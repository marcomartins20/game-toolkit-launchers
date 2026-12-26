# Pariah Ultrawide Fix · v6.0

**[Descarregar o patch para Windows](https://github.com/marcomartins20/pariah-ultrawide-fix/releases/latest/download/Pariah-Ultrawide-v6.0.zip)**

**Windows · Pariah 1.03 · Campanha · 3440 × 1440**

![Pariah com a V6 instalada, objetivo da missão e HUD a 3440 × 1440](media/v6-defence.jpg)

Em *Pariah*, o médico Jack Mason sobrevive à queda de uma nave de transporte. A procura de Karina leva-o por desfiladeiros e instalações industriais. Este patch ajusta a câmara, as armas e a interface para monitores ultrawide.

## Como instalar

1. Usa uma cópia funcional de Pariah para Windows com a [atualização 1.03](https://community.pcgamingwiki.com/files/file/551-pariah-v103-patch/). A edição russa 1.078 é incompatível. Inicia o jogo uma vez, cria o perfil e fecha o jogo.
2. Guarda uma cópia do jogo e dos progressos. Usa uma pasta com permissões de escrita. Para usar a resolução do ambiente de trabalho, instala primeiro o [dgVoodoo2](https://github.com/dege-diosg/dgVoodoo2/releases). Guarda os ficheiros antigos antes de colocar **MS/x86/D3D8.dll** e **dgVoodoo.conf** ao lado de Pariah.exe.
3. Extrai o ZIP completo fora do jogo. Abre **bin/Pariah-Ultrawide.exe**. Se só tiveres o código-fonte, executa **build.cmd** primeiro. O utilitário usa .NET Framework 4.x e não tem assinatura digital.
4. Cola o caminho da pasta que contém **System**. Carrega em Enter, revê a lista e escreve **YES**. O instalador verifica os cinco pacotes e copia os ficheiros a alterar para **Pariah-backup-…** na raiz do jogo.
5. Joga diretamente através de **System/Pariah.exe**. Não é preciso voltar a executar o instalador a cada arranque.

## O que muda

- Câmara a 110°, dez modelos de armas e equipamento com FOV entre 69° e 84°.
- Indicador de munições reposicionado e barra de vida dos veículos ajustada.
- Opções dos menus mais pequenas, objetivos e botão Back reduzidos, mensagens locais maiores.
- Resolução lógica de 3440 × 1440. Com dgVoodoo2, a saída acompanha o ambiente de trabalho. **5120 × 2160 continua experimental.** Sem o wrapper, o monitor tem de aceitar 3440 × 1440 em ecrã inteiro.
- O ajuste para os flashes nas explosões segue a [PCGamingWiki](https://www.pcgamingwiki.com/wiki/Pariah). Os componentes de áudio e o executável ficam intactos.

## Galeria da campanha

Capturas do próprio jogo com a V6 instalada a 3440 × 1440. Abre as imagens para veres os detalhes da interface.

![Vista das escadas com a mira centrada e a arma à direita](media/v6-stairs.jpg)

| Lança-granadas | Em combate |
| --- | --- |
| [![Lança-granadas e contador de munições](media/v6-launcher.jpg)](media/v6-launcher.jpg) | [![Mira vermelha sobre o adversário](media/v6-combat.jpg)](media/v6-combat.jpg) |

## Reverter ou resolver problemas

Fecha o jogo e copia **System** da pasta **Pariah-backup-…** para a raiz do jogo, aceitando substituir os ficheiros. Isto repõe também as definições guardadas nessa data. Se fizeste várias instalações, começa pela cópia mais recente.

Se surgir **Unknown package**, o instalador parou antes de escrever. Confirma a edição e o ficheiro indicado. Se o menu de vídeo repuser a resolução, fecha o jogo e volta a aplicar o patch. Para transportar a campanha, preserva **Saves/SavedGame**, **Save** e os perfis em **System**.

O pacote exige o jogo instalado e não inclui o jogo, a atualização oficial, DLLs externas ou perfis. Consulta o [guia completo](README.md) e a [tabela técnica](TUNING.md).
