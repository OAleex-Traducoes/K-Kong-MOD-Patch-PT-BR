using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace KingKongPatch
{
    internal static class Program
    {
        internal const string HashOriginal = "36E5D73E8726AAA525E7E7B6B314E10F6FFDC9A8B3F4AB2E0038E90B55CFB2F6";

        // WinExe: sem console, caixas de diálogo ou arquivos de log.
        [STAThread]
        private static int Main()
        {
            try { return Aplicar(); }
            catch (IOException) { return 5; }
            catch (UnauthorizedAccessException) { return 5; }
            catch (Win32Exception) { return 5; }
            catch (Exception) { return 6; }
        }

        private static int Aplicar()
        {
            string pasta = AppDomain.CurrentDomain.BaseDirectory;
            string alvo = Path.Combine(pasta, "ResLang_EN.dll");
            if (!File.Exists(alvo)) return 2;
            if (Hash(alvo) != HashOriginal) return 3;

            List<Recurso> recursos = Recursos.Ler(alvo);
            List<Recurso> traduzidos = Recursos.Traduzir(recursos);
            string temporario = Path.Combine(pasta, ".kkpatch-" + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                File.Copy(alvo, temporario, false);
                Recursos.Gravar(temporario, recursos, traduzidos);
                if (!Recursos.Equivalentes(traduzidos, Recursos.Ler(temporario))) return 6;

                if (Hash(alvo) != HashOriginal) return 3;
                // Troca no mesmo volume, sem renomear a DLL antiga para ~RF...TMP.
                // Se a DLL estiver mapeada em memória, falha preservando o destino.
                // Não habilitar COPY_ALLOWED: nunca copiar parcialmente sobre o alvo.
                if (!MoveFileExW(temporario, alvo, 0x1 | 0x8))
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                return 0;
            }
            finally
            {
                if (File.Exists(temporario)) File.Delete(temporario);
            }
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
