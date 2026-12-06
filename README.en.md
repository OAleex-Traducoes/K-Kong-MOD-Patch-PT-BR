# K-Kong MOD Patch PT-BR

**Português (padrão):** [README.md](README.md) · **English**

Fan translation mod into Brazilian Portuguese for *Peter Jackson's King Kong: The Official Game of the Movie*, distributed as a patch. It does not include the game: it only works when applied to an original copy you already own.

It is a **free, independent and non-commercial** project, made by fans of the game and of romhacking. It has no affiliation with Ubisoft, Universal or any other rights holder.

## Identify your copy

Pick the package by your **copy's ID**.

| Platform | Package ID | Version | Changelog | Where to find the ID |
| --- | --- | --- | --- | --- |
| NGC | `GWKE41` | `v1.0` | - | Game ID in the image header |
| PS2 | `SLUS-21311` | `v2.0` | Translation fully redone, with more consistent terms and dialogue. | Boot executable named in `SYSTEM.CNF`, written `SLUS_213.11` |
| PSP | `ULUS-10072` | `v1.0` | - | `UMD_DATA.BIN` |
| Xbox | `5553004C` | `v1.0` | - | Title ID in the `default.xbe` certificate |
| X360 | `555307D3` | `v1.0` | - | Title ID in `default.xex` |
| PC (WIN) | `KK-WIN` | `v2.0` | Translation fully redone, with more consistent terms and dialogue. | **Signature Edition** of the game. The PC version has no code of its own, so `KK-WIN` is the project identifier |

The translation debuted on PS2 in 2023. `v2.0` updates the PS2 and PC `v1.0`.

## Translation status

| Area | Status |
| --- | --- |
| Text | 100% |
| Graphics | N/A |
| Videos | N/A |
| Accents | 100% |
| Review | 100% |

## How to install

1. Find your copy's ID in the table above.
2. Download your edition's ZIP, named `KKong-PLATFORM-Patch-BR-ID.zip` (for example, `KKong-X360-Patch-BR-555307D3.zip`), once the package is available.
3. Extract the whole ZIP. The `Patches` folder must stay next to the executable.
4. Open `Assistente de Instalação (ID).exe` and follow the steps in `LEIA-ME.txt`. The installer and its instructions are in Portuguese.

## External applications

This section lists the third-party tools used by the installers, their licenses and project links.

The sources and scripts used to edit the text and files are in [`src/Tools/`](src/Tools/).

| Tool | Purpose | Editions | License | Project |
| --- | --- | --- | --- | --- |
| Xdelta3 (Joshua MacDonald) | Applies the `.xdelta` (VCDIFF) patches | All | Apache-2.0 on consoles. On PC, xdelta 3.0.11, license to be confirmed | [jmacd/xdelta](https://github.com/jmacd/xdelta) |
| DolphinTool (Dolphin Emulator) | Extracts and rebuilds the image | GameCube | GPL-2.0-or-later | [dolphin-emu/dolphin](https://github.com/dolphin-emu/dolphin) |
| mkps2iso / dumps2iso | Extracts and rebuilds the ISO | PS2 | GPL-2.0 | [N4gtan/mkps2iso](https://github.com/N4gtan/mkps2iso) |
| mkpsxiso / dumpsxiso | Support tools in the PS2 package | PS2 | GPL-2.0 | [Lameguy64/mkpsxiso](https://github.com/Lameguy64/mkpsxiso) |
| extract-xiso (XboxDev) | Extracts and rebuilds the image | Xbox and Xbox 360 | Modified BSD | [XboxDev/extract-xiso](https://github.com/XboxDev/extract-xiso) |
| STFS-Forge | Handles STFS/GOD packages | Xbox 360 | To be defined | [OAleex/STFS-Forge](https://github.com/OAleex/STFS-Forge) |
| god2iso (XSF header) | Converts GOD packages to a temporary ISO | Xbox 360 | CC BY-SA 4.0 | [raburton/god2iso](https://github.com/raburton/god2iso) |
| Inno Setup | Installer base | PC | Inno Setup License | [jrsoftware.org](https://jrsoftware.org/isinfo.php) |
| WebView2 Loader (Microsoft) | Displays the installer pages | PC | WebView2 SDK License | [Microsoft WebView2](https://developer.microsoft.com/microsoft-edge/webview2/) |

## Credits

| Role | Name |
| --- | --- |
| Project Lead | OAleex |
| Romhacking | OAleex |
| Translation | OAleex and Lucaz “BIG BOSS” Andrade |
| Review | OAleex and Lucaz “BIG BOSS” Andrade |
| Graphics Editing | OAleex (PC and PS2) |
| Video Editing | *to be confirmed* |
| Text Tool | Master Luc and OAleex |
| File Tool | Aluigi |
| Graphics Tool | N/A |
| Testing | OAleex |
| Installer | OAleex |

## License

The patch, the translation and the documentation are licensed under [CC BY-NC-ND 4.0](LICENSE): share with credit, non-commercially and without modified versions, which includes the game with the patch already applied. The license covers only the project's own work, not the game.

## Rights

*Peter Jackson's King Kong: The Official Game of the Movie* was developed and published by Ubisoft in 2005, under license from Universal, based on Peter Jackson's film *King Kong* (2005). The game, the film, the characters, the trademarks and all original materials belong to their respective owners. See [Ubisoft's 2004–2005 annual report](https://staticctf.ubisoft.com/8aefmxkxpxwl/4nfaFHUL3ELhByQCtTkHTE/7fbcdc27f8fbcc94f5ee1a66d004524f/annual_report_2004-2005_UK.pdf), which records the agreement with Universal for the game.

This repository publishes only the patch, to be applied to the user's original copy. Third-party tools are listed under [External applications](#external-applications).

Distributing only the patch, without game files, is standard practice in romhacking communities. [Romhack Plaza](https://community.romhackplaza.org/help/terms/), for example, accepts patches and does not accept ROMs.
