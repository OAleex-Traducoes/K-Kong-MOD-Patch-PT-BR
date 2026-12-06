using System;
using System.IO;
using System.Text;

namespace KingKongPatch
{
    internal sealed class Texto
    {
        internal readonly string Arquivo, Original, Traducao;
        internal readonly int Endereco;

        internal Texto(string arquivo, int endereco, string original, string traducao)
        { Arquivo = arquivo; Endereco = endereco; Original = original; Traducao = traducao; }
    }

    internal static class Codigo
    {
        private static readonly Encoding Ansi = Encoding.GetEncoding(1252,
            EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);

        private static readonly Texto[] Textos =
        {
            new Texto("RegistrationReminder.exe", 0x31298, "Never register",
                "Nunca registrar"),
            new Texto("RegistrationReminder.exe", 0x312B0, "Remind later in",
                "Lembrar em"),
            new Texto("RegistrationReminder.exe", 0x312C0, "Register now",
                "Registrar agora"),
            new Texto("RegistrationReminder.exe", 0x312D0, "\nThere are several benefits to registering the product\nPlease register it soon!",
                "\nRegistrar o produto traz várias vantagens.\nRegistre-o em breve!"),
            new Texto("RegistrationReminder.exe", 0x31854, "Please give a positive integer for the amount of days to remind later!",
                "Informe um número inteiro positivo de dias para o lembrete!"),
            new Texto("KingKongP.dll", 0x23954, "Unable to run process %1!s! (error code %2!d!)",
                "Falha ao executar %1!s! (código do erro %2!d!)"),
            new Texto("KingKongP.dll", 0x25C98, "Unhandled exception in the StarForce Copy Protection host application. Try restarting the application. If the problem persists, contact the product customer support.\r\n\r\nDetailed error information:\r\nFile or function: %s\r\nLine: %s\r\nMessage: %s",
                "Exceção não tratada no host da proteção StarForce. Reinicie o aplicativo. Se o problema continuar, entre em contato com o suporte ao cliente do produto.\r\n\r\nDetalhes do erro:\r\nArquivo ou função: %s\r\nLinha: %s\r\nMensagem: %s"),
            new Texto("KingKongP.dll", 0x25DA0, "Unhandled exception in the StarForce Copy Protection host application. Try restarting the application. If the problem persists, contact the product customer support.",
                "Exceção não tratada no host da proteção StarForce. Reinicie o aplicativo. Se o problema continuar, entre em contato com o suporte ao cliente do produto."),
            new Texto("KingKongP.dll", 0x25E48, "StarForce Copy Protection Fatal Error",
                "Erro fatal da proteção StarForce"),
        };

        internal static bool Aplicar(string arquivo, string nome)
        {
            byte[] dados = File.ReadAllBytes(arquivo);
            byte[] esperado = (byte[])dados.Clone();
            bool algum = false;
            foreach (Texto t in Textos)
            {
                if (!string.Equals(t.Arquivo, nome, StringComparison.OrdinalIgnoreCase)) continue;
                byte[] original = Ansi.GetBytes(t.Original);
                byte[] traducao = Ansi.GetBytes(t.Traducao);
                int fim = t.Endereco + original.Length;
                if (fim >= dados.Length || dados[fim] != 0) throw new InvalidDataException("Texto original fora do lugar.");
                for (int i = 0; i < original.Length; i++)
                    if (dados[t.Endereco + i] != original[i]) throw new InvalidDataException("Texto original diferente.");
                int limite = fim;
                while (limite + 1 < dados.Length && dados[limite + 1] == 0) limite++;
                if (traducao.Length > limite - t.Endereco) throw new InvalidDataException("Tradução maior que o espaço disponível.");
                Array.Clear(esperado, t.Endereco, fim + 1 - t.Endereco);
                Array.Copy(traducao, 0, esperado, t.Endereco, traducao.Length);
                algum = true;
            }
            if (!algum) return false;
            File.WriteAllBytes(arquivo, esperado);
            return Recursos.Iguais(File.ReadAllBytes(arquivo), esperado);
        }
    }
}
