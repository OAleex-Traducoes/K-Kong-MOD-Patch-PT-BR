using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace KingKongPatch
{
    internal sealed class Recurso
    {
        internal readonly ushort Tipo, Nome, Idioma;
        internal readonly byte[] Dados;
        internal string Chave { get { return Tipo + "/" + Nome + "/" + Idioma; } }

        internal Recurso(ushort tipo, ushort nome, ushort idioma, byte[] dados)
        { Tipo = tipo; Nome = nome; Idioma = idioma; Dados = dados; }
    }

    internal static class Recursos
    {
        private static readonly Encoding Unicode = new UnicodeEncoding(false, false, true);
        private static readonly Encoding Ansi = Encoding.GetEncoding(1252,
            EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);

        internal static List<Recurso> Ler(string arquivo)
        {
            IntPtr modulo = LoadLibraryExW(arquivo, IntPtr.Zero, 0x22);
            if (modulo == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
            List<Recurso> resultado = new List<Recurso>();
            Exception erro = null;
            try
            {
                EnumTipo tipos = delegate(IntPtr h, IntPtr tipo, IntPtr p)
                {
                    try
                    {
                        ushort t = Id(tipo);
                        EnumNome nomes = delegate(IntPtr h2, IntPtr t2, IntPtr nome, IntPtr p2)
                        {
                            try
                            {
                                ushort n = Id(nome);
                                EnumIdioma idiomas = delegate(IntPtr h3, IntPtr t3, IntPtr n3, ushort idioma, IntPtr p3)
                                {
                                    try
                                    {
                                        IntPtr recurso = FindResourceExW(h3, t3, n3, idioma);
                                        if (recurso == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
                                        uint tamanho = SizeofResource(h3, recurso);
                                        IntPtr carregado = LoadResource(h3, recurso);
                                        IntPtr dados = LockResource(carregado);
                                        if (dados == IntPtr.Zero && tamanho != 0)
                                            throw new Win32Exception(Marshal.GetLastWin32Error());
                                        byte[] bytes = new byte[checked((int)tamanho)];
                                        if (bytes.Length != 0) Marshal.Copy(dados, bytes, 0, bytes.Length);
                                        resultado.Add(new Recurso(t, n, idioma, bytes));
                                        return true;
                                    }
                                    catch (Exception e) { erro = e; return false; }
                                };
                                bool ok = EnumResourceLanguagesW(h2, t2, nome, idiomas, IntPtr.Zero);
                                GC.KeepAlive(idiomas);
                                if (!ok && erro == null) erro = new Win32Exception(Marshal.GetLastWin32Error());
                                return ok;
                            }
                            catch (Exception e) { erro = e; return false; }
                        };
                        bool sucesso = EnumResourceNamesW(h, tipo, nomes, IntPtr.Zero);
                        GC.KeepAlive(nomes);
                        if (!sucesso && erro == null) erro = new Win32Exception(Marshal.GetLastWin32Error());
                        return sucesso;
                    }
                    catch (Exception e) { erro = e; return false; }
                };
                bool enumerado = EnumResourceTypesW(modulo, tipos, IntPtr.Zero);
                GC.KeepAlive(tipos);
                if (erro != null) throw erro;
                if (!enumerado) throw new Win32Exception(Marshal.GetLastWin32Error());
                return resultado;
            }
            finally { FreeLibrary(modulo); }
        }

        private static ushort Id(IntPtr valor)
        {
            long id = valor.ToInt64();
            if (id < 0 || id > ushort.MaxValue) throw new InvalidDataException("Recurso nomeado não suportado.");
            return (ushort)id;
        }

        internal static List<Recurso> Traduzir(List<Recurso> originais, string arquivo)
        {
            List<Recurso> resultado = new List<Recurso>();
            foreach (Recurso r in originais)
            {
                byte[] dados = r.Dados;
                switch (r.Tipo)
                {
                    case 4: dados = Menu(dados); break;
                    case 6: dados = Tabela(dados, r.Nome, arquivo); break;
                    case 5: dados = Dialogo(dados); break;
                    case 23: dados = Html(dados); break;
                    case 240: dados = DlgInit(dados); break;
                }
                resultado.Add(new Recurso(r.Tipo, r.Nome, r.Idioma, dados));
            }
            return resultado;
        }

        private static byte[] Tabela(byte[] dados, ushort bloco, string arquivo)
        {
            using (BinaryReader r = new BinaryReader(new MemoryStream(dados), Unicode))
            using (MemoryStream saida = new MemoryStream())
            using (BinaryWriter w = new BinaryWriter(saida, Unicode))
            {
                for (int i = 0; i < 16; i++)
                {
                    string texto = Unicode.GetString(LerBytes(r, r.ReadUInt16() * 2));
                    string porId;
                    int id = (bloco - 1) * 16 + i;
                    texto = texto.Length > 0 && Traducoes.TraduzirPorId(arquivo, id, out porId)
                        ? porId : Traducoes.Traduzir(texto);
                    w.Write(checked((ushort)texto.Length));
                    w.Write(Unicode.GetBytes(texto));
                }
                Fim(r);
                return saida.ToArray();
            }
        }

        private static byte[] Menu(byte[] dados)
        {
            if (dados.Length < 4 || BitConverter.ToUInt16(dados, 0) != 0) return dados;
            using (BinaryReader r = new BinaryReader(new MemoryStream(dados), Unicode))
            using (MemoryStream saida = new MemoryStream())
            using (BinaryWriter w = new BinaryWriter(saida, Unicode))
            {
                w.Write(LerBytes(r, 4 + BitConverter.ToUInt16(dados, 2)));
                ItensMenu(r, w);
                Fim(r);
                return saida.ToArray();
            }
        }

        private static void ItensMenu(BinaryReader r, BinaryWriter w)
        {
            while (true)
            {
                ushort flags = r.ReadUInt16();
                w.Write(flags);
                if ((flags & 0x10) == 0) w.Write(r.ReadUInt16());
                Campo(r, w, true);
                if ((flags & 0x10) != 0) ItensMenu(r, w);
                if ((flags & 0x80) != 0) return;
            }
        }

        private static byte[] Dialogo(byte[] dados)
        {
            bool ex = dados.Length >= 4 && dados[0] == 1 && dados[1] == 0 && dados[2] == 255 && dados[3] == 255;
            using (BinaryReader r = new BinaryReader(new MemoryStream(dados), Unicode))
            using (MemoryStream saida = new MemoryStream())
            using (BinaryWriter w = new BinaryWriter(saida, Unicode))
            {
                byte[] cabecalho = LerBytes(r, ex ? 26 : 18);
                w.Write(cabecalho);
                ushort controles = BitConverter.ToUInt16(cabecalho, ex ? 16 : 8);
                uint estilo = BitConverter.ToUInt32(cabecalho, ex ? 12 : 0);
                Campo(r, w, false);
                Campo(r, w, false);
                Campo(r, w, true);
                if ((estilo & 0x40) != 0)
                {
                    w.Write(LerBytes(r, ex ? 6 : 2));
                    Campo(r, w, false);
                }
                for (int i = 0; i < controles; i++)
                {
                    while ((r.BaseStream.Position & 3) != 0) r.ReadByte();
                    while ((saida.Position & 3) != 0) w.Write((byte)0);
                    w.Write(LerBytes(r, ex ? 24 : 18));
                    Campo(r, w, false);
                    Campo(r, w, true);
                    ushort extra = r.ReadUInt16();
                    w.Write(extra);
                    w.Write(LerBytes(r, ex ? extra : Math.Max(extra - 2, 0)));
                }
                Fim(r);
                return saida.ToArray();
            }
        }

        private static void Campo(BinaryReader r, BinaryWriter w, bool traduzir)
        {
            ushort primeiro = r.ReadUInt16();
            if (primeiro == 0 || primeiro == 0xFFFF)
            {
                w.Write(primeiro);
                if (primeiro == 0xFFFF) w.Write(r.ReadUInt16());
                return;
            }
            StringBuilder s = new StringBuilder();
            s.Append((char)primeiro);
            ushort c;
            while ((c = r.ReadUInt16()) != 0) s.Append((char)c);
            string texto = s.ToString();
            if (traduzir) texto = Traducoes.Traduzir(texto);
            w.Write(Unicode.GetBytes(texto));
            w.Write((ushort)0);
        }

        private static byte[] Html(byte[] dados)
        {
            string html = Ansi.GetString(dados);
            html = Regex.Replace(html, @">([^<>]*)<", delegate(Match m)
            { return ">" + Traducoes.Traduzir(m.Groups[1].Value) + "<"; });
            return Ansi.GetBytes(html);
        }

        private static byte[] DlgInit(byte[] dados)
        {
            using (BinaryReader r = new BinaryReader(new MemoryStream(dados)))
            using (MemoryStream saida = new MemoryStream())
            using (BinaryWriter w = new BinaryWriter(saida))
            {
                while (true)
                {
                    ushort controle = r.ReadUInt16();
                    w.Write(controle);
                    if (controle == 0) break;
                    ushort mensagem = r.ReadUInt16();
                    uint tamanho = r.ReadUInt32();
                    byte[] valor = LerBytes(r, checked((int)tamanho));
                    if (mensagem == 0x403 && valor.Length > 0 && valor[valor.Length - 1] == 0)
                    {
                        string texto = Ansi.GetString(valor, 0, valor.Length - 1);
                        valor = Ansi.GetBytes(Traducoes.Traduzir(texto) + "\0");
                    }
                    w.Write(mensagem);
                    w.Write((uint)valor.Length);
                    w.Write(valor);
                }
                Fim(r);
                return saida.ToArray();
            }
        }

        private static byte[] LerBytes(BinaryReader r, int tamanho)
        {
            byte[] dados = r.ReadBytes(tamanho);
            if (dados.Length != tamanho) throw new InvalidDataException("Recurso truncado.");
            return dados;
        }

        private static void Fim(BinaryReader r)
        {
            if (r.BaseStream.Position != r.BaseStream.Length)
                throw new InvalidDataException("Tamanho inesperado de recurso.");
        }

        internal static void Gravar(string arquivo, List<Recurso> originais, List<Recurso> novos)
        {
            IntPtr atualizacao = BeginUpdateResourceW(arquivo, false);
            if (atualizacao == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
            try
            {
                for (int i = 0; i < novos.Count; i++)
                {
                    Recurso r = novos[i];
                    if (Iguais(r.Dados, originais[i].Dados)) continue;
                    if (!UpdateResourceW(atualizacao, new IntPtr(r.Tipo), new IntPtr(r.Nome),
                        r.Idioma, r.Dados, (uint)r.Dados.Length))
                        throw new Win32Exception(Marshal.GetLastWin32Error());
                }
                IntPtr finalizar = atualizacao;
                atualizacao = IntPtr.Zero;
                if (!EndUpdateResourceW(finalizar, false)) throw new Win32Exception(Marshal.GetLastWin32Error());
            }
            finally
            {
                if (atualizacao != IntPtr.Zero) EndUpdateResourceW(atualizacao, true);
            }
        }

        internal static bool Equivalentes(List<Recurso> esperados, List<Recurso> reais)
        {
            if (esperados.Count != reais.Count) return false;
            Dictionary<string, byte[]> indice = new Dictionary<string, byte[]>();
            foreach (Recurso r in reais) indice.Add(r.Chave, r.Dados);
            foreach (Recurso r in esperados)
            {
                byte[] dados;
                if (!indice.TryGetValue(r.Chave, out dados) || !Iguais(r.Dados, dados)) return false;
            }
            return true;
        }

        internal static bool Iguais(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }

        [return: MarshalAs(UnmanagedType.Bool)]
        private delegate bool EnumTipo(IntPtr modulo, IntPtr tipo, IntPtr parametro);
        [return: MarshalAs(UnmanagedType.Bool)]
        private delegate bool EnumNome(IntPtr modulo, IntPtr tipo, IntPtr nome, IntPtr parametro);
        [return: MarshalAs(UnmanagedType.Bool)]
        private delegate bool EnumIdioma(IntPtr modulo, IntPtr tipo, IntPtr nome, ushort idioma, IntPtr parametro);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr LoadLibraryExW(string arquivo, IntPtr reservado, uint flags);
        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool FreeLibrary(IntPtr modulo);
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool EnumResourceTypesW(IntPtr modulo, EnumTipo callback, IntPtr parametro);
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool EnumResourceNamesW(IntPtr modulo, IntPtr tipo, EnumNome callback, IntPtr parametro);
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool EnumResourceLanguagesW(IntPtr modulo, IntPtr tipo, IntPtr nome, EnumIdioma callback, IntPtr parametro);
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr FindResourceExW(IntPtr modulo, IntPtr tipo, IntPtr nome, ushort idioma);
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint SizeofResource(IntPtr modulo, IntPtr recurso);
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr LoadResource(IntPtr modulo, IntPtr recurso);
        [DllImport("kernel32.dll")]
        private static extern IntPtr LockResource(IntPtr recurso);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr BeginUpdateResourceW(string arquivo, [MarshalAs(UnmanagedType.Bool)] bool apagar);
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UpdateResourceW(IntPtr atualizacao, IntPtr tipo, IntPtr nome,
            ushort idioma, byte[] dados, uint tamanho);
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool EndUpdateResourceW(IntPtr atualizacao, [MarshalAs(UnmanagedType.Bool)] bool descartar);
    }
}
