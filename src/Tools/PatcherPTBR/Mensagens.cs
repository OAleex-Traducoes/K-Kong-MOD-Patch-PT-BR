using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace KingKongPatch
{
    internal static class Mensagens
    {
        private const int Tabela = 0x78;
        private static readonly Encoding Unicode = new UnicodeEncoding(false, false, true);

        private static readonly Dictionary<uint, string> Textos = new Dictionary<uint, string>
        {
            { 0x1000, "OK" },
            { 0x1001, "Cancelar" },
            { 0x1002, "Sim" },
            { 0x1003, "Não" },
            { 0x1004, "Avançar" },
            { 0x1005, "Voltar" },
            { 0x1006, "Tentar novamente" },
            { 0x1007, "Sair" },
            { 0x1008, "Sobre" },
            { 0x1009, "Informações" },
            { 0x100A, "Ver relatório" },
            { 0x100B, "Ajuda" },
            { 0x100C, "Site" },
            { 0x100D, "E-mail" },
            { 0x100E, "Copiar" },
            { 0x100F, "Salvar" },
            { 0x1010, "Verificar disco" },
            { 0x1011, "Inserir chave" },
            { 0x1012, "Comprar" },
            { 0x1100, "Verificar disco" },
            { 0x1200, "Automaticamente" },
            { 0x1201, "Manualmente" },
            { 0x1202, "Ativar" },
            { 0x1203, "Registro" },
            { 0x2000, "Sistema de proteção" },
            { 0x2001, "Ativação" },
            { 0x2002, "Informações" },
            { 0x2003, "Aviso" },
            { 0x2004, "Erro" },
            { 0x2100, "Verificando o disco" },
            { 0x3036, "ATENÇÃO! O aplicativo foi iniciado com a Chave de Teste. A Chave de Teste é apenas para uso não comercial. Para uso comercial, obtenha uma Chave de Lançamento." },
            { 0x3032, "\r\nFaltam menos de %1!d! dia(s). Data de expiração: %2!s! %3!s!." },
            { 0x3034, "\r\nO número de execuções é limitado. Restam %1!s! execução(ões)." },
            { 0x3035, "\r\nO número de execuções é limitado. Esta é a última vez." },
            { 0x3000, "Seu processador não é totalmente compatível com Intel Pentium (tm), o que pode fazer o aplicativo funcionar incorretamente. Deseja continuar mesmo assim? Se o aplicativo não iniciar, entre em contato com o suporte ao cliente do produto." },
            { 0x3001, "Para funcionar corretamente, o aplicativo precisa de um processador Pentium (tm) ou compatível." },
            { 0x3002, "Este aplicativo só pode ser iniciado em versões finais do Microsoft Windows 95 OSR2.1/98/ME/NT 4.0/2000/XP/Server 2003." },
            { 0x3003, "Não foi possível acessar ou modificar o Registro do sistema. Verifique se você tem permissão para gravar no Registro." },
            { 0x3004, "Houve uma tentativa de carregar mais de uma biblioteca protegida no mesmo processo." },
            { 0x3005, "Algumas bibliotecas do aplicativo foram modificadas. Elas podem estar danificadas ou infectadas por vírus. Reinstale o aplicativo." },
            { 0x3007, "Este aplicativo não pode ser executado com um depurador. Para iniciá-lo, feche o depurador." },
            { 0x3008, "Para instalar o aplicativo, você precisa ter privilégios de Administrador no computador." },
            { 0x3009, "Aplicativo instalado com sucesso. Reinicie o computador para concluir a instalação. Deseja continuar?" },
            { 0x3046, "Aplicativo desinstalado com sucesso. Reinicie o computador para concluir a desinstalação. Deseja continuar?" },
            { 0x300A, "Não foi possível reiniciar o computador automaticamente. Reinicie-o manualmente." },
            { 0x300D, "Erro interno ao acessar uma das bibliotecas do aplicativo. Entre em contato com o suporte ao cliente. Código do erro: %1!d!." },
            { 0x300E, "Não foi possível ler o disco ou o computador não tem memória suficiente. Feche os outros aplicativos e reinstale o programa." },
            { 0x300F, "Outro programa está usando uma versão diferente da biblioteca do aplicativo. Feche todas as janelas e reinicie o programa." },
            { 0x3010, "A biblioteca de proteção foi encontrada em uma pasta do sistema. Para evitar conflitos, mova-a para a pasta do programa." },
            { 0x3011, "Não foi possível carregar a biblioteca de vínculo dinâmico: %1!s!." },
            { 0x3012, "Não foi possível iniciar o aplicativo. O módulo protegido %1!s! contém importações de dados protegidas. Erro na implementação da proteção." },
            { 0x3013, "Salve os detalhes do relatório abaixo. Você vai precisar deles ao entrar em contato com o suporte ao cliente:\r\n%1!s!" },
            { 0x3014, "O módulo %1!s! do aplicativo foi modificado. Ele pode estar danificado ou infectado por vírus. Reinstale o aplicativo." },
            { 0x3015, "Coletando informações do sistema. Aguarde..." },
            { 0x3016, "Não foi possível exibir o relatório. Para copiar os dados do relatório para a área de transferência, clique em \"Copiar\"." },
            { 0x3017, "Prezado usuário!\r\n\r\nEste arquivo contém informações detalhadas sobre o problema ocorrido.\r\nSalve o arquivo e envie-o ao suporte ao cliente do produto." },
            { 0x3019, "O Windows está em Modo de Segurança. O aplicativo não pode ser iniciado. Reinicie o computador no modo normal." },
            { 0x301A, "Não é possível iniciar o aplicativo em Modo de Compatibilidade. Desative o Modo de Compatibilidade na guia Compatibilidade das Propriedades do atalho." },
            { 0x301B, "Para iniciar o aplicativo, é necessário instalar bibliotecas adicionais no computador. Deseja instalá-las agora?" },
            { 0x301C, "Empresa: %1!s!\r\nProduto: %2!s!\r\nPara mais informações e atualizações, visite nosso site:\r\n%3!s!" },
            { 0x301D, "Empresa: %1!s!\r\nProduto: %2!s!" },
            { 0x301F, "Não foi possível iniciar o aplicativo. A versão do sistema operacional não atende aos requisitos do produto." },
            { 0x3020, "Não foi possível iniciar o aplicativo. Memória insuficiente. Feche todos os aplicativos abertos e tente novamente." },
            { 0x3021, "Não foi possível iniciar o aplicativo. Memória insuficiente. Feche todos os aplicativos abertos e tente novamente." },
            { 0x3022, "Erro ao acessar os dados do aplicativo. Reinstale o aplicativo e tente novamente." },
            { 0x3023, "Não foi possível iniciar o aplicativo. Memória insuficiente. Feche todos os aplicativos abertos e tente novamente." },
            { 0x3024, "Não foi possível coletar as informações de hardware. Reinicie o aplicativo. Se o problema continuar, entre em contato com o suporte ao cliente do produto." },
            { 0x3025, "Erro interno: falha ao acessar uma das bibliotecas do aplicativo. Entre em contato com o suporte ao cliente do produto." },
            { 0x3026, "Erro interno: erro em um dos módulos do aplicativo. Entre em contato com o suporte ao cliente do produto." },
            { 0x3027, "Erro interno em um dos módulos do aplicativo. Entre em contato com o suporte ao cliente do produto." },
            { 0x3028, "Erro interno em um dos módulos do aplicativo. Entre em contato com o suporte ao cliente do produto." },
            { 0x3029, "Erro interno em um dos módulos do aplicativo. Entre em contato com o suporte ao cliente do produto." },
            { 0x302A, "Entre em contato com o suporte técnico do produto." },
            { 0x302B, "E-mail: %1!s!" },
            { 0x302C, "Site: %1!s!" },
            { 0x302D, "Telefone: %1!s!" },
            { 0x302E, "Os dados foram gravados no Registro do sistema com sucesso." },
            { 0x3030, "O aplicativo não pode ser iniciado remotamente. Inicie-o diretamente no seu computador." },
            { 0x3037, "A chave digitada está errada. Digite uma chave válida e tente novamente." },
            { 0x3038, "Deseja instalar os drivers de proteção StarForce no computador?" },
            { 0x3039, "Deseja remover os drivers de proteção StarForce do computador?" },
            { 0x3040, "Os drivers de proteção StarForce foram instalados com sucesso." },
            { 0x3041, "Os drivers de proteção StarForce foram removidos com sucesso." },
            { 0x3042, "Os drivers de proteção StarForce estão instalados por completo no computador." },
            { 0x3043, "Os drivers de proteção StarForce não estão instalados no computador ou foram instalados de forma incompleta." },
            { 0x3044, "Para comprar este produto, entre em contato com o departamento de vendas." },
            { 0x3045, "O número de série foi alterado. Deseja salvá-lo no Registro do sistema?" },
            { 0x3100, "Digite a Chave do Disco do disco identificado como %1!s!." },
            { 0x3101, "Aguarde. Verificando o disco..." },
            { 0x3102, "Insira o disco 1 de Peter Jackson's King Kong na unidade e clique em \"Tentar novamente\"." },
            { 0x313A, "Foi encontrado mais de um disco do produto nas unidades. Deixe apenas um disco e clique em \"Tentar novamente\"." },
            { 0x3103, "Insira o disco 1 de Peter Jackson's King Kong na unidade %2!s!: e clique em \"Tentar novamente\"." },
            { 0x3120, "Insira o disco 1 de Peter Jackson's King Kong em outra unidade e clique em \"Tentar novamente\"." },
            { 0x3121, "Erro de leitura ao verificar o disco. Confira se há um disco original na unidade, se ele não está danificado e se a Chave do Disco digitada é válida." },
            { 0x3122, "Erro interno. Não foi possível acessar a unidade de disco. Feche todos os aplicativos abertos e inicie o produto novamente." },
            { 0x3124, "Não foi possível acessar o disco. Entre em contato com o administrador do sistema." },
            { 0x3125, "A verificação do disco foi cancelada pelo usuário." },
            { 0x3128, "A licença do disco expirou. Você excedeu o limite de execuções do aplicativo. Clique em \"Informações\" para entrar em contato com o suporte ao cliente." },
            { 0x312A, "A licença do disco expirou. Clique em \"Informações\" para entrar em contato com o suporte ao cliente." },
            { 0x312C, "Não foi possível iniciar o aplicativo porque a data e a hora estão incorretas. Confira as configurações de data e hora e inicie o aplicativo novamente. Se o problema continuar, clique em \"Informações\" para entrar em contato com o suporte ao cliente." },
            { 0x3126, "A Chave do Disco digitada não corresponde ao disco na unidade. Verifique se está usando a Chave do Disco correta." },
            { 0x3130, "Não foi possível identificar o disco na unidade. Insira um disco original." },
            { 0x3139, "ATENÇÃO! A licença do produto está prestes a expirar. O aplicativo não será iniciado depois que a licença expirar." },
            { 0x3127, "A configuração de hardware mudou. Insira o disco e inicie o aplicativo novamente. Se o problema continuar, clique em \"Informações\" para entrar em contato com o suporte ao cliente." },
            { 0x3129, "A Chave de Ativação expirou. Você excedeu o limite de execuções do aplicativo. Insira o disco e inicie o aplicativo novamente. Se o problema continuar, clique em \"Informações\" para entrar em contato com o suporte ao cliente." },
            { 0x312B, "A Chave de Ativação expirou. Insira o disco e inicie o aplicativo novamente. Se o problema continuar, clique em \"Informações\" para entrar em contato com o suporte ao cliente." },
            { 0x312E, "Erro de integridade da Chave de Ativação. Insira o disco e inicie o aplicativo novamente. Se o problema continuar, clique em \"Informações\" para entrar em contato com o suporte ao cliente." },
            { 0x3123, "Não foram encontradas no Registro do sistema as informações de autorização do produto. Confira a Chave do Disco digitada ou clique em \"Informações\" para obter uma nova Chave de Ativação." },
            { 0x312D, "Não foi possível iniciar o aplicativo porque a data e a hora estão incorretas. Confira as configurações de data e hora ou insira o disco e inicie o aplicativo novamente. Se o problema continuar, clique em \"Informações\" para entrar em contato com o suporte ao cliente." },
            { 0x3131, "ATENÇÃO! A licença do produto está prestes a expirar. O aplicativo não será iniciado depois que a licença expirar." },
            { 0x3132, "ATENÇÃO! O prazo para usar este aplicativo sem o disco original vai terminar em breve. Depois disso, será preciso reativá-lo iniciando o aplicativo com o disco original na unidade." },
            { 0x3133, "A configuração de hardware mudou. Insira o disco e inicie o aplicativo novamente. Se o problema continuar, clique em \"Informações\" para entrar em contato com o suporte ao cliente." },
            { 0x3134, "A Chave de Ativação expirou. Você excedeu o limite de execuções do aplicativo. Insira o disco e inicie o aplicativo novamente. Se o problema continuar, clique em \"Informações\" para entrar em contato com o suporte ao cliente." },
            { 0x3135, "A Chave de Ativação expirou. Insira o disco e inicie o aplicativo novamente. Se o problema continuar, clique em \"Informações\" para entrar em contato com o suporte ao cliente." },
            { 0x3136, "Erro de integridade da Chave de Ativação. Insira o disco e inicie o aplicativo novamente. Se o problema continuar, clique em \"Informações\" para entrar em contato com o suporte ao cliente." },
            { 0x3137, "Não foram encontradas no Registro do sistema as informações de autorização do produto. Confira a Chave do Disco digitada ou clique em \"Informações\" para obter uma nova Chave de Ativação." },
            { 0x3138, "Não foi possível iniciar o aplicativo porque a data e a hora estão incorretas. Confira as configurações de data e hora ou insira o disco e inicie o aplicativo novamente. Se o problema continuar, clique em \"Informações\" para entrar em contato com o suporte ao cliente." },
            { 0x3200, "Este produto precisa ser ativado. Clique em \"Avançar\" para ativar o produto ou em \"Sair\" para fechar o aplicativo." },
            { 0x3202, "Digite a sua Chave de Ativação." },
            { 0x3208, "Para ativar o aplicativo, entre em contato com o suporte ao cliente do produto." },
            { 0x3209, "Deseja salvar os dados de ativação em um arquivo? Assim, será possível iniciar o produto sem reativá-lo depois de reinstalar o sistema operacional." },
            { 0x320A, "Não foi possível salvar os dados de ativação no arquivo. Verifique o caminho do arquivo." },
            { 0x320C, "Para ativar o produto, entre em contato com o suporte ao cliente e informe o seu número de série e o Código de Hardware abaixo. Clique em \"Ajuda\" para ver os contatos do suporte." },
            { 0x320D, "Para ativar o produto, entre em contato com o suporte ao cliente e informe o Código de Hardware abaixo. Clique em \"Ajuda\" para ver os contatos do suporte." },
            { 0x3204, "Falha na verificação do hardware. A configuração do sistema mudou. Clique em \"Tentar novamente\" para reativar o aplicativo." },
            { 0x320F, "A Chave de Ativação digitada expirou. O limite de execuções definido para a licença foi excedido." },
            { 0x3205, "A Chave de Ativação digitada expirou. Clique em \"Tentar novamente\" para reativar o aplicativo." },
            { 0x3206, "Falha na verificação de integridade da Chave de Ativação. Digite uma chave válida ou reative o aplicativo." },
            { 0x3207, "Falha na ativação. Dados de registro do sistema incorretos. Clique em \"Tentar novamente\" para reativar o aplicativo." },
            { 0x320B, "Não foi possível iniciar o aplicativo porque a data e a hora estão incorretas." },
            { 0x320E, "ATENÇÃO! A licença do produto está prestes a expirar. O aplicativo não será iniciado depois que a licença expirar." },
            { 0x3280, "Falha na ativação. Não passou tempo suficiente desde a última ativação do produto. Tente novamente em %1!d! dia(s) ou entre em contato com o suporte ao cliente do produto." },
            { 0x3293, "O número de série digitado expirou em %1!s!. Peça outro número de série ao suporte ao cliente do produto e tente novamente." },
            { 0x3281, "Falha na ativação. Você excedeu o número de ativações permitidas para este número de série. Peça um novo número de série ao suporte ao cliente do produto." },
            { 0x3282, "Falha na ativação. O número de série digitado foi bloqueado. Entre em contato com o suporte ao cliente do produto." },
            { 0x328C, "O número de série digitado é inválido ou foi digitado incorretamente." },
            { 0x3283, "Formato de solicitação de ativação não reconhecido. Baixe a atualização mais recente do produto e tente novamente." },
            { 0x3298, "O servidor de ativação está em manutenção. Tente novamente mais tarde." },
            { 0x3284, "Erro ao ativar o produto. Entre em contato com o suporte ao cliente do produto." },
            { 0x3285, "Não foi possível conectar ao servidor de ativação. Tente novamente mais tarde." },
            { 0x3286, "Não foi possível conectar ao servidor de ativação. Verifique a sua conexão com a Internet e tente novamente." },
            { 0x3287, "Falha na conexão com o servidor de ativação. Tente novamente mais tarde." },
            { 0x3288, "Resposta inesperada recebida: %1!s!. Baixe a atualização mais recente do produto e tente novamente." },
            { 0x3289, "Escolha o modo de ativação do produto. Clique em \"Automaticamente\" (recomendado) se você tiver acesso à Internet ou em \"Manualmente\" para ativar o produto por telefone, e-mail ou pelo site de ativação." },
            { 0x328A, "A Chave de Ativação foi recebida com sucesso." },
            { 0x328D, "Código de Hardware inválido." },
            { 0x328E, "O aplicativo está desatualizado. Peça as atualizações mais recentes ao suporte ao cliente do produto." },
            { 0x328F, "Ativação automática em andamento..." },
            { 0x3290, "Falha na ativação. Entre em contato com o suporte ao cliente do produto." },
            { 0x3291, "Digite o número de série do produto." },
            { 0x3292, "Falha na ativação. A data e a hora do sistema estão incorretas." },
            { 0x3294, "Para ativar serviços adicionais, digite o seu endereço de e-mail. Clique em \"Salvar\" para guardar o e-mail digitado no Registro do sistema." },
            { 0x3295, "A sua Chave de Ativação é válida no período de %1!s! a %2!s!." },
            { 0x3296, "Reativação disponível em %1!d! dia(s)." },
            { 0x3297, "Ativações restantes: %1!d!" },
            { 0x3299, "Falha na ativação. O número de série digitado não pode ser ativado a partir de %1!s! por limitações definidas pela editora do software. Entre em contato com o suporte ao cliente do produto." },
            { 0x329A, "Falha na ativação. Formato de número de série inválido. Peça um número de série correto ao suporte ao cliente do produto." },
            { 0x329B, "Falha na ativação automática. Clique em \"OK\" para ativar o produto manualmente.\r\nMotivo da falha: " },
            { 0x3210, "Falha na verificação do hardware. A configuração do sistema mudou. Clique em \"Tentar novamente\" para reativar o aplicativo." },
            { 0x3211, "O período de avaliação do produto terminou. Adquira um número de série do produto completo e ative o aplicativo." },
            { 0x3212, "Falha na verificação de integridade da Chave de Ativação. Digite uma chave válida." },
            { 0x3213, "Falha na ativação. Dados de registro do sistema incorretos. Clique em \"Tentar novamente\" para reativar o aplicativo." },
            { 0x3214, "Não foi possível iniciar o aplicativo porque a data e a hora estão incorretas." },
            { 0x3215, "A Chave de Ativação digitada expirou. O limite de execuções definido para a licença foi excedido." },
            { 0x3216, "ATENÇÃO! O período de avaliação do produto está prestes a terminar. Para continuar usando o aplicativo depois disso, adquira um número de série do produto completo." },
            { 0x3217, "Não foi possível remover as informações do período de avaliação. Verifique as suas permissões de acesso." }
        };

        internal static bool Aplicar(string arquivo)
        {
            byte[] dados = File.ReadAllBytes(arquivo);
            int quantidade = checked((int)BitConverter.ToUInt32(dados, Tabela));
            int inicio = Tabela + 4 + quantidade * 8;
            using (MemoryStream saida = new MemoryStream())
            using (BinaryWriter w = new BinaryWriter(saida))
            {
                w.Write(dados, 0, inicio);
                List<KeyValuePair<uint, string>> lidos = new List<KeyValuePair<uint, string>>();
                for (int i = 0; i < quantidade; i++)
                {
                    uint id = BitConverter.ToUInt32(dados, Tabela + 4 + i * 8);
                    int registro = checked((int)BitConverter.ToUInt32(dados, Tabela + 8 + i * 8));
                    int idiomas = checked((int)BitConverter.ToUInt32(dados, registro));
                    long novoRegistro = saida.Position;
                    saida.Position = Tabela + 8 + i * 8;
                    w.Write(checked((uint)novoRegistro));
                    saida.Position = novoRegistro;
                    w.Write((uint)idiomas);
                    string[] textos = new string[idiomas];
                    uint[] codigos = new uint[idiomas];
                    for (int k = 0; k < idiomas; k++)
                    {
                        codigos[k] = BitConverter.ToUInt32(dados, registro + 4 + k * 8);
                        textos[k] = Ler(dados, checked((int)BitConverter.ToUInt32(dados, registro + 8 + k * 8)));
                        string traducao;
                        if (codigos[k] == 0x409 && textos[k].Length > 0 && Textos.TryGetValue(id, out traducao))
                            textos[k] = traducao;
                        lidos.Add(new KeyValuePair<uint, string>(id, textos[k]));
                    }
                    long enderecos = saida.Position;
                    saida.Position += idiomas * 8;
                    for (int k = 0; k < idiomas; k++)
                    {
                        long texto = saida.Position;
                        w.Write(Unicode.GetBytes(textos[k]));
                        w.Write((ushort)0);
                        long depois = saida.Position;
                        saida.Position = enderecos + k * 8;
                        w.Write(codigos[k]);
                        w.Write(checked((uint)texto));
                        saida.Position = depois;
                    }
                }
                byte[] novo = saida.ToArray();
                File.WriteAllBytes(arquivo, novo);
                return Conferir(File.ReadAllBytes(arquivo), lidos);
            }
        }

        private static bool Conferir(byte[] dados, List<KeyValuePair<uint, string>> esperados)
        {
            int quantidade = checked((int)BitConverter.ToUInt32(dados, Tabela));
            int n = 0;
            for (int i = 0; i < quantidade; i++)
            {
                uint id = BitConverter.ToUInt32(dados, Tabela + 4 + i * 8);
                int registro = checked((int)BitConverter.ToUInt32(dados, Tabela + 8 + i * 8));
                int idiomas = checked((int)BitConverter.ToUInt32(dados, registro));
                for (int k = 0; k < idiomas; k++, n++)
                {
                    string texto = Ler(dados, checked((int)BitConverter.ToUInt32(dados, registro + 8 + k * 8)));
                    if (n >= esperados.Count || esperados[n].Key != id || esperados[n].Value != texto) return false;
                }
            }
            return n == esperados.Count;
        }

        private static string Ler(byte[] dados, int endereco)
        {
            int fim = endereco;
            while (dados[fim] != 0 || dados[fim + 1] != 0) fim += 2;
            return Unicode.GetString(dados, endereco, fim - endereco);
        }
    }
}
