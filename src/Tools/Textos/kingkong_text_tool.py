import struct
import sys
from dataclasses import dataclass
from pathlib import Path


TEXT_ENCODING = "latin1"
# The game mixes Western text with Polish menu strings. Keep the byte-preserving
# Latin1 base: a blanket CP1252 conversion would turn Polish 0x9C/0x9F into œ/Ÿ.
# Map the extra glyphs explicitly, and accept legacy Latin1 TXT files on input.
GAME_CHARACTERS = {"\x92": "\u2019", "\x9c": "\u015b", "\x9f": "\u017a"}
DECODE_GAME_CHARACTERS = str.maketrans(GAME_CHARACTERS)
ENCODE_GAME_CHARACTERS = str.maketrans(
    {character: byte for byte, character in GAME_CHARACTERS.items()}
)
TXG_TAG = b".txg"
TXL_TAG = b".txl"
TXL_SLOT_COUNT = 29
NO_STRING_OFFSET = 0xFFFFFFFF
ZERO_REFERENCE = b"\x00" * 8

SECTION_SIZE = struct.Struct("<I")
REFERENCE = struct.Struct("<I4s")
TEXT_ENTRY = struct.Struct("<IiIIII")


class ToolError(Exception):
    """An input error that can be displayed without a traceback."""


class ArchiveFormatError(ToolError):
    """The DEC archive does not follow the documented binary grammar."""


@dataclass
class TextEntry:
    identifier: int
    signed_field: int
    original_offset: int
    field_3: int
    field_4: int
    field_5: int
    text: str | None


@dataclass
class TextBlock:
    entries: list[TextEntry]


@dataclass
class Section:
    offset: int
    payload: bytes
    text_block: TextBlock | None = None


@dataclass
class Archive:
    sections: list[Section]
    group_count: int
    txg_record_count: int
    txl_table_count: int

    @property
    def text_blocks(self) -> list[TextBlock]:
        return [
            section.text_block
            for section in self.sections
            if section.text_block is not None
        ]

    @property
    def editable_entries(self) -> list[TextEntry]:
        return [
            entry
            for block in self.text_blocks
            for entry in block.entries
            if entry.text is not None
        ]


def split_sections(data: bytes) -> list[Section]:
    """Read the archive's complete sequence of size-prefixed sections."""
    sections = []
    offset = 0

    while offset < len(data):
        if len(data) - offset < SECTION_SIZE.size:
            raise ArchiveFormatError(
                f"Truncated section size at 0x{offset:X}: "
                f"only {len(data) - offset} byte(s) remain"
            )

        payload_size = SECTION_SIZE.unpack_from(data, offset)[0]
        payload_start = offset + SECTION_SIZE.size
        payload_end = payload_start + payload_size
        if payload_end > len(data):
            available = len(data) - payload_start
            raise ArchiveFormatError(
                f"Truncated section at 0x{offset:X}: declared {payload_size} "
                f"byte(s), only {available} available"
            )

        sections.append(Section(offset, data[payload_start:payload_end]))
        offset = payload_end

    return sections


def parse_reference_table(
    payload: bytes,
    expected_tag: bytes,
    *,
    slot_count: int | None,
    context: str,
) -> list[int | None]:
    """Parse an exact table of zero slots or tagged 8-byte references."""
    if not payload or len(payload) % REFERENCE.size != 0:
        raise ArchiveFormatError(
            f"{context} must contain complete {REFERENCE.size}-byte slots"
        )

    actual_slots = len(payload) // REFERENCE.size
    if slot_count is not None and actual_slots != slot_count:
        raise ArchiveFormatError(
            f"{context} must contain exactly {slot_count} slots, "
            f"found {actual_slots}"
        )

    records = []
    for slot_index in range(actual_slots):
        start = slot_index * REFERENCE.size
        record = payload[start:start + REFERENCE.size]
        if record == ZERO_REFERENCE:
            records.append(None)
            continue

        identifier, tag = REFERENCE.unpack(record)
        if tag != expected_tag:
            raise ArchiveFormatError(
                f"{context}, slot {slot_index}: expected "
                f"{expected_tag.decode('ascii')}, found {tag!r}"
            )
        records.append(identifier)

    if all(record is None for record in records):
        raise ArchiveFormatError(f"{context} contains no references")

    return records


def matches_reference_table(
    payload: bytes,
    expected_tag: bytes,
    *,
    slot_count: int | None,
) -> bool:
    """Match a grammar token using its complete binary definition."""
    try:
        parse_reference_table(
            payload,
            expected_tag,
            slot_count=slot_count,
            context="reference table",
        )
    except ArchiveFormatError:
        return False
    return True


def parse_text_block(payload: bytes, *, context: str) -> TextBlock:
    """Parse a TEXT payload and require exact, sequential string storage."""
    if len(payload) < SECTION_SIZE.size:
        raise ArchiveFormatError(f"{context} is missing its entry count")

    entry_count = SECTION_SIZE.unpack_from(payload)[0]
    if entry_count == 0:
        raise ArchiveFormatError(f"{context} has zero entries")

    string_pool_start = SECTION_SIZE.size + entry_count * TEXT_ENTRY.size
    if string_pool_start > len(payload):
        raise ArchiveFormatError(
            f"{context} declares {entry_count} entries, but the table is truncated"
        )

    string_pool = payload[string_pool_start:]
    string_cursor = 0
    entries = []

    for entry_index in range(entry_count):
        entry_offset = SECTION_SIZE.size + entry_index * TEXT_ENTRY.size
        values = TEXT_ENTRY.unpack_from(payload, entry_offset)
        identifier, signed_field, text_offset, field_3, field_4, field_5 = values

        if text_offset == NO_STRING_OFFSET:
            text = None
        else:
            if text_offset != string_cursor:
                raise ArchiveFormatError(
                    f"{context}, entry {entry_index}: string offset is "
                    f"0x{text_offset:X}, expected 0x{string_cursor:X}"
                )

            terminator = string_pool.find(b"\x00", string_cursor)
            if terminator < 0:
                raise ArchiveFormatError(
                    f"{context}, entry {entry_index}: string has no NUL terminator"
                )

            text = string_pool[string_cursor:terminator].decode(TEXT_ENCODING).translate(
                DECODE_GAME_CHARACTERS
            )
            string_cursor = terminator + 1

        entries.append(
            TextEntry(
                identifier,
                signed_field,
                text_offset,
                field_3,
                field_4,
                field_5,
                text,
            )
        )

    if string_cursor != len(string_pool):
        raise ArchiveFormatError(
            f"{context} leaves {len(string_pool) - string_cursor} "
            "unclaimed byte(s) in its string pool"
        )

    return TextBlock(entries)


def parse_archive(data: bytes) -> Archive:
    """Parse the full DEC grammar without content-based TEXT guessing."""
    sections = split_sections(data)
    section_index = 0
    group_count = 0
    txg_record_count = 0
    txl_table_count = 0

    while section_index < len(sections):
        section = sections[section_index]
        if not section.payload:
            section_index += 1
            continue

        graphics = parse_reference_table(
            section.payload,
            TXG_TAG,
            slot_count=None,
            context=f"section {section_index} at 0x{section.offset:X} (TXG table)",
        )
        graphics_count = sum(record is not None for record in graphics)
        group_count += 1
        txg_record_count += graphics_count
        section_index += 1

        for graphic_index in range(graphics_count):
            if section_index >= len(sections):
                raise ArchiveFormatError(
                    f"TXG group {group_count - 1} is missing TXL table "
                    f"{graphic_index}"
                )

            language_section = sections[section_index]
            parse_reference_table(
                language_section.payload,
                TXL_TAG,
                slot_count=TXL_SLOT_COUNT,
                context=(
                    f"section {section_index} at 0x{language_section.offset:X} "
                    "(TXL table)"
                ),
            )
            txl_table_count += 1
            section_index += 1

            if section_index >= len(sections):
                continue

            candidate = sections[section_index]
            more_graphics_in_group = graphic_index + 1 < graphics_count

            if more_graphics_in_group and matches_reference_table(
                candidate.payload,
                TXL_TAG,
                slot_count=TXL_SLOT_COUNT,
            ):
                continue

            if not candidate.payload or matches_reference_table(
                candidate.payload,
                TXG_TAG,
                slot_count=None,
            ):
                if more_graphics_in_group:
                    raise ArchiveFormatError(
                        f"TXG group {group_count - 1} is missing TXL table "
                        f"{graphic_index + 1}"
                    )
                continue

            candidate.text_block = parse_text_block(
                candidate.payload,
                context=f"section {section_index} at 0x{candidate.offset:X} (TEXT)",
            )
            section_index += 1

    return Archive(
        sections,
        group_count,
        txg_record_count,
        txl_table_count,
    )


def build_text_block(block: TextBlock) -> bytes:
    string_pool = bytearray()
    offsets = []

    for entry_index, entry in enumerate(block.entries):
        if entry.text is None:
            offsets.append(NO_STRING_OFFSET)
            continue

        if "\x00" in entry.text:
            raise ToolError(f"TEXT entry {entry_index} contains a NUL character")

        try:
            encoded = entry.text.translate(ENCODE_GAME_CHARACTERS).encode(TEXT_ENCODING)
        except UnicodeEncodeError as exc:
            character = entry.text[exc.start]
            raise ToolError(
                f"TEXT entry {entry_index} contains an unsupported character: "
                f"U+{ord(character):04X}"
            ) from None

        offsets.append(len(string_pool))
        string_pool.extend(encoded)
        string_pool.append(0)

    payload = bytearray(SECTION_SIZE.pack(len(block.entries)))
    for entry, text_offset in zip(block.entries, offsets):
        payload.extend(
            TEXT_ENTRY.pack(
                entry.identifier,
                entry.signed_field,
                text_offset,
                entry.field_3,
                entry.field_4,
                entry.field_5,
            )
        )
    payload.extend(string_pool)
    return bytes(payload)


def build_archive(archive: Archive) -> bytes:
    output = bytearray()
    for section in archive.sections:
        payload = (
            build_text_block(section.text_block)
            if section.text_block is not None
            else section.payload
        )
        output.extend(SECTION_SIZE.pack(len(payload)))
        output.extend(payload)
    return bytes(output)


def encode_text_line(text: str) -> str:
    """Encode one game string as one reversible line of UTF-8 text."""
    return text.replace("\\", "\\\\").replace("\n", "\\n").replace("\r", "\\r")


def decode_text_line(line: str, *, line_number: int) -> str:
    """Decode the strict backslash syntax used by extracted TXT files."""
    output = []
    index = 0
    while index < len(line):
        character = line[index]
        if character != "\\":
            if character == "\x00":
                raise ToolError(f"TXT line {line_number} contains a NUL character")
            output.append(character)
            index += 1
            continue

        if index + 1 >= len(line):
            raise ToolError(f"TXT line {line_number} ends with an incomplete escape")

        escaped = line[index + 1]
        replacements = {"\\": "\\", "n": "\n", "r": "\r"}
        if escaped not in replacements:
            raise ToolError(
                f"TXT line {line_number} contains unsupported escape \\{escaped}"
            )
        output.append(replacements[escaped])
        index += 2

    return "".join(output)


def translation_lines(content: str, *, expected_count: int) -> list[str]:
    """Split a TXT file while preserving empty strings, including the last one."""
    if content.endswith("\n"):
        lines = content[:-1].split("\n")
    elif content:
        lines = content.split("\n")
    elif expected_count == 1:
        lines = [""]
    else:
        lines = []

    if len(lines) != expected_count:
        raise ToolError(
            f"TXT file must contain exactly {expected_count} line(s), "
            f"found {len(lines)}"
        )
    return lines


def require_dec_path(input_file: str | Path) -> Path:
    path = Path(input_file)
    if path.suffix.lower() != ".dec":
        raise ToolError(f"Expected a .dec file, received: {path}")
    if not path.is_file():
        raise ToolError(f"DEC file not found: {path}")
    return path


def block_txt_path(dec_path: Path, block_index: int) -> Path:
    return dec_path.with_name(f"{dec_path.stem}_{block_index:03d}.txt")


def extract(input_file: str | Path) -> list[Path]:
    dec_path = require_dec_path(input_file)
    archive = parse_archive(dec_path.read_bytes())
    txt_paths = []
    string_count = 0

    for block_index, block in enumerate(archive.text_blocks):
        txt_path = block_txt_path(dec_path, block_index)
        editable_entries = [entry for entry in block.entries if entry.text is not None]
        content = "".join(
            encode_text_line(entry.text) + "\n" for entry in editable_entries
        )

        with txt_path.open("w", encoding="utf-8", newline="\n") as output:
            output.write(content)

        txt_paths.append(txt_path)
        string_count += len(editable_entries)

    print(
        f"Extracted {string_count} string(s) to "
        f"{len(txt_paths)} TXT block file(s)"
    )
    return txt_paths


def reinsert(input_file: str | Path) -> Path:
    dec_path = require_dec_path(input_file)
    archive = parse_archive(dec_path.read_bytes())
    string_count = 0

    for block_index, block in enumerate(archive.text_blocks):
        txt_path = block_txt_path(dec_path, block_index)
        if not txt_path.is_file():
            raise ToolError(f"TXT block file not found: {txt_path}")

        editable_entries = [entry for entry in block.entries if entry.text is not None]
        with txt_path.open("r", encoding="utf-8", newline=None) as source:
            lines = translation_lines(
                source.read(),
                expected_count=len(editable_entries),
            )

        decoded = [
            decode_text_line(line, line_number=index + 1)
            for index, line in enumerate(lines)
        ]
        for entry, text in zip(editable_entries, decoded):
            entry.text = text
        string_count += len(decoded)

    output = build_archive(archive)
    dec_path.write_bytes(output)
    print(
        f"Reinserted {string_count} string(s) from "
        f"{len(archive.text_blocks)} TXT block file(s): {dec_path}"
    )
    return dec_path


def print_usage(program: str) -> None:
    print("King Kong PS2 text tool")
    print()
    print("Usage:")
    print(f"  python {program} extract <file.dec>")
    print(f"  python {program} reinsert <file.dec>")
    print()
    print("Extraction creates numbered UTF-8 files such as file_000.txt.")
    print("Reinsertion reads those block files and updates the .dec file in place.")


def main(argv: list[str] | None = None) -> int:
    arguments = sys.argv[1:] if argv is None else argv
    if not arguments:
        print_usage(Path(sys.argv[0]).name)
        return 0

    command = arguments[0].lower()
    if command not in {"extract", "reinsert"}:
        raise ToolError(
            f"Unknown command: {command}. Use 'extract' or 'reinsert'."
        )
    if len(arguments) != 2:
        raise ToolError(f"Command '{command}' requires exactly one .dec file")

    if command == "extract":
        extract(arguments[1])
    else:
        reinsert(arguments[1])
    return 0


if __name__ == "__main__":
    try:
        sys.exit(main())
    except (ToolError, OSError, UnicodeError) as error:
        print(f"Error: {error}", file=sys.stderr)
        sys.exit(1)
