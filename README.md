# K-Kong MOD Patch PT-BR

**Português (padrão)** · **English:** [README.en.md](README.en.md)

Mod de tradução de fã para Português do Brasil de *Peter Jackson's King Kong: The Official Game of the Movie*, distribuído como patch. Ele não inclui o jogo: só funciona aplicado sobre uma cópia original que você já tem.

É um projeto **gratuito, independente e sem fins comerciais**, feito por fãs que gostam do jogo e de romhacking. Ele não tem vínculo com a Ubisoft, a Universal ou qualquer outro titular de direitos.

## Identifique sua cópia

Escolha o pacote pelo **ID da sua cópia**.

| Plataforma | ID do pacote | Versão | Changelog | Onde fica o ID |
| --- | --- | --- | --- | --- |
| NGC | `GWKE41` | `v1.0` | - | Game ID no cabeçalho da imagem |
| PS2 | `SLUS-21311` | `v2.0` | Tradução refeita por completo, com mais consistência nos termos e diálogos. | Executável de boot indicado no `SYSTEM.CNF`, escrito `SLUS_213.11` |
| PSP | `ULUS-10072` | `v1.0` | - | `UMD_DATA.BIN` |
| Xbox | `5553004C` | `v1.0` | - | Title ID no certificado do `default.xbe` |
| X360 | `555307D3` | `v1.0` | - | Title ID no `default.xex` |
| PC (WIN) | `KK-WIN` | `v2.0` | Tradução refeita por completo, com mais consistência nos termos e diálogos. | Versão **Signature Edition** do jogo. O PC não tem código próprio, então `KK-WIN` é o identificador do projeto |

A tradução estreou no PS2 em 2023. A `v2.0` atualiza a `v1.0` de PS2 e PC.

## Estado da tradução

| Área | Estado |
| --- | --- |
| Textos | 100% |
| Gráficos | N/A |
| Vídeos | N/A |
| Acentos | 100% |
| Revisão | 100% |

## Como instalar

1. Descubra o ID da sua cópia na tabela acima.
2. Baixe o ZIP da sua edição, no formato `KKong-PLATAFORMA-Patch-BR-ID.zip` (por exemplo, `KKong-X360-Patch-BR-555307D3.zip`), quando o pacote estiver disponível.
3. Extraia o ZIP inteiro. A pasta `Patches` precisa ficar ao lado do executável.
4. Abra `Assistente de Instalação (ID).exe` e siga os passos do `LEIA-ME.txt`.

## Aplicações externas

Este README reúne as ferramentas de terceiros usadas pelos assistentes, suas licenças e os links dos projetos.

Os fontes e scripts usados na edição de textos e arquivos ficam em [`src/Tools/`](src/Tools/).

| Ferramenta | Para que serve | Versões | Licença | Projeto |
| --- | --- | --- | --- | --- |
| Xdelta3 (Joshua MacDonald) | Aplica os patches `.xdelta` (VCDIFF) | Todas | Apache-2.0 nos consoles. No PC, xdelta 3.0.11, licença a confirmar | [jmacd/xdelta](https://github.com/jmacd/xdelta) |
| DolphinTool (Dolphin Emulator) | Extrai e reconstrói a imagem | GameCube | GPL-2.0-or-later | [dolphin-emu/dolphin](https://github.com/dolphin-emu/dolphin) |
| mkps2iso / dumps2iso | Extrai e reconstrói a ISO | PS2 | GPL-2.0 | [N4gtan/mkps2iso](https://github.com/N4gtan/mkps2iso) |
| mkpsxiso / dumpsxiso | Ferramentas de apoio do pacote do PS2 | PS2 | GPL-2.0 | [Lameguy64/mkpsxiso](https://github.com/Lameguy64/mkpsxiso) |
| extract-xiso (XboxDev) | Extrai e reconstrói a imagem | Xbox e Xbox 360 | BSD modificada | [XboxDev/extract-xiso](https://github.com/XboxDev/extract-xiso) |
| STFS-Forge | Lida com pacotes STFS/GOD | Xbox 360 | A definir | [OAleex/STFS-Forge](https://github.com/OAleex/STFS-Forge) |
| god2iso (cabeçalho XSF) | Converte pacotes GOD em ISO temporária | Xbox 360 | CC BY-SA 4.0 | [raburton/god2iso](https://github.com/raburton/god2iso) |
| Inno Setup | Base do assistente | PC | Licença do Inno Setup | [jrsoftware.org](https://jrsoftware.org/isinfo.php) |
| WebView2 Loader (Microsoft) | Mostra as páginas do assistente | PC | Licença do WebView2 SDK | [Microsoft WebView2](https://developer.microsoft.com/microsoft-edge/webview2/) |

## Créditos

| Função | Nome |
| --- | --- |
| Administrador do Projeto | OAleex |
| Romhacking | OAleex |
| Tradução | OAleex e Lucaz “BIG BOSS” Andrade |
| Revisão | OAleex e Lucaz “BIG BOSS” Andrade |
| Edição de Gráficos | OAleex (PC e PS2) |
| Edição de Vídeos | *a confirmar* |
| Ferramenta de Textos | Master Luc e OAleex |
| Ferramenta de Arquivos | Aluigi |
| Ferramenta de Gráficos | N/A |
| Testes | OAleex |
| Instalador | OAleex |

## Licença

O patch, a tradução e a documentação estão sob a [CC BY-NC-ND 4.0](LICENSE): compartilhe com crédito, sem fins comerciais e sem versões alteradas, o que inclui jogo com o patch já aplicado. A licença cobre só o trabalho do projeto, não o jogo.

## Direitos

*Peter Jackson's King Kong: The Official Game of the Movie* foi desenvolvido e publicado pela Ubisoft em 2005, sob licença da Universal, com base no filme *King Kong* (2005) de Peter Jackson. O jogo, o filme, os personagens, as marcas e todos os materiais originais pertencem aos respectivos titulares. Veja o [relatório anual 2004–2005 da Ubisoft](https://staticctf.ubisoft.com/8aefmxkxpxwl/4nfaFHUL3ELhByQCtTkHTE/7fbcdc27f8fbcc94f5ee1a66d004524f/annual_report_2004-2005_UK.pdf), que registra o acordo com a Universal para o jogo.

Este repositório publica apenas o patch, para ser aplicado sobre uma cópia original do usuário. As ferramentas de terceiros estão listadas em [Aplicações externas](#aplicações-externas).

Distribuir só o patch, sem arquivos do jogo, é a prática das comunidades de romhacking. A [Romhack Plaza](https://community.romhackplaza.org/help/terms/), por exemplo, aceita patches e não aceita ROMs.

