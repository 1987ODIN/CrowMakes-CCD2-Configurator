# CrowMakes – Configurador para City Car Driving 2.0

Ferramenta independente Windows x64, não oficial. Não é um launcher: **Guardar alterações** apenas grava as definições. Inicia o jogo pela Steam.

## Edição pública com português (2.1.8)
- [Instalador com dobragem em português](https://github.com/1987ODIN/CrowMakes-CCD2-Configurator/releases/tag/v2.1.8-pt) inclui os quatro patches de voz e menus sem Galp/Repsol. Requer Steam build 27466218; reconstrói os bancos portugueses localmente a partir dos originais verificados. Não redistribui os bancos originais.
- [Documentação da localização](localizacao/LEIA-ME.md). A reprodução integral em jogo ainda não está confirmada.

## Edição pública sem localização (2.1.7)
- Deteção da instalação Steam e das bibliotecas de jogos; seleção manual da pasta.
- Monitor, resolução, HDR, qualidade gráfica, limite de FPS, som e opções adicionais.
- Gestão de módulos locais por ficheiro e hash SHA-256, verificação de versão do jogo, deteção de conflitos e restauro das alterações conhecidas.
- Não inclui conteúdos do jogo, arquivos PAK, bancos FMOD, logótipos, texturas, diálogos, traduções derivadas ou gravações do projeto pessoal. O gestor mostra módulos indisponíveis se os ficheiros não existirem.
- Esta edição 2.1.7 não inclui a localização. A versão 2.1.8-pt inclui apenas o módulo de localização e dados necessários para o reconstruir, sem as marcas dos postos nem os bancos originais.

## Instalação
1. Descarrega o instalador da edição pública na área Releases (ou compila abaixo).
2. Abre o instalador e escolhe uma pasta dedicada. Não exige privilégios de administrador.
3. Abre o Configurador; confirma a pasta Steam detetada ou seleciona a pasta do jogo.
4. Fecha o jogo antes de aplicar alterações. Guarda as definições. Abre o jogo normalmente pela Steam.

Os módulos são opcionais. Não alteres ficheiros desconhecidos e não copies mods de outra versão. A versão de referência atual é Steam build **27466218**. Em caso de conflito, o configurador não substitui ficheiros desconhecidos. O instalador não aplica mods automaticamente nem inicia o jogo.

## Compilar
Windows 10/11, .NET Framework 4.8 (compilador em Framework64 v4.0.30319), PowerShell. Executa .\build.ps1. O instalador e o manifesto SHA-256 são criados em dist/.
O instalador é compilado a partir de Setup.cs; não está assinado digitalmente. Não descarregues executáveis de fontes desconhecidas: o código e a receita de compilação estão aqui.

## Estrutura
- src/Configurador.cs: interface principal, opções e gravação.
- src/LauncherUI.cs: gestão de módulos e testes.
- src/ModEngine.cs: manifesto, hash, conflitos e transações.
- src/Monitores.cs: deteção de monitores e modos.
- src/Ajustes.cs: edição isolada de definições.
- src/Audio.cs: valores de áudio.
- Setup.cs / build.ps1: instalador e compilação.

## Estado
Projeto de assistência ao jogo em desenvolvimento. Não é um simulador certificado para exames portugueses. As opções só são efetivas se o jogo as suportar. Testes técnicos não substituem o teste real de condução e reprodução das vozes.

## Direitos
City Car Driving 2.0 pertence aos respetivos titulares; não é afiliado à CrowMakes.
[Guia de modding](https://steamcommunity.com/sharedfiles/filedetails/?id=3763865332), [Steam Workshop](https://steamcommunity.com/workshop/about/?appid=2327720), [EULA](https://store.steampowered.com/eula/2327720_eula_0). O Workshop prevê mods e localizações, mas não confirma a redistribuição externa dos recursos do jogo. O projeto pessoal usa voz sintética [tiny-voca PT-PT](https://huggingface.co/joserui/tiny-voca-pt-pt), modelo Apache-2.0; a licença do modelo não substitui os direitos sobre diálogos e ativos de terceiros.