using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace KingKongPatch
{
    internal enum Tratamento { Recursos, Codigo, Mensagens, Mcl }

    internal sealed class Alvo
    {
        internal readonly string Arquivo, HashOriginal;
        internal readonly Tratamento[] Etapas;

        internal Alvo(string arquivo, string hash, params Tratamento[] etapas)
        { Arquivo = arquivo; HashOriginal = hash; Etapas = etapas; }
    }

    internal static class Program
    {
        internal static readonly Alvo[] Alvos =
        {
            new Alvo("ResLang_EN.dll", "36E5D73E8726AAA525E7E7B6B314E10F6FFDC9A8B3F4AB2E0038E90B55CFB2F6", Tratamento.Recursos),
            new Alvo("CheckApplication.exe", "83ECAFB3F40DF618B3EC4675C387F21A196DD166C100960103EEE7E6F5207966", Tratamento.Recursos),
            new Alvo("SettingsApplication.exe", "F1F312AC391A82DDBE0FC0D051AA65EFC51DFC6813D9223E415EAA66ED51AFCB", Tratamento.Recursos),
            new Alvo("RegistrationReminder.exe", "A8C71C528EC9BB3BFC4B18E5A382D043259E88BAD530D9EA3F42934F440973F4", Tratamento.Codigo, Tratamento.Recursos),
            new Alvo("Installer.exe", "2C19A255F7BADFBFA89578311F73D0C0539421FD0EA136A8E38C23F97F1D8874", Tratamento.Recursos),
            new Alvo("KingKongP.msg", "4E2399116352D12926045382E6C802C648980085691B84BEFDA689B8F8B68543", Tratamento.Mensagens),
            new Alvo("KingKongP.dll", "A084F9FAEEEA94B8FAB0FF711B9D79DB20E18376DA83B2B48D62D40F37BB2B5F", Tratamento.Codigo),
            new Alvo("MCEAppLauncherKingKongGame.mcl", "98609AA4280C3206B6A52243F9F3F470E8A49115936DD7A3B8EA970EA5F8E686", Tratamento.Mcl),
        };

        [STAThread]
        private static int Main(string[] args)
        {
            try { return Aplicar(args.Length > 0 ? args[0] : AppDomain.CurrentDomain.BaseDirectory); }
            catch (IOException) { return 5; }
            catch (UnauthorizedAccessException) { return 5; }
            catch (Win32Exception) { return 5; }
            catch (Exception) { return 6; }
        }

        private static int Aplicar(string pasta)
        {
            pasta = Path.GetFullPath(pasta);
            if (!Directory.Exists(pasta)) return 2;
            foreach (Alvo alvo in Alvos)
            {
                string caminho = Path.Combine(pasta, alvo.Arquivo);
                if (!File.Exists(caminho)) return 2;
                if (Hash(caminho) != alvo.HashOriginal) return 3;
            }

            List<string> temporarios = new List<string>();
            try
            {
                foreach (Alvo alvo in Alvos)
                {
                    string caminho = Path.Combine(pasta, alvo.Arquivo);
                    string temporario = Path.Combine(pasta, ".kkpatch-" + Guid.NewGuid().ToString("N") + ".tmp");
                    temporarios.Add(temporario);
                    File.Copy(caminho, temporario, false);
                    File.SetAttributes(temporario, File.GetAttributes(temporario) & ~FileAttributes.ReadOnly);
                    foreach (Tratamento etapa in alvo.Etapas)
                        if (!Executar(etapa, alvo.Arquivo, temporario)) return 6;
                }

                for (int i = 0; i < Alvos.Length; i++)
                {
                    string caminho = Path.Combine(pasta, Alvos[i].Arquivo);
                    if (Hash(caminho) != Alvos[i].HashOriginal) return 3;
                    FileAttributes atributos = File.GetAttributes(caminho);
                    if ((atributos & FileAttributes.ReadOnly) != 0)
                        File.SetAttributes(caminho, atributos & ~FileAttributes.ReadOnly);
                    if (!MoveFileExW(temporarios[i], caminho, 0x1 | 0x8))
                    {
                        int erro = Marshal.GetLastWin32Error();
                        File.SetAttributes(caminho, atributos);
                        throw new Win32Exception(erro);
                    }
                    File.SetAttributes(caminho, atributos);
                }
                return 0;
            }
            finally
            {
                foreach (string temporario in temporarios)
                    if (File.Exists(temporario)) File.Delete(temporario);
            }
        }

        private static bool Executar(Tratamento etapa, string nome, string arquivo)
        {
            switch (etapa)
            {
                case Tratamento.Recursos:
                    List<Recurso> recursos = Recursos.Ler(arquivo);
                    List<Recurso> traduzidos = Recursos.Traduzir(recursos, nome);
                    Recursos.Gravar(arquivo, recursos, traduzidos);
                    return Recursos.Equivalentes(traduzidos, Recursos.Ler(arquivo));
                case Tratamento.Codigo:
                    return Codigo.Aplicar(arquivo, nome);
                case Tratamento.Mensagens:
                    return Mensagens.Aplicar(arquivo);
                case Tratamento.Mcl:
                    return Mcl.Aplicar(arquivo);
            }
            return false;
        }

        private static string Hash(string arquivo)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(arquivo))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "");
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool MoveFileExW(string existente, string destino, uint flags);
    }
}
