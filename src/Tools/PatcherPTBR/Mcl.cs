using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace KingKongPatch
{
    internal static class Mcl
    {
        private static readonly KeyValuePair<string, string>[] Trocas =
        {
            new KeyValuePair<string, string>("title=\"King Kong Game\"", "title=\"Jogo King Kong\""),
            new KeyValuePair<string, string>("description=\"Launch King Kong Game\"", "description=\"Iniciar o jogo King Kong\""),
            new KeyValuePair<string, string>("title=\"King Kong Settings\"", "title=\"Configurações de King Kong\""),
            new KeyValuePair<string, string>("description=\"Launch King Kong Settings\"", "description=\"Abrir as configurações de King Kong\"")
        };

        internal static bool Aplicar(string arquivo)
        {
            string xml = File.ReadAllText(arquivo, Encoding.ASCII);
            foreach (KeyValuePair<string, string> t in Trocas)
            {
                if (xml.IndexOf(t.Key, StringComparison.Ordinal) < 0) return false;
                xml = xml.Replace(t.Key, t.Value);
            }
            byte[] novo = new UTF8Encoding(false).GetBytes(xml);
            File.WriteAllBytes(arquivo, novo);
            return Recursos.Iguais(File.ReadAllBytes(arquivo), novo);
        }
    }
}
