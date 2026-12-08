# Enma no Chō — Plano da versão final

Atualizado em 2026-12-04. O [`design.md`](design.md) é o dono das decisões e dos
números; este plano é o dono das tarefas, que aqui se chamam cards. A avaliação final é
em 2026-12-08, com a rubrica da seção 2 do design.

**Arquitetura:** a lógica pura fica em classes C# testáveis (`Game.Core`), e os
componentes do Unity só as embrulham (`Game.Runtime`). Há uma cena de menu e uma cena de
jogo; nela, as salas de cada mundo ficam lado a lado e são percorridas em sequência.
Inimigos e chefes são máquinas de estados com `enum` (seção 8 do design).

**Tech stack** (medido em 2026-11-27): Unity 6000.5.9f1, URP 2D 17.6.0, Input System
1.20.0, Unity Test Framework 1.7.0 (EditMode), importador de Aseprite 5.0.3 e MCP for
Unity 10.0.0.

**A demo** está na `master` (PR #1, da `camada-1`). O plano dela, com as Tarefas 0 a 53,
fica no histórico: `git show 0f99498:docs/plan.md`. O que ficou aberto nela entrou nos
cards abaixo: as conferências no NI-01; o atirador, o tanque e a Sala 3 (Tarefa 23) no
IN-02, no IN-03 e no MU-02; o leque de fogo (Tarefa 24) no CH-04; a recompensa e a sala
segura (Tarefa 26) no CH-05 e nos cards do santuário (SA); o save (Tarefa 27) no SF-01 e
no SF-02; o build (Tarefa 13) no SF-04. A kunoichi (Tarefa 10) foi descartada: o
atirador faz o papel dela.

---

## Regras

- **Cards e estados:** cada card tem um responsável, o Enzo ou o Miguel, e um estado:
  PENDENTE, EM ANDAMENTO, CONCLUÍDO ou DESCARTADO. O estado fica só no card, e não no
  quadro, para não ter dois donos e para duas branches não brigarem pela mesma linha.
- **Blocos com um dono só:** cada bloco é de uma pessoa e é uma branch
  `bloco-N-assunto`, que sai da `camada-2` atualizada e volta por um pull request. Os
  blocos se alternam entre os dois na ordem em que um destrava o outro: os do Enzo são
  curtos, para a arte e as salas chegarem logo ao Miguel. O desenho dos blocos está
  aprovado com este plano; um card novo dentro de um bloco precisa de aprovação do Enzo
  antes de começar.
- **Começar antes da dependência:** um bloco pode começar antes de entrarem os blocos de
  que ele precisa, pelos cards que já dá para fazer. Quando o bloco esperado entra na
  `camada-2`, a branch recebe a `camada-2` por merge, antes do card que dependia dele.
  Nunca rebase numa branch já enviada.
- **Pull requests:** o do Miguel, o Enzo revisa e faz o merge; o do Enzo entra direto,
  sem revisão. Revisar um pull request do Miguel passa na frente do card em curso,
  porque quase todo bloco dele destrava um do Enzo. No fim, um pull request leva a
  `camada-2` para a `master`, como na demo.
- **Plano do card:** quem começa um card escreve o plano dele no próprio card, no campo
  Plano (arquivos, prova e commits), e muda o estado para EM ANDAMENTO, no primeiro
  commit do card (`card XX-NN: plano`). O último commit do card muda o estado para
  CONCLUÍDO.
- **TDD onde há lógica:** o teste primeiro, conferindo que ele falha pelo motivo certo;
  depois o mínimo para passar e a suíte inteira. No começo do card, o relatório diz, em
  português simples, o que cada caso de teste verifica e por quê.
- **Sem lógica** (cena, importação, UI): a prova é o console do Unity sem erro e a lista
  de conferência do card, jogada por quem não fez o card.
- **Commits:** um por etapa, com a suíte inteira passando e o console sem erro; uma
  linha só, `card XX-NN: descrição curta`, sem corpo e sem trailer. Na máquina do Enzo,
  o commit local é do Claude Code, pelo pedido de permissão do `.claude/settings.json`;
  push, merge, reset e branch -d são de quem é a máquina.
- **Cena e prefab compartilhados:** dois blocos abertos ao mesmo tempo não mexem na
  mesma cena nem no mesmo prefab. Quem vai mexer em `Scenes/Game.unity` avisa o outro e
  abre o pull request logo, e o outro recebe a `camada-2` antes de mexer.
- **Play Mode:** script que grava cena, prefab ou asset recusa rodar em Play Mode.
  Depois de cada Play, `git diff`, para conferir que nada foi gravado sem querer.
- **Assets de origem:** três pastas ao lado do repositório, em cada máquina: `extraidos`
  (Ninja Adventure), `assets novos que achei` (os complementos da seção 7 do design) e
  `arte-propria` (a arte própria aprovada, com um `LEIA.txt` por pasta). Copie para
  `Assets/_Project/Art/...` só o que o card usa, nunca um conjunto inteiro.
- **Importação da arte própria** (seção 7 do design, item 7): PPU 16, filtro Point, sem
  compressão; o pivô nos pés, porque a tela muda de um arquivo para outro (32 px no
  parado, 40 a 48 px nas animações); o ataque é a pose única de cada direção. A exceção são
  os itens (`Art/Items`): item é um quadro só, como as armas do conjunto, e por isso o pivô
  fica no centro, onde o baú e a troca põem o item, e o da arma na mão (`_hand`) na borda de
  cima, no meio dos pixels da linha de cima, que é o cabo: na foice da kusarigama o cabo fica no
  canto, e no meio da borda ela giraria em volta do vazio. Antes de importar, a barreira do NI-02 tem de existir.
- **Achado fora do escopo** vira card novo, PENDENTE, num bloco do dono do assunto, e
  quem achou avisa o outro. Produção quebrada (a `master`) é exceção: vai numa branch
  própria antes de qualquer bloco.

## Datas e blocos

| Quando | O quê |
|---|---|
| 2026-11-27 a 2026-12-05 | Blocos 1 a 14, desenvolvimento; no dia 5, o build final (SF-04) |
| 2026-12-06 e 2026-12-07 | Blocos 15 e 16, a entrega: README, página, PDF e apresentação |
| 2026-12-08 | avaliação final |

| Bloco | Dono | Assunto | Espera pelos blocos |
|---|---|---|---|
| 1 | Miguel | Barreira de metadados | — |
| 2 | Enzo | Conferência da demo | — |
| 3 | Miguel | Terreno e atributos | — |
| 4 | Enzo | Arte dos personagens | 1 |
| 5 | Miguel | Inimigos | 4 |
| 6 | Enzo | Mundos 1 e 2 | 3 |
| 7 | Enzo | Pausa, armas, equipáveis e save | 3 |
| 8 | Enzo | Mundo 3, santuário e Oni | 3, 4 e 6 |
| 9 | Enzo | Fujin e Raijin | 4 e 6 |
| 10 | Enzo | Acabamento, abaixo da linha de corte | 1, 6 e 8 |
| 11 | Enzo | NPCs | 8 |
| 12 | Enzo | Recompensas, ferreiro, poderes e baús | 7, 8, 9 e 11 |
| 13 | Miguel | Fluxo e save | 5, 6, 7, 8, 11 e 12 |
| 14 | Enzo | Final e build | todos os anteriores |
| 15 | Enzo | Repositório e README | 14 |
| 16 | Enzo | Entrega | 2, 14 e 15 |

Se o bloco seguinte de alguém estiver esperando um pull request do outro, adiante um
bloco que não espera: o 7, do Miguel, só precisa do 3, e pode vir antes do 5 se a arte
do Bloco 4 atrasar; o 10, do Enzo, é o que ele faz enquanto espera o Miguel.

**Linha de corte:** sete cards ficam abaixo dela. Se o prazo apertar, eles saem nesta
ordem, do que menos muda o jogo para o que mais muda:

| Ordem | Card | Sem ele |
|---|---|---|
| 1 | SA-09, anel do boneco inteiro | os 6 px de baixo do anel ficam sob a pedra |
| 2 | IN-06, ninjas da abertura em 32 px | os ninjas de 16 px na abertura |
| 3 | MU-06, vida das salas | as salas sem partículas e sem as manchas do chão |
| 4 | MU-05, tom e luz dos Mundos 2 e 3 | os dois mundos com a cor e a luz padrão |
| 5 | NI-05, Enma vivo | o Enma da demo no tribunal e no retrato |
| 6 | SA-05, mercador | as Contas de Oração vão para um baú do Mundo 2 |
| 7 | SF-03, final | a morte do Oni abre a Vitória da demo |

O pull request de um bloco não espera um card abaixo da linha de corte: se o prazo
apertar, o card vira DESCARTADO e o bloco segue sem ele.

## Quadro

| Bloco | Card | Título | Responsável | Depende de |
|---|---|---|---|---|
| 1 | NI-02 | Barreira de metadados nas imagens | Miguel | — |
| 2 | NI-01 | Conferência da demo | Enzo | — |
| 3 | MU-01 | Terreno gerado | Miguel | — |
| 3 | NI-03 | Atributos | Miguel | — |
| 4 | NI-04 | Arte do ninja e retrato | Enzo | NI-02 |
| 4 | IN-01 | Arte dos inimigos | Enzo | NI-02 |
| 4 | CH-01 | Arte dos chefes e dos objetos dos golpes | Enzo | NI-02 |
| 5 | IN-02 | Atirador | Miguel | IN-01 |
| 5 | IN-03 | Tanque | Miguel | IN-01 |
| 5 | IN-04 | Explosivo | Miguel | IN-01 |
| 5 | IN-05 | Inimigos por mundo | Miguel | IN-02, IN-03, IN-04 |
| 6 | MU-02 | Mundo 1 e Arena do Fujin | Enzo | MU-01 |
| 6 | MU-03 | Mundo 2 e Arena do Raijin | Enzo | MU-01 |
| 7 | NI-06 | Pausa com os atributos e HUD com os equipáveis | Enzo | NI-03 |
| 7 | SA-07 | Ōdachi e kusarigama | Enzo | — |
| 7 | SA-04 | Equipáveis e amuletos | Enzo | NI-03, NI-06 |
| 7 | SF-01 | O que o santuário salva | Enzo | NI-03, SA-04 |
| 8 | MU-04 | Mundo 3 e Arena do Sanzu | Enzo | MU-01 |
| 8 | SA-01 | O pátio do santuário | Enzo | MU-01 |
| 8 | CH-04 | Oni: arte nova e leque de fogo | Enzo | CH-01 |
| 8 | NI-07 | Uma arma só no ataque para a esquerda | Enzo | NI-04 |
| 8 | MU-08 | Arte própria da porta trancada | Enzo | MU-02 |
| 9 | CH-02 | Fujin | Enzo | CH-01, MU-02 |
| 9 | CH-03 | Raijin | Enzo | CH-01, MU-03 |
| 10 | NI-05 | Enma vivo no tribunal (abaixo da linha de corte) | Enzo | NI-02 |
| 10 | MU-05 | Tom e luz dos Mundos 2 e 3 (abaixo da linha de corte) | Enzo | MU-03, MU-04 |
| 10 | MU-06 | Vida das salas (abaixo da linha de corte) | Enzo | MU-02, MU-03, MU-04 |
| 10 | IN-06 | Ninjas da abertura em 32 px (abaixo da linha de corte) | Enzo | NI-04 |
| 10 | SA-09 | Anel do boneco inteiro (abaixo da linha de corte) | Enzo | SA-01 |
| 11 | SA-02 | Os NPCs que falam | Enzo | SA-01 |
| 11 | IN-07 | Atirador perto do ninja | Enzo | IN-02 |
| 12 | SA-08 | Baús dos Mundos 2 e 3 e boneco de palha | Enzo | SA-04, SA-07 |
| 12 | CH-05 | Recompensa, saída e barra com o nome | Enzo | CH-02, CH-03, CH-04 |
| 12 | SA-03 | Ferreiro | Enzo | SA-02 |
| 12 | SA-06 | Fūton e Raiton | Enzo | SA-02, CH-03 |
| 12 | IN-08 | Ataque dos três ninjas na abertura | Enzo | IN-06 |
| 12 | NI-08 | HUD com tudo cheio e a arma no canto | Enzo | NI-06, SA-04 |
| 12 | CH-06 | Fujin e Oni ordenados pelo pivô | Enzo | CH-02, CH-04 |
| 13 | MU-07 | Os três mundos no fluxo | Miguel | MU-02, MU-03, MU-04, IN-05 |
| 13 | SF-02 | Salvar no altar e Continuar | Miguel | SF-01, SA-01, SA-03, SA-06 |
| 13 | SA-05 | Mercador (abaixo da linha de corte) | Miguel | SA-02, SA-04 |
| Correção | MU-09 | Borda do penhasco andável | Miguel | MU-01 |
| Correção | IN-09 | Inimigos comuns ordenados pelo pé | Miguel | IN-05 |
| 14 | SF-03 | Final (abaixo da linha de corte) | Enzo | CH-05, MU-04 |
| 14 | EN-00 | Teste de publicação no itch.io | Enzo | SF-02 |
| 14 | SF-05 | Sair escondido no navegador | Enzo | EN-00 |
| 14 | SF-07 | O altar cura e diz que salvou | Enzo | SF-02 |
| 14 | NI-09 | Voltar ao menu pede confirmação | Enzo | NI-06, SF-02 |
| 14 | CH-07 | Oni e Raijin com a vida da progressão | Enzo | CH-03, CH-04, SA-03 |
| 14 | NI-10 | Descrição dos itens e do poder | Enzo | NI-06, SA-04, SA-06, SF-07 |
| 14 | SA-10 | Falas do ferreiro por nível | Enzo | SA-03 |
| 14 | SF-04 | Build final e conferência da rubrica | Enzo | os outros cards dos Blocos 1 a 14, menos os cortados; EN-05, EN-02 |
| 15 | EN-05 | Repositório pronto para a avaliação | Enzo | EN-00 |
| 15 | EN-02 | README | Enzo | EN-05 |
| 15 | EN-06 | Revisão final do repositório | Enzo | EN-05, EN-02 |
| 16 | EN-01 | Página pública no itch.io | Enzo | SF-04, EN-00 |
| 16 | EN-03 | Documentação em PDF | Enzo | SF-04 |
| 16 | EN-04 | Apresentação e defesa | Enzo | EN-01, EN-02, EN-03 |

---

## Bloco 1 — Barreira de metadados (Miguel)

### NI-02 · Barreira de metadados nas imagens

- **Estado:** CONCLUÍDO · **Responsável:** Miguel · **Depende de:** —
- **Referências:** design, seção 11 (assets e licenças).
- **Branch:** `bloco-1-barreira`
- **Entrega:** um teste da suíte que falha se alguma imagem em `Assets/_Project/Art`
  tiver metadados de procedência embutidos (o bloco `caBX` do C2PA, um bloco JUMBF) ou
  blocos de texto com o nome do programa que a gravou.
- **Critérios de aceite:**
  - TDD: a leitura dos blocos do PNG é uma classe pura, testada com um PNG limpo e com
    um PNG com cada tipo de bloco proibido, montados no próprio teste;
  - o teste que percorre a pasta passa com a arte de hoje e falha com uma imagem
    proibida colocada nela (prova no relatório, com a imagem retirada depois);
  - roda junto com a suíte, então trava qualquer commit que traga uma imagem assim.
- **Fora do escopo:** limpar imagens; quem limpa é quem importa.
- **Plano:**
  - *Arquivos:* `Scripts/Core/PngMetadata.cs`, uma classe pura que recebe os bytes de
    um PNG, percorre os blocos até o `IEND` e devolve a lista do que é proibido: `caBX`,
    `jumb` e os blocos `tEXt`, `zTXt` e `iTXt` com as palavras-chave `Software`,
    `Source`, `Comment` e `XML:com.adobe.xmp`. Um arquivo que não é PNG ou que acaba
    antes do `IEND` entra na lista como inválido ou cortado, sem exceção: a barreira não
    aprova o que não conseguiu ler. `Tests/EditMode/PngMetadataTests.cs`, com os PNGs
    montados em bytes no teste; `Tests/EditMode/ArtMetadataTests.cs`, que percorre os
    `.png` de `Assets/_Project/Art`.
  - *Prova:* o RED com o esqueleto em `NotImplementedException` e depois o GREEN; a
    suíte inteira verde com a arte de hoje; uma imagem proibida posta na pasta faz o
    teste falhar com o nome do arquivo e o bloco, e a suíte volta ao verde quando ela e
    o `.meta` dela saem. A imagem não entra em commit.
  - *Commits:* `card NI-02: plano`; `card NI-02: leitura dos blocos do PNG`;
    `card NI-02: teste da pasta de arte`, que muda o estado para CONCLUÍDO.

## Bloco 2 — Conferência da demo (Enzo)

### NI-01 · Conferência da demo

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** —
- **Referências:** o plano da demo (`git show 0f99498:docs/plan.md`).
- **Branch:** `bloco-2-conferencia`
- **Entrega:** as conferências que ficaram abertas na demo, jogadas e fechadas.
- **Critérios de aceite:**
  - jogar a demo do menu à Vitória, conferindo uma a uma as conferências abertas
    das Tarefas 11, 12, 16 a 22, 28 a 30, 49 e 50;
  - o que passar é anotado no relatório do card; o que falhar vira card novo, num bloco
    do dono do assunto.
- **Fora do escopo:** corrigir o que falhar dentro deste card.
- **Plano:** o Enzo joga no editor, do menu à Vitória, e confere esta lista:
  - T11: cada ataque do Oni avisa antes, dá para esquivar e sobra uma janela para bater.
  - T12: o fluxo vai do tribunal à Sala 1, à Sala 2, à sala do baú e à Arena, com a
    câmera centralizada em cada sala; a sala do baú, sem inimigos, já entra aberta; o
    Game Over tem Renascer e Menu, e o Renascer volta ao tribunal com vida cheia; a
    Vitória tem Menu e Sair.
  - T16: as falas entram letra a letra; o primeiro clique completa e o seguinte avança;
    o menu tem fundo e botões do jogo.
  - T17: cada sala tem forma e tema próprios; a porta tranca ao entrar e abre ao limpar.
  - T18: o texto se lê sem esforço; depois de morrer, o Enma muda de fala.
  - T19: a vida do ninja, dos inimigos e do chefe se lê sem poluir a tela.
  - T20: o Game Over e a Vitória combinam com o jogo; a música combina com o menu, o
    tribunal, as salas e o Oni.
  - T21: cada ataque do Oni se lê pelo aviso, e a esquiva tem graça.
  - T22: o shuriken é útil sem substituir a espada; os projéteis não se acumulam
    (conferido pelo código; ver o Resultado).
  - T28: o "i" se lê como "i"; o título combina com o resto; o Esc pausa em qualquer
    momento.
  - T29: o menu, no rio Sanzu, tem cara própria e não repete o tribunal.
  - T30: a abertura conta a história sem travar, dá para pular, e o nome aparece nas
    falas, inclusive nas de renascimento.
  - T49: nenhum aviso deixa rastro no chão, e cada um diz o que vai acontecer e onde.
  - T50: a segunda fase se reconhece pela luz vermelha, sem fogo solto embaixo do Oni.

  Ficam fora dois itens abertos que não são conferência: o fogo depois da investida
  (Tarefa 11) era opcional, e o Oni da seção 6 do design não tem esse fogo; a música da
  sala segura (Tarefa 20) é do SA-01. Arquivo: só este plano. Commits: `card NI-01:
  plano`; `card NI-01: conferência`, com o resultado, os cards novos do que falhar e o
  estado CONCLUÍDO.
- **Resultado:** os 14 itens passaram, jogados pelo Enzo em 2026-12-02, com a demo
  apresentada em 2026-10-07; nenhum card novo. No T22, o shuriken sai de um
  `ObjectPool<Projectile>` (`Projectile.cs`), que reaproveita os mesmos objetos.

## Bloco 3 — Terreno e atributos (Miguel)

### MU-01 · Terreno gerado

- **Estado:** CONCLUÍDO · **Responsável:** Miguel · **Depende de:** —
- **Referências:** design, seções 7 ("Cenários", "Água das salas") e 8 ("Salas em
  texto"); o `meta.json` dos tilesets em `arte-propria`.
- **Branch:** `bloco-3-terreno`
- **Entrega:** o `RoomLayout` lendo o planalto do texto, e o `RoomBuilder` escolhendo
  cada tile pelos quatro cantos, com o tileset de cada mundo.
- **Critérios de aceite:**
  - TDD: a peça certa para cada combinação de cantos; a parede do penhasco nas duas
    linhas abaixo da borda; a recusa de penhascos vizinhos com menos de duas linhas de
    diferença e da água encostada no penhasco;
  - a água sai do tileset de 16 peças, com qualquer forma de lago ou rio;
  - remontar uma sala não duplica nada.
- **Fora do escopo:** desenhar as salas de cada mundo (MU-02 a MU-04).
- **Plano:**
  - *Formato* (decidido com o Enzo): o `.txt` da sala continua com as 11 linhas de 20
    tiles e ganha, depois de uma linha em branco, 12 linhas de 21 caracteres com o
    terreno nos cantos dos tiles: `.` chão, `^` planalto, `~` água. Com a grade dos
    cantos, `#` e `~` não valem na grade dos tiles; sem ela, a sala monta como hoje.
  - *Arquivos:* `Core/RoomLayout.cs` lê a grade dos cantos: o canto vale 0 (chão), 1
    (planalto) ou 2 (parede, o canto de chão logo abaixo de um de planalto); um tile
    bloqueia se algum canto dele não é chão; e o tile que toca a água sem os quatro
    cantos de chão no terreno recusa a sala. `Core/CornerTileset.cs` escolhe a peça
    pelos 4x4 cantos em volta do tile, repetindo a borda da sala: entre os padrões do
    `meta.json` que casam (255 vale qualquer um), a que casa mais valores; nenhuma
    recusa a sala com a linha e a coluna do tile. A escolha não sabe que é água: serve
    também à trilha, ao caminho e às nuvens. `Editor/RoomBuilder.cs` monta a sala com
    cantos pelos tilesets do mundo dela (o `WorldDefinition` diz a pasta da arte do
    mundo); a peça vira um `Tile` ao lado do PNG; tile que bloqueia vai para o tilemap
    com colisor. Testes em `RoomLayoutTests.cs` e `CornerTilesetTests.cs`.
  - *Arte:* o `Terrain` dos três mundos e o `Water` dos Mundos 1 e 3, com os
    `meta.json`, em `Art/` na mesma estrutura da `arte-propria`; PPU 16, Point, sem
    compressão; a barreira do NI-02 passa com eles.
  - *Prova:* o RED com o esqueleto em `NotImplementedException` e depois o GREEN; a
    sala de teste (a Sala 2 do Mundo 1, com os tilesets do Mundo 1) ao lado de
    `World1/Reference/room2_raw.png`, sem entrar no mundo, na `Game.unity` nem em
    commit; "Enma/Montar salas" duas vezes, com o `git diff` vazio depois da segunda.
  - *Commits:* `card MU-01: plano`; `card MU-01: grade dos cantos`;
    `card MU-01: peça pelos quatro cantos`; `card MU-01: tilesets dos três mundos`;
    `card MU-01: salas montadas pelos cantos`, que escreve o formato na seção 8 do
    design e muda o estado para CONCLUÍDO.

### NI-03 · Atributos

- **Estado:** CONCLUÍDO · **Responsável:** Miguel · **Depende de:** —
- **Referências:** design, seções 4 ("Atributos") e 5; seção 8 (`Attributes`).
- **Branch:** `bloco-3-terreno`
- **Entrega:** a classe `Attributes` (Vida, Ki, Força e Velocidade: os valores de
  partida mais o que os equipáveis e os amuletos somam), ligada ao ninja.
- **Critérios de aceite:**
  - TDD: os valores de partida; um equipável soma e, tirado, deixa de somar; um amuleto
    soma para sempre; a Máscara de Oni soma Força e tira Velocidade;
  - a Força soma ao dano de cada golpe de arma, e não ao shuriken; a Velocidade muda o
    andar, e não o dash; a Vida e o Ki mudam os máximos do HUD.
- **Fora do escopo:** os itens no jogo (SA-04) e a tela da pausa (NI-06).
- **Plano:**
  - *Regra do máximo* (combinada com o Enzo): equipável muda só o máximo da vida e do
    Ki, e subir não enche, e tirar corta o que passar do novo máximo, para que trocar a
    Contas de Oração no chão não encha o Ki; amuleto soma ao máximo e enche o que somou.
  - *Arquivos:* `Core/Attributes.cs`, com os quatro valores de partida, o `Equip` e o
    `Unequip` de um `AttributeBonus` (os quatro números de um item) e o `AddAmulet`;
    `Core/Health.cs` e `Core/KiMeter.cs` ganham o máximo que muda (`SetMax`, sem
    encher, e `AddToMax`, que enche o que somou). Testes em `AttributesTests.cs`,
    `HealthTests.cs` e `KiMeterTests.cs`, com os números da seção 5. No `PlayerStats`,
    a Força e a Velocidade de partida e os 5% por ponto de Velocidade; a Vida e o Ki de
    partida continuam no `maxHealth` e no `kiCharges`. No `PlayerController`, a vida e o
    Ki nascem dos atributos, a Força soma ao dano de cada golpe de arma (o giro da lança
    incluído) e a Velocidade ao andar, também atacando; o shuriken, o dash e o passo da
    estocada não mudam; `EquipItem`, `UnequipItem` e `AddAmulet` aplicam a regra do
    máximo para o SA-04. No `Hud`, os ícones de Ki somem quando o máximo cai, como os
    corações, e o comentário da vida máxima passa a falar do atributo Vida.
  - *Prova:* o RED com o esqueleto em `NotImplementedException` e depois o GREEN; no
    jogo, com Força 1, Velocidade 2, Vida 6 e Ki 4 no `PlayerStats` (mudados fora do
    Play e voltados no fim, com o `git diff` do asset vazio): o monge cai com menos
    golpes de katana, o shuriken não muda, o andar fica 10% mais rápido e o dash não, e
    o HUD mostra 6 corações e 4 de Ki.
  - *Commits:* `card NI-03: plano`; `card NI-03: atributos e o máximo que muda`;
    `card NI-03: atributos ligados ao ninja`, que muda o estado para CONCLUÍDO.

## Bloco 4 — Arte dos personagens (Enzo)

### NI-04 · Arte do ninja e retrato

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** NI-02
- **Referências:** design, seção 7 (itens 1, 2 e 7); `arte-propria/Ninja`.
- **Branch:** `bloco-4-arte`
- **Entrega:** o ninja de 32 px no jogo, com parado, andar, ataque, pulo (a pose do
  dash) e morte nas quatro direções, e o retrato novo na caixa de diálogo.
- **Critérios de aceite:**
  - a importação segue as regras deste plano, e a barreira do NI-02 passa;
  - o ninja olha para onde deve em cada direção, e a arma na mão sai do lugar certo;
  - a área que leva golpe e os alcances crescem com o tamanho, ajustados jogando; a
    colisão nos pés não muda;
  - o retrato novo aparece em toda fala do ninja.
- **Fora do escopo:** mudar golpes ou números.
- **Plano:**
  - *Importação, para os três cards do bloco:* a cópia sai de `arte-propria` só com o
    que o card usa, conferida pelo sha256 do `MANIFESTO.csv`. O menu
    `Enma/Arte própria/Importar` (`Scripts/Editor/OwnArtImporter.cs`) percorre
    `Art/Ninja`, `Art/Enemies` e `Art/Bosses`: acerta a importação de cada PNG (PPU 16,
    Point, sem compressão), põe o pivô nos pés, monta os clipes e os controladores e
    só grava o que mudou. Ele recusa o Play Mode, e rodado duas vezes não deixa
    diferença no `git diff`. O pivô sai do desenho: no x, o centro da tela, porque a
    tela de 40 px é a de 32 px com 4 px de folga em volta; no y, a linha mais baixa do
    desenho entre os quadros da mesma animação, e não a de cada quadro, que tiraria o
    balanço de 1 px do andar. Os nomes dos quadros e a linha dos pés são lógica pura
    em `Scripts/Core/ArtFrames.cs`, com `Tests/EditMode/ArtFramesTests.cs`.
  - *Morte nas quatro direções:* a tabela de estados (`CharacterAnimation`) vai do
    `PlayerController.cs` para `Scripts/Core/CharacterAnimation.cs`, com
    `Tests/EditMode/CharacterAnimationTests.cs`, e ganha `death_down`, `death_up`,
    `death_left` e `death_right`; o ninja morre olhando para onde olhava. O
    `MonkBrain` passa para a morte com direção no IN-01, junto com o tengu.
  - *Arte:* `Art/Ninja`, com os clipes e o `Ninja.controller`; o retrato é o
    `Art/Ninja/portrait.png`.
  - *Cena:* em `Scenes/Game.unity`, num commit só dela, o ninja usa o `Ninja.controller`,
    a área que leva golpe, a origem do golpe e a luz sobem com o tamanho, o clipe da
    morte do `GameFlow` passa a ser o novo e o retrato do ninja passa a ser o novo; a
    colisão nos pés não muda. Entre esse commit e o da morte, o ninja morre sem o
    estado certo: a cena e o código não vão no mesmo commit.
  - *Alcances:* os da katana, da lança e do sai (`Settings/Weapons`) e o `handDistance`
    (`Settings/PlayerStats.asset`), ajustados jogando. A nota de alcance da pausa sai
    do `slashRadius`: se alguma nota mudar, o card para antes do commit.
  - *Prova:* o RED e o GREEN dos dois testes novos; a captura do parado e do andar
    sobrepostos pelo pivô, sem o pé pular; capturas do ninja nas quatro direções
    parado, andando, atacando, no dash e na morte, e de uma fala com o retrato novo;
    a suíte inteira verde e o console sem erro antes de cada commit. O Enzo confere
    jogando.
  - *Commits:* `card NI-04: plano`; `card NI-04: nomes e pés dos quadros`;
    `card NI-04: importador da arte própria`; `card NI-04: arte do ninja`;
    `card NI-04: ninja e retrato na cena`; `card NI-04: morte nas quatro direções`;
    `card NI-04: morte do ninja na abertura`; `card NI-04: alcances`;
    `card NI-04: conclusão`, com o resultado e o estado CONCLUÍDO.
- **Resultado:** provado em 2026-12-02, no editor. O parado e o andar sobrepostos pelo
  pivô ficam com os pés na mesma linha nas quatro direções; o ninja aparece nas quatro
  direções parado, andando, atacando, no dash e na morte; a fala do ninja mostra o
  retrato novo, e toda fala dele passa pelo mesmo `DialogBox.StartLine`. O importador,
  rodado duas vezes, não grava nada na segunda, e recusa o Play Mode. A abertura
  (`Settings/Opening.asset`) tocava a morte sem direção no ninja e passou a tocar
  `death_down`. Os alcances subiram 0,2 com o tamanho, e a régua da nota de alcance
  (`WeaponRating`) subiu junto, para as notas da seção 5 do design não mudarem; os
  números são os da seção 5, da cena e dos assets em `Settings`. A área que leva golpe,
  os alcances e a arma na mão foram conferidos jogando pelo Enzo em 2026-12-02. A
  katana desenhada na pose `attack_left` virou o NI-07, e os ninjas de 16 px da
  abertura, o IN-06.

### IN-01 · Arte dos inimigos

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** NI-02
- **Referências:** design, seções 6 e 7 (itens 1, 2 e 7); `arte-propria/Enemies`.
- **Branch:** `bloco-4-arte`
- **Entrega:** os 13 inimigos importados, com as animações de cada um; o tengu no lugar
  do monge, o lutador da demo.
- **Critérios de aceite:**
  - a importação segue as regras deste plano, e a barreira do NI-02 passa;
  - as variações de um inimigo usam a mesma máquina de animação, trocando só os clipes
    (um Animator Override Controller por variação; conferir na 6000.5 antes de seguir);
  - cada inimigo conferido andando nas quatro direções numa sala do mundo dele.
- **Fora do escopo:** o comportamento dos papéis novos (IN-02 a IN-04).
- **Plano:**
  - *Importação:* a mesma do NI-04, pelo `Enma/Arte própria/Importar`, com os 13
    inimigos em `Art/Enemies`, conferidos pelo `MANIFESTO.csv`. Cada inimigo ganha os
    clipes e o controlador dele; o TenguDark, o LanternGreen e o KappaRed ganham um
    Animator Override Controller sobre o controlador do original, como o
    `Monk2.overrideController`, que funciona na 6000.5 (base Monk, 17 de 17 clipes
    trocados, usado pelo `Monk2.prefab`).
  - *O tengu no lugar do monge:* no `Monk.prefab`, o `Tengu.controller` e o quadro
    parado; no `Monk2.prefab`, que é uma variante do Monk, o
    `TenguDark.overrideController` e o quadro dele. O `MonkBrain` e o `MonkStats` não
    mudam de número; a área que leva golpe, a origem do golpe e a barra de vida
    acompanham o tamanho, como no ninja. O monge passa a morrer olhando para onde
    olhava, e a morte sem direção sai do `CharacterAnimation`, no mesmo commit dos
    prefabs, para nenhum commit deixar o monge sem o estado da morte. Os nomes `Monk`
    ficam.
  - *Prova:* a sobreposição do parado e do andar pelo pivô em todos os inimigos; cada
    inimigo andando nas quatro direções numa sala da demo, ao lado do ninja, com
    objetos criados só durante o Play; o tengu e o tengu escuro lutando na sala; a
    suíte inteira verde e o console sem erro antes de cada commit. A conferência de
    cada inimigo no mundo dele fica para o IN-05, porque as salas dos Mundos 2 e 3
    ainda não existem (MU-03 e MU-04).
  - *Commits:* `card IN-01: plano`; `card IN-01: arte dos inimigos`;
    `card IN-01: tengu no lugar do monge`; `card IN-01: conclusão`, com o resultado e
    o estado CONCLUÍDO.
- **Resultado:** provado em 2026-12-02, no editor. Os 13 inimigos ficam com os pés na
  mesma linha no parado e no andar, nas quatro direções; os três Animator Override
  Controllers trocam todos os clipes do original (16 de 16 no TenguDark, 8 de 8 no
  LanternGreen e no KappaRed). Na sala do baú, ao lado do ninja, cada inimigo andou
  nas quatro direções, com objetos criados só durante o Play. Na Sala 2, os tengus
  lutaram, um deles morreu em `death_down`, olhando para baixo, e o ninja morreu em
  `death_left`, olhando para a esquerda, sem erro no console. Ao salvar o `Monk.prefab`,
  o Unity gravou os campos atuais do `GroundMark` com os valores padrão do script, os
  mesmos que o jogo já usava. A conferência de cada inimigo no mundo dele fica para o
  IN-05: as salas dos Mundos 2 e 3 ainda não existem (MU-03 e MU-04).

### CH-01 · Arte dos chefes e dos objetos dos golpes

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** NI-02
- **Referências:** design, seções 6 e 7 ("Chefes: arte própria", item 7);
  `arte-propria/Bosses`.
- **Branch:** `bloco-4-arte`
- **Entrega:** o Oni, o Fujin e o Raijin importados, com as animações de cada um, e os
  objetos dos golpes (a lâmina de vento, o redemoinho, o raio e as chamas do anel de
  trovão).
- **Critérios de aceite:**
  - a importação segue as regras deste plano, e a barreira do NI-02 passa;
  - os quadros de aviso e os tempos do `LEIA.txt` de `Bosses` estão nos clipes;
  - cada chefe conferido na arena dele, ao lado do ninja.
- **Fora do escopo:** o comportamento (CH-02 a CH-04).
- **Plano:**
  - *Importação:* `Oni`, `Fujin`, `Raijin` e `Objects` de `arte-propria/Bosses` para
    `Art/Bosses`, sem o Enma (NI-05), conferidos pelo `MANIFESTO.csv`. O
    `OwnArtImporter` passa a ler `Art/Bosses`: os chefes têm o pivô nos pés, pela mesma
    regra dos personagens, e uma tabela dos clipes de cada um, com o tempo por quadro e
    o laço; uma animação sem linha na tabela é recusada, em vez de ganhar um tempo
    chutado. Os objetos: `wind_blade`, com o pivô no centro; `wind_blade_slash_sheet`,
    cortado em 4 quadros de 32×32, e `thunder_ring_sheet`, em 8 de 25×30, como o Flam,
    os dois com o pivô no centro; o `lightning`, com o pivô no ponto do impacto, (16, 88)
    contado do alto; o `whirlwind`, com o pivô na base. Os objetos não ganham clipe: o
    código toca os quadros pelo `FxSprite` e pelo `Projectile`, que já desenham com o
    Sprite-Unlit-Default, sem luz 2D.
  - *Avisos:* o Oni toca `sweep` a partir do `sweep_00`, que o código segura, e o outro
    lado é o espelho. O Fujin e o Raijin têm o golpe dividido em dois clipes: a
    preparação, que para no quadro do aviso (`gust_03`, `slam_03`), e a soltura; a do
    Fujin termina com `gust_02`, `gust_01` e `gust_00`. A volta ao parado depois disso
    é do código do chefe (CH-02).
  - *Prova:* cada chefe na Arena da demo, ao lado do ninja, com objetos criados só
    durante o Play, no parado, no quadro do aviso e na morte; os objetos dos golpes
    sem luz; a suíte inteira verde e o console sem erro antes de cada commit. O Oni do
    jogo continua com a arte da demo (CH-04); as arenas do Fujin e do Raijin ainda não
    existem (MU-02 e MU-03).
  - *Commits:* `card CH-01: plano`; `card CH-01: chefes e objetos no importador`;
    `card CH-01: arte dos chefes e dos objetos`; `card CH-01: conclusão`, com o
    resultado e o estado CONCLUÍDO.
- **Resultado:** provado em 2026-12-02, no editor. As telas dos chefes são alinhadas por
  baixo, e não centradas como as do ninja (medido nas três pastas), e o `float` do
  Raijin tem faíscas abaixo da nuvem: por isso o pivô de todas as animações de um chefe
  sai dos pés do parado dele. Na Arena da demo, ao lado do ninja, com objetos criados
  só durante o Play: o Oni no parado, no `sweep_00` segurado, no espelho e no fim da
  morte; o Fujin no parado, no `gust_03` ao fim da preparação, no `gust_00` ao fim da
  soltura, igual ao parado, e no fim da morte; o Raijin no parado, no flutuar, no
  `slam_03` ao fim da preparação e no fim da morte, todos com os pés na mesma linha.
  Os objetos tocados pelo `FxSprite` saem com o Sprite-Unlit-Default, e o raio cai com
  o clarão no pivô. Os tempos por quadro estão na tabela do `OwnArtImporter` e nos
  clipes. Ficam para o CH-02: a volta da rajada ao parado depois do `gust_00` e o
  tempo do laço do redemoinho (100 ms, LEIA.txt), que o código do golpe toca; o Oni do
  jogo continua com a arte da demo até o CH-04.

## Bloco 5 — Inimigos (Miguel)

### IN-02 · Atirador

- **Estado:** CONCLUÍDO · **Responsável:** Miguel · **Depende de:** IN-01
- **Referências:** design, seções 5 e 6 ("Atirador", "Navegação"); seção 8 ("Projétil
  único").
- **Branch:** `bloco-5-inimigos`
- **Entrega:** o `ShooterBrain`, com a lanterna (Mundos 1 e 2) e a caveira azul (Mundo
  3).
- **Critérios de aceite:**
  - mantém a distância média, brilha antes de atirar e recua quando o ninja chega perto;
  - a bola de fogo usa o `Projectile` com o pool, e nada se acumula no Hierarchy;
  - a barrinha de vida aparece depois do primeiro dano.
- **Fora do escopo:** a vida por mundo (IN-05).
- **Plano:**
  - *Arquivos:* `Core/WindupCycle.cs` (aviso, golpe uma vez e recuperação, e o piscar
    durante o aviso; serve também ao tanque e ao explosivo) e `Core/RangedTactic.cs`
    (aproxima, recua ou atira, pela distância e pela vista), com
    `WindupCycleTests.cs` e `RangedTacticTests.cs`. `Runtime/EnemyBrain.cs`, a base do
    que todo inimigo comum faz: a navegação da seção 6, o empurrão, a vida e a
    barrinha, o `HitFeedback`, a morte em fumaça, as moedas e o `LogError` desligando o
    componente sem o asset ou sem o ninja; o `MonkBrain` passa a herdar dela, com o
    código só mudando de lugar e os campos com os mesmos nomes. `Runtime/ShooterBrain.cs`
    atira a bola de fogo (`FX/Projectile/Fireball`) pelo `Projectile`, com a camada do
    ninja como alvo. O `EnemyStats` ganha a distância de recuo e a velocidade do tiro.
    A lanterna vermelha (`Prefabs/Lantern.prefab`, com `Settings/LanternStats.asset`) é
    o atirador do Mundo 1; a lanterna verde e a caveira azul entram com os números por
    mundo, no IN-05.
  - *Prova:* o RED com o esqueleto em `NotImplementedException` e depois o GREEN; o
    monge igual depois da base comum; no jogo, a lanterna posta por objeto temporário
    numa sala (nada gravado na `Game.unity`), com a captura dela brilhando e atirando e
    o Hierarchy sem tiros acumulados.
  - *Commits:* `card IN-02: plano`; `card IN-02: aviso e distância do atirador`;
    `card IN-02: base comum dos inimigos`; `card IN-02: lanterna atiradora`, que muda o
    estado para CONCLUÍDO.

### IN-03 · Tanque

- **Estado:** CONCLUÍDO · **Responsável:** Miguel · **Depende de:** IN-01
- **Referências:** design, seções 5 e 6 ("Tanque", "Navegação").
- **Branch:** `bloco-5-inimigos`
- **Entrega:** o `TankBrain`, com o kappa (Mundos 1 e 2) e o esqueleto-demônio (Mundo
  3).
- **Critérios de aceite:**
  - lento, não é empurrado pelos golpes, avisa com o arco largo no chão e acerta o arco;
  - a janela para atacar é depois do golpe.
- **Fora do escopo:** a vida por mundo (IN-05).
- **Plano:**
  - *Arquivos:* `Core/WindupCycle.cs` ganha o `TryBegin` (o aviso só começa no alcance e
    com o inimigo livre: é quando o tanque golpeia, e o explosivo usa o mesmo), com dois
    casos novos em `WindupCycleTests.cs`. `Runtime/TankBrain.cs`, na base comum: persegue
    devagar, no alcance trava a direção, mostra o arco largo no chão e pisca, acerta o
    arco e fica parado na recuperação, que é a janela do ninja. "Não é empurrado" é o
    empurrão zerado no asset, e o dano entra normalmente. O kappa verde
    (`Prefabs/Kappa.prefab`, com `Settings/KappaStats.asset`) é o tanque do Mundo 1; o
    kappa vermelho e o esqueleto-demônio entram no IN-05.
  - *Prova:* o RED com o esqueleto em `NotImplementedException` e depois o GREEN; no
    jogo, o kappa posto por objeto temporário numa sala: a captura do arco no chão e do
    golpe, o golpe do ninja tirando vida sem empurrar o kappa, e a recuperação parada
    depois do golpe.
  - *Commits:* `card IN-03: plano`; `card IN-03: quando o tanque golpeia`;
    `card IN-03: kappa tanque`, que muda o estado para CONCLUÍDO.

### IN-04 · Explosivo

- **Estado:** CONCLUÍDO · **Responsável:** Miguel · **Depende de:** IN-01
- **Referências:** design, seções 5 e 6 ("Explosivo").
- **Branch:** `bloco-5-inimigos`
- **Entrega:** o explosivo, com a chama laranja (Mundo 2) e a alma branca (Mundo 3).
- **Critérios de aceite:**
  - vem flutuando até o ninja, para, pisca com o círculo no chão e explode;
  - o círculo é um componente que o Raijin (CH-03) e o Raiton (SA-06) reaproveitam;
  - a explosão é a do Ninja Adventure, e dá para escapar com o dash.
- **Fora do escopo:** a vida por mundo (IN-05).
- **Plano:**
  - *Arquivos:* `Runtime/GroundMark.cs` ganha o `ShowCircle`: o mesmo setor que enche, a
    360°, sem o traço do contorno até o centro. `Runtime/CircleStrike.cs` é o componente
    do círculo: mostra o círculo no chão e, na hora do golpe, dá o dano em quem está
    dentro, na camada configurada no componente, e toca o efeito. O Raijin (CH-03) e o
    Raiton (SA-06) põem o mesmo componente, com a camada e o efeito deles.
    `Runtime/ExplosiveBrain.cs`, na base comum: vem flutuando pela mesma navegação, para
    no alcance, pisca com o círculo e explode. A explosão é a morte dele (a porta da sala
    conta e a moeda cai); morto antes, não explode. Quando começa e o piscar são do
    `WindupCycle` (o `TryBegin` do IN-03), sem caso novo no Core. A explosão é a
    `FX/Explosion.png` do conjunto de arte, a mesma do Oni (no conjunto original,
    `FX/Elemental/Explosion`). A chama laranja (`Prefabs/FlameOrange.prefab`, com
    `Settings/FlameOrangeStats.asset`) entra com os números da seção 5, sem a regra por
    mundo; a alma branca entra no IN-05.
  - *Prova:* no jogo, a chama posta por objeto temporário numa sala: a captura do
    círculo e da explosão; o ninja dentro do círculo leva 1 de dano; com o dash na hora
    da explosão, não leva. O dash é ligado pelo código, porque não dá para apertar
    Espaço daqui, e passa pela mesma checagem de invulnerabilidade do jogo.
  - *Commits:* `card IN-04: plano`; `card IN-04: círculo do aviso`;
    `card IN-04: chama explosiva`, que muda o estado para CONCLUÍDO.

### IN-05 · Inimigos por mundo

- **Estado:** CONCLUÍDO · **Responsável:** Miguel · **Depende de:** IN-02, IN-03, IN-04
- **Referências:** design, seções 3 ("Salas dos Mundos 2 e 3") e 5.
- **Branch:** `bloco-5-inimigos`
- **Entrega:** os números de cada inimigo por mundo, nos assets de stats, e um prefab
  por inimigo e mundo.
- **Critérios de aceite:**
  - a vida sobe junto com o dano do ninja, e o lutador e o atirador continuam caindo
    com dois ou três golpes em cada mundo; o tanque pede mais golpes e o explosivo cai
    com um, pelo papel de cada um (design, seção 6), e com a lança o atirador do Mundo 1
    cai com um (conferido jogando, com o dano de cada mundo);
  - os avisos ficam mais curtos nos Mundos 2 e 3, como na seção 5, com a cor e a forma
    da seção 6.
- **Fora do escopo:** pôr os inimigos nas salas (MU-07).
- **Plano:**
  - *O dano do ninja em cada mundo* (seções 4 e 5): o dano é o da arma, mais o
    ferreiro, mais a Força. No Mundo 1, a katana dá 1, e ainda não há ferreiro nem
    Força; a lança do baú dá 2, e o sai, 1. No Mundo 2 entram o ferreiro (+1 por 10
    moedas), a Bandana (Força +1) e a ōdachi (3). No Mundo 3, o segundo nível do
    ferreiro e a Máscara de Oni (Força +2). É a faixa que a seção 3 já escreve: 1 no
    Mundo 1, de 2 a 3 no Mundo 2 e de 3 a 5 no Mundo 3.
  - *Golpes para cair, com a vida da seção 5* (vida ÷ dano, arredondado para cima):

    | Inimigo (vida 1 / 2 / 3) | Mundo 1, dano 1 | Mundo 2, dano 2 a 3 | Mundo 3, dano 3 a 5 |
    |---|---|---|---|
    | Lutador (3 / 6 / 9) | 3 | 3 a 2 | 3 a 2 |
    | Atirador (2 / 4 / 6) | 2 | 2 | 2 |
    | Tanque (6 / 12 / 18) | 6 | 6 a 4 | 6 a 4 |
    | Explosivo (— / 2 / 3) | — | 1 | 1 |

    Com a lança no Mundo 1 (dano 2), o atirador cai com 1 golpe.
  - *A conta não fechava* com o critério de dois ou três golpes para todos: o tanque
    pede de 4 a 6 em todo mundo, e o explosivo cai com 1. Decisão do Enzo em
    2026-12-03, a opção (a): os números da seção 5 ficam como estão, e os dois ou três
    golpes valem para o lutador e o atirador; o tanque e o explosivo seguem o papel de
    cada um (seção 6). A frase da seção 3 do design e o critério de aceite acima mudam
    do mesmo jeito.
  - *Números* (seção 5): a vida dobra no Mundo 2 e triplica no Mundo 3, e o aviso fica
    10% e 20% mais curto. Lutador 6 e 9 de vida, aviso de 0,36 e 0,32 s; atirador 4 e
    6, de 0,45 e 0,4 s; tanque 12 e 18, de 0,72 e 0,64 s; explosivo 2 e 3, de 0,54 e
    0,48 s. O resto (velocidade, alcances, recuperação, dano e moedas) é o do papel no
    Mundo 1.
  - *Arquivos:* um asset de stats e um prefab por inimigo e mundo, pela tabela da seção
    6. Cada prefab novo é variante do prefab do mesmo papel no Mundo 1, como o `Monk2`
    já é do `Monk`: troca o controller (o `overrideController` da arte, quando a pasta
    tem um), o sprite e o asset. Mundo 1: `Monk`, `Lantern` e `Kappa`, que ficam como
    estão. Mundo 2: o `Monk2` ganha o `Monk2Stats` (hoje usa o `MonkStats`),
    `LanternGreen`, `KappaRed`, e o `FlameOrangeStats` passa aos números do Mundo 2.
    Mundo 3: `SkeletonRonin`, `SkeletonJingasa` e `SkeletonKabuto`, com o `MonkBrain` e
    um asset só, o `SkeletonStats`; `SkullBlue`, `SkeletonDemon` e `SoulWhite`. Nenhum
    nome de prefab do `Monk` muda. Sem caso novo no Core: o IN-05 só tem números.
  - *Prova:* cada inimigo de cada mundo posto por objeto temporário numa sala, com o
    dano do mundo mudado no `PlayerStats` fora do Play Mode (a Força: a katana dá 1, e
    o ferreiro ainda não está no código) e devolvido no fim, com o `git diff` do asset
    vazio: os golpes contados para cada um cair, nas pontas de cada mundo (dano 1; 2 e
    3; 3 e 5). Os golpes saem pelo `TakeDamage`, com o dano do ninja lido no jogo (arma
    + Força), porque não dá para apertar o mouse daqui. O aviso de um inimigo por mundo
    é medido, e uma captura por mundo mostra os inimigos atacando.
  - *Commits:* `card IN-05: plano`; `card IN-05: traz a camada-2 com o Bloco 6`;
    `card IN-05: critério dos golpes`; `card IN-05: inimigos do Mundo 2`;
    `card IN-05: inimigos do Mundo 3`, que muda o estado para CONCLUÍDO.

## Bloco 6 — Mundos 1 e 2 (Enzo)

### MU-02 · Mundo 1 e Arena do Fujin

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** MU-01
- **Referências:** design, seções 3 (salas do Mundo 1, "Arena do Fujin") e 7
  ("Cenários"); `arte-propria/World1`.
- **Branch:** `bloco-6-mundos-1-e-2`
- **Entrega:** as Salas 1 e 2, a sala do baú, a Sala 3 (o cemitério) e a Arena do Fujin,
  montadas do texto com o terreno, a água, os adereços e as nuvens da arena.
- **Critérios de aceite:**
  - cada sala bate com a cena aprovada em `World1/Reference`;
  - todo adereço tem colisor sólido, e as nuvens bloqueiam como a água;
  - o torii da saída da arena tem o selo por cima.
- **Fora do escopo:** o tom e a luz (já existem no Mundo 1); as partículas (MU-06).
- **Plano:**
  - *Porta do tamanho da abertura:* de 1 a 3 `E` ou `S` seguidos na mesma borda são
    uma porta só, e o `Door` ganha o comprimento; o tile da porta precisa dos quatro
    cantos de chão. O `WorldLayout` recusa portas vizinhas de comprimentos diferentes e
    alinha pelo primeiro tile. O `RoomBuilder` cobre a fileira com a porta (um colisor do
    tamanho da abertura e um sprite por tile), o gatilho e o ponto de entrada (no meio da
    fileira), e põe uma
    parede invisível na layer `Wall` em todo tile de chão da borda fora da porta, o que
    fecha também os recuos do altar e do santuário e as saídas das arenas, que só abrem
    no CH-05.
  - *a) Legenda:* os adereços novos não gastam caractere. O texto ganha, depois da grade
    dos cantos e de uma linha em branco, uma lista, uma linha por adereço: o caminho da
    arte e a posição em pixel, como nas cenas aprovadas, e as palavras opcionais
    `espelhado`, `chão` (marca no chão: sem colisor, debaixo dos personagens, posição no
    centro) e `acima` (desenhado por cima de outro adereço, sem colisor), por exemplo
    `World1/Animated/willow 92 78`. Um adereço novo é um prefab novo, sem mudar a
    legenda. Os caracteres da demo (`P`, `T`, `F`, `L`, `1`, `2`) continuam para a sala
    segura e os baús. Na mesma lista, a linha `terreno <pasta>` dá à sala um tileset só
    (item c).
  - *b) Posição em pixel:* o `RoomLayout` lê a lista e converte o pixel para a sala:
    x = px/16 − 10 e y = 5,5 − py/16 (o Grid fica em y = −0,5). Medido nas três cenas
    aprovadas, com casamento de 100% dos pixels opacos: o x é o centro da tela da arte,
    e o y é a borda de baixo da linha mais baixa do desenho. Por isso o pivô do adereço
    é (centro da tela, linha mais baixa do desenho), e o espelhado é a escala x = −1,
    que vira o colisor junto. O selo tem a tela do torii e usa o pivô dele. A fita fica
    29 px à esquerda e 22 px acima do pé do pilar (medido na referência). O colisor é
    uma caixa na layer `Wall` por trecho contínuo do desenho nas 4 linhas de baixo, com
    meio tile de altura: o torii ganha duas caixas, uma por pé, e o vão fica livre. O
    caminho dos inimigos marca como bloqueado todo tile que um colisor de adereço toca,
    lido dos colisores da sala no `RoomController`, sem cópia no texto.
  - *c) Arena do Fujin:* com `terreno World1/FujinArena/Clouds`, todo tile sai do
    tileset das nuvens, como hoje sai a água: `~` é a nuvem (o `lower` do `meta.json`)
    e `.` é o palco; a nuvem vai para o tilemap com colisor e bloqueia como a água.
    Sala com tileset só recusa `^`.
  - *Arquivos:* `Core/RoomLayout.cs` (portas, lista de adereços, `terreno`, pixel para
    a sala, tiles debaixo de uma caixa); `Core/WorldLayout.cs`; testes em
    `RoomLayoutTests.cs` e `WorldLayoutTests.cs`. `Editor/OwnArtImporter.cs` importa
    `World1/Props`, `World1/Animated`, `World1/FujinArena` e, do Mundo 2, o capim e as
    pedras, com o pivô acima, e grava um prefab por arte em `Prefabs/Props/<caminho da
    arte>`: animados em laço, com o quadro 00 parado no prefab. `Editor/RoomBuilder.cs`
    (porta, parede da borda, lista, `terreno`; a conferência dos inimigos passa a usar
    `layout.Blocks(c, r)` e os colisores dos adereços; todo mundo em asset é conferido
    pelo `WorldLayout`). `Runtime/RoomController.cs` (tiles dos adereços no caminho).
    `Room1`, `Room2`, `ChestRoom`, `Room3` e `Arena` (`.txt` e prefab);
    `Settings/World1.asset` com a Room3 entre o baú e a arena; `Scenes/Game.unity`.
  - *Números a decidir no import:* lanterna a 100 ms por quadro, salgueiro, bandeira e
    fita a 125 ms; ordem de desenho da marca no chão −9 (acima do chão, −10) e de
    `acima` +1.
  - *Prova:* o RED discriminante e o GREEN; a Sala 2 e a arena renderizadas a 1:1, sem
    tom, a 320x176, ao lado de `room2_raw.png` e `fujin_arena_raw.png`, com a
    porcentagem de pixels iguais; as Salas 1 e 3 e a sala do baú, compostas pelas
    seções 3 e 7, com a captura aprovada pelo Enzo antes do commit de cada uma; no
    jogo, do menu até a arena, sem sair pela borda e com o tengu contornando os
    adereços; "Enma/Montar salas" duas vezes, com o `git diff` vazio na segunda; a
    barreira do NI-02 passando.
  - *Commits:* `card MU-02: plano`; `card MU-02: porta do tamanho da abertura`;
    `card MU-02: adereços em pixel e tileset da sala`; `card MU-02: importação dos
    adereços do Mundo 1`; `card MU-02: montagem com portas, borda e adereços`;
    `card MU-02: Sala 2`; `card MU-02: Arena do Fujin`; `card MU-02: Sala 1`;
    `card MU-02: sala do baú`; `card MU-02: Sala 3`; `card MU-02: Sala 3 no mundo`;
    `card MU-02: conclusão`,
    que escreve o formato novo na seção 8 do design e muda o estado para CONCLUÍDO.
  - *Fica de fora:* a trilha do Mundo 2 (`World2/Ground`), que nenhuma sala aprovada
    usa; abrir a saída das arenas e queimar o selo (CH-05); a arte da porta (MU-08).

### MU-03 · Mundo 2 e Arena do Raijin

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** MU-01
- **Referências:** design, seções 3 ("Salas dos Mundos 2 e 3", "Arena do Raijin") e 7
  ("Cenários"); `arte-propria/World2`.
- **Branch:** `bloco-6-mundos-1-e-2`
- **Entrega:** as três salas, a sala do baú e a Arena do Raijin do Mundo 2.
- **Critérios de aceite:**
  - cada sala bate com a cena aprovada em `World2/Reference`;
  - a arena tem o meio livre, de 16×7 tiles, as lanternas só nos cantos e as marcas
    queimadas no chão, sem poças.
- **Fora do escopo:** o tom e a luz (MU-05); a chuva (MU-06).
- **Plano:** o formato e o montador do MU-02 (design, seção 8), sem código novo; se
  alguma sala pedir código, o card para e volta ao Enzo.
  - *Importação:* `Props` (pinheiro, hokora, taiko, rocha sagrada, torii, lanterna) e
    `RaijinArena` copiados de `arte-propria/World2` para `Art/World2`, com o
    "Enma/Arte própria/Importar", que já percorre essas pastas: PPU 16, Point, sem
    compressão, um prefab por arte em `Prefabs/Props/World2`. A lanterna do Mundo 2 é
    parada (um quadro só) e ganha a luz clara pelo nome, como a do Mundo 1.
  - *Mundo em asset:* `Settings/World2.asset`, "A Montanha", com `World2Room1`,
    `World2Room2`, `World2ChestRoom`, `World2Room3` e `RaijinArena`, nessa ordem. É o
    asset que dá à sala a arte do mundo (`Art/World2/Terrain`); sem ele, a sala monta
    com a do Mundo 1. O Mundo 2 não entra na cena (MU-07).
  - *Arena do Raijin:* a grade dos cantos da cena aprovada; a entrada é uma porta de 2
    tiles embaixo, no meio (linha 10, colunas 9 e 10), e não há `S`: o torii com o selo
    fecha a saída até o CH-05, como na Arena do Fujin. Na lista: o santuário, os dois
    cones, o torii e o selo `acima`, as quatro lanternas e as marcas queimadas com
    `chão`, na posição do centro.
  - *Salas sem cena aprovada:* compostas pelas seções 3 e 7, com a sala de teste
    (`test_room_board.png`) como guia de adereços e de terreno. Sala 1, a trilha entre
    penhascos; Sala 2, o planalto com a mesa de rocha e o taiko no meio; sala do baú,
    pequena e fechada; Sala 3, a encosta aberta. A Sala 3 sai por uma porta de 2 tiles
    em cima, que encaixa na entrada da arena.
  - *Prova:* a suíte inteira e o console sem erro antes de cada commit; a arena
    renderizada a 1:1, sem tom, ao lado de `raijin_arena_raw.png`, com a porcentagem de
    pixels iguais; as quatro salas compostas, com a captura aprovada pelo Enzo antes do
    commit de cada uma; o `WorldLayout` encaixando o Mundo 2 inteiro; "Enma/Montar
    salas" duas vezes, com o md5 igual na segunda; a barreira do NI-02 passando.
  - *Commits:* `card MU-03: plano`; `card MU-03: importação dos adereços do Mundo 2`;
    `card MU-03: Arena do Raijin` (com o `World2.asset` só com a arena);
    `card MU-03: Sala 1`; `card MU-03: Sala 2`; `card MU-03: sala do baú`;
    `card MU-03: Sala 3`; `card MU-03: salas no mundo` (o `World2.asset` com as cinco);
    `card MU-03: conclusão`, que muda o estado para CONCLUÍDO.
  - *Fica de fora:* os inimigos (MU-07); os baús e o que eles dão (SA-08); a trilha
    (`World2/Ground`); as poças e a chuva da sala de teste (MU-06); o tom (MU-05).

## Bloco 7 — Pausa, armas, equipáveis e save (Enzo)

### NI-06 · Pausa com os atributos e HUD com os equipáveis

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** NI-03
- **Referências:** design, seção 4 ("Stats das armas", "Atributos", "Equipáveis e
  amuletos", "HUD").
- **Branch:** `bloco-7-equipamento`
- **Entrega:** a pausa com os quatro atributos; o HUD com os dois espaços de equipável,
  de 32 px, ao lado do quadro da arma.
- **Critérios de aceite:**
  - os atributos da pausa acompanham o que o `Attributes` diz;
  - um ícone de 24 px fica centralizado no espaço de 32, sem esticar; o de 32 ocupa o
    espaço todo;
  - capturas em 1280×720 e 1920×1080 no relatório.
- **Fora do escopo:** pegar e trocar equipáveis (SA-04).
- **Plano:**
  - Pausa (`PauseStats.cs` e o `StatsPanel` da `Game.unity`): a parte do ninja vira duas colunas de
    três linhas, "Vida 5/5", "Força 0" e "Onigiris 2" à esquerda e "Ki 3/3", "Velocidade 0" e
    "Moedas 0" na coluna dos quadradinhos, para a pausa não passar da altura da tela; os máximos e a
    Força e a Velocidade vêm do `Attributes`. O ícone da arma desce para o lado das notas, porque a
    kusarigama tem 32 px e cobriria a segunda coluna. O painel passa a crescer só para a direita e
    para baixo (pivô no canto de cima à esquerda): crescendo para os dois lados, ele entrava no painel
    de controles.
  - HUD (`Hud.cs` e o `Hud` da `Game.unity`): dois espaços de 32 px, com a moldura do quadro da arma,
    logo depois dele e andando junto; `ShowEquipped(espaço, ícone)` põe o ícone no tamanho dele,
    centralizado em pixel inteiro, e null deixa o espaço vazio. Os dois entram na lista do que a
    comparação da arma no chão não cobre. Para a prova, o `Helmet` de 24 px do conjunto e o
    `oni_mask_icon` de 32 px da arte própria entram no projeto agora; os outros ícones, no SA-04.
  - Sem TDD: não há regra nova no `Game.Core`, só texto e posição de UI. A prova é o console sem erro
    e as capturas em 1280×720 e 1920×1080, da pausa e do HUD com um espaço de 24 e outro de 32,
    postos por `ShowEquipped` no Play, sem gravar nada na cena.
  - Commits: `card NI-06: plano`, `card NI-06: atributos na pausa`, `card NI-06: espaços de equipável
    no HUD` e `card NI-06: conclusão`.
  - Fora: pegar e trocar (SA-04) e o nível no ferreiro na pausa (SA-03).
- **Resultado:** a pausa mostra "Vida 5/5 · Ki 3/3 / Força 0 · Velocidade 0 / Onigiris 2 ·
  Moedas 0", lidos do `Attributes`; no Play, com a Máscara de Oni e um amuleto de vida postos
  pelo `EquipItem` e pelo `AddAmulet`, ela mostrou Vida 6/6, Força 2 e Velocidade -1. No HUD,
  o `Helmet` de 24 ficou em (4, 4) dentro do espaço de 32, sem esticar, e a `oni_mask_icon` em
  (0, 0), ocupando o espaço todo. Os espaços ficam no alto da tela, embaixo do título "Pausa",
  e por isso o HUD some enquanto o jogo está pausado (`PauseMenu.IsPaused`): a pausa já repete
  vida, Ki, moedas e arma, e os atributos mostram o efeito dos equipáveis. Descartamos um fundo
  escuro atrás da pausa, com o título sobre a máscara apagada, e mover o título, porque os
  corações e a arma ocupam a faixa de cima. Sem RED: não houve teste novo. Capturas em
  1280×720 e 1920×1080 da pausa e do HUD, com os espaços vazios e com os dois ícones; o Enzo
  aprovou o HUD e o esconder na pausa em 2026-12-06, e as da pausa foram refeitas depois disso.

### SA-07 · Ōdachi e kusarigama

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** —
- **Referências:** design, seções 4 ("Armas", tabela) e 5; `arte-propria/Items`.
- **Branch:** `bloco-7-equipamento`
- **Entrega:** as duas armas novas, com os combos, os efeitos e as notas.
- **Critérios de aceite:**
  - a ōdachi tem o arco largo e o empurrão forte, e o ninja quase para no golpe;
  - a corrente da kusarigama sai em linha reta até o alcance longo, e a foice fecha de
    perto;
  - a arma na mão gira para a direção do golpe, como as do conjunto.
- **Fora do escopo:** os baús onde elas aparecem (SA-08).
- **Plano:**
  - `WeaponStats.cs` e `PlayerController.cs`: o giro da lança vira o caso geral do último golpe
    próprio, com alcance, abertura, dano, empurrão e tamanho do desenho dele, sem o 1,5× e sem o
    passo à frente; a lança fica com abertura de 360°, e a foice da kusarigama, com 140°. Os
    campos mudam de nome com `FormerlySerializedAs`, para a `Lance.asset` continuar valendo sem
    ser regravada. A arma ganha o tamanho do desenho do golpe normal (a ōdachi corta "maior") e
    a marca de golpe normal em corrente.
  - `SlashArc.cs` e o `SlashArc` do ninja na `Game.unity`: a corrente é um traço de 1 px, de um
    `LineRenderer`, que sai do ninja em linha reta até o alcance e volta; a área é a faixa que a
    estocada da lança já usa.
  - Arte: a `BigSword` do conjunto (`Sprite` e `SpriteInHand`) em `Art/NinjaAdventure/Items/
    Weapons`, com as configurações da katana; a `kusarigama.png` e a `kusarigama_hand.png` em
    `Art/Items`, pelo importador. Sons do conjunto, escolhidos pelo nome: `Slash3` na ōdachi e
    `Launch` na kusarigama.
  - Assets `Odachi.asset` e `Kusarigama.asset` em `Settings/Weapons`, com os números da seção 5.
    Números decididos aqui: o desenho da ōdachi a 1,3 vez o da katana (1,8 ÷ 1,4), afastado
    0,4; o golpe final dela a 1,5×, com alcance 2,7 e empurrão 2,7×; a foice sem o 1,5×, com o
    `SlashCurved` no tamanho do conjunto (1,0), sem reduzir para não borrar o pixel, e afastado
    0,3, como o da katana; o empurrão da corrente e da foice a 1 vez o normal, que a seção 5 não
    dá; a kusarigama inteira a 0% da velocidade de andar.
  - Notas (aprovadas pelo Enzo em 2026-12-06, seção 4 do design): ōdachi 3/4/1/5 e kusarigama
    1/5/1/1, da corrente, pela mesma regra que tira o giro da lança.
  - Sem TDD: as notas saem do `WeaponRating`, que já tem teste, e o resto é golpe e desenho no
    `Game.Runtime`. A prova é no Play, com as duas armas no chão por objeto temporário numa
    sala, sem gravar nada na cena, e o console sem erro.
  - Commits: `card SA-07: plano`, `card SA-07: último golpe próprio e corrente`, `card SA-07:
    ōdachi e kusarigama` e `card SA-07: conclusão`.
  - Fora: os baús onde elas aparecem (SA-08).
- **Resultado:** notas medidas no Play pelo `WeaponStats.Scores`: ōdachi 3/4/1/5 e kusarigama
  1/5/1/1. Com as duas no chão por objeto temporário na Sala 1, o E trocou a katana pela ōdachi
  (a katana ficou no chão), e a comparação mostrou "Dano +2 Alc +2 Área +2 / Vel -2" na ōdachi e
  "Vel +2 Área +2 / Alc -3" na katana contra a kusarigama. Os golpes foram disparados pelo
  `SlashArc.Swing`, com o golpe montado como o `PlayerController` monta, porque o clique
  simulado no Input System não chegou à ação com o editor sem foco: a corrente saiu em linha
  reta até 3,2, a foice fechou em arco de 140° a 1,2, o arco da ōdachi saiu a 1,3×, e as armas
  na mão giraram para o golpe. O cabo da `kusarigama_hand` fica no canto de cima, e por isso o
  pivô da arma na mão passou a ser o meio dos pixels da linha de cima (1,5; 14), e não o meio
  da borda. O `FormerlySerializedAs` manteve o giro da lança (alcance 1,7, dano 1, empurrão 2)
  sem regravar a `Lance.asset`. Sem RED: não houve teste novo. Falta conferir jogando: o combo
  pelo botão, o ritmo e os sons, escolhidos pelo nome.

### SA-04 · Equipáveis e amuletos

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** NI-03, NI-06
- **Referências:** design, seções 4 ("Equipáveis e amuletos", "Como se ganha cada
  coisa") e 5; `arte-propria/Items`.
- **Branch:** `bloco-7-equipamento`
- **Entrega:** os quatro equipáveis e os dois amuletos, no chão e no HUD.
- **Critérios de aceite:**
  - com os dois espaços cheios, pegar um terceiro com o E deixa o antigo no chão;
  - um amuleto soma 1 para sempre e aparece nos corações ou nas cargas de Ki;
  - a Máscara de Oni usa o próprio ícone, e as outras, os do Ninja Adventure.
- **Fora do escopo:** onde cada item aparece (SA-08 e CH-05) e a loja (SA-05).
- **Plano:**
  - `Game.Core/EquipmentSlots.cs`, em TDD (`EquipmentSlotsTests.cs`): os dois espaços e a troca
    (seção 4 do design: sai o mais antigo, e o novo entra no lugar dele). A regra do máximo já
    está no Core e testada desde o NI-03: `HealthTests` (`SetMax_Raising_DoesNotFill`,
    `SetMax_Lowering_CutsWhatIsOver`, `AddToMax_FillsWhatItAdds`) e `KiMeterTests` (os casos
    do `SetMax`); o `PlayerController` só a chama, tirando o que saiu antes de pôr o novo.
  - Casos, e por quê; o esqueleto devolve null e não guarda nada:
    1. o primeiro item vai para o primeiro espaço: é o quadrinho em que o HUD o mostra (falha
       no RED);
    2. com espaço livre, nada fica no chão: devolve null (passa no RED, porque null é o valor
       neutro do esqueleto; é o caso que mostra que o RED discrimina);
    3. o segundo item vai para o segundo espaço, sem tirar o primeiro (falha no RED);
    4. com os dois cheios, o terceiro entra no lugar do mais antigo e o devolve, para ficar
       no chão (falha no RED);
    5. o quarto entra no lugar do que agora é o mais antigo, o do segundo espaço: a idade
       conta de quando o item entrou, e não da posição (falha no RED).
  - `Game.Runtime`: `ItemStats` (um asset por item, com o que soma, o ícone do HUD, o desenho
    no chão e a marca de amuleto), `ItemPickup` (o item no chão; o E põe o equipável e deixa o
    que saiu no lugar, ou soma o amuleto e some) e o prefab `ItemPickup`, no molde do
    `WeaponPickup`; o `Hud` mostra nos dois espaços o que o ninja tem.
  - Arte: `Boot`, `Ring` e `Amulet` de 24 px do conjunto ao lado do `Helmet`, em
    `Art/NinjaAdventure/Ui/Equipment`; ao lado deles, os recortes do chão (`HelmetGround`,
    `BootGround`, `RingGround`, `AmuletGround`), pelo contorno escuro (`131B1B`), sem o fundo e
    sem os brilhos, cortados até o desenho e na mesma escala; a `oni_mask.png` em `Art/Items`.
    Os dois amuletos usam o mesmo ícone, como diz a seção 4.
  - Assets em `Settings/Items`: `Bandana`, `Tabi`, `PrayerBeads`, `OniMask`, `LifeAmulet` e
    `KiAmulet`, com os números da seção 5.
  - Prova: os seis itens no chão por objeto temporário numa sala, sem gravar nada na cena;
    pegar um terceiro com os dois cheios, a vida e o Ki pela regra do máximo, e o amuleto nos
    corações e no Ki. Captura antes do commit de conclusão, para o Enzo aprovar os recortes.
  - Commits: `card SA-04: plano`, `card SA-04: dois espaços e a troca` (RED e GREEN no mesmo
    commit, com o RED registrado aqui), `card SA-04: itens no chão e no HUD` e `card SA-04:
    conclusão`.
  - Fora: onde cada item aparece (SA-08 e CH-05) e a loja (SA-05).
- **Resultado:** no RED do `EquipmentSlotsTests`, os casos 1, 3, 4 e 5 falharam com "esperado o
  item, veio null", e o caso 2 passou, como previsto; no GREEN, a suíte deu 195 de 195. Provado
  em 2026-12-06, no Play, com os seis itens no chão por objeto temporário na Sala 1, pegos pelo
  `Interact`: as Contas de Oração levaram o Ki a 3/4 sem encher; com Contas e Bandana nos
  espaços, a Tabi entrou no lugar das Contas, que ficaram no chão, e o Ki voltou a 3/3; o
  amuleto de vida levou a vida a 6/6 e o de Ki o Ki a 4/4, nos corações e nas cargas; a Máscara
  de Oni entrou no lugar da Bandana, a mais antiga, e deixou Força 2 e Velocidade 1. Os
  recortes do chão e os ícones do HUD foram aprovados pelo Enzo na captura. Falta conferir
  jogando: o E de verdade em cada item e a troca andando pela sala.

### SF-01 · O que o santuário salva

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** NI-03, SA-04
- **Referências:** design, seções 3 ("Salvar") e 8 ("Salvar").
- **Branch:** `bloco-7-equipamento`
- **Entrega:** a classe `SaveData` e a gravação em JSON no `persistentDataPath`.
- **Critérios de aceite:**
  - TDD: o que é salvo volta igual (cada campo da seção 3, "Salvar"); arquivo corrompido
    vira "sem save", sem exceção; valores fora da faixa são corrigidos ao carregar;
  - o nome carregado passa pelo mesmo filtro do campo do nome.
- **Aviso:** no WebGL, gravar em `persistentDataPath` pode exigir sincronizar com o
  IndexedDB do navegador; no teste de 2026-12-02 (EN-00), um JSON gravado ali não
  sobreviveu ao F5.
- **Fora do escopo:** o altar e o menu (SF-02).
- **Plano:**
  - `Game.Core/SaveData.cs`, em TDD (`SaveDataTests.cs`): uma classe C# comum com campos
    públicos (seção 8 do design), um por item da seção 3 ("Salvar"): `name`, `weapon`,
    `weaponLevel`, `coins`, `equipment`, `amulets`, `powers`, `attackPower` e `world`; arma,
    itens e poderes pelo nome do asset. A vida máxima não entra: vem dos amuletos pelo
    `Attributes` (seção 3 do design). O Core não enxerga o Unity, e por isso
    `SaveData.Load(json, parse, drawable, known)` recebe o leitor de JSON, a fonte e os nomes
    conhecidos por parâmetro, no molde do `PlayerName.Clean`; o jogo passa o `JsonUtility`.
    Descartado escrever o JSON à mão no Core: código a mais só para fugir do `JsonUtility`.
  - Correções ao carregar: nível no ferreiro de 0 a 2 (seção 5), moedas negativas viram 0,
    mundo de 1 a 3, arma desconhecida vira katana, item ou poder desconhecido ou repetido sai,
    no máximo 2 equipáveis, poder de ataque não aprendido volta ao shuriken, e o nome passa
    pelo `PlayerName.Clean`.
  - Casos, e por quê; o esqueleto devolve null:
    1. o que é salvo volta igual, campo a campo: é o que o santuário promete (falha no RED);
    2. texto quebrado ou vazio vira "sem save", sem exceção: um save estragado não pode
       travar o menu (passa no RED, porque null é o valor neutro do esqueleto; é o caso que
       mostra que o RED discrimina);
    3. nível no ferreiro fora de 0 a 2 volta à ponta mais perto (falha no RED);
    4. moedas negativas viram 0 (falha no RED);
    5. mundo fora de 1 a 3 volta à ponta mais perto (falha no RED);
    6. arma desconhecida vira katana: sem isso o ninja renasceria sem arma (falha no RED);
    7. equipável e amuleto desconhecidos ou repetidos saem, e sobram no máximo 2 equipáveis
       (falha no RED);
    8. poder desconhecido sai, e o poder de ataque não aprendido volta ao shuriken (falha no
       RED);
    9. o nome passa pelo mesmo filtro do campo do nome (falha no RED).
  - `Game.Runtime/SaveFile.cs`: grava e lê o JSON em `persistentDataPath`. No WebGL, depois
    de gravar, chama `Plugins/WebGL/SaveSync.jslib`, com `FS.syncfs(false, …)`, só sob
    `#if UNITY_WEBGL && !UNITY_EDITOR`, para o arquivo chegar ao IndexedDB do navegador
    (o Aviso acima). A prova no editor é gravar e ler um save num Play, com o console sem
    erro; a do navegador é do EN-00.
  - Commits: `card SF-01: plano`, `card SF-01: SaveData` (RED e GREEN no mesmo commit, com o
    RED registrado aqui), `card SF-01: gravação no arquivo` e `card SF-01: conclusão`.
  - Fora: o altar e o "Continuar" (SF-02), aplicar o save no ninja, e o teste no navegador
    (EN-00).
- **Resultado:** no RED do `SaveDataTests`, os casos 1 e 3 a 9 falharam com "um save válido
  deveria carregar", e o caso 2 passou, como previsto; no GREEN, a suíte deu 204 de 204.
  Provado em 2026-12-06, no Play: o `SaveFile` gravou um save com a kusarigama no nível 2, 23
  moedas, Tabi e Máscara de Oni, o amuleto de vida, o Fūton e o Mundo 3, e o leu de volta
  igual, com o catálogo montado dos assets de `Settings/Weapons` e `Settings/Items`; o mesmo
  arquivo cortado no meio foi lido como "sem save", sem exceção e com o console sem erro. O
  `SaveSync.jslib` ficou marcado só para o WebGL. Não conferido: a compilação do trecho sob
  `UNITY_WEBGL`, que só entra num build para o navegador, e o save sobrevivendo ao F5 (EN-00).

## Bloco 8 — Mundo 3, santuário e Oni (Enzo)

### MU-04 · Mundo 3 e Arena do Sanzu

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** MU-01
- **Referências:** design, seções 3 ("Salas dos Mundos 2 e 3", "Arena do Sanzu") e 7
  ("Cenários"); `arte-propria/World3`.
- **Branch:** `bloco-8-mundo-3-e-santuario`
- **Entrega:** as três salas, a sala do baú e a Arena do Sanzu do Mundo 3.
- **Critérios de aceite:**
  - cada sala bate com a cena aprovada em `World3/Reference`;
  - na arena, o rio fica na camada `Wall`, e o Oni fica atordoado quando bate nele
    correndo.
- **Fora do escopo:** o tom e a luz (MU-05); a margem do final (SF-03).
- **Plano:** o formato e o montador do MU-02 (design, seção 8), com uma palavra nova na
  lista para as passagens sobre a água.
  - *a) Passagem sobre a água:* a palavra opcional `passagem` na lista (por exemplo
    `World3/Props/bridge 240 142 passagem`). O adereço com ela não tem colisor e é
    desenhado acima da água e da parede (ordem −4, entre a água, −6, e quem anda, 0), por
    baixo de todo adereço de pé e dos personagens. Cada tile de água que a tela da arte
    cobre (a mesma conta do `RoomLayout.TilesUnder`, que já não conta a divisa) sai do
    tilemap `Water`, que tem colisor na layer `Wall`, e vai para um tilemap novo,
    `Crossing`, com a mesma peça e a mesma ordem, sem colisor: o desenho não muda, e o
    ninja e os inimigos andam por cima. O caminho dos inimigos libera esses tiles lendo o
    `Crossing` da sala montada, como o `RoomController.PropTiles` já lê os colisores dos
    adereços: o texto continua sem cópia da largura da arte. Medido nas telas: a ponte,
    de 32×64, cobre as colunas 14 e 15 das linhas 5 a 8; as pedras, de 32×48, as colunas
    4 e 5 das linhas 5 a 7; ao lado delas, a água continua sólida. Descartei marcar a
    passagem com um caractere na grade dos cantos: a água em volta teria de virar chão,
    e a margem desenhada apareceria debaixo da ponte.
  - *Importação:* `Props` e `Animated` copiados de `arte-propria/World3` para
    `Art/World3`, com o "Enma/Arte própria/Importar", que já percorre essas pastas.
    `Terrain` e `Water` já estão no projeto desde o MU-01 e conferem com a origem (os PNGs
    pelo `MANIFESTO.csv`, os `meta.json` iguais fora o fim de linha). Tempos por quadro, a
    decidir, porque a LEIA.txt não os dá: a lanterna de chama azul a 100 ms, como a
    lanterna do Mundo 1, porque é a mesma chama; os cata-ventos a 100 ms, 0,8 s por volta,
    girando no vento, mais rápido que o pano; a fumarola a 125 ms, o vapor devagar, como
    o vento no salgueiro e na bandeira. A luz da lanterna azul fica para o MU-05.
  - *Mundo em asset:* `Settings/World3.asset`, "A Margem do Sanzu", com `World3Room1`,
    `World3Room2`, `World3ChestRoom`, `World3Room3` e `SanzuArena`, nessa ordem. O
    Mundo 3 não entra na cena (MU-07).
  - *Salas aprovadas:* a Sala 2 e a Arena do Sanzu pela grade e pelos adereços do pedido,
    renderizadas a 1:1, sem tom, ao lado de `room2_raw.png` e `sanzu_arena_raw.png`, com a
    porcentagem de pixels iguais. A Sala 2 entra por baixo e sai por cima, as duas portas
    com 2 tiles (colunas 9 e 10); a arena entra por baixo, também com 2 tiles, e não tem
    saída. O Oni não entra no prefab da arena: o começo dele, em (160, 84), fica no
    Resultado, para o MU-07.
  - *Salas compostas* (seções 3 e 7), cada uma com a captura aprovada antes do commit:
    Sala 1, o leito de pedras com as pilhas, entrando pela esquerda e saindo por cima; a
    sala do baú, pequena e fechada, de baixo para a direita; Sala 3, os Jizō, da esquerda
    para cima, encaixando na entrada da arena.
  - *Oni no Sanzu* (critério do card e do CH-04): com objetos temporários, que saem antes
    do commit, a investida bate no rio e o Oni fica atordoado.
  - *Arquivos:* `Core/RoomLayout.cs` (a palavra `passagem`), com teste em
    `RoomLayoutTests.cs`; `Editor/RoomBuilder.cs` (a ordem, o colisor e o tilemap
    `Crossing`); `Runtime/RoomController.cs` (o caminho pelo `Crossing`); as cinco salas
    (`.txt` e prefab); `Settings/World3.asset`.
  - *Prova:* o RED discriminante e o GREEN da palavra nova (só o teste dela falha no
    RED); a suíte inteira e o console sem erro antes de cada commit; o ninja atravessando
    a ponte e as pedras, e o caminho de um inimigo passando por elas, com objetos
    criados só durante o Play; "Enma/Montar salas" duas vezes, com o md5 igual na
    segunda; o `WorldLayout` encaixando o Mundo 3 inteiro; a barreira do NI-02 passando.
  - *Commits:* `card MU-04: plano`; `card MU-04: passagem sobre a água`;
    `card MU-04: importação dos adereços do Mundo 3`; `card MU-04: Arena do Sanzu` (com o
    `World3.asset` só com a arena); `card MU-04: Sala 2`; `card MU-04: Sala 1`;
    `card MU-04: sala do baú`; `card MU-04: Sala 3`; `card MU-04: salas no mundo`;
    `card MU-04: conclusão`, que escreve a palavra `passagem` na seção 8 do design e muda
    o estado para CONCLUÍDO.
  - *Fica de fora:* os inimigos e os baús (MU-07 e SA-08); o tom, a luz e a névoa (MU-05
    e MU-06); as chamas espirituais sobre o rio da arena (MU-06).
- **Resultado:** provado em 2026-12-04, no editor, com objetos criados só durante o Play.
  A Sala 2 e a arena, renderizadas a 1:1 e sem tom, têm 86% e 79% dos pixels iguais aos de
  `room2_raw.png` e `sanzu_arena_raw.png`. O resto são os personagens e o aviso do Oni,
  as manchas do chão (MU-06), a peça da porta (MU-08) e uma faixa de até 8 px na margem
  da água, mais escura na cena aprovada (de 5 a 14 pontos por canal): o tile da margem
  renderizado é igual pixel a pixel ao `Water/t03.png` da arte própria, e a sombra só
  existe na cena aprovada. A Sala 1, a sala do baú e a Sala 3 foram aprovadas pela
  captura; a Sala 1 foi recomposta antes, com as pilhas e os cata-ventos em três grupos
  encostados nas paredes e nenhum colisor de adereço entre y = 64 e y = 140, onde ficam
  o caminho da porta à saída e o meio do chão. Os commits mudaram em dois pontos: as
  salas entram no `World3.asset` junto com o commit de cada uma, porque o montador
  escolhe a arte do terreno pelo mundo que lista a sala, e por isso o commit
  `card MU-04: salas no mundo` deixou de existir; e a sala do baú e a Sala 3 entraram
  num commit só (`card MU-04: sala do baú e Sala 3`), porque cada commit deixa o Mundo 3
  encaixando no `WorldLayout`, e a sala do baú sozinha não encaixa (ela sai pela direita,
  e a arena entra por baixo). O Mundo 3 inteiro encaixa, com as salas em (0, 0),
  (0, 11), (0, 22), (20, 22) e (20, 33). Na arena, a água fica na layer `Wall`, e a
  investida contra o rio de cima, o da esquerda e o da direita atordoou o Oni cerca de
  1,1 s depois de começar a correr, antes do fim dela (1,5 s); a que começa encostada no
  rio atordoa no primeiro quadro. Na Sala 2, a caixa do pé do ninja não toca nada da
  layer `Wall` da margem de baixo à de cima, pela ponte e pelas pedras, e na água ao lado
  bate no rio; o caminho dos inimigos atravessa pelas colunas da ponte e das pedras. O
  "Enma/Montar salas" duas vezes deu o md5 igual nos 18 prefabs; a suíte inteira, com a
  barreira do NI-02, passou (163 testes), e o console ficou sem erro. Para o MU-07: o Oni
  começa no centro da arena, em (160, 84).

### SA-01 · O pátio do santuário

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** MU-01
- **Referências:** design, seções 3 ("Sala segura") e 7 ("Sala segura: arte própria", "O
  pátio do santuário"); `arte-propria/SafeRoom`.
- **Branch:** `bloco-8-mundo-3-e-santuario`
- **Entrega:** o pátio montado do texto, com os adereços, os NPCs parados nas estações,
  a luz quente e a música da sala segura (`Audio/Music/9 - Quiet.ogg`).
- **Critérios de aceite:**
  - o pátio bate com a montagem aprovada em `SafeRoom/Reference`;
  - o meio fica vazio para andar; a entrada fica à esquerda e a saída à direita, pelos
    torii (design, seção 3, "Salas conectadas").
- **Fora do escopo:** falar com os NPCs (SA-02) e o altar salvar (SF-02).
- **Plano:** o formato e o montador do MU-02 (design, seção 8), com o caminho de pedra
  como um valor novo da grade dos cantos.
  - *Caminho no formato:* o `:` na grade dos cantos é chão com caminho: não bloqueia, e a
    porta pode ficar em cima dele. O `Courtyard` tem as 25 peças do penhasco, com os
    mesmos padrões do `World3/Terrain`; o `Path` tem 16 peças opacas, com o cascalho
    desenhado no `lower` (medido: nenhum pixel transparente). Por isso o caminho é
    escolhido como a água: o tile que toca um `:` e tem os quatro cantos de chão sai do
    `Path`, no tilemap do chão, sem colisor; o que toca `:` e penhasco fica com a peça do
    penhasco. Na grade aprovada, são os tiles da linha 2, colunas 8 a 11, debaixo do
    altar. Descartei recusar a sala, como a água faz: a grade aprovada teria de mudar.
  - *Arte de sala fora de mundo:* as linhas `penhasco <pasta>` e `caminho <pasta>` na
    lista (`penhasco SafeRoom/Courtyard`, `caminho SafeRoom/Path`). O montador escolhe a
    arte pelo mundo que lista a sala, e o santuário não é de mundo nenhum. A grade com `:`
    e sem `caminho` é recusada. Descartei pôr o santuário num `WorldDefinition`, que o
    `GameFlow` percorreria como mundo, e renomear as pastas na cópia (`Courtyard` para
    `Terrain`), que separaria o caminho da arte do da origem.
  - *TDD no `RoomLayout`:* o esqueleto lê o `:` como chão, com o `PathTile` falso e as
    duas linhas nulas. No RED falham só o tile com caminho e quatro cantos de chão, a
    leitura das duas linhas e a recusa da grade com `:` sem `caminho`; passam o tile que
    toca caminho e penhasco, o tile sem caminho, a porta em cima do caminho e os 163
    testes de hoje.
  - *A sala:* o `SafeRoom.txt` da demo vira o pátio, com o mesmo prefab e o mesmo GUID
    (nenhuma cena nem asset o referencia, conferido em 2026-12-04). A entrada e a saída
    têm 3 tiles, nas linhas 4 a 6, à esquerda e à direita, pelos torii. O pé do torii tem
    um trecho só, de +4 a +17 px do centro da tela: em x = 2, o colisor fica em py
    110–118, e a passagem pela porta continua livre de py 80 a 108. O ringue e o degrau
    vão com `chão` (sem colisor, debaixo dos personagens, e por isso o mestre fica por
    cima do degrau), com o y no centro da tela: (244, 142) e (118, 149), conferidos na
    referência.
  - *Importação:* `Courtyard`, `Path`, `Props` e `Npcs` copiados de
    `arte-propria/SafeRoom` para `Art/SafeRoom`. O "Enma/Arte própria/Importar" passa a
    percorrer o `SafeRoom`: os tilesets com o pivô no centro; os adereços como os dos
    mundos; os NPCs com um prefab por personagem, o colisor do pé e o idle em laço (o
    boneco com o `hit_00` parado, sem clipe). A luz do adereço passa a ser escolhida pela
    arte, e não só pelo nome: a `SafeRoom/Props/lantern` tem a chama quente, e o nome só
    daria a clara dos mundos. A forja e o altar ganham o brilho pela mesma tabela.
  - *Luz e música:* o `SafeRoom.prefab` ganha uma luz quente do tamanho da sala, que o
    montador não toca, e a música `9 - Quiet.ogg`. A luz 2D só soma claridade: ela não
    escurece como o painel "ao entardecer", e fica o mais perto que a medida der.
    Descartei trocar a luz global ao entrar, que é fluxo (MU-07), e a luz global é a das
    cenas também.
  - *Números a decidir:* o idle dos NPCs a 150 ms por quadro, mais calmo que o dos chefes
    (100 a 130 ms); o sapo, de 2 quadros, a 400 ms; a cor e a intensidade das luzes,
    medidas contra o painel "ao entardecer".
  - *Arquivos:* `Core/RoomLayout.cs`, com teste em `RoomLayoutTests.cs`;
    `Editor/RoomBuilder.cs`; `Editor/OwnArtImporter.cs`; `Art/SafeRoom` e
    `Prefabs/Props/SafeRoom`; `SafeRoom.txt` e `SafeRoom.prefab`.
  - *Prova:* o RED discriminante e o GREEN; a captura a 1:1, sem tom, ao lado da metade
    crua de `courtyard_board.png`, com a porcentagem de pixels iguais; "Enma/Montar salas"
    duas vezes, com o md5 igual; a barreira do NI-02; com objetos criados só durante o
    Play, o ninja entrando pela esquerda e saindo pela direita, e os NPCs animando; a
    suíte inteira e o console sem erro antes de cada commit.
  - *Commits:* `card SA-01: plano`; `card SA-01: caminho no formato da sala`;
    `card SA-01: montagem do caminho`; `card SA-01: importação do santuário`;
    `card SA-01: pátio`; `card SA-01: conclusão`.
  - *Fica de fora:* falar com os NPCs (SA-02); o altar salvar (SF-02); o fade e o nome
    na tela (MU-07); os vaga-lumes e as linhas de ancinho (MU-06).
- **Resultado:** provado em 2026-12-04, no editor, com objetos e valores mudados só durante
  o Play. O `RoomLayout` teve o RED discriminante (169 testes; falharam só o tile com
  caminho, com falso, a leitura das duas linhas, com nulo, e a recusa da grade com `:` sem
  `caminho`, sem exceção) e o GREEN, com a suíte inteira. Mudaram duas coisas do Plano:
  as portas têm 2 tiles (linhas 5 e 6, py 80–112), e não 3, porque o canto logo abaixo do
  planalto da linha 3 vira parede e o montador recusou a porta na linha 4; e o acesso
  `Path(x, y)` do `RoomLayout`, que o montador pede para escolher a peça, entrou no commit
  da montagem, e não no do formato. A importação gravou 78 imagens, 4 clipes, 4
  controladores e 14 prefabs, e a segunda rodada não gravou nada; os 78 PNGs batem com o
  `MANIFESTO.csv`. O pátio a 1:1, sem as luzes, tem 93,6% dos pixels iguais à metade crua
  de `courtyard_board.png`; o ringue e o degrau caem no lugar (o melhor deslocamento é 0).
  O resto é o ninja, as linhas de ancinho (MU-06) e os 6 px de baixo do ringue (py
  160–166), que ficam debaixo do tile de rocha da linha 10: a marca no chão (ordem −9) é
  desenhada abaixo da parede (−5), e na cena aprovada o ringue fica por cima (SA-09). Os tiles do
  pé do altar que tocam o penhasco ficam escondidos pelo altar, como no plano. A luz
  quente, medida no Play contra o painel "ao entardecer", com a luz global da cena
  ((0,75; 0,78; 1) × 0,45): uma luz do tamanho da sala, cor (1; 0,56; 0) e intensidade
  0,14, e a chama da lanterna da demo na lanterna (1,69 un acima do pé), na forja
  (−0,66; 1,35) e nas velas do altar (0; 1,49). No cascalho, o jogo fica em (0,68; 0,60;
  0,54) contra (0,69; 0,60; 0,50) da referência; o azul fica acima, porque a luz global
  da cena já passa do da referência e a luz 2D não tira cor; a diferença média no quadro
  é de 11 em 255. Na cena de pré-visualização do editor, as luzes locais não aparecem, e
  por isso a medida é a do Play. No Play, os NPCs trocam de quadro, a porta da saída some
  ao começar (a sala não tem inimigo), a de trás fica fechada na chegada, e o ninja posto
  no gatilho da direita dispara a saída, e fora dele não; do ponto de chegada à saída, a
  caixa do pé do ninja passa livre na linha py 108. A música é o `9 - Quiet.ogg`. O
  "Enma/Montar salas" duas vezes deu o md5 igual nos 18 prefabs; a suíte inteira, com a
  barreira do NI-02, passou, e o console ficou sem erro.

### CH-04 · Oni: arte nova e leque de fogo

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** CH-01
- **Referências:** design, seções 5 e 6 ("Oni", "Segunda fase").
- **Branch:** `bloco-8-mundo-3-e-santuario`
- **Entrega:** o Oni com a arte nova e o leque de fogo da segunda fase.
- **Critérios de aceite:**
  - a área que recebe golpes é o corpo dele; o lado esquerdo é o espelho;
  - cada golpe recomeça a animação do primeiro quadro;
  - o leque marca as 5 linhas antes e usa o `Projectile`; dá para ficar entre as
    linhas ou atravessar com o dash;
  - a investida que começa encostada numa parede, na água ou na nuvem também atordoa.
- **Fora do escopo:** as seis moedas (CH-05) e o final (SF-03).
- **Plano:**
  - *Arte nova:* o `Oni.prefab` passa ao `Art/Bosses/Oni/Oni.controller` do CH-01. Os
    estados da demo viram os novos: o corte toca `sweep`, segurado no `sweep_00` durante o
    aviso; a pancada e a investida tocam `club_raise`; o atordoado toca `hurt`. A arte
    golpeia para a direita (medido: o `sweep` anda de x 8–71 para 21–85 na tela de 96 px),
    e a esquerda é o `flipX`, com o corpo que leva golpe espelhado junto (os pontos do
    polígono com o x trocado de sinal), para a área seguir o desenho. O polígono do corpo
    sai do `idle_00`, sem a clava erguida. A morte toca `death` (9 quadros a 100 ms) e só
    então a fumaça e o sumiço; hoje ela toca o parado, porque a arte da demo não tinha
    morte. Todo golpe continua recomeçando do quadro 0 pelo `Restart`.
  - *Leque de fogo (Game.Core, TDD):* `FanLines.Directions(aimX, aimY, count, spacing)`
    devolve as direções das linhas, de um lado ao outro, com a do meio na mira; mira zero
    vira "para baixo", como o `Facing` começa. O Fujin (CH-02) usa a mesma conta com 3
    linhas. No `OniBrain`, na segunda fase e longe do ninja, o leque sai no lugar da
    investida quando a recarga dele acabou: é o golpe de longe. Ele trava a mira, pisca
    como o corte por 0,6 s (sem a redução da segunda fase: ele só existe nela, e os 0,6 s
    da seção 6 já são o tempo dela) e marca as 5 linhas com contorno no `GroundMark`, cada
    uma da largura do tiro e até a parede; depois toca `sweep` e dispara 5 bolas de fogo
    (`FX/Projectile/Fireball`) pelo `Projectile`, com o pool, do mesmo ponto de onde as
    linhas saem. O `GroundMark` ganha o contorno de vários polígonos de uma vez.
  - *Números no `OniStats`:* 5 linhas a 30° uma da outra (a área do ninja que leva golpe
    tem 1,5 de altura, e com 30° o vão entre as bordas de duas linhas passa disso a cerca
    de 4 unidades, a distância mínima do leque; perto dele, o vão fecha e a saída é o
    dash); velocidade de 6 unidades/s (mais lenta que o shuriken, de 10, para dar para ler e
    sair); dano 1 (seção 6: cada golpe tira 1); raio do tiro de 0,3, que é meia largura
    da linha marcada; recarga de 4 s, como a pancada; parado 0,8 s depois do disparo,
    como os outros golpes.
  - *Investida encostada:* hoje o choque só conta no primeiro contato
    (`OnCollisionEnter2D`), e a investida que começa encostada desliza. O contato que
    continua (`OnCollisionStay2D`) também atordoa, se a parede está à frente da corrida
    (normal do contato contra a direção travada): sem essa conferência, a parede às
    costas o atordoaria assim que ele saísse dela.
  - *Prova:* o RED discriminante e o GREEN do `FanLines`; no editor, o Oni na arena do
    Mundo 1, com objetos criados só durante o Play: parado, corte segurado no
    `sweep_00` dos dois lados, investida, pancada, leque com as 5 linhas e o tiro passando
    entre elas, a investida começando encostada na nuvem, e a morte; o `git diff` depois
    de cada Play; a suíte inteira e o console sem erro antes de cada commit. O teste na
    Arena do Sanzu fica no MU-04, depois de ela existir.
  - *Commits:* `card CH-04: plano`; `card CH-04: direções do leque`;
    `card CH-04: arte nova no Oni`; `card CH-04: leque de fogo`;
    `card CH-04: investida encostada`; `card CH-04: conclusão`.
  - *Fica de fora:* as moedas (CH-05), o final (SF-03), a vida e os outros números do
    Oni, e a conferência dele no Sanzu (MU-04).
- **Resultado:** provado em 2026-12-03, no editor, na arena do Mundo 1, com objetos e
  valores mudados só durante o Play. O `FanLines` teve o RED discriminante (passaram a
  quantidade, a linha do meio e o comprimento 1; falharam o espaçamento e o sentido, com
  0°, e a mira zero, com NaN) e o GREEN, com a suíte inteira, 162 testes. O Oni toca o
  corte segurado no `sweep_00` para os dois lados, com a clava atrás e o arco do lado do
  golpe; a investida com a faixa e as setas; o `hurt` no atordoado ao bater no pilar; a
  pancada; e a morte até o `death_08`, depois a fumaça e o sumiço. Na segunda fase,
  longe dele, o leque marca as 5 linhas até a parede (a que encontra um pilar para nele)
  e dispara as 5 bolas de fogo pelo `Projectile`. O ângulo do plano, 20°, caiu na
  medida: com o ninja a 10° da mira e a 5 unidades, ele levou o golpe, porque o corpo
  dele tem 1,5 de altura e o vão tinha 1,1; com 30°, a 15° da mira e a 5 unidades, a
  vida não mudou. O dash atravessa o tiro pela regra que já existe, que ignora o dano
  durante o dash (`PlayerController.TakeDamage`, conferido no código, sem jogar). A
  investida que começa encostada no pilar atordoa em 0,01 s, sem andar; com o pilar às
  costas, ela corre 5,6 unidades e acaba pela duração máxima, sem atordoar. O console
  ficou sem erro, e o `git diff` depois de cada Play só mostrou o ruído conhecido da
  `Game.unity`. Fica para o MU-04: o Oni na Arena do Sanzu e o choque no rio.

### NI-07 · Uma arma só no ataque para a esquerda

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** NI-04
- **Referências:** design, seções 4 (a arma na mão) e 7 (item 1); achado do NI-04.
- **Branch:** `bloco-8-mundo-3-e-santuario`
- **Entrega:** o ninja atacando para a esquerda com uma arma só na mão: hoje a pose
  `attack_left` tem uma katana desenhada, e a arma do jogo aparece por cima dela, até
  com a lança e o sai.
- **Critérios de aceite:**
  - nas quatro direções e com as três armas, uma arma só aparece no golpe;
  - se a arte mudar, a importação segue as regras deste plano, e a barreira do NI-02
    passa.
- **Fora do escopo:** mudar os golpes ou os números das armas.
- **Plano:**
  - **Arte:** a pose nova é `arte-propria/Ninja/attack_left.png`, o espelho exato da
    `attack_right`, sem a katana. A arma do jogo continua sendo a única, pelo
    `weaponInHand` do `PlayerController`, que não muda. A escolha foi feita em
    2026-12-03: descartamos apagar a katana e pôr um punho perto do rosto, que lia
    como guarda, e não como golpe.
  - **Prova automática:** um teste de EditMode diz que a `attack_left` do projeto é o
    espelho, pixel a pixel, da `attack_right`. No RED, com a pose antiga, só ele falha,
    porque a katana não existe no espelho. No GREEN, depois da cópia, ele passa. É ele
    que impede a katana de voltar numa importação futura.
  - **Importação:** copiar só `Ninja/attack_left.png` para `Art/Ninja` e rodar "Enma/Arte
    própria/Importar" (PPU 16, Point, sem compressão). O hash bate com o
    `MANIFESTO.csv`, e a barreira do NI-02 (`ArtMetadataTests`) passa.
  - **Prova no jogo:** em Play, golpear nas quatro direções com a katana, a lança e o
    sai, e capturar cada golpe: uma arma só aparece em cada um.
  - **Arquivos:** `Art/Ninja/attack_left.png` e um teste novo em `Tests/EditMode`.
  - **Commits:** `card NI-07: plano`, `card NI-07: pose sem katana` (a arte e o teste)
    e `card NI-07: conclusão`.
  - **Fora:** as outras poses do ninja e o desenho das armas na mão.
- **Resultado:** o `NinjaPoseTests` falhou no RED com 327 pixels fora do espelho, e
  só ele; depois da cópia, a suíte passou inteira (170). O hash da pose bate com o
  `MANIFESTO.csv`. A importação não gravou nada, porque o `.meta` já seguia as regras
  (PPU 16, Point, sem compressão, conferido no importador da textura), e a textura
  manteve o GUID, de modo que os clipes não mudaram. Em Play, os 12 golpes (quatro
  direções, três armas), compostos pelo `ShowWeaponInHand` e pelo Animator do jogo,
  mostram uma lâmina só. As poses para cima e para baixo têm uma empunhadura curta,
  sem lâmina (no quadril e sobre o ombro), que já existia antes e fica como está. O
  `git diff` depois do Play só mostrou o ruído conhecido da `Game.unity`.

### MU-08 · Arte própria da porta trancada

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** MU-02
- **Referências:** design, seções 3 ("Salas de combate") e 7 ("Cenários"); achado do
  MU-02.
- **Branch:** `bloco-8-mundo-3-e-santuario`
- **Entrega:** a porta trancada das salas de combate com arte própria, na densidade do
  terreno de cada mundo: hoje ela é a peça de parede do Ninja Adventure
  (`TilesetWallSimple`), que traz o visual de caixa de volta ao lado do terreno gerado.
  A `arte-propria` não tem a porta: de onde vem a arte é a primeira decisão do card.
- **Critérios de aceite:**
  - a porta cobre a abertura inteira, de 1 a 3 tiles, nos três mundos, e some quando o
    último inimigo morre, como hoje;
  - a importação segue as regras deste plano, e a barreira do NI-02 passa.
- **Fora do escopo:** o selo das arenas, o torii com a shimenawa (MU-02, MU-03 e CH-05).
- **Plano:**
  - **Arte:** a corda do selo com shide, `arte-propria/Shared/locked_door_h.png` nas
    portas de cima e de baixo e `locked_door_v.png` nas dos lados, espelhada na borda
    direita (design, seção 3, "Salas de combate", e o `LEIA.txt` do Shared). A
    `BackDoor` também vira a corda.
  - **Desenho:** um SpriteRenderer só, em modo Tiled, no objeto da porta, no lugar dos
    filhos de um tile. O sprite tem borda de 8 px no eixo comprido, e o meio de 16 px
    se repete. O tamanho é o comprimento da porta mais 1 tile no eixo dela, por 1 tile
    no outro, centrado na fileira: a abertura que se vê é mais larga que os tiles, e o
    desenho passa meio tile para cada lado, por cima da beirada. Descartamos uma
    ponta, N meios e outra ponta em objetos separados, que faziam com três objetos o
    que o modo Tiled faz com um. A ordem de desenho é −4: acima das paredes (−5), para
    a corda passar por cima da beirada, e abaixo dos personagens. O `RoomBuilder`
    passa a trocar o desenho também numa porta que já existe, o que hoje não acontece.
  - **Igual a hoje:** o colisor do tamanho da abertura e a porta que some quando o
    último inimigo morre.
  - **TDD:** `LockedDoorShape.For(Door)` em `Game.Core` devolve o tamanho, se é
    vertical, se espelha e o centro. Os casos são a porta de cima de 2 tiles, a de
    baixo de 1, a da esquerda de 3, a da direita espelhada e o centro no meio da
    fileira. O esqueleto devolve (1, 1), horizontal, sem espelho e centro zero.
  - **Importação:** só `Shared/locked_door_h.png` e `locked_door_v.png`, por "Enma/Arte
    própria/Importar", com pivô no centro, FullRect, PPU 16, Point e sem compressão. Os
    hashes batem com o `MANIFESTO.csv`, e a barreira do NI-02 passa.
  - **Prova:** montar as salas, capturar uma porta horizontal e uma vertical em cada
    mundo e, em Play, conferir que a porta some com o último inimigo. Se o `flipX`
    não espelhar no modo Tiled, a escala −1 em x faz o espelho.
  - **Commits:** `card MU-08: plano`, `card MU-08: forma da porta`, `card MU-08:
    importação da porta`, `card MU-08: porta nas salas` e `card MU-08: conclusão`.
  - **Fora:** as manchas do chão do Shared (MU-06).
- **Resultado:** no RED, os 6 casos do `LockedDoorShapeTests` falharam pelo valor
  neutro do esqueleto, e só eles; no GREEN, a suíte passou inteira (176). As duas
  imagens batem com o `MANIFESTO.csv` e entraram com borda de 8 px no eixo comprido
  (8, 0, 8, 0 na `_h`; 0, 8, 0, 8 na `_v`), pivô no centro, FullRect, PPU 16, Point e
  sem compressão; a segunda importação gravou 0. A montagem trocou a porta e a
  `BackDoor` dos 16 prefabs de sala que têm porta, e a segunda montagem deixou os 18
  prefabs com o mesmo md5. Em cada porta, a corda tem o comprimento mais 1 tile, o
  colisor tem só os tiles da porta, e a borda direita é a única espelhada. O `flipX`
  espelha no modo Tiled: na captura a 4×, o papel fica do lado de dentro nas duas
  bordas. Na Sala 2 do Mundo 3, a corda de cima vai de x = 136 a 184 e cobre a
  abertura de 137 a 182. Em Play, no Room1, a corda ficou com o primeiro monge morto e
  sumiu com o segundo. O `git diff` depois do Play só mostrou o ruído conhecido da
  `Game.unity`. O santuário também tem a corda na `BackDoor`, ao pé do torii da
  chegada.

## Bloco 9 — Fujin e Raijin (Enzo)

### CH-02 · Fujin

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** CH-01, MU-02
- **Referências:** design, seções 3 ("Arena do Fujin") e 6 ("Fujin").
- **Branch:** `bloco-9-fujin-e-raijin`
- **Entrega:** o `FujinBrain`, com a rajada, os redemoinhos e as lâminas de vento.
- **Critérios de aceite:**
  - cada golpe tem o aviso, a esquiva e a janela da tabela da seção 6;
  - atrás de um pilar, a rajada não empurra o ninja;
  - a rajada volta ao parado pelos quadros 02, 01 e 00.
- **Fora do escopo:** a recompensa e a saída (CH-05).
- **Plano:**
  - *Vento, e não o `Shove` (decidido com o Enzo em 2026-12-06):* o `Shove` empurra 3
    unidades em 0,25 s e passa na frente do andar e do dash; repetido por 1,5 s, levaria o
    ninja por ~18 unidades, sem sair pelo lado nem atravessar com o dash, as duas esquivas
    da seção 6. O `PlayerController` ganha `Wind(velocidade)`, que soma ao andar, ao dash e
    ao parado daquele passo da física; a parede e o pilar seguram o corpo como hoje.
  - *Pilar:* a física só seguraria o ninja encostado na frente do pilar; atrás dele, o
    empurrão o afasta do pilar. Por isso, a cada passo do vento, o Fujin lança contra o
    vento, do pé do ninja até o começo da faixa, um círculo do tamanho do pé, na layer
    `Wall`, sem contar paredes e nuvens; se ele bate num adereço (filho de `Props`), o
    vento não empurra.
  - *`Game.Core/WindBand.cs`, em TDD (`WindBandTests.cs`):* a faixa da rajada, do Fujin na
    direção do vento, com comprimento e largura; diz se um ponto está dentro e devolve os
    4 cantos. O aviso no `GroundMark` e o empurrão usam a mesma conta, para o aviso
    mostrar exatamente a área que empurra. Casos, e por quê; o esqueleto devolve `false`
    e cantos zerados:
    1. o ponto no meio da faixa, com a direção sem normalizar, está dentro: é o
       empurrão acontecendo (falha no RED);
    2. o ponto ao lado da faixa está fora: é a esquiva pelo lado (passa no RED; mostra
       que o RED discrimina);
    3. o ponto atrás do Fujin, contra o vento, está fora: o vento não puxa (passa no
       RED);
    4. o ponto depois do fim da faixa está fora: a faixa para na parede (passa no RED);
    5. com a faixa na diagonal, o ponto no meio está dentro: o Fujin mira em qualquer
       direção (falha no RED);
    6. os cantos ficam a meia largura de cada lado, no começo e no fim: é o contorno do
       aviso (falha no RED).
  - *`Runtime/FujinBrain.cs`:* flutua devagar para ficar entre 3 e 5 unidades do ninja
    (`float` andando, `idle` parado) e ataca na ordem redemoinhos, rajada, lâminas,
    rajada, com 1 s flutuando entre os golpes; enquanto houver redemoinho vivo, as
    lâminas tomam o lugar dos redemoinhos (a seção 6 diz que o desafio é a rajada empurrar
    o ninja para eles). Ele é desenhado de frente, sem espelho. Só golpe machuca; o golpe
    do ninja só pisca o corpo; a morte toca `death`, depois a fumaça e o sumiço, e avisa
    pelo `Died` (CH-05).
    - *Rajada:* `gust_windup`, que para no `gust_03`, e a faixa com as setas da investida
      por 0,8 s, travada na direção do ninja, até a parede ou a nuvem (adereço não corta a
      faixa); depois `gust_release` segurado no `gust_08` enquanto o vento sopra 1,5 s;
      quando para, a soltura segue pelos 02, 01 e 00, e o `idle`; parado 1,5 s.
    - *Redemoinhos:* `whirlwind_cast`; 2 ou 3 círculos no chão, cada um onde um vai surgir,
      no chão livre da arena e longe do ninja; quando enchem, cada redemoinho
      (`Runtime/Whirlwind.cs`, `whirlwind_00` a `_05` em laço de 100 ms) anda devagar numa
      direção qualquer, ricocheteia na parede, na nuvem e no pilar, e some no fim da vida;
      encostar tira 1 (a invulnerabilidade do ninja evita dois golpes seguidos; o dash
      atravessa).
    - *Lâminas:* como o leque do Oni: pisca e marca as 3 linhas pelo `FanLines`, até a
      parede; depois `blade_cast`, o corte da `wind_blade_slash_sheet` na boca e 3
      `wind_blade` pelo `Projectile`, com o pool.
  - *Números no `FujinStats` (`Settings/FujinStats.asset`):* vida 30 (seção 5); aviso da
    rajada 0,8 s, vento 1,5 s e parado 1,5 s (seção 6); faixa de 3 de largura (duas vezes
    o corpo do ninja, para sair pelo lado pedir um passo de verdade); vento a 4 u/s (abaixo
    do andar, 5: parado, o ninja anda ~6 unidades; andando contra, avança devagar);
    redemoinhos 2 a 3, aviso 0,8 s (o mesmo dos outros círculos), raio 0,45 (o funil de 32
    px), 1,5 u/s (devagar perto do andar, 5), 8 s de vida, a pelo menos 3 unidades do
    ninja, dano 1, parado 0,8 s depois; lâminas com 3 linhas a 30°, aviso 0,6 s, 6 u/s e
    raio 0,3, os mesmos do leque do Oni pelo motivo medido no CH-04, dano 1, parado 0,8 s;
    flutuar a 1,2 u/s.
  - *Prefab:* `Prefabs/Fujin.prefab`, no molde do `Oni.prefab` (layer `Enemy`, corpo com
    `Rigidbody2D` dinâmico sem gravidade, pés sólidos, corpo que leva golpe em polígono do
    `idle_00`, `GroundMark` do aviso, 3 redemoinhos filhos reaproveitados), montado por
    script no editor, que recusa rodar em Play Mode.
  - *Prova:* o RED discriminante e o GREEN do `WindBand`; no editor, na Arena do Fujin do
    Mundo 1, com o Oni desligado e o Fujin criado só durante o Play: o aviso e o golpe de
    cada ataque, o ninja empurrado pela faixa, o ninja atrás do pilar sem andar, o
    redemoinho ricocheteando, as lâminas passando entre as linhas e a morte; o `git diff`
    depois de cada Play; a suíte inteira e o console sem erro antes de cada commit. O
    teste pela entrada de verdade fica no fim do bloco.
  - *Commits:* `card CH-02: plano`; `card CH-02: faixa da rajada`;
    `card CH-02: vento no ninja`; `card CH-02: Fujin com os três golpes`;
    `card CH-02: conclusão`, que corrige as seções 3 (o pilar) e 6 (a lâmina é arte
    própria, a `wind_blade`) do design.
  - *Fica de fora:* a recompensa e a saída (CH-05); a barra de vida, que só lê o Oni
    (CH-05); o Fujin no fluxo do Mundo 1 (MU-07); juntar os chefes numa classe base.
- **Resultado:** no RED do `WindBandTests`, falharam os casos 1, 5 e 6 (o ponto no meio e
  o da diagonal deram `false`; o 1º canto deu 0) e passaram os casos 2, 3 e 4, como
  previsto; no GREEN, a suíte deu 210 de 210. Provado em 2026-12-06, no editor, na Arena do
  Mundo 1, com o Oni desligado e o Fujin criado só durante o Play, com a ordem dos golpes
  congelada numa cópia do `FujinStats` para disparar um golpe por vez:
  - *rajada:* o `gust_windup` para no `gust_03` enquanto a faixa e as setas ficam 0,8 s; o
    vento sopra 1,5 s com o `gust_08` segurado e leva o ninja parado de x 66,0 a 60,3, até
    a parede da entrada (~3,8 u/s medidos); depois tocam `gust_02`, `gust_01`, `gust_00` e o
    `idle`, e ele fica 1,5 s parado. Atrás do pilar, com o pé na altura da base dele, o
    ninja andou 0,08 em 1,2 s de vento; o círculo contra o vento bateu no pilar, e não nas
    fitas, cujos colisores têm tamanho zero;
  - *redemoinhos:* 2 círculos no chão livre; depois os funis andam, e o registro mostrou
    ricochetes no pilar e na borda de cima; encostar tirou 1 de vida (5 para 4);
  - *lâminas:* as 3 linhas até a parede ou a bandeira, o corte na boca e as 3
    `wind_blade` pelo `Projectile`. Com o ninja a 5 unidades e a 15° da mira, entre duas
    linhas, a vida não mudou; com a mira no corpo dele, caiu de 5 para 4. Mudança achada
    no teste: as linhas saem da boca, 1,5 acima dos pés, e mirando dos pés aos pés
    passavam por cima do corpo do ninja; agora miram da boca ao corpo. O `FxSprite` ganhou o
    ângulo, sempre gravado, para o corte apontar para a mira sem o próximo efeito da pilha
    herdar o giro;
  - *ordem:* redemoinhos, rajada, lâminas, rajada e redemoinhos de novo, com 1 s flutuando
    entre eles; chamado com redemoinho vivo, saiu o leque;
  - *morte:* `death_00` a `death_07`, a fumaça e o sumiço em 1,75 s, com o `Died`.
  O console ficou sem erro e o `git diff` depois de cada Play não mostrou nada além dos
  arquivos do card. Para o MU-07: o Fujin começa no meio da arena, em (0; 0,5) da sala, o
  pixel (160, 80) da lista. O teste pela entrada de verdade, com os dois chefes, fica no
  Resultado do CH-03: nesta prova o ninja ficou parado, e andar contra o vento, sair pelo
  lado e o dash na faixa ficam para lá.

### CH-03 · Raijin

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** CH-01, MU-03
- **Referências:** design, seções 3 ("Arena do Raijin") e 6 ("Raijin", "Segunda fase do
  Raijin").
- **Branch:** `bloco-9-fujin-e-raijin`
- **Entrega:** o `RaijinBrain`, com os raios marcados, o anel de trovão, a linha de
  raios e a segunda fase.
- **Critérios de aceite:**
  - cada golpe tem o aviso, a esquiva e a janela da tabela da seção 6;
  - o raio cai no centro do círculo, e o círculo é o do explosivo (IN-04);
  - a segunda fase dispara uma vez, com o rugido, os avisos mais curtos e um círculo a
    mais.
- **Fora do escopo:** a recompensa e a saída (CH-05).
- **Plano:**
  - *`Game.Core/StrikePattern.cs`, em TDD (`StrikePatternTests.cs`):* onde caem os
    círculos. `Marked(alvo, quantidade, distância, ângulo inicial)`: o primeiro em cima do
    ninja e os outros em volta dele, à mesma distância e espalhados por igual; com a segunda
    fase, a quantidade sobe e a mesma conta abre mais um. `Line(de, até, quantidade)`: a
    fila do Raijin até onde o ninja estava, com o mesmo passo entre os círculos e o último
    no ponto do ninja. Casos, e por quê; o esqueleto devolve a quantidade certa de pontos,
    todos em (0, 0):
    1. os raios marcados devolvem um ponto por círculo: é o número que a segunda fase sobe
       (passa no RED; mostra que o RED discrimina);
    2. o primeiro raio marcado cai em cima do ninja: é o que obriga a sair do lugar (falha
       no RED);
    3. os outros ficam à distância pedida, espalhados por igual em volta dele: sem buraco
       de um lado só (falha no RED);
    4. a linha devolve um ponto por círculo (passa no RED);
    5. o último círculo da linha cai onde o ninja estava (falha no RED);
    6. os círculos da linha andam do Raijin até o ninja com o mesmo passo: é a fila que
       corre pelo chão (falha no RED).
  - *`Runtime/RaijinBrain.cs`:* flutua como o Fujin, entre 3 e 5 unidades do ninja, e
    ataca na ordem raios marcados, anel de trovão e linha de raios, com 1 s flutuando
    entre eles: cada golpe pede uma resposta diferente (sair do círculo, o dash e sair pelo
    lado). Desenhado de frente, sem espelho; só golpe machuca; a morte toca `death`, a
    fumaça e o sumiço, e avisa pelo `Died` (CH-05).
    - *Raios marcados:* `drums`; 3 `CircleStrike`, um em cima do ninja e dois em volta,
      enchendo em 0,8 s; quando enchem, cada um acerta quem está dentro (camada `Player`) e
      toca o `lightning_00` a `_03` no centro, que é o pivô do raio (16, 88).
    - *Anel de trovão:* `slam_windup`, que para no `slam_03`, por 0,6 s; depois
      `slam_release` e 3 `ShockwaveRing` com as chamas da `thunder_ring_sheet`, 0,8 s um
      depois do outro, a partir dele.
    - *Linha de raios:* `point`; 6 círculos de onde ele está até onde o ninja estava, um a
      cada 0,15 s, cada um com o aviso de 0,8 s; parado 1,5 s depois do último.
    - *Segunda fase:* pelo `BossPhaseTracker`, com vida ≤ 50%, uma vez: os círculos
      ainda no chão somem, ele toca `roar` e fica 1,2 s parado sem levar golpe; depois os
      avisos (o enchimento dos círculos e o `slam_03`) duram 80%, e os raios marcados
      ganham um círculo. Os 0,8 s entre os anéis não encurtam: é a folga que a seção 6 dá
      para o dash recarregar.
  - *Números no `RaijinStats` (`Settings/RaijinStats.asset`):* vida 35 (seção 5); segunda
    fase com 50%, 1,2 s, avisos a 80% e +1 círculo (seção 6); círculos de raio 1, o do
    Raiton (seção 5), que usa o mesmo círculo e o mesmo raio; os dois em volta a 2,2 do
    ninja (o vão entre as bordas é de 0,2, e a saída é para longe, a 5 u/s em 0,8 s; com 3
    em volta, na segunda fase, sobram 1,8 entre eles); parado 0,8 s depois dos raios
    marcados; anel com a velocidade, o alcance e a largura do anel do Oni (5 u/s, 10 e 0,5),
    porque a seção 6 diz "como o anel da pancada do Oni", e parado 0,8 s depois do 3º;
    linha com 6 círculos, 0,15 s e 1,5 s parado (seção 6); dano 1 em tudo; flutuar a 1,2
    u/s.
  - *Prefab:* `Prefabs/Raijin.prefab`, no molde do Fujin, com 6 `CircleStrike` filhos
    (reaproveitados entre os raios marcados e a linha, que nunca estão no chão juntos) e 3
    `ShockwaveRing`, montado por script que recusa rodar em Play Mode.
  - *Prova:* o RED discriminante e o GREEN do `StrikePattern`; no editor, com a
    `RaijinArena` (o Mundo 2 não está na cena) e o Raijin criados só durante o Play: o aviso
    e o golpe de cada ataque, o raio no centro do círculo, o ninja fora do círculo sem
    perder vida, a segunda fase uma vez só, com o rugido, sem levar golpe, os avisos mais
    curtos e o 4º círculo, e a morte; o `git diff` depois de cada Play; a suíte inteira e o
    console sem erro antes de cada commit. No fim do bloco, os dois chefes pela entrada de
    verdade, com o resultado aqui.
  - *Commits:* `card CH-03: plano`; `card CH-03: pontos dos raios`;
    `card CH-03: Raijin com os três golpes`; `card CH-03: segunda fase`;
    `card CH-03: conclusão`.
  - *Fica de fora:* a recompensa e a saída (CH-05); a barra de vida (CH-05); o Raijin no
    fluxo do Mundo 2 (MU-07); juntar os chefes numa classe base.
- **Resultado:** no RED do `StrikePatternTests`, com todos os pontos em (0, 0), falharam
  os casos 2, 3, 5 e 6 e passaram os casos 1 e 4, como previsto; no GREEN, a suíte deu 216
  de 216. Provado em 2026-12-06, no editor, com a `RaijinArena` e o Raijin criados só
  durante o Play e a ordem dos golpes congelada numa cópia do `RaijinStats`:
  - *raios marcados:* `drums` e 3 círculos, um nos pés do ninja e dois a 2,2; o raio caiu
    no centro de cada um e tirou 1 de vida (5 para 4); com o ninja levado 4 para o lado
    durante o aviso, a vida não mudou;
  - *anel de trovão:* o `slam_windup` para no `slam_03`; os anéis saem dele e o primeiro
    acertou o ninja parado a 3,5 (4 para 3);
  - *linha de raios:* `point` e um círculo a cada 0,15 s, do Raijin até onde o ninja
    estava; o último acertou (2 para 1), e ele ficou 1,5 s parado. Com o ninja a ~4, os
    6 círculos de raio 1 se sobrepõem numa faixa só;
  - *segunda fase:* aos 18 de 35 ainda era a fase 1; aos 17 entrou, com o evento uma vez
    só; os 3 círculos no chão sumiram, tocou o `roar` e um golpe no meio dele não tirou
    vida; depois ele voltou a levar golpe. Na fase 2, os raios marcados têm 4 círculos, o
    enchimento dura 0,64 s, a preparação do anel 0,48 s (a batida inteira a 1,25×, e o
    `slam_03` fica na tela de 0,30 a 0,48 s) e a linha mantém os 0,15 s entre círculos.
    Os anéis já no ar seguem durante o rugido: não são círculos no chão;
  - *ordem e morte:* raios marcados, anel e linha, e de novo os raios; a morte toca
    `death`, a fumaça e some em 1,65 s, com o `Died`.
  Mudança achada no teste: pelo centro do sprite, os quadros altos do slam (96×80 px)
  punham o Raijin atrás da escada do santuário, que ordena pelo pivô; o prefab ordena pelo
  pivô (os pés). Pela entrada de verdade (eventos de teclado no Input System, com o foco
  trocado para outra janela do editor e de volta à Game view antes de cada tecla), com
  os dois chefes: o dash na faixa da rajada tirou o ninja dela, e o vento não o moveu
  (0,00 em 1,5 s); andar com W até a sombra do pilar o deixou parado no vento (0,00);
  andar contra o vento segurando D avançou 1,02 em 1 s; andar 1,1 para o lado durante a
  preparação das lâminas deixou o ninja entre as linhas, sem perder vida; o dash com a
  borda de cada anel a ~0,14 atravessou os 3 anéis sem perder vida; e sair do círculo
  andando na diagonal livre durante o aviso manteve a vida em 5. O console ficou sem erro
  e o `git diff` depois de cada Play não mostrou nada além dos arquivos do card. Para o
  MU-07: o Raijin começa em (0; −0,5) da sala, o pixel (160, 96) da lista, na pedra livre
  logo abaixo da escada do santuário.

## Bloco 10 — Acabamento, abaixo da linha de corte (Enzo)

### NI-05 · Enma vivo no tribunal (abaixo da linha de corte)

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** NI-02
- **Referências:** design, seções 1 ("Abertura"), 3 ("Tribunal", "Game Over") e 7 (item
  3); `arte-propria/Bosses/Enma`.
- **Branch:** `bloco-10-acabamento`
- **Entrega:** o Enma sentado à mesa, com o parado e o falando; o retrato novo na caixa
  de diálogo e no Game Over; na abertura, ele abre os olhos antes da primeira fala.
- **Critérios de aceite:**
  - o falando toca enquanto o texto do Enma entra, e o parado nas outras horas;
  - o retrato novo aparece em toda fala do Enma e no Game Over.
- **Fora do escopo:** mudar as falas.
- **Plano:**
  - *Os olhos:* a folha não tem um quadro só de olhos fechados, mas o piscar do parado
    tem três: idle_01, idle_02 e idle_03 estão de olhos fechados, e idle_00, idle_04 e
    idle_05, abertos (medido recortando os olhos a 12×). Dois clipes saem do parado, sem
    PNG novo: `eyes_closed`, o idle_03 segurado, e `eyes_open`, idle_03, idle_04 e
    idle_05, sem laço. O idle_03 é o último quadro fechado, e o 04 e o 05 levam o corpo
    de volta ao idle_00: o `idle` em laço começa dali sem pulo. Ficou de fora segurar o
    idle_01 e tocar do 01 ao 05: os 0,7 s passam da espera de 0,6 s que vem depois do
    passo dos olhos na abertura.
  - *Arquivos e commits:*
    1. `card NI-05: arte do Enma` — os 13 PNGs em `Art/Bosses/Enma` e, no
       `OwnArtImporter`, as linhas do Enma na tabela dos chefes (`idle` a 140 ms em laço,
       `talk` a 130 ms em laço, `eyes_closed` e `eyes_open` a 140 ms) e o retrato tratado
       como imagem solta, com o pivô no centro, como o do ninja; sem isso, o importador
       dá erro no `portrait`, que não tem linha na tabela.
    2. `card NI-05: fala do Enma` — `Core/EnmaPose.cs` e `EnmaPoseTests`: o falando só
       enquanto a fala do Enma ainda está entrando, com TDD.
    3. `card NI-05: Enma no tribunal` — no `Tribunal.prefab`, o Enma no lugar da
       `Statue`, na mesma posição, com um colisor na mesa; e `Runtime/EnmaPresence.cs`,
       que lê a caixa de diálogo e troca o clipe só quando o falando liga ou desliga, para
       não apagar os olhos fechados da abertura. A luz `EnmaEyes` vai para a altura dos
       olhos novos.
    4. `card NI-05: retrato e abertura` — na `Game.unity`, o retrato novo no `DialogBox` e
       no Game Over e o alvo `enma` na lista do `CutscenePlayer`; no `Opening.asset`, o
       `eyes_closed` ao chegar ao tribunal, o `eyes_open` junto do passo dos olhos e o
       `idle` depois da espera de 0,6 s.
    5. `card NI-05: conclusão` — o Resultado, e o estado muda para CONCLUÍDO.
  - *Prova:* a suíte inteira, com a barreira do NI-02; a importação rodada duas vezes,
    sem gravar nada na segunda; no Play, as capturas da abertura de olhos fechados e
    abertos, do Enma falando no meio de uma fala dele e parado depois dela, e do Game
    Over com o retrato; o console sem erro e o `git diff` depois de cada Play.
  - *Fica de fora:* mudar as falas; o Enma no menu.
- **Resultado:** provado em 2026-12-05, no Play, com a abertura de verdade. O plano mudou
  num ponto, aprovado pelo Enzo: o Enma não coube no lugar da `Statue`. O desenho tem
  84 px de altura (5,25 un), contra 48 px da estátua, e com os pés em y = 2,5 a coroa
  passaria da tela; com os pés em y = 0,25, a coroa fica onde ficava a da estátua (5,5),
  mas a mesa esconde o torii do meio da sala (0,5 a 2,5). O torii saiu do tribunal, e a
  seção 3 do design passou a dizer o que a sala é. A luz `EnmaEyes` foi para (−0,09;
  3,97), o centro dos olhos no idle_00; o colisor da mesa cobre as 4 linhas de baixo do
  desenho, de x 11 a 82. A importação gravou 13 imagens, 4 clipes e 1 controlador, e a
  segunda e a terceira rodadas não gravaram nada; os 13 PNGs batem com o
  `MANIFESTO.csv`. O `EnmaPoseTests` tem 4 casos; no RED, com o esqueleto devolvendo
  sempre o parado, só `EnmaLineTyping_Talks` falhou. No Play: na fala do ninja, antes
  dos olhos, o Enma fica em `eyes_closed`; depois do clique, em `eyes_open`; com a fala
  dele entrando, em `talk` (quadro talk_01 na captura); com a fala inteira na tela,
  em `idle`. O retrato novo aparece na caixa de diálogo e no Game Over. As capturas
  renderizam a câmera a 320x180 vezes 2, porque a janela Game do editor é menor que a
  resolução de referência, e o Game Over foi aberto pelo mesmo painel que o `GameFlow`
  liga na morte. A suíte inteira, com a barreira do NI-02, passou (189 testes), e o
  console ficou sem erro.

### MU-05 · Tom e luz dos Mundos 2 e 3 (abaixo da linha de corte)

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** MU-03, MU-04
- **Referências:** design, seções 6 (avisos), 7 (item 4, "Cenários") e 12.
- **Branch:** `bloco-10-acabamento`
- **Entrega:** o volume de cor e a luz 2D de cada um dos dois mundos.
- **Critérios de aceite:**
  - as salas batem com as versões com tom em `Reference`;
  - o brilho do aviso laranja medido de novo no chão do Mundo 2; se ele se perder, a
    borda escura fina no contorno, em todos os mundos, e a linha da seção 12 sai.
- **Fora do escopo:** as partículas (MU-06).
- **Plano:**
  - *O tom vem da luz, e o volume fica um só.* O `SpiritVolume` (filtro azulado,
    saturação −20 e vinheta) é global e já pega os três mundos, e a cor dos avisos foi
    calibrada contra ele (`GroundMark.WarningColor`): os avisos não recebem a luz 2D, mas
    recebem o volume. Com um volume por mundo, o laranja mudaria de mundo para mundo, e a
    seção 6 pede a mesma cor em todos. Por isso cada mundo ganha uma luz do tamanho da
    sala, como a `WarmLight` do santuário, que só clareia os sprites com luz. Medido no
    Play, com as salas criadas só durante o Play: sem ela, o jogo fica de 25 a 30 pontos
    abaixo da referência com tom em cada canal; com a luz calculada contra
    `raijin_arena_toned`, `room2_toned` e `sanzu_arena_toned`, a razão jogo/cru por
    canal cai a até 0,05 da razão tom/cru. Ficou de fora um volume local por mundo, que
    pede um colisor 3D por sala e mudaria a cor dos avisos.
  - *Arquivos e commits:*
    1. `card MU-05: luz da lanterna azul` — no `OwnArtImporter`, a linha `blue_lantern`
       da tabela de luzes, com a cor da chama (0,47; 0,76; 1) e o centro dela, medido nos 6
       quadros, em (−0,06; 1,51) do pé; a importação regrava só o prefab da lanterna azul.
    2. `card MU-05: luz do Mundo 2` — `Prefabs/Lights/World2Light.prefab`, dona da cor e
       da intensidade, posta nas 5 salas do Mundo 2.
    3. `card MU-05: luz do Mundo 3` — o mesmo, com o `World3Light.prefab`, nas 5 salas do
       Mundo 3.
    4. Se o aviso se perder no chão do Mundo 2: `card MU-05: borda escura do aviso`, no
       `GroundMark`, para todos os mundos.
    5. `card MU-05: conclusão` — o Resultado; na seção 7 do design, o item 4 passa a dizer
       que o volume é o mesmo nos três mundos e que o tom dos Mundos 2 e 3 vem da luz; sai a
       linha da seção 12 sobre o brilho do aviso; o estado muda para CONCLUÍDO.
  - *Prova:* as três salas com referência renderizadas a 1:1, com a porcentagem de pixels
    iguais, a de pixels a até 8 pontos por canal e a diferença média; as outras salas dos
    dois mundos pela captura. O brilho do contorno do aviso contra o do chão do Mundo 2,
    na mesma escala de 0 a 255 da seção 12; abaixo de 20 pontos de diferença, o aviso
    conta como perdido, e entra a borda. "Enma/Montar salas" duas vezes, com o md5
    igual nos prefabs; a suíte inteira e o console sem erro.
  - *Números a decidir:* a cor e a intensidade das duas luzes, medidas contra as
    referências; a cor e o lugar da luz da lanterna azul; o limite de 20 pontos para o
    aviso perdido.
  - *Fica de fora:* a névoa, que clareia o preto da Sala 2 do Mundo 3 na referência (cerca
    de 30 pontos), e a chuva do Mundo 2, que são do MU-06.
- **Resultado:** provado em 2026-12-05, no Play, com as salas criadas só durante o Play e
  renderizadas a 320x176. Contra as referências com tom, antes e depois: na Arena do
  Raijin, 0,4% de pixels iguais, os pixels a até 8 pontos por canal de 1,5% para 27,8% e
  a diferença média de 26,9 para 16,5; na Sala 2 do Mundo 3, 0,7%, de 5,2% para 37,6% e
  de 24,5 para 14,0; na Arena do Sanzu, 0,2%, de 1,9% para 29,8% e de 22,9 para 14,2. Os
  pixels iguais ficam perto de zero porque as referências têm chuva, névoa, personagens,
  avisos e brilhos desenhados; o que sobra da diferença é isso, e não o tom. As luzes,
  calculadas em duas rodadas pela razão jogo/cru contra tom/cru no miolo de cada sala:
  `World2Light`, cor (0,896; 1; 0,641) e intensidade 0,270; `World3Light`, cor (1;
  0,609; 0,412) e intensidade 0,325. A luz da lanterna azul tem a intensidade e o raio da
  lanterna da demo e brilha menos que o halo da referência; fica para ajustar jogando. O
  aviso no chão do Mundo 2: contorno com brilho 138 e chão com 106, então ele continua
  visível, a borda escura não entrou e a linha da seção 12 saiu. Uma luz 2D
  criada no mesmo quadro da renderização não aparece nela: a medida cria num quadro e
  renderiza no seguinte. A importação regravou só o prefab da lanterna azul, e a segunda
  rodada não gravou nada; o "Enma/Montar salas" duas vezes deu o md5 igual nos 18
  prefabs, com as luzes preservadas; a suíte inteira passou (189 testes), e o console
  ficou sem erro. As capturas foram aprovadas pelo Enzo.

### MU-06 · Vida das salas (abaixo da linha de corte)

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** MU-02, MU-03, MU-04
- **Referências:** design, seção 7 ("Cenários", item 3); `arte-propria/*/Animated` e
  `arte-propria/Shared`.
- **Branch:** `bloco-10-acabamento`
- **Entrega:** as partículas (chuva, névoa, folhas, brasas, chamas espirituais, vapor),
  os adereços animados, as manchas do chão, as pedras molhadas na beira da água e as
  linhas de ancinho no cascalho do santuário.
- **Critérios de aceite:**
  - nenhuma partícula se confunde com um aviso nem com um projétil;
  - o jogo não perde quadros na sala mais cheia (medido no relatório).
- **Fora do escopo:** mudar o desenho das salas.
- **Plano:**
  - *Os adereços animados* (lanternas, salgueiro, cata-ventos, fumarola, lanterna azul) já
    estão nas salas desde o MU-02 e o MU-04; o Mundo 2 não tem arte animada.
  - *Pedras molhadas e linhas de ancinho:* não têm arquivo, mas aparecem na diferença entre
    a cena aprovada crua e a sala montada, renderizada sem tom e sem luz: na Sala 2 dos
    Mundos 1 e 3 e na Arena do Sanzu, uma faixa mais escura acompanhando a margem da água;
    no pátio, linhas horizontais mais escuras no cascalho. Toda sala com água ou cascalho
    tem cena aprovada, então elas saem dali: para cada uma dessas quatro salas, um PNG da
    sala inteira (320x176), preto com a transparência que escurece a sala montada até a cena
    aprovada, como as manchas e as marcas de raio. Só entram os pixels de uma máscara: na
    água, os tiles de margem e o chão a até 8 px dela; no pátio, os tiles de cascalho fora
    dos adereços. Assim o personagem, a mancha e o quadro diferente de um adereço animado,
    que também aparecem na diferença, ficam de fora. Os PNGs vão para
    `Art/<mundo>/Overlays` e entram na lista da sala como um adereço. A faixa fica em cima
    do tile de margem, que é da água (ordem −6), e a marca no chão (−9) ficaria debaixo dela.
    Por isso o montador ganha a palavra `sobre`: desenhada na ordem −4, acima da água e da
    parede e debaixo de tudo que fica de pé, sem colisor e sem mexer na água (a `passagem`
    tira o colisor da água que a tela cobre, e a tela aqui é a sala inteira). O SA-09 usa a
    mesma palavra no anel. As linhas de ancinho ficam só no cascalho, que é chão, e entram
    com a palavra `chão` (ordem −9). Ficou de fora gerar a faixa e as linhas por regra no
    montador: mais código, e não bateria com a cena aprovada.
  - *Manchas do chão:* `ground_spot_s`, `_m` e `_l` com a palavra `chão` (ordem −9). Nas
    salas com cena aprovada, nos lugares dela, medidos na diferença; nas outras, até 3 por
    sala (uma de cada tamanho, a maior primeiro, cada uma no lugar de maior folga), no chão a
    pelo menos 8 px de parede, água e sprite, a pelo menos 2 tiles da borda da sala, onde
    ficam as portas, e a pelo menos 2 tiles uma da outra, escolhidas uma vez e escritas no
    texto da sala. Os 2 tiles de folga e os 4 de distância que o plano pedia não cabem nos
    corredores, que têm cerca de 64 px de chão livre; nas cenas aprovadas, a folga vai de 0
    a 32 px e as manchas chegam a se tocar.
  - *Partículas*, da pasta `FX` do Ninja Adventure, que já é a dos efeitos:
    - Mundo 1: folhas (`Particle/Leaf`) caindo devagar na diagonal, nas 5 salas; brasas
      (`Particle/Spark`, branco-azulado) subindo das lanternas de pedra de chama clara.
    - Mundo 2: chuva (`Particle/Rain`) na diagonal e os respingos no chão
      (`Particle/RainOnFloor`), nas 5 salas.
    - Mundo 3: névoa baixa (`Environment/Fog`, em violeta) andando devagar, nas 5 salas;
      chamas espirituais (a `SpiritFlame` do menu) subindo do rio, só na Sala 2 e na Arena do
      Sanzu, as salas com rio; vapor da fumarola (`Smoke`, claro e transparente).
    - A chuva, as folhas e a névoa são um prefab por mundo, como as luzes do MU-05, posto nas
      5 salas; as brasas e o vapor saem do importador, como a luz da lanterna; as chamas do
      rio ficam no prefab de cada sala, com a forma do rio.
    - Nenhuma tem a cor dos avisos: a `Particle/Fire` (laranja) ficou de fora das brasas.
      Nenhuma tem a forma de um projétil: a bola de fogo é laranja e redonda, a lâmina de
      vento é uma meia-lua de 32 px voando reto, e o shuriken é uma estrela cinza; a chuva é
      um traço de 1 px, e as chamas sobem devagar e somem. As partículas ficam abaixo da
      ordem 20, a dos avisos; a névoa fica na ordem −3, debaixo dos personagens.
  - *Arquivos e commits:*
    1. `card MU-06: palavra sobre` — `RoomBuilder` e a seção 8 do design; nenhum prefab muda
       (md5 igual nos 18).
    2. `card MU-06: pedras molhadas` — os 3 PNGs das salas com água e a linha `sobre` em
       `Room2.txt`, `World3Room2.txt` e `SanzuArena.txt`, com as salas remontadas.
    3. `card MU-06: linhas de ancinho` — o PNG do pátio e a linha em `SafeRoom.txt`.
    4. `card MU-06: manchas do chão` — os 3 PNGs de `Shared` e as linhas `chão` nos textos
       das salas dos mundos.
    5. `card MU-06: partículas do Mundo 1`, `do Mundo 2` e `do Mundo 3` — um commit por
       mundo, com os prefabs, as texturas copiadas do Ninja Adventure e as salas.
    6. `card MU-06: conclusão` — o Resultado, e o estado muda para CONCLUÍDO.
  - *Prova:* as salas com cena aprovada a 1:1, sem tom, com a porcentagem de pixels iguais
    antes e depois; as capturas de cada mundo antes do commit; os quadros por segundo da
    sala mais cheia, medidos no Play; "Enma/Montar salas" duas vezes com o md5 igual; a
    suíte inteira e o console sem erro.
  - *Números a decidir:* a quantidade, a velocidade e a transparência de cada partícula; a
    máscara de 8 px; as posições das manchas nas salas sem cena aprovada.
  - *Fica de fora:* os vaga-lumes do santuário e as rajadas da Arena do Fujin, que o card
    não pede.
- **Resultado:** provado em 2026-12-05, no Play, com as salas criadas só durante o Play e
  renderizadas a 320x176 na cena `Game`. As pedras molhadas e o ancinho saíram da diferença
  entre a sala montada sem tom e sem luz e a cena aprovada crua: só entra o pixel da máscara
  em que a cena é a mesma cor, mais escura (os três canais na mesma proporção, a menos de
  0,15), com alfa até 0,3 e num trecho de pelo menos 30 px; assim saem os personagens e os
  avisos desenhados nas referências. A diferença média com a cena aprovada, antes e depois:
  Sala 2 do Mundo 1, de 16,8 para 16,2; Sala 2 do Mundo 3, de 17,4 para 16,2; Arena do
  Sanzu, de 21,5 para 19,9. Os pixels iguais quase não mudam (a mistura do alfa raramente
  acerta o valor exato), e os pixels que a sala montada escureceu batem 100% com os do PNG.
  No pátio, os 2.753 pixels do ancinho têm alfa entre 0,1 e 0,2. As manchas: 13 nas cenas
  aprovadas, achadas por casamento com o desenho de cada tamanho (1 na Sala 2 do Mundo 1, 7
  na Arena do Raijin, 5 na Arena do Sanzu; a Arena do Fujin e a Sala 2 do Mundo 3 não têm),
  com 98% a 100% dos pixels escurecidos sobre a mancha da referência nas que aparecem
  inteiras; as que ficam entre 64% e 80% estão em parte debaixo de personagens desenhados.
  Pela regra, 20 manchas em 9 salas; a Sala 1 do Mundo 1 fica sem, porque nenhuma cabe entre
  os pilares. As partículas, com o tamanho de cada sprite em unidades (pixels / 16), o
  material dos adereços e os três eixos da velocidade no mesmo modo (com modos diferentes, o
  Unity ignora a velocidade): folhas, 1,2 por segundo e 10 s de vida; brasas, 1,2 por
  segundo da chama da lanterna; chuva, 70 por segundo, com respingos no chão; névoa
  violeta, uma a cada 20 s, com alfa 0,2 e na ordem −7, só no chão; vapor, 0,5 por segundo;
  chamas espirituais, 0,06 por segundo por tile de água, com alfa 0,6. Os quadros por
  segundo: a Arena do Raijin, a sala com mais partículas (84), rodou a 312 quadros por
  segundo no editor, sem os inimigos, que só nascem com o ninja na sala; no cronômetro, a
  renderização foi de 0,781 para 0,796 ms por quadro com as partículas, e a simulação gastou
  0,005 ms; na Sala 2 do Mundo 3, a de mais sistemas, de 0,970 para 1,167 ms e 0,021 ms. A
  segunda importação não gravou nada; o "Enma/Montar salas" duas vezes deu o md5 igual nos
  18 prefabs, com as partículas preservadas; a suíte inteira passou (190 testes), e o
  console ficou sem erro. As capturas foram aprovadas pelo Enzo.

### IN-06 · Ninjas da abertura em 32 px (abaixo da linha de corte)

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** NI-04
- **Referências:** design, seções 1 e 7 (itens 1 e 2); `Settings/Opening.asset`; achado
  do NI-04.
- **Branch:** `bloco-10-acabamento`
- **Entrega:** os três ninjas da emboscada da abertura na densidade do ninja de 32 px;
  hoje são o NinjaRed do Ninja Adventure, de 16 px. A `arte-propria` não tem esses
  ninjas: de onde vem a arte é a primeira decisão do card.
- **Critérios de aceite:**
  - a abertura toca o ataque de cada um, como hoje (`attack_right`, `attack_left` e
    `attack_up`), e o console fica sem erro;
  - nenhum personagem de 16 px aparece ao lado do ninja na abertura.
- **Fora do escopo:** mudar a história ou os passos da abertura.
- **Plano:**
  - *A arte:* o ninja de 32 px da arte própria, com outro tom, sem PNG novo. O
    `Ninja.controller` tem os estados que a abertura toca (`attack_right`, `attack_left` e
    `attack_up`, de 1 s e uma vez só, como os do NinjaRed), então o `Opening.asset` não
    muda. O tom vem do `SpriteRenderer.color`, que multiplica as cores do desenho.
    Descartados: um inimigo de 32 px da `arte-propria/Enemies` (nenhum é ninja, e a
    história é uma emboscada de ninjas) e um shader de troca de cor (código novo para três
    personagens que aparecem por um segundo).
  - *Arquivos e commits:*
    1. `card IN-06: plano` — este plano, e o estado muda para EM ANDAMENTO.
    2. `card IN-06: ninjas da abertura` — no `Prologue.prefab`, os três inimigos passam ao
       `Ninja.controller`, ao primeiro quadro virado para o ninja (`idle_right`,
       `idle_left` e `idle_up`) e à cor do tom.
    3. `card IN-06: conclusão` — o Resultado, e o estado muda para CONCLUÍDO.
  - *Prova:* sem lógica nova, sem TDD; a abertura no Play, com a captura no quadro do
    ataque dos três ao lado da de hoje; o console sem erro; a suíte inteira.
  - *Número a decidir:* o tom, escolhido pela captura com a luz da abertura; começa no azul
    (0,55; 0,65; 1), porque a sombra pode sumir no fundo escuro.
  - *Risco:* os inimigos ficam a 1,3 unidade do ninja; com 32 px (40 px no ataque), podem
    cobri-lo. Se a captura mostrar isso, a mudança das posições do `Opening.asset` é
    perguntada antes.
  - *Fica de fora:* apagar o NinjaRed, que fica sem uso.
- **Resultado:** provado em 2026-12-05, no Play, no fluxo real da abertura na cena `Game`.
  Os três inimigos são o ninja da arte própria com o tom azul (0,55; 0,65; 1), que ficou
  como começou: a sombra se lê no chão da abertura. A captura confirmou o risco: a 1,3, o
  ataque de 40 px cobria o ninja; com a aprovação do Enzo, os passos do `Opening.asset`
  levam os inimigos a 1,9 do ninja, em (−1,9; 0,2), (1,9; 0,2) e (0; −1,9), e a história
  e os passos não mudam. Nenhum personagem de 16 px fica na abertura. No quadro do ataque,
  só o de baixo está em `attack_up`: os dois dos lados chegam depois e o parado apaga o
  ataque deles, como já acontecia antes do card; isso virou o IN-08. A suíte inteira
  passou (190 testes), e o console ficou sem erro. As capturas foram aprovadas pelo Enzo.

### SA-09 · Anel do boneco inteiro (abaixo da linha de corte)

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** SA-01
- **Referências:** design, seção 8 (a marca no chão); Resultado do SA-01.
- **Branch:** `bloco-10-acabamento`
- **Entrega:** o anel de corda do boneco de palha do santuário (`SafeRoom/Props/ring`,
  marca no chão) aparece inteiro: hoje os 6 px de baixo ficam sob a pedra da beirada,
  porque a marca no chão desenha na ordem −9, abaixo das paredes (−5).
- **Critérios de aceite:**
  - na captura do pátio, o anel aparece inteiro, como na cena aprovada;
  - as marcas no chão das outras salas continuam abaixo dos personagens, e os prefabs
    que o card não precisa mudar ficam com o mesmo md5.
- **Fora do escopo:** mudar a posição aprovada do anel ou o desenho do pátio.
- **Plano:**
  - *A mudança:* a linha do anel no `SafeRoom.txt` passa de `ring 244 142 chão` para
    `ring 244 166 sobre`, sem código novo. O `sobre` desenha na ordem −4, acima da parede
    (−5) e abaixo de quem anda (0), e sem colisor, como a marca no chão. O `chão` posiciona
    pelo centro do desenho, e o `sobre`, pelo pivô no pé: o y desce metade da altura do anel
    (24 px de 48), e a posição na sala fica a mesma, (5,25; −4,875). O pátio não tem
    passagem, que empataria na mesma ordem. Descartados: subir a ordem de toda marca no
    chão (muda as outras salas), uma palavra nova (código para o que o `sobre` já faz) e
    cortar os 6 px do PNG (muda a arte aprovada).
  - *Arquivos e commits:*
    1. `card SA-09: plano` — este plano, e o estado muda para EM ANDAMENTO.
    2. `card SA-09: montador confere a ordem` — no `RoomBuilder`, a conferência dos
       adereços (`SameProps`) passa a comparar a ordem de desenho de quem não fica de pé,
       pela mesma regra que a dá (`OrderOf`). Sem isso, a troca só da palavra não chega ao
       prefab: a posição e o colisor do anel não mudam, e o montador mantém a ordem antiga.
    3. `card SA-09: anel por cima da beirada` — a linha do `SafeRoom.txt` e o
       `SafeRoom.prefab` remontado.
    4. `card SA-09: conclusão` — o Resultado, e o estado muda para CONCLUÍDO.
  - *Prova:* sem lógica de jogo nova, sem TDD (o `RoomBuilder` não tem teste); com a
    linha antiga, o montador novo deixa o md5 dos 18 prefabs igual; com a nova, só o
    `SafeRoom.prefab` muda e, nele, comparando os adereços pelo conteúdo, só a ordem do
    anel (o montador recria o contêiner dos adereços inteiro, e os ids mudam); "Enma/Montar salas" duas vezes
    com o md5 igual; a captura do pátio ao lado da cena aprovada; a suíte inteira e o
    console sem erro.
  - *Efeito a conferir:* onde cruza as linhas do ancinho (as duas na ordem −9 hoje), o anel
    passa a ficar por cima delas.
  - *Fica de fora:* o boneco de palha (SA-08) e o desenho do pátio.
- **Resultado:** provado em 2026-12-05. A troca só da palavra não chegou ao prefab na
  primeira montagem: o md5 ficou igual e o anel continuou na ordem −9, porque a conferência
  dos adereços não olhava a ordem; daí o passo do montador. Com o montador novo e a linha
  antiga, o md5 dos 18 prefabs ficou igual; com a linha nova, só o `SafeRoom.prefab` mudou,
  e, nos 17 adereços comparados pelo conteúdo, só a ordem do anel, de −9 para −4, na mesma
  posição (5,25; −4,875). A segunda montagem não gravou nada. Na captura do pátio sem tom e
  sem luz, a 320x176, ao lado da metade crua de `courtyard_board.png`, o anel aparece
  inteiro, por cima da beirada e das linhas do ancinho; na faixa de 64x13 px da beirada
  debaixo dele, 819 de 832 pixels batem com a referência (eram 624), e a diferença média
  caiu de 29,9 para 0,4. A suíte inteira passou (190 testes), e o console ficou sem erro.

## Bloco 11 — NPCs (Enzo)

### SA-02 · Os NPCs que falam

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** SA-01
- **Referências:** design, seções 1 e 3 ("Sala segura").
- **Branch:** `bloco-11-npcs`
- **Entrega:** o ferreiro, o tanuki e o mestre falando pela caixa de diálogo, com o E; o
  sapo no chão, ao lado do mestre.
- **Critérios de aceite:**
  - o objeto mais perto dentro do alcance mostra o ícone do E e é o que responde;
  - as falas ficam num asset editável, fora do código.
- **Fora do escopo:** a forja (SA-03), a loja (SA-05) e os poderes (SA-06).
- **Plano:**
  - **Caixa de diálogo:** a `DialogBox` só conhece o Enma e o ninja. Ela ganha o
    `Speaker.Npc` e um `Begin` com o nome e o retrato de quem fala; o tribunal continua
    no `Begin` de hoje. A fala avança pelo clique na caixa, como no tribunal (design,
    seção 3).
  - **Falas:** um asset `NpcLines` por NPC em `Settings/Npcs`, com o nome na caixa
    ("Ferreiro", "Tanuki", "Mestre": "Amenomahitotsu" não cabe no rótulo feito para
    "Enma"), o retrato e as falas, a mesma conversa a cada visita.
  - **NPC:** o `NpcTalk`, um `Interactable`, abre a caixa no E, desliga o ninja e o
    religa quando a conversa fecha: o clique que avança a fala é o botão do ataque.
    Desligado, o ninja guarda a última velocidade (o `OnDisable` só desliga a entrada),
    e o `PlayerController` passa a zerá-la, se o Play confirmar que ele desliza.
  - **Prefabs:** o `Blacksmith`, o `Merchant` e o `Master` ganham o `NpcTalk` e o
    ícone do E (o filho `Prompt` do `WeaponPickup`, na ordem 30, acima da cabeça). O
    sapo fica como está. Os três prefabs são gerados pelo `OwnArtImporter`, que os
    recria do zero se a arte mudar: um teste de EditMode barra o NPC sem fala (os três
    falam, com 2 a 4 falas e retrato; o sapo não fala). Descartamos ensinar o
    importador a pôr o `NpcTalk`, mais código num gerador para o que o teste já pega.
  - **Retrato:** a `arte-propria` só tem o idle. Um quadrado de 19×19 do `idle_00`, da
    linha de cima do desenho para baixo e centrado na cabeça, ampliado 2× em Point
    para 38×38, sobre o fundo (20, 27, 27) do retrato do Enma, em
    `Art/SafeRoom/Npcs/<NPC>/portrait.png`. O `ImportNpc` passa a importar o
    `portrait` como os personagens (pivô no centro, PPU 16, Point, sem compressão), e a
    barreira do NI-02 passa. Descartamos o recorte em 1×: a cabeça tem cerca de 12 px
    e viraria um ponto no quadro de 38.
  - **TDD:** sem lógica nova. A regra do mais perto já é do `Interactable`; o resto é
    caixa de diálogo e asset.
  - **Prova:** em Play, o `SafeRoom` instanciado por objeto temporário e o ninja posto
    perto de cada NPC: a captura da caixa com cada um. Nenhum par de NPCs fica a menos
    de 2 do outro (o mais perto é o ferreiro e o mestre, a 3,6), e o alcance do E é 1:
    para o mais perto, uma cópia temporária do tanuki a 1,2 do ferreiro. Depois de cada
    Play, `git diff`. No fim do bloco, o E e a conversa inteira pela entrada de verdade.
  - **Commits:** `card SA-02: plano`, `card SA-02: caixa de diálogo com o nome e o
    retrato de quem fala`, `card SA-02: ferreiro, tanuki e mestre falam com o E` e
    `card SA-02: conclusão`.
  - **Fora:** o santuário na `Game.unity` e no fluxo (MU-07) e o sapo falando.
- **Resultado:** sem TDD, como no Plano. O `NpcPrefabTests` tem 4 casos (os três NPCs
  com fala, retrato, nome e ícone; o sapo sem fala), e a suíte passou inteira (220). O
  importador gravou os 3 retratos com PPU 16, Point, sem compressão e pivô no centro, e
  a segunda rodada gravou 0, sem regravar nenhum prefab. Em Play, com o `SafeRoom` por
  objeto temporário: o ícone do E fica a 2 px da cabeça de cada NPC (y = 1,97, 2,16 e
  2,28), só no focado; cada conversa vai até o fim pelo clique e devolve o ninja
  ligado; o `{nome}` e o "ō" aparecem; a fala mais longa (83 letras) cabe em 2 linhas.
  Desligado, o ninja deslizava 1,24 até a parede; na conversa, a velocidade dele é 0. Achado
  jogando: o nome de quem fala nunca aparecia, nem o do Enma, porque a linha da fonte
  (12 px) é mais alta que o rótulo `Box/Speaker` (11 px) com o corte vertical; o rótulo
  passou a transbordar (aprovado pelo Enzo em 2026-12-07). No retrato do tanuki, o
  chapéu é mais largo que o recorte e sai cortado dos lados. O `git diff` depois de cada
  Play só mostrou o ruído conhecido da `Game.unity`, fora dos commits. Pela entrada de
  verdade, no fim do bloco: o E abriu a conversa com cada um dos três; com a cópia do
  tanuki a 1,2 do ferreiro, só o mais perto acendeu o ícone e respondeu, dos dois lados.
  A conversa inteira pelo clique do mouse, até fechar e devolver o ninja, foi conferida
  pelo Enzo em 2026-12-07: o clique simulado não chega à interface, como no SA-07.

### IN-07 · Atirador perto do ninja

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** IN-02
- **Referências:** design, seções 5 e 6 ("Atirador").
- **Branch:** `bloco-11-npcs`
- **Entrega:** o atirador volta a atirar quando o ninja está perto e ele não consegue
  recuar.
- **Por que** (achado jogando, em 2026-12-04): o `RangedTactic` manda recuar sempre que o
  ninja está a menos do `retreatRange` (2,5), e o `ShooterBrain` recua em linha reta, e a
  parede o segura. A katana alcança 1,4, então para bater na lanterna é preciso estar
  dentro dos 2,5, e aí ela nunca começa o aviso: encostada numa parede, só leva golpe.
  Jogando, a lanterna pareceu demorar para atacar e fácil demais.
- **Critérios de aceite:**
  - com o ninja a menos do `retreatRange` e o recuo travado pela parede, o atirador volta
    a atirar;
  - com espaço atrás, ele continua recuando antes de atirar, como na seção 6;
  - o caso novo entra no `RangedTacticTests`.
- **Fora do escopo:** os números da seção 5, que se ajustam jogando depois do card.
- **Plano:**
  - **Recuo travado:** a cada quadro em que a decisão seria recuar, o atirador lança o
    colisor dos pés para trás, para longe do ninja, contra a camada `Wall`, a mesma do
    `CanSee`. Travado é bater a menos do `retreatClearance` numa parede de frente para o
    recuo: a parede ao lado, em que ele só raspa, não conta. O lançamento é um método
    protegido do `EnemyBrain`, ao lado do `CanSee`, porque o colisor dos pés e o filtro
    são dele. Decide no mesmo quadro: quando o ninja dá a volta, o lançamento sai na
    direção nova. Descartamos medir o deslocamento numa janela de tempo, que pede estado e
    um jeito de o travado expirar e confunde deslizar na parede com estar preso. Outro
    inimigo atrás não conta como parede.
  - **Número:** `retreatClearance` = 0,5 no `EnemyStats` e nos três atiradores
    (`LanternStats`, `LanternGreenStats` e `SkullBlueStats`): na velocidade 2 da
    lanterna, 0,25 s de recuo. Com menos espaço que isso, ele chegaria na parede quase
    sem ganhar distância, e a katana (1,4) ainda o alcançaria.
  - **Decisão:** o `RangedTactic.Decide` ganha o `retreatBlocked`. Travado, a regra de
    perto não vale, e vale a de longe: atira se vê o ninja, se aproxima pelo caminho se
    não vê.
  - **TDD** (`RangedTacticTests`): os três casos de hoje passam a chamar com o recuo
    livre; o `TooClose_Retreats_EvenInSight` é a prova de que, com espaço atrás, ele
    continua recuando. Dois casos novos: `TooClose_RetreatBlocked_ShootsInSight` (a 1,5,
    vendo o ninja e travado, atira) e `TooClose_RetreatBlocked_OutOfSight_Approaches`
    (perto, travado e com um pilar no meio, se aproxima, porque o tiro bateria na
    parede). O esqueleto recebe o `retreatBlocked` e o ignora: só os dois novos falham,
    com Retreat no lugar do esperado.
  - **Prova:** nenhuma sala tem atirador ainda (MU-07); na Sala 1 do Mundo 1, uma
    lanterna por objeto temporário, com os dois tengus desligados. Encostada numa
    parede, com o ninja a menos de 2,5, ela atira; longe da parede, ela recua antes de
    atirar. Em Play, também a lanterna encostada numa parede ao lado, para conferir que
    ela continua recuando. Depois de cada Play, `git diff`. No fim do bloco, pela
    entrada de verdade.
  - **Commits:** `card IN-07: plano`, `card IN-07: atirador atira com o recuo travado`
    (Core, teste, `EnemyBrain`, `ShooterBrain`, `EnemyStats` e os três assets) e
    `card IN-07: conclusão`.
- **Resultado:** no RED, só os dois casos novos falharam, com Retreat no lugar de Shoot
  e de Approach; os três de antes passaram. No GREEN, a suíte passou inteira (222). Em
  Play, na Sala 1 com a lanterna temporária: encostada na parede de cima, com o ninja
  embaixo a 1,5, ela ficou em y = 1,10 e começou o aviso, mas a bola sumia no quadro em
  que nascia, porque o meio do corpo fica 0,54 dentro do colisor da parede. Achado
  jogando: a bola passou a sair dos pés, um raio à frente na mira, quando o meio do corpo
  está dentro da parede (aprovado pelo Enzo em 2026-12-07). Depois disso, o ninja parado
  foi de 5 para 3 corações em 3,6 s e morreu. Longe da parede, ela recuou de 1,50 para
  2,54 antes de atirar. Na parede ao lado, com o ninja embaixo, ela deslizou para cima
  até 2,51: a parede de lado não trava o recuo (o lançamento acha essa parede a 0,00,
  com a face perpendicular, e o filtro da face a descarta). Na parede ao lado, com o
  ninja do lado, ela atirou e levou o ninja de 5 a 2 corações em 4,5 s. Pela entrada de
  verdade, no fim do bloco, a lanterna encostada na parede de cima matou o ninja parado
  a 1,52 dela, sem sair da parede. O `git diff` depois de cada Play só mostrou o ruído
  conhecido da `Game.unity`, fora dos commits.

## Bloco 12 — Recompensas, ferreiro, poderes e baús (Enzo)

### SA-08 · Baús dos Mundos 2 e 3 e boneco de palha

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** SA-04, SA-07
- **Referências:** design, seções 3 ("O boneco de palha") e 4 ("Como se ganha cada
  coisa").
- **Branch:** `bloco-12-recompensas-e-poderes`
- **Entrega:** a sala do baú dos Mundos 2 e 3 com o conteúdo da tabela; o boneco de
  palha no ringue do santuário.
- **Critérios de aceite:**
  - cada baú dá o item da tabela, no chão, ao lado dele;
  - o boneco leva golpe, pisca, mostra o número do dano por cima e nunca morre; o número
    de dano só aparece nele.
- **Fora do escopo:** —
- **Plano:**
  - **Baú:** o `Chest` só conhece arma. Ele passa a guardar uma arma ou um equipável, e
    abrir põe no chão o `WeaponPickup` ou o `ItemPickup`, no mesmo lugar de hoje (a
    célula à direita). Os cinco baús novos são variantes do `LanceChest.prefab` em
    `Prefabs/Props` (`BandanaChest`, `TabiChest`, `OdachiChest`, `KusarigamaChest` e
    `OniMaskChest`), e entram pela lista de adereços do `World2ChestRoom.txt` e do
    `World3ChestRoom.txt`, que já aceita qualquer prefab de `Prefabs/Props`: o
    `RoomBuilder` e as marcas `1` e `2` não mudam. A posição de cada um é proposta minha,
    no meio livre da sala, com a captura das duas salas aprovada pelo Enzo antes do
    commit.
  - **Boneco:** o `TrainingDummy`, um `IDamageable`, no `Dummy.prefab`: ao levar golpe,
    toca o `hit_01` a `hit_06` e volta ao `hit_00`, e pede ao `Hud` o número do dano por
    cima dele, que sobe e some. Não tem vida, e por isso não morre. Leva golpe por um
    filho `Hurtbox` na camada `Enemy`, que é o que o arco, o shuriken e o círculo do
    Raiton procuram; o colisor do pé continua sólido. O número é um texto do `Hud`, que
    só o boneco chama.
  - **Barreira:** o `Dummy.prefab` é gerado pelo `OwnArtImporter`, como os NPCs: o
    `NpcPrefabTests` ganha o caso do boneco com o `TrainingDummy` e os quadros do golpe;
    e um caso por sala do baú confere o conteúdo da tabela da seção 4.
  - **TDD:** sem lógica nova; os casos acima são barreira de prefab e falham antes do
    prefab mudar.
  - **Prova:** em Play, a sala do baú de cada mundo e o `SafeRoom` por objeto
    temporário: o E abre cada baú e o item cai à direita dele, em chão; o boneco leva
    golpe da katana, do shuriken e da ōdachi e mostra 1, 1 e 3. Capturas em
    `Temp/Captures`; depois de cada Play, `git diff`.
  - **Commits:** `card SA-08: plano`, `card SA-08: boneco de palha leva golpe e mostra o
    dano`, `card SA-08: baús dos Mundos 2 e 3` e `card SA-08: conclusão`.
- **Resultado:** no RED do boneco, só o caso novo do `NpcPrefabTests` falhou, sem o
  `TrainingDummy`; no dos baús, só os casos dos Mundos 2 e 3 falharam, com zero baús, e o
  do Mundo 1 passou com a lança e o sai. No GREEN, a suíte passou inteira (226). Em Play,
  com o `SafeRoom` por objeto temporário, o boneco mostrou 1 com a katana e o shuriken e 3
  com a ōdachi, e piscou do `hit_01` ao `hit_06`; sem golpe ainda, o `Update` lançava
  exceção a cada quadro, corrigido antes do commit. Cada acerto no boneco conta para o Ki,
  como numa luta. Com as salas do baú por objeto temporário, o E abriu cada baú e o item
  caiu à direita dele, em chão: no Mundo 2, os pés em y = 116 e x = 112, 160 e 208 (em
  y = 124 os das pontas ficavam em cima do capim); no Mundo 3, em y = 96 e x = 136 e 184,
  as colunas do Mundo 1. As posições foram aprovadas pelo Enzo em 2026-12-07, pelas
  capturas. O `git diff` depois de cada Play só mostrou o ruído conhecido da `Game.unity`,
  fora dos commits.

### CH-05 · Recompensa, saída e barra com o nome

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** CH-02, CH-03, CH-04
- **Referências:** design, seções 3 ("Recompensa do chefe", arenas) e 4 ("Barra do
  chefe").
- **Branch:** `bloco-12-recompensas-e-poderes`
- **Entrega:** o amuleto de vida do Fujin, o amuleto de Ki do Raijin e as seis moedas do
  Oni; o selo do torii queimando e a saída abrindo para o santuário; o nome de cada
  chefe na barra.
- **Critérios de aceite:**
  - a saída só abre com o chefe morto;
  - a arena do Oni não leva ao santuário: as moedas abrem o final (ou a Vitória, se o
    SF-03 for cortado).
- **Fora do escopo:** o efeito do amuleto no ninja (SA-04).
- **Plano** (o `ArenaSeal` e as suposições aprovados pelo Enzo em 2026-12-07):
  - **Chefe:** o `IBoss` (vida, nome, marca da segunda fase e o `Died` que os três já
    têm), implementado pelo `FujinBrain`, pelo `RaijinBrain` e pelo `OniBrain`, que se
    registram ao ligar e saem ao desligar. O nome fica no asset de cada chefe
    (`displayName`): "Fujin do Portão", "Raijin do Cume" e "Oni do Sanzu". O molde é o
    chefe e o lugar dele: o Fujin guarda o Mundo 1, "O Portão", e nos templos é guardião
    de portão (seção 3); o Raijin luta no cume da montanha. Descartamos "Raijin da
    Montanha", com 95 px na fonte de 9, que não cabe na barra de meia tela com a moldura,
    e "Fujin do Vento", que repete o que o nome já diz.
  - **Barra:** o `Hud` deixa de ler o `OniBrain` e lê o chefe registrado, com o nome e a
    marca da fase dele. O nome mais longo, "Fujin do Portão", mede 78 px, e o rótulo de
    hoje tem 62: o rótulo passa a 78, alinhado à direita, junto da moldura, e o vão do
    recheio cai de 88 para 72 px, para a barra continuar com 160 px, a metade da tela.
  - **Recompensa:** o `BossReward`, em cada prefab de chefe, põe a recompensa no chão,
    nos pés dele, quando a fumaça da morte começa (pela duração do clipe de morte, o dono
    dela): o `LifeAmuletPickup` no Fujin e o `KiAmuletPickup` no Raijin, variantes do
    `ItemPickup.prefab`, e o `SixCoins` no Oni. As seis moedas se pegam com o E, como os
    itens, porque fecham a história; o E abre a Vitória pelo `ShowVictory` do `GameFlow`.
    O `GameFlow` perde a ligação com a morte do Oni (o campo `oni` e a assinatura do
    `Died`) e nada mais. A arte `six_coins.png` entra em `Art/Items`, como item (pivô no
    centro, PPU 16, Point, sem compressão), e a barreira do NI-02 tem de passar.
  - **Selo:** o `ArenaSeal`, num filho da `Arena` e da `RaijinArena` que o
    `RoomBuilder` não recria. Ao começar, ele acha o chefe entre os filhos da sala, o
    `torii_seal` nos adereços e as caixas da borda de cima (`Border`) na passagem do
    torii: a sequência de caixas vizinhas que contém a coluna do selo, pela regra pura
    `PassageRun` (`Game.Core`). Com o chefe vivo, um colisor na camada `Wall` fecha o vão
    do torii. Quando o chefe morre, o selo queima: o fogo do conjunto de arte
    (`FX/Flam`, 8 quadros) toca sobre a corda enquanto ela escurece e some (0,6 s); só
    então o colisor do vão e as caixas da borda da passagem desligam. Sem chefe na sala,
    o selo fica fechado. O torii até o santuário é do MU-07.
  - **TDD** (`PassageRunTests`): (1) a passagem de um tile do Fujin sai sozinha, sem o
    recuo do altar ao lado; (2) a de três tiles do Raijin sai inteira; (3) o selo fora de
    qualquer caixa dá vazio; (4) a ordem das caixas não muda a resposta. O esqueleto
    devolve vazio: falham o 1, o 2 e o 4; o 3 passa.
  - **Prova:** em Play, a `RaijinArena` com o Raijin e a `Arena` com o Fujin por objeto
    temporário: o ninja empurrado contra o torii para no vão com o chefe vivo e passa da
    borda depois da queima; a captura do selo queimando, de cada recompensa no chão e da
    barra com cada nome; o E nas seis moedas abre a Vitória. O "Enma/Montar salas" duas
    vezes, com o `ArenaSeal` ainda nas duas arenas e o md5 dos prefabs igual na segunda
    rodada. Depois de cada Play, `git diff`.
  - **Commits:** `card CH-05: plano`, `card CH-05: chefes com nome e registro`,
    `card CH-05: barra do chefe com o nome de cada um`, `card CH-05: recompensa dos
    chefes`, `card CH-05: selo do torii queima e a saída abre` e `card CH-05: conclusão`.
- **Resultado:** no RED do `PassageRunTests`, falharam o 1, o 2 e o 4, com a lista vazia
  do esqueleto, e o 3 passou; no GREEN, a suíte passou inteira (230). As caixas da borda
  de cima, medidas nos prefabs: na `Arena`, -1,5 a 1,5 (o recuo do altar) e 6,5 (a
  passagem); na `RaijinArena`, o mesmo recuo e 5,5 a 7,5; o selo fica em 6,5 nas duas. Em
  Play, com cada arena por objeto temporário e o chefe dentro, o ninja empurrado para
  cima parou no vão do torii com o chefe vivo (y = 62,30 no Raijin e 62,24 no Fujin; o
  colisor do vão começa em 62,56) e, depois da queima, passou da borda de cima (y = 67,14
  nas duas; a borda acaba em 65,75). A queima desligou só as caixas da passagem: 3 de 7
  no Raijin e 1 de 5 no Fujin. A recompensa cai no começo da fumaça: no Fujin, com o
  clipe de morte de 1,04 s, o amuleto apareceu em +1,12 s e o chefe sumiu em +1,52 s. O E
  nas seis moedas abriu a Vitória. A barra mostrou os três nomes, a marca da fase em
  0,5 no Raijin e no Oni e nenhuma no Fujin. No `GameFlow` saíram quatro linhas e nada
  mais: o comentário e o campo `oni` (linhas 27 e 28 de `d1317cb`) e a assinatura
  `if (oni != null) oni.Died += ShowVictory;` (linhas 58 e 59); na `Game.unity`, saiu o
  campo `oni` do `GameFlow` e a referência ao `OniBrain` que só ele usava. O `Oni.prefab`,
  regravado com o `BossReward`, ganhou os campos da corrente do `SlashArc` (SA-07) com o
  valor padrão; o Oni não usa corrente. O "Enma/Montar salas" rodou duas vezes: o
  `ArenaSeal` continuou nas duas arenas, e nenhum md5 das salas nem da cena mudou, nem na
  primeira rodada. A raiz da `Arena.prefab` já era gravada desligada (antes deste card), e
  o `ArenaSeal` só começa quando a sala liga. Enquanto o Fujin não entra na arena dele
  (MU-07), a `Arena` da cena tem o Oni da demo: a morte dele queima o selo dessa arena e
  solta as moedas. O `git diff` depois de cada Play só mostrou o ruído conhecido da
  `Game.unity`, fora dos commits.

### SA-03 · Ferreiro

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** SA-02
- **Referências:** design, seções 4 ("Stats das armas", "HUD") e 5.
- **Branch:** `bloco-12-recompensas-e-poderes`
- **Entrega:** o ferreiro subindo o nível da arma equipada por moedas.
- **Critérios de aceite:**
  - o nível aparece no quadro da arma do HUD e na pausa, e a nota de Dano conta o
    ferreiro;
  - sem moedas suficientes, ou com a arma no nível máximo, nada muda.
- **Fora do escopo:** salvar o nível (SF-01).
- **Plano** (a escolha e o nível por arma aprovados pelo Enzo em 2026-12-07):
  - **Pedido:** o E abre a conversa com o ferreiro como hoje; depois das falas, ele
    oferece a forja, e a caixa mostra duas opções, "Forjar (10 moedas)" e "Agora
    não". W/S ou as setas trocam a opção, e o E ou o clique nela confirma. Com as
    moedas, ele forja e entrega com uma fala curta; sem elas, recusa, e nada muda; com
    a arma no nível máximo, diz que não há mais o que tirar daquele ferro e não
    oferece. Descartamos forjar só de falar, porque um E distraído gastaria as moedas
    que disputam com o mercador, e o segundo E para confirmar, que se confunde com o
    clique que avança a fala. A escolha fica na `DialogBox` (`Ask`), e o mestre do
    SA-06 a usa para trocar o poder.
  - **Nível por arma:** o nível fica guardado por arma; a lança pega do chão começa do
    0, e a katana largada volta com o nível dela. Descartamos o nível do ninja, que
    contradiz "na arma atual" (seção 5) e "o nível dela no ferreiro" (save), e zerar
    na troca, que pune quem experimenta a arma do baú. O nível conta no golpe normal e
    no final, na nota de Dano, e na comparação da arma no chão, cada uma com o dela.
  - **Arquivos:** `Game.Core/ForgeLevels.cs` (a regra); `PlayerStats` com o custo, o
    dano por nível e o máximo (10, 1 e 2, no asset); `PlayerController` forja e soma o
    nível no golpe; `WeaponStats` dá as notas para um dano dado; o `NpcTalk` chama, no
    fim das falas, a oferta do NPC (`INpcOffer`), e o `BlacksmithForge`, no prefab do
    ferreiro, ao lado do `NpcTalk`, é a do ferreiro, com as falas dele no prefab; a
    `DialogBox` ganha a escolha; o `Hud` mostra "+1" ou "+2" no canto do quadro da
    arma, apagado no 0; a `PauseStats` põe o nível no nome da arma ("Katana +1"); na
    `Game.unity`, as duas opções na caixa e o número no quadro. O design (seção 4, pausa)
    passa o nível do ferreiro da coluna do ninja para a da arma.
  - **TDD** (`ForgeLevelsTests`): (1) com 10 moedas e a arma no 0, a forja sobe para 1
    e deixa 0 moedas; (2) com 9 moedas, nada muda; (3) com 30 moedas e a arma no 2,
    nada muda; (4) com 25 moedas e a arma no 1, sobe para 2 e sobram 15; (5) forjar a
    katana não sobe a lança, e a katana mantém o nível; (6) o dano conta o ferreiro: a
    katana (dano 1) no nível 2 dá 3. O esqueleto não muda nada e devolve o nível 0 e o
    dano da arma: falham o 1, o 4, o 5 e o 6; o 2 e o 3 passam.
  - **Prova:** em Play, o `SafeRoom` por objeto temporário: falar com o ferreiro com
    25 moedas, forjar duas vezes (moedas 25 → 15 → 5, "+1" e "+2" no quadro, "Katana
    +2" e Dano 3 na pausa, 3 no boneco), a recusa com 5 moedas e a falta da oferta no
    nível 2; capturas. A escolha pelas teclas de verdade fica no teste do fim do bloco.
  - **Commits:** `card SA-03: plano`, `card SA-03: regra do ferreiro`, `card SA-03: o
    ninja golpeia com o nível da arma`, `card SA-03: o ferreiro oferece a forja` e
    `card SA-03: conclusão`.
- **Resultado:** RED com o esqueleto que não muda nada e devolve o nível 0 e o dano da
  arma: falharam o 1, o 4, o 5 e o 6, e passaram o 2 e o 3, como previsto; GREEN com a
  suíte inteira em 241. O `NpcPrefabTests` ganhou a barreira da forja no prefab do
  ferreiro, que a reimportação da arte apagaria como apagaria o `NpcTalk` (242).
  Na tela, duas medidas mudaram o desenho. A fala da oferta encurtou para "Esse ferro é
  fraco. Me dê 10 moedas.": com o "Como você." do rascunho do design, ela quebrava em
  duas linhas e cobria a primeira opção. E as opções e o "+N" têm 12 px de altura, a da
  linha da fonte: com 11, o `Text` não desenhava a linha. A resposta pelo E sai no quadro
  seguinte, porque no mesmo quadro o ninja religado leria o mesmo E e abriria a conversa
  de novo.
  Em Play, a `SafeRoom` por objeto temporário, com a conversa aberta pelo `Interact` e a
  resposta pelo `Choose`: com 25 moedas, a primeira forja deixou 15 e o "+1" no quadro, e
  a segunda deixou 5 e o "+2"; no nível 2, o ferreiro disse "Esse ferro já deu tudo o que
  tinha." sem as opções; a pausa mostrou "Katana +2" com 3 quadradinhos de Dano; o golpe
  da katana pelo clique do mouse do Input System, com a Game view em foco, pôs 3 em cima
  do boneco, sem gastar Ki; com a lança, ainda no 0, e as 5 moedas, ele recusou ("Sem
  moedas, sem ferro."), e nada mudou; o "Agora não" fechou a caixa com as moedas intactas
  e devolveu o ninja. Capturas em `Temp/Captures`: `SA-03_pergunta`, `SA-03_forja_1`,
  `SA-03_nivel_maximo`, `SA-03_pausa`, `SA-03_boneco` e `SA-03_recusa`. A escolha pelas
  teclas de verdade fica no teste do fim do bloco. O `git diff` depois de cada Play só
  mostrou o ruído conhecido da `Game.unity`, fora dos commits.

### SA-06 · Fūton e Raiton

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** SA-02, CH-03
- **Referências:** design, seção 4 ("Poderes") e 5.
- **Branch:** `bloco-12-recompensas-e-poderes`
- **Entrega:** o mestre ensinando o Fūton depois do Fujin e o Raiton depois do Raijin, e
  trocando o poder de ataque entre o shuriken e o Raiton.
- **Critérios de aceite:**
  - o Fūton empurra os inimigos em volta e apaga os projéteis perto, sem dano, com o
    empurrão que já existe;
  - o Raiton cai no ponto do cursor, com o círculo e o raio do Raijin;
  - os dois gastam Ki, e a troca só acontece no santuário.
- **Fora do escopo:** salvar o poder escolhido (SF-01).
- **Plano:**
  - **Como o mestre sabe:** a `BossReward`, que já escuta a morte de cada chefe para
    soltar a recompensa, grava no `RunProgress` qual guardião caiu (um campo novo no
    prefab: Fujin, Raijin ou Oni). O `RunProgress` guarda também os poderes, porque o
    Renascer recarrega a cena e o que o mestre ensinou vale a partida inteira; o menu
    zera os dois, como zera o resto. Descartamos o mestre perguntar à cena se o chefe
    está morto, porque a arena do Fujin e a do Raijin só entram na cena com o MU-07, e
    perguntar ao `GameFlow`, que é do Miguel e mudaria além do mínimo. O `GameFlow`, o
    `RoomBuilder` e o `RoomController` não mudam.
  - **O mestre:** depois das falas dele, ensina um poder por conversa: o Fūton, se o
    Fujin caiu e ele ainda não o ensinou; senão, o Raiton, se o Raijin caiu. Com o
    Raiton aprendido, ele pergunta, com a escolha da `DialogBox` (SA-03), qual poder vai
    no botão direito: "Raiton" ou "Shuriken". Ensinar não troca o poder do botão direito:
    a troca é sempre uma escolha. As falas não escrevem "Fūton", porque a fonte não tem
    o "ū" (conferido no `NormalFontCharset.txt` em 2026-12-07).
  - **Raiton, no botão direito:** gasta 2 Ki; o círculo do Raijin aparece no ponto do
    cursor, e 0,3 s depois cai o raio dele, com dano 3 em quem estiver no círculo de raio
    1, na camada Enemy. Cada raio é uma cópia do `CircleStrike` do ninja, para dois raios
    seguidos não dividirem o mesmo círculo.
  - **Fūton, no Shift esquerdo:** gasta 1 Ki; empurra os inimigos comuns num raio de 3
    com o empurrão do golpe (o do `EnemyBrain`, agora num método `Push`, sem o piscar
    branco do dano) e apaga os projéteis que miram o ninja nesse raio; sem dano. O
    redemoinho do Fujin toca nos pés do ninja. Os chefes e o boneco não saem do lugar,
    como o tanque. Antes de aprendido, o Shift não faz nada.
  - **Sem Ki:** os dois são recusados como o shuriken, com o Ki piscando no HUD.
  - **Controles:** a ação `Dodge` no `GameInput`, no Shift esquerdo; no `ControlsPanel`
    (o prefab da pausa e do painel da Sala 1), a linha "Esquiva" com a tecla Shift,
    depois do Dash, com o recorte novo do Shift na folha das teclas. "Esquiva" é o nome
    do espaço no design, como "Poder" é o do botão direito.
  - **Números** (design, seção 5, no `PlayerStats`): Raiton 2 Ki, 0,3 s, dano 3, raio 1;
    Fūton 1 Ki, raio 3, e o empurrão 3 vezes o do golpe (escolha minha: com 1 vez, o
    inimigo anda 0,6, e a lufada não abriria espaço).
  - **Arquivos:** `Game.Core/KiMeter.cs` (`TrySpend(int)`) e `Game.Core/PowerBook.cs`
    (o que o mestre ensina e o que vai no botão direito), com `KiMeterTests` e
    `PowerBookTests`; `RunProgress`, `BossReward` e os prefabs dos três chefes;
    `PlayerController` e `PlayerStats`; `EnemyBrain` (`Push`); `Projectile` (apagar
    perto); `MasterTeaching` no prefab do mestre, com a barreira no `NpcPrefabTests`;
    `GameInput`, `ControlsPanel.prefab`, a folha das teclas e, na `Game.unity`, o
    `CircleStrike` do Raiton no ninja. O design (seções 4 e 5) ganha a tecla e a regra do
    mestre.
  - **TDD:** no `KiMeterTests`, (1) com 2 cargas, gastar 2 deixa 0; (2) com 1 carga,
    gastar 2 é recusado e deixa 1. No `PowerBookTests`, (3) sem chefe vencido, nada a
    ensinar; (4) com o Fujin vencido, o Fūton; (5) com os dois vencidos e nada
    aprendido, o Fūton primeiro; (6) com o Fūton aprendido e o Raijin vencido, o Raiton;
    (7) sem o Raiton, escolher o Raiton é recusado e fica o shuriken; (8) com o Raiton,
    escolher o Raiton e depois o shuriken troca as duas vezes. O esqueleto recusa todo
    gasto, não ensina nada e recusa toda escolha: falham o 1, o 4, o 5, o 6 e o 8, e
    passam o 2, o 3 e o 7.
  - **Prova:** em Play, a `SafeRoom` e as arenas por objeto temporário: o Fujin morto
    pelo `TakeDamage`, e o mestre ensina o Fūton; o Shift com inimigos e uma bola de fogo
    em volta (Ki de 3 para 2, os inimigos a mais de 3 do ninja, a bola apagada); o Raijin
    morto, e o mestre ensina o Raiton e troca; o botão direito no boneco (Ki 2 a menos,
    círculo, raio e o 3 no boneco); a troca de volta para o shuriken; capturas. As teclas
    de verdade ficam no teste do fim do bloco. Depois do Play, `git diff`.
  - **Commits:** `card SA-06: plano`, `card SA-06: regras do Ki e do mestre`, `card SA-06:
    Raiton e Fūton no ninja`, `card SA-06: o mestre ensina e troca` e `card SA-06:
    conclusão`.
- **Resultado:** RED com o esqueleto que recusa todo gasto, não ensina nada e recusa toda
  escolha: falharam o 1, o 4, o 5, o 6 e o 8, e passaram o 2, o 3 e o 7, como previsto;
  GREEN com a suíte inteira em 254. A barreira do mestre no `NpcPrefabTests` falhou antes
  de o `MasterTeaching` entrar no prefab, com a mensagem dela, e a suíte fechou em 255.
  Em Play, com a `SafeRoom` temporária: o Fūton gastou 1 Ki (de 3 para 2), apagou a bola
  de fogo a menos de 3 e deixou a de longe, e levou a chama laranja de 1,50 para 3,11 do
  ninja em 0,2 s; o kappa, que é o tanque, não saiu do lugar, como manda o empurrão do
  golpe (`SA-06_futon`). O Raiton gastou 2 Ki (de 3 para 1); aos 0,15 s o boneco ainda
  não tinha levado nada, e o raio o acertou aos 0,30 s, com o 3 por cima
  (`SA-06_raiton_circulo`, `SA-06_raiton_dano`). Sem chefe vencido, o mestre só fala;
  com o Fujin morto pelo `TakeDamage`, ensina o Fūton e não pergunta
  (`SA-06_mestre_futon`); com o Raijin, ensina o Raiton e pergunta (`SA-06_mestre_troca`,
  `SA-06_mestre_pergunta`); "Raiton" pôs o Raiton no botão direito, e, na conversa
  seguinte, sem repetir a lição, "Shuriken" o trouxe de volta. As capturas estão em
  `Temp/Captures`. O `git diff` depois de cada Play só mostrou o ruído conhecido da
  `Game.unity`, fora dos commits.
  No editor, o teclado e o botão do mouse enfileirados pelo Input System mudam o estado
  da tecla, mas não disparam as ações do jogo, nem com a entrada mandada sempre para a
  Game view; por isso o Fūton e o Raiton foram chamados por reflexão, e o Shift e o botão
  direito de verdade ficam no teste com entrada real do fim do bloco. Pelo mesmo motivo,
  a mira ficou no canto da tela, e o raio caiu ali, com o boneco posto embaixo dele.

### IN-08 · Ataque dos três ninjas na abertura

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** IN-06
- **Referências:** design, seção 7 (itens 1 e 2); `Settings/Opening.asset`; Resultado do
  IN-06.
- **Branch:** `bloco-12-recompensas-e-poderes`
- **Entrega:** na emboscada da abertura, os três ninjas aparecem atacando ao mesmo tempo.
- **Por que** (achado no IN-06, em 2026-12-05): os passos de ataque começam quando o
  ninja de baixo chega (0,84 s); os dois dos lados, mais longe, ainda andam, e chegam em
  1,79 s. Ao chegar, o `MoveActor` do `CutscenePlayer` toca o parado, que apaga o ataque
  deles. Na captura do quadro do ataque, só o de baixo ataca. Já era assim antes do
  IN-06.
- **Critérios de aceite:**
  - no quadro do ataque, os três estão na pose de ataque virada para o ninja;
  - o console fica sem erro.
- **Fora do escopo:** mudar a história da abertura.
- **Plano:**
  - **Medido** (2026-12-07, no `CutscenePlayer` da cena, `walkSpeed` 2,5): o enemy1 e o
    enemy2 andam 4,478 cada, em 1,791 s, e o enemy3 anda 2,100, em 0,840 s.
  - **O roteiro espera o último:** no `Opening.asset`, o enemy3 e o enemy1 andam sem
    esperar, e o passo que espera é o do enemy2, o mais longe junto com o enemy1. O
    ataque sai quando os três já chegaram, 0,95 s depois de antes; a história não muda.
  - **O parado não apaga a pose:** o enemy1 e o enemy2 chegam no mesmo quadro, e a ordem
    das corrotinas nesse quadro não é garantida; o parado do enemy1 ainda apagaria o
    ataque pedido no mesmo quadro. O `CutscenePlayer` passa a anotar quem está andando e
    quem ganhou uma pose do roteiro no caminho (`CutsceneWalks`, no `Game.Core`): ao
    chegar, o parado só toca se o roteiro não pediu outra animação para o ator. Pelo
    estado do Animator não dá: o `Play` só troca o estado no quadro seguinte.
  - **Descartado:** só a regra do parado, porque os dois dos lados atacariam deslizando
    por 0,95 s; e só o roteiro, com uma espera de um quadro depois do último passo, porque
    funcionaria pela coincidência das distâncias e quebraria calado se um ninja mudasse
    de lugar.
  - **Arquivos:** `Game.Core/CutsceneWalks.cs` e `CutsceneWalksTests`; `CutscenePlayer`;
    `Settings/Opening.asset`. O `GameFlow`, o `RoomBuilder` e o `RoomController` não
    mudam.
  - **TDD:** (1) andou e chegou sem pose no caminho: toca o parado; (2) com uma pose
    pedida no caminho, chegar não toca o parado; (3) a pose pedida antes de começar a
    andar não vale para a caminhada nova; (4) a pose de um ator não segura o parado do
    outro. O esqueleto devolve sempre "toca o parado", como hoje: falha só o 2.
  - **Prova:** em Play, a abertura do começo; no quadro em que o ataque começa e 0,1 s
    depois, os três Animators no estado de ataque virado para o ninja
    (`attack_right`, `attack_left`, `attack_up`), com a captura `IN-08_ataque`; console
    sem erro; `git diff` depois do Play.
  - **Commits:** `card IN-08: plano`, `card IN-08: regra do parado na chegada`, `card
    IN-08: os três atacam juntos` e `card IN-08: conclusão`.
- **Resultado:** RED com o esqueleto que devolve sempre "toca o parado": falhou só o 2,
  e passaram o 1, o 3 e o 4, como previsto; GREEN com a suíte inteira em 259.
  Em Play, a abertura do começo: 0,1 s e 0,4 s depois do ataque pedido, o enemy1 está em
  `attack_right` em (-1,9; 0,2), o enemy2 em `attack_left` em (1,9; 0,2) e o enemy3 em
  `attack_up` em (0; -1,9), os três no ponto de chegada e virados para o ninja
  (`IN-08_ataque`, em `Temp/Captures`, tirada no clarão vermelho que o roteiro toca no
  mesmo quadro). No quadro do pedido, só o enemy1 já aparecia no ataque, porque o `Play`
  do Animator só troca o estado no quadro seguinte. Console sem erro; o `git diff` depois
  do Play só mostrou o ruído conhecido da `Game.unity`, fora dos commits.

### NI-08 · HUD com tudo cheio e a arma no canto

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** NI-06, SA-04
- **Referências:** design, seção 4 ("HUD" e "Arma no chão").
- **Branch:** `bloco-12-recompensas-e-poderes`
- **Entrega:** com 6 corações e 5 cargas de Ki, as cargas aparecem inteiras; com a arma no
  chão no canto de cima à esquerda, a comparação fica ao lado dela, e o ícone do E não
  cobre as moedas.
- **Por que** (achado jogando o Bloco 7, em 2026-12-06): com os dois amuletos, o quadro
  da arma anda para a direita com os corações, e a metade de cima da 5ª carga de Ki fica
  embaixo dele; com a ōdachi no canto de cima à esquerda da Sala 1, a comparação foge do
  HUD e aparece a uns 10 tiles da arma, sobre o portão, e o ícone do E cobre a contagem
  de moedas.
- **Critérios de aceite:**
  - captura com 6 corações e 5 cargas de Ki, todas à vista;
  - captura com a arma no canto de cima à esquerda, a comparação ao lado dela e as moedas
    à vista.
- **Fora do escopo:** o nível do ferreiro no quadro da arma (SA-03).
- **Plano:**
  - **Medição** (2026-12-07, em Play, com a `Room1` por objeto temporário, o amuleto de
    vida, o de Ki e as Contas de Oração): no Canvas de 320×180, os corações começam em x 4
    e andam 17 px cada; o quadro da arma vai para x 108 com 6 corações e desce de y 2 a
    31 (katana). As cargas de Ki ficam na linha dos onigiris (y 22 a 38), depois dos 2
    onigiris, e com 5 vão de x 42 a 127: a 5ª (x 110 a 126) fica embaixo do quadro. Com a
    ōdachi no chão de cima à esquerda, o texto da comparação encosta nos corações, e a
    regra de hoje o empurra para a direita de cada parte do HUD, uma depois da outra, até
    x 185, em cima do portão. O ícone do E (tela de 1280×720: x 27 a 63, y 517 a 561)
    cai sobre a linha das moedas (x 16 a 256, y 520 a 560), e a moeda do HUD, que é
    desenhada por cima do mundo, o corta.
  - **Quadro da arma:** fica depois do que acabar mais à direita entre os corações e as
    cargas de Ki, porque ele desce até a linha delas. Com 5 corações e 3 cargas, ele anda
    4 px para a direita (de 91 para 95): a 3ª carga já encostava 1 px na borda dele.
    Descartamos levar as cargas para outra linha, porque embaixo dos onigiris ficam as
    moedas e a linha nova cobriria mais tela.
  - **Comparação e ícone do E:** cada um tenta o lugar de hoje, em cima do objeto; se
    encostar no HUD, vai para o lado direito do objeto, na altura dele, e desce até sair
    de baixo das partes do HUD que ainda tocar. O E vai primeiro, e a comparação começa
    depois dele quando ele também foi para o lado. Descartamos continuar empurrando para
    a direita, que é o defeito, e mandar para baixo do objeto, onde cobriria o ninja, que
    quase sempre chega pela frente da arma; do lado, ele pode cobrir o ninja só quando o
    ninja está à direita, e por um instante.
  - **Arquivos:** `Game.Core/HudPlacement.cs` (a regra, com um retângulo próprio, porque
    o `Game.Core` não usa o Unity) e `HudPlacementTests`; o `Hud` usa a regra para a
    comparação e para o E e põe o quadro depois das cargas; o `Interactable` expõe o
    ícone e guarda o lugar dele em cima; a linha das cargas entra no `keepClear` da
    `Game.unity`. O design (seção 7, HUD; seção 4, arma no chão) ganha as duas regras.
  - **TDD** (`HudPlacementTests`): (1) com o lugar de cima livre, fica em cima; (2) se o
    lugar de cima encosta no HUD e o do lado está livre, vai para o lado; (3) se o do lado
    encosta numa parte, desce até ficar a margem abaixo dela; (4) com duas partes
    empilhadas, dadas da de baixo para a de cima, desce até sair das duas. O esqueleto
    devolve sempre o lugar de cima: falham o 2, o 3 e o 4, e o 1 passa.
  - **Prova:** as duas capturas do card em Play, com a `Room1` temporária e a ōdachi no
    canto de cima à esquerda, mais a captura de antes, já feita (`NI-08_antes` e
    `NI-08_antes_arma`). Depois do Play, `git diff`.
  - **Commits:** `card NI-08: plano`, `card NI-08: regra do lugar livre do HUD`, `card
    NI-08: HUD com tudo cheio e a arma no canto` e `card NI-08: conclusão`.
- **Resultado:** RED com o esqueleto que devolve sempre o lugar de cima: falharam o 2, o
  3 e o 4, os três recebendo o lugar de cima, e o 1 passou, como previsto; GREEN com a
  suíte inteira em 246. A linha das cargas passou a ter a largura das cargas, porque no
  `keepClear` os 120 px fixos dela iriam até x 162 e tirariam a comparação de lugares
  livres.
  Em Play, com a `Room1` temporária, 6 corações e 5 cargas cheias: as cargas vão de x 42
  a 127, e o quadro foi para x 129, com a 5ª inteira à vista (`NI-08_cheio`). Com a ōdachi
  no chão de cima à esquerda e o ninja ao lado dela, o ícone do E foi para o lado direito
  da arma (tela de 1280×720: x 85 a 121, y 453 a 497, abaixo da linha das moedas), as
  moedas ficaram à vista, e a comparação começou 4 px depois do E e desceu até sair de
  baixo da linha das moedas (`NI-08_arma_no_canto`). Com a arma no meio da sala, o E e a
  comparação continuaram em cima dela, como antes (`NI-08_arma_no_meio`). As capturas de
  antes são `NI-08_antes` e `NI-08_antes_arma`, todas em `Temp/Captures`. O `git diff`
  depois do Play só mostrou o ruído conhecido da `Game.unity`, fora dos commits.

### CH-06 · Fujin e Oni ordenados pelo pivô

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** CH-02, CH-04
- **Referências:** Resultado do CH-03; `Prefabs/Fujin.prefab`, `Prefabs/Oni.prefab` e
  `Prefabs/Raijin.prefab`.
- **Branch:** `bloco-12-recompensas-e-poderes`
- **Entrega:** o Fujin e o Oni ficam na frente dos objetos da arena que estão atrás deles,
  em todos os quadros, como o Raijin.
- **Por que** (achado no CH-03, em 2026-12-06): os objetos das arenas ordenam pelo pivô, e
  os chefes pelo centro do sprite. Nos quadros altos do slam (96×80 px), o centro do Raijin
  subia acima do pivô do santuário, e ele sumia atrás da escada; o prefab do Raijin passou
  a ordenar pelo pivô (os pés). O Fujin e o Oni ainda ordenam pelo centro; não se conferiu
  se algum quadro deles some atrás do torii, dos pilares ou das bandeiras.
- **Critérios de aceite:**
  - captura do Fujin e do Oni no quadro mais alto de cada golpe, encostados no objeto mais
    próximo da arena, na frente dele;
  - o console fica sem erro.
- **Fora do escopo:** os inimigos comuns; se algum deles sumir atrás de um objeto, é
  outro card.
- **Plano:**
  - **Mudança:** o `SpriteRenderer` do corpo do Fujin e o do Oni, na raiz de cada
    prefab, passam a ordenar pelo pivô (os pés), como o do Raijin. Os redemoinhos do
    Fujin e o efeito do golpe do Oni ficam como estão: o card é do corpo dos chefes.
    Sem lógica nova, sem TDD; a prova são as capturas.
  - **Quadros:** o mais alto de cada golpe, medido pela linha opaca mais alta do PNG
    acima do pivô: no Fujin, o `gust_02` (4,31), o `whirlwind_cast_00` (3,88) e o
    `blade_cast_00` (3,88); no Oni, o `club_raise_03` (4,56) e o `sweep_00` (3,25).
  - **Prova:** em Play, a `Arena` com o Fujin e a `SanzuArena` com o Oni por objeto
    temporário, com o cérebro e o Animator desligados e o quadro posto à mão. O objeto
    mais alto perto da luta: um pilar da `Arena` e uma lanterna azul da `SanzuArena`.
    Os pés do chefe ficam meio tile à frente do pivô do objeto, por cima dele na
    horizontal: pelo centro do sprite (1,75 a 2,25 acima dos pés), o chefe ficaria
    atrás, e por isso a posição separa o antes do depois. Uma captura por quadro com o
    pivô, e uma por chefe com o centro posto de volta só no Play, para mostrar o antes.
    Depois do Play, `git diff`.
  - **Commits:** `card CH-06: plano`, `card CH-06: Fujin e Oni ordenados pelo pivô` e
    `card CH-06: conclusão`.
  - **O ninja** (pedido do Enzo em 2026-12-07, depois da conclusão): conferir se ele
    ordena pelo pé. A prova é a mesma: o quadro mais alto do ninja, medido pelo PNG,
    meio tile à frente do pilar da `Arena`, com o pivô e com o centro no corpo, só no
    Play. Commits: `card CH-06: plano com o ninja` e `card CH-06: conclusão com o ninja`.
- **Resultado:** a mudança é uma linha em cada prefab (`m_SpriteSortPoint` de 0 para 1),
  e nenhuma instância a sobrescreve. Em Play, o Fujin com os pés meio tile à frente do
  pivô de um pilar da `Arena`, e o Oni meio tile à frente de uma lanterna azul da
  `SanzuArena`, os dois na mesma camada e ordem do objeto: com o pivô, o `gust_02`, o
  `whirlwind_cast_00` e o `blade_cast_00` do Fujin e o `club_raise_03` e o `sweep_00` do
  Oni ficaram na frente do objeto; com o centro posto de volta só no Play, o pilar e a
  bandeira passaram na frente do `gust_02`, e a lanterna, na frente do `club_raise_03`.
  A fita das pilastras, marcada `acima` no texto da arena, continua por cima do chefe,
  como foi desenhada. O `git diff` depois do Play só mostrou o ruído conhecido da
  `Game.unity`, fora dos commits.
  O ninja já ordena pelo pé: a raiz dele tem um `SortingGroup`, que ordena o corpo, a
  arma na mão e o efeito de comer juntos pela posição da raiz, nos pés; o ponto de
  ordenação do sprite do corpo só vale dentro do grupo. O quadro mais alto dele é o
  `jump_right` (o desenho sobe 2,06 acima do pé; o centro do sprite, 0,88). Com os pés
  meio tile à frente do pé do pilar e o centro do sprite acima dele (60,63 contra
  60,25), o ninja ficou na frente do pilar com o pivô e também com o centro, e por
  isso o campo do corpo na `Game.unity` ficou como estava.

## Bloco 13 — Fluxo e save (Miguel)

### MU-07 · Os três mundos no fluxo

- **Estado:** CONCLUÍDO · **Responsável:** Miguel · **Depende de:** MU-02, MU-03, MU-04,
  IN-05
- **Referências:** design, seções 3 ("Mundos", "Entrar num mundo", "Onde se renasce",
  salas e inimigos de cada mundo) e 8 ("Mundos em asset").
- **Branch:** `bloco-13-fluxo-e-save`
- **Entrega:** um asset por mundo, com as salas em ordem e a mistura de inimigos de cada
  sala, e o `GameFlow` levando do Mundo 1 ao Mundo 3, passando pelo santuário.
- **Critérios de aceite:**
  - cada mundo abre com o nome dele na tela;
  - morrer volta ao começo do mundo, com as salas do zero e o chefe vencido continuando
    vencido;
  - jogar do menu ao Oni, passando pelos três mundos.
- **Fora do escopo:** o save (SF-02).
- **Plano:**
  - *Mundo atual:* `Core/WorldProgress.cs` diz em que mundo o ninja está pelos chefes
    vencidos (o `RunProgress` já guarda): sem o Fujin, o Mundo 1; com o Fujin, o 2; com o
    Raijin também, o 3. Renascer volta ao começo dele, e o chefe vencido continua vencido
    sem guardar mais nada. TDD em `WorldProgressTests.cs`.
  - *Salas em jogo:* o `GameFlow` recebe os três `WorldDefinition` e monta, ao entrar num
    mundo, as salas do asset, encaixadas pelo `WorldLayout` com o texto de cada uma, como
    o `PlaceWorld` fazia na cena; renascer recarrega a cena e as salas voltam do zero. A
    `Game.unity` perde as instâncias do Mundo 1 e o Oni da demo, e o `RoomBuilder` perde o
    `PlaceWorld`, que encaixava um mundo só na cena.
  - *Santuário:* passar pela borda de cima da arena, que o selo do Enzo abre quando o chefe
    morre, leva ao santuário com o fade e "Santuário de Jizō" na tela; a saída dele, o
    torii da direita, leva ao mundo seguinte com o nome dele. Depois do Oni, a Vitória
    abre pelas seis moedas (CH-05).
  - *Chefes e inimigos:* o Fujin entra na `Arena`, em (0; 0,5) da sala; o Raijin na
    `RaijinArena`, em (0; −0,5); o Oni na `SanzuArena`, em (0; 0,25), o pixel (160, 84)
    do MU-04. Os inimigos de cada sala seguem as tabelas da seção 3 (a Sala 2 do Mundo 1
    troca o `Monk2` pela lanterna), em tiles de chão livres, longe da entrada; o
    `RoomBuilder` confere que cada um está no chão.
  - *Prova:* o RED e o GREEN do `WorldProgress`; no jogo, entrar em cada mundo com o nome
    na tela, a passagem da arena ao santuário e dele ao mundo seguinte, e renascer no
    começo do mundo em que se morreu.
  - *Commits:* `card MU-07: plano`; `card MU-07: mundo atual pelos chefes vencidos`;
    `card MU-07: três mundos e o santuário no fluxo`; `card MU-07: chefes e inimigos nas
    salas`, que muda o estado para CONCLUÍDO.
- **Resultado:** o `WorldProgress` saiu do RED (os dois casos de chefe vencido davam 0) para
  o GREEN, 262 de 262. Em Play, do tribunal: "O Portão" na tela e as cinco salas do Mundo
  1 montadas nas mesmas posições que a cena tinha; com o Fujin vencido na `Arena`, a borda
  de cima levou ao santuário com "Santuário de Jizō", e o torii da direita a "A Montanha",
  com as cinco salas do Mundo 2. Recarregar a cena com o Fujin vencido, como faz o
  "Renascer", montou o Mundo 2 do começo. Com o Fujin e o Raijin vencidos, a cena montou o
  Mundo 3; o Oni da `SanzuArena` soltou as seis moedas onde caiu, e pegá-las abriu a
  Vitória. A passagem do Mundo 2 ao 3 pelo santuário não foi jogada: é o mesmo código da
  do 1 ao 2.
  Inimigos, pelas tabelas da seção 3: Sala 2 do Mundo 1, 2 tengus e a lanterna no lugar
  do `Monk2`; Sala 3, kappa e 2 lanternas; Mundo 2, `Monk2` ×2 e lanterna verde, kappa
  vermelho e `Monk2` ×2, e `Monk2`, lanterna verde, kappa vermelho e 2 chamas laranja;
  Mundo 3, esqueleto de jingasa, ronin e 2 caveiras azuis, esqueleto demônio, caveira e
  2 almas, e esqueleto demônio, de kabuto, ronin, caveira e 2 almas. Cada um num tile de
  chão com os quatro vizinhos livres, a 6 tiles ou mais da entrada, espalhados a partir do
  meio da sala; o `RoomBuilder` remontou as salas sem aviso de inimigo fora do chão.
  Achados: o painel dos controles guardava a `Room1` da cena, que saiu, e quebrava a cada
  quadro; passou a perguntar ao `GameFlow` se a sala atual é a primeira do Mundo 1. O
  ninja já ordena pelo pé pelo `SortingGroup` (CH-06); pôr o pivô no corpo dele trocaria a
  ordem entre o corpo e a katana na mão, que têm a mesma ordem no grupo, e foi desfeito.
  O `git diff` depois de cada Play só mostrou o que o card mudou.

### SF-02 · Salvar no altar e Continuar

- **Estado:** CONCLUÍDO · **Responsável:** Miguel · **Depende de:** SF-01, SA-01, SA-03,
  SA-06
- **Referências:** design, seções 3 ("Sala segura", "Game Over", "Onde se renasce",
  "Salvar") e 4 ("Cura").
- **Branch:** `bloco-13-fluxo-e-save`
- **Entrega:** o altar de Jizō salvando e devolvendo os onigiris; "Continuar" no menu.
- **Critérios de aceite:**
  - "Continuar" começa no santuário com o que foi salvo, e fica desligado sem save;
  - morrer zera as moedas e volta à katana: só passa o que o altar salvou;
  - salvar, fechar o jogo, abrir e continuar com tudo igual;
  - a gravação é atômica: grava num arquivo temporário e só troca pelo save depois de
    completo, para uma queda no meio não apagar o progresso (achado no SF-01, em
    2026-12-06);
  - ao aplicar o save, os equipáveis entram na ordem salva, que é a ordem dos espaços, e
    na troca seguinte sai o do primeiro espaço: o save não guarda qual entrou primeiro
    (achado no SF-01, em 2026-12-06).
- **Fora do escopo:** —
- **Plano:**
  - *Gravar atômico:* `Core/AtomicFile.cs` grava o texto num `.tmp` ao lado do save e só
    depois troca um pelo outro (`File.Replace`, ou `File.Move` quando ainda não há save);
    o `SaveFile.Write` passa a usá-lo. TDD em `AtomicFileTests.cs`: grava um save novo;
    regrava por cima com o texto novo inteiro; não sobra o `.tmp`.
  - *Do save para o jogo:* o `PowerBook` diz os poderes pelo nome e volta deles; o
    `ForgeLevels` aceita o nível salvo de uma arma, até o máximo; o `WorldProgress` diz
    quais guardiões caíram antes de um mundo, o inverso do `Current`. TDD em
    `SaveRestoreTests.cs`.
  - *Catálogo:* um asset `SaveCatalog` com as armas e os itens, que o menu e a cena leem
    para achar o asset pelo nome; o ninja passa a guardar quais amuletos pegou.
  - *Altar:* o `JizoAltar`, no `jizo_shrine`, grava com o E o nome, a arma e o nível
    dela, as moedas, os equipáveis na ordem dos espaços, os amuletos, os poderes, o
    poder de ataque e o mundo seguinte; devolve os onigiris e diz "Jizō guarda o caminho
    que você já andou.". O save fica também no `RunProgress`, para o renascer.
  - *Renascer:* a cena aplica no `Start` o save da partida: a arma e o nível, as moedas,
    os equipáveis na ordem salva (na troca seguinte sai o do primeiro espaço), os
    amuletos e a vida cheia. Sem save na partida, o ninja volta à katana sem moedas,
    como hoje.
  - *Continuar:* um botão no menu, abaixo de "Nova jornada", desligado sem save; lê o
    arquivo, marca os guardiões vencidos pelo mundo salvo, o nome e os poderes, e abre a
    `Game` direto no santuário, sem abertura e sem tribunal.
  - *Prova:* o RED e o GREEN; no jogo, salvar no altar, pegar moedas, morrer e voltar com
    o que foi salvo e sem as moedas de depois; ir ao menu, "Continuar" ligado e começar
    no santuário com tudo igual; sem save, "Continuar" desligado.
  - *Commits:* `card SF-02: plano`; `card SF-02: gravação atômica e o save de volta ao
    jogo`; `card SF-02: altar salva e devolve os onigiris`; `card SF-02: continuar no
    menu`, que muda o estado para CONCLUÍDO.
- **Resultado:** no RED, 9 dos 12 casos novos falharam com os esqueletos: os 3 da gravação,
  os 2 do ferreiro, os 2 do `PowerBook` com o save e os Mundos 2 e 3. Passaram já no RED o
  shuriken mantido sem o Raiton, o Mundo 1 e a ordem dos equipáveis, que só documenta o que
  o `EquipmentSlots` já fazia. GREEN: 280 de 280.
  Em Play: sem save, "Continuar" desligado e meio apagado (o botão troca de sprite e não
  tem o de desligado). No santuário, com a lança +1, 12 moedas, bandana e tabi, o amuleto
  de vida, o Fūton e um onigiri a menos, o E achou o altar, a fala saiu com o desenho do
  altar no retrato, os onigiris voltaram a 2 e o save ficou no disco, sem o `.tmp`. Depois
  de salvar, 5 moedas a mais e a odachi na mão; renascer voltou pelo tribunal com a lança
  +1, 12 moedas, bandana e tabi, o amuleto, vida 6/6, o Fūton e o Mundo 2, e na troca
  seguinte saiu a bandana, do primeiro espaço. No menu, com os estáticos zerados,
  "Continuar" leu o arquivo, abriu o santuário com tudo igual e o ninja no controle, e a
  saída levou a "A Montanha".
  Achados: o ninja guardava só a soma dos amuletos, e passou a guardar quais pegou; o
  santuário saiu de (−90; 0), onde o SF-03 pôs a margem do final, para (−120; 0). O save
  do teste foi apagado no fim. Não conferido: o jogo construído fechado e aberto de novo
  (o editor lê o mesmo arquivo) e o navegador, onde o `File.Replace` não foi testado.

### SA-05 · Mercador (abaixo da linha de corte)

- **Estado:** CONCLUÍDO · **Responsável:** Miguel · **Depende de:** SA-02, SA-04
- **Referências:** design, seções 3 ("O mercador"), 4 ("Como se ganha cada coisa") e 5.
- **Branch:** `bloco-13-fluxo-e-save`
- **Entrega:** o tanuki vendendo as Contas de Oração no Mundo 2 e, no Mundo 3, a que
  faltar entre a Máscara de Oni e as Contas.
- **Critérios de aceite:**
  - comprar gasta as moedas e põe o item no chão, como o baú;
  - sem moedas suficientes, nada muda.
- **Fora do escopo:** —
- **Plano:**
  - *O que vende:* `Core/MerchantStock.cs` diz o item pelo mundo (contado de 1) e pelo que
    o ninja tem nos espaços: no Mundo 1, nada; no 2, as Contas, se ele não as tem; no 3, as
    Contas, se ele não as tem, e senão a Máscara, se não a tem. Sem as duas, as Contas vêm
    primeiro: a Máscara ainda sai do baú do Mundo 3. TDD em `MerchantStockTests.cs`.
  - *A venda:* o `MerchantOffer`, ao lado do `NpcTalk` no prefab do tanuki, pergunta depois
    das falas, como a forja; "Comprar" gasta 15 moedas no Mundo 2 e 20 no 3 (seção 5) e
    põe o item no chão, na frente dele, com o `ItemPickup` do baú. Sem moedas, nada muda.
    Vendido, ele não vende de novo na mesma visita.
  - *Prova:* o RED e o GREEN; no jogo, comprar as Contas com 15 moedas e pegá-las do chão,
    e tentar com menos.
  - *Commits:* `card SA-05: plano`; `card SA-05: o que o mercador vende`; `card SA-05:
    mercador vende`, que muda o estado para CONCLUÍDO.
- **Resultado:** no RED, os 3 casos em que ele vende falharam com o esqueleto; os 3 de
  nada a vender passaram. GREEN: 286 de 286. Em Play, entrando pelo "Continuar" com o
  Mundo 2: com 14 moedas, "Comprar" não gastou nada nem pôs item no chão; com 15, a
  pergunta saiu com o nome e o preço, as moedas foram a 0 e as Contas caíram na frente do
  tanuki; o E as achou e elas entraram no primeiro espaço; a conversa seguinte terminou
  sem pergunta. A resposta da escolha entra um quadro depois do clique, como na forja.
  Não conferido em Play: o Mundo 3 com a Máscara (coberto pelos testes).

## Bloco 14 — Final e build (Enzo)

### SF-03 · Final (abaixo da linha de corte)

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** CH-05, MU-04
- **Referências:** design, seções 1 ("Final") e 3 ("Final"); `arte-propria/World3`.
- **Branch:** `bloco-14-build-final`
- **Entrega:** a cena do final, da morte do Oni aos créditos, com a margem do Sanzu
  montada do texto e a família em silhueta na névoa.
- **Critérios de aceite:**
  - a margem bate com a cena aprovada em `World3/Reference`;
  - o final não mexe no save, e "Continuar" volta à última sala segura.
- **Fora do escopo:** mudar as falas.
- **Plano** (aprovado pelo Enzo em 2026-12-07):
  - *Fora da cena primeiro:* o Bloco 13 do Miguel mexe no `GameFlow` e na `Game.unity`; tudo o que fica
    fora deles vem antes, e o commit que toca a `Game.unity`, o `GameFlow.cs`, o `SixCoins.cs`, a
    `MainMenu.unity` (que o SF-02 também muda, com o "Continuar") e, se for o caso, o `Oni.prefab` só sai
    depois de o Enzo combinar com o Miguel o que muda ali.
  - *Arte da sala fora dos mundos:* o montador escolhe o terreno e a água pelo mundo que lista a sala, e sala
    sem mundo sai com a arte do Mundo 1. A margem não entra no `World3.asset`, porque viraria sala jogável
    depois da arena, que não tem saída. A lista ganha a palavra `água <pasta>`, ao lado de `penhasco` e
    `caminho`, que o santuário já usa; descartei `mundo <pasta>`, um segundo jeito de escolher a arte.
  - *A margem* (`SanzuBank.txt`), montada pelo "Enma/Montar salas", com `penhasco World3/Terrain` e
    `água World3/Water`: a margem de cá embaixo, entre duas lanternas azuis; o rio no meio; a margem de lá
    no alto, com a família num vão entre as higanbanas. Sem `E`: a corda da porta de trás apareceria
    embaixo, e a cena aprovada não tem; o `EntryPoint` fica no prefab, que o montador preserva. No prefab,
    como na Arena do Sanzu, o `World3Light`, a névoa e as chamas do rio, e uma faixa de névoa
    (`Environment/Fog`, já no projeto) sobre a margem de lá, que apaga a família.
  - *O roteiro do final* (`Settings/Ending.asset`), no `CutscenePlayer` da abertura, que ganha
    `Play(roteiro)`: com dois, os dois ouviriam o mesmo botão de pular e o mesmo OK do nome. Tribunal, as
    duas falas de Enma, o branco de 0,6 s da abertura, a margem, o shinobi andando até a beira, a espera,
    o escuro e "Fim". O `Move` passa a contar da sala atual, como o enum já diz: o ninja fica na raiz da
    cena, e o destino dele seria em coordenada do mundo. Pular o final leva aos créditos. A música da
    margem é a do tribunal.
  - *As almas* saindo do Oni: arte própria, que chega em `arte-propria/World3/Ending` antes do commit do
    roteiro; sem ela, o card para ali. Quantas, de onde, a velocidade e quando somem ficam no asset.
  - *Créditos:* o texto sai da `MainMenu.unity` para `Settings/Credits.txt`, lido pelo `CreditsText` no
    menu e no final, para ter um dono só; no final, sobem pela `CreditsScroll` (`Game.Core`) e acabam no
    menu. A Vitória da demo sai: sem ela, seria código morto.
  - *TDD* (o esqueleto devolve valor neutro): em `RoomLayoutTests`, (1) `água World3/Water` dá
    `WaterTileset` "World3/Water" e (2) sala sem a linha dá nulo — no RED, falha só o 1; em
    `CreditsScrollTests`, (1) em t = 0 o topo do texto está na borda de baixo, (2) depois de t segundos
    subiu velocidade × t, (3) com a última linha na tela, não terminou, e (4) com a última linha acima da
    borda de cima, terminou — no RED, falham o 2 e o 4.
  - *Prova:* depois de montar, os 18 prefabs que já existem iguais ao git e o md5 igual na segunda rodada;
    a margem renderizada a 1:1, sem tom contra `ending_bank_raw.png` (pixels iguais) e com tom contra
    `ending_bank_toned.png` (pixels a até 8 pontos por canal e diferença média); a abertura do IN-08 com
    os três ninjas nos mesmos pontos, atacando juntos, antes e depois do `Move` novo; se a troca para a
    margem deixa um quadro sem o branco (`frameCount`); o save: ninguém chama `SaveFile.Write` e o
    `save.json` igual antes e depois de jogar o final; a barreira do NI-02; a suíte inteira e o console sem
    erro antes de cada commit; no fim, o final jogado pela entrada de verdade.
  - *Commits:* `card SF-03: plano`; `card SF-03: palavra água no texto da sala` (com a seção 8 do
    design); `card SF-03: arte da família`; `card SF-03: margem do Sanzu`;
    `card SF-03: créditos num texto só`; `card SF-03: rolagem dos créditos`;
    `card SF-03: roteiro do final` (com as almas); `card SF-03: final na cena`; `card SF-03: conclusão`.
  - *Números a decidir:* a velocidade dos créditos, o tempo do "Fim" e das esperas, a beira e o
    `EntryPoint`, a transparência da névoa sobre a família, as posições medidas na cena aprovada e as
    almas.
  - *Fica de fora:* mudar as falas; o "Continuar" (SF-02); o EN-00 e o SF-04.
- **Resultado:**
  - *Mudanças no plano, aprovadas pelo Enzo:* as almas são a `SpiritFlame` num filho do `Oni.prefab`
    (`OniSouls`, variante da `SpiritFlames`), ligada ao `Died` pelo `DeathSouls`, e não arte própria: os
    PNGs das almas traziam um bloco de procedência que a barreira do NI-02 recusa. O teste pela entrada de
    verdade achou o HUD de volta por cima dos créditos: o fim de todo roteiro religa o HUD, porque depois
    da abertura vem a Sala 1. O `Ending` passou a desligá-lo no próprio aviso de fim do roteiro, no mesmo
    quadro (commit extra, `card SF-03: créditos sem o HUD`).
  - *TDD:* no RED do `RoomLayoutTests`, falhou só o 1 (o esqueleto devolvia nulo) e o 2 passou; no do
    `CreditsScrollTests` (velocidade 20, texto 100, tela 176), falharam o 2 (subiu 0 em vez de 50 em
    2,5 s) e o 4 (não terminou em 13,8 s), e o 1 e o 3 passaram. No GREEN e antes de cada commit, a suíte
    passou inteira (265) e o console ficou sem erro.
  - *Montar salas:* rodou duas vezes; os 18 prefabs que já existiam ficaram iguais ao git e o md5 dos 19
    não mudou na segunda rodada.
  - *Margem:* sem tom, contra `ending_bank_raw.png`, 91,0% dos pixels iguais, 93,0% a até 8 pontos por
    canal e diferença média de 1,4. O que sobra é o shinobi, que a referência desenha e a sala não, a
    faixa de pedra molhada e a sombra em volta da higanbana do canto (abaixo, em aberto). Com tom, contra
    `ending_bank_toned.png`, a diferença média foi de 15,5 com a névoa e 16,6 sem; na margem de lá, 17,1
    contra 20,6; na família, 26,4 contra 59,0. As peças casam com a referência em 99 a 100% dos pixels.
  - *Abertura do IN-08 com o `Move` novo:* os três ninjas chegam aos mesmos pontos, (-1,9; 0,2),
    (1,9; 0,2) e (0; -1,9), antes e depois; do passo ao primeiro ataque, 1,809 s antes e 1,805 s depois,
    com os mesmos 2 quadros entre o primeiro e o terceiro ataque.
  - *Branco:* o quadro em que a margem liga já tem o branco (alfa 0,99, depois de 1 no quadro anterior);
    nenhum quadro da margem sem o branco.
  - *Save:* ninguém chama `SaveFile.Write`, e o `save.json` não existia antes nem depois de jogar o final
    inteiro.
  - *Entrada de verdade* (teclas e clique esquerdo pelo SO, com o foco passando do Console para a Game
    view antes de cada aperto): o último golpe no Oni saiu pelo clique (a vida dele desceu a 1 pelo
    código, e o ninja ficou na frente dele, na direção da mira, que não se move pelo SO); o E pegou as
    moedas; as falas do tribunal avançaram pelo clique na primeira corrida. O clique na fala é da UI e
    depende da posição do ponteiro, que só o mouse físico muda; na corrida das capturas, com o ponteiro
    fora da tela, as falas avançaram pelo `DialogBox.Click()`. Na corrida das capturas: as moedas no chão,
    as duas falas, o branco, o ninja na beira em (0; -2,5), o "Fim", os créditos com o HUD desligado em
    todos os 3269 quadros, o Game Over em nenhum, o menu com o tempo em 1, nenhum `save.json` e o console
    sem erro. O `git diff` depois de cada Play só mostrou o ruído conhecido da `Game.unity`.
  - *Conferido à mão pelo Enzo* (2026-12-08, com o mouse físico; a arena e o Oni a 1 de vida preparados
    pelo código): o golpe, as moedas no chão, o E, as duas falas avançadas pelo clique, o branco, a margem
    com o shinobi na beira e a família na névoa, o "Fim", os créditos sem o HUD e a volta ao menu; e o
    "Pular" no tribunal, que leva direto aos créditos sem o HUD e depois ao menu. Sem `save.json` e sem
    erro no console nas duas corridas.
  - *Números:* a família em x 161 da referência; a mancha pequena em (249, 26); o `EntryPoint` em
    (0; -5,25) e a beira em (0; -2,5); a névoa sobre a família com alfa 0,6, altura 8, taxa 0,2 e no máximo
    10; as chamas do rio numa caixa de 20 × 3, a 3,6 por segundo; as almas, 12 em três rajadas de 4 (0,
    0,3 e 0,6 s), com vida de 2,5 s e subida de 1,2 a 1,8; os créditos a 20 unidades por segundo; o "Fim"
    por 3 s; as esperas de 0,5, 1 e 3 s; os fades de 0,8 e 1,5 s e o escuro das moedas em 1 s; a música
    da margem é a "13 - Mystical", a do tribunal.
  - *Commits:* os do plano, mais `card SF-03: meta do texto da margem`, porque o `.meta` do
    `SanzuBank.txt` ficou fora do commit da margem, e `card SF-03: créditos sem o HUD`.
  - *Em aberto:* "Continuar volta à última sala segura" só se confere quando o SF-02 entrar nesta branch;
    a sombra em volta da higanbana do canto, que a mancha do chão não reproduz. A faixa de pedra molhada da
    margem, que não tem arte em `arte-propria`, fica como está.

### EN-00 · Teste de publicação no itch.io

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** SF-02
- **Referências:** design, seções 2 e 12.
- **Branch:** `bloco-14-build-final`
- **Entrega:** a resposta, medida, para "o jogo roda no navegador?", anotada no design.
- **Critérios de aceite:**
  - um build WebGL da `camada-2` numa página do itch.io ainda não pública;
  - jogar no navegador do menu à primeira sala: imagem nítida, som, teclado e mouse,
    pausa ao perder o foco e o save gravando entre uma visita e outra;
  - se tudo passar, o jogo vai para o navegador; se não, vai como download para
    Windows. A escolha, com a data da medição, entra no design, e a linha da seção 12
    sai.
- **Fora do escopo:** a página pública (EN-01).
- **Plano:**
  - *Câmera e colisores do ninja:* a `Game.unity` volta aos valores de 5fb157d no tamanho da
    câmera (6,0625 para 5,625), na altura do viewport dela (0,9974293 para 1) e no `pivot` e no
    `oldSize` do `SpriteTilingProperty` dos dois `BoxCollider2D` do ninja, trocados no texto da
    cena: salvar pelo editor regravaria outros objetos. Nenhum script do jogo mexe na câmera; quem
    recalcula o tamanho e o viewport é o `PixelPerfectCamera` (referência 320 × 180, PPU 16), em
    Play e também no editor, conforme o tamanho da Game view. Por isso a mudança volta a cada vez
    que a cena é salva com a Game view num tamanho diferente, sem mudar nada no jogo.
  - *Build:* WebGL, com o gzip do projeto, em `Builds/EnmaNoCho-WebGL/`, e o conteúdo da pasta
    num `.zip`, com o `index.html` na raiz, para o itch.io. O build usa o save real (SF-02), que
    grava pelo `SaveFile` e sincroniza com o IndexedDB pelo `SaveSync.jslib`.
  - *Prova:* o `git diff` da cena só com as 6 linhas; no navegador, numa página do itch.io ainda
    não pública, a lista do card jogada pelo Enzo, com o save salvo no altar e conferido depois
    de recarregar a página.
  - *Commits:* `card EN-00: plano`; `card EN-00: câmera e colisores do ninja como antes`;
    `card EN-00: conclusão`, com a escolha e a data da medição na seção 2 do design e a linha
    da seção 12 fora, que muda o estado para CONCLUÍDO.
- **Resultado parcial (2026-12-02):** um build WebGL com gzip, numa página do itch.io,
  passou na imagem, no som, no teclado, no mouse e na pausa ao perder o foco. O save não
  foi medido: uma sonda gravou um JSON em `persistentDataPath`, o número não subiu com
  F5, e o `/idbfs` não apareceu no DevTools, talvez por ele mostrar o domínio da página
  e não o do iframe do jogo. A compressão gzip ficou no projeto.
- **Resultado:** num build WebGL com gzip, na página do itch.io ainda não pública
  (https://enzodaun.itch.io/enma-no-cho), jogado do menu ao final em 2026-12-08: carregou até
  o menu sem nenhuma linha de erro no console; "Continuar" desligado sem save; pixels nítidos
  em 1:1; som tocando; teclado e mouse; a pausa abriu sozinha ao trocar de janela; nada
  impediu de progredir; o save gravou entre uma visita e outra (salvar no altar, recarregar
  com F5, "Continuar" aceso e o santuário com tudo igual). Todos os itens passaram, e o jogo
  fica no navegador; a escolha e a data entraram na seção 2 do design, e a linha da seção 12
  saiu. Achados da jogada, cada um num card: o "Sair" travando a tela (SF-05), o altar sem
  cura e sem aviso (SF-07) e o "Menu" da pausa sem confirmação (NI-09); os outros seguem
  nos cards do Bloco 14. O `git diff` da cena teve as 6 linhas da câmera e dos colisores.

### SF-05 · Sair escondido no navegador

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** EN-00
- **Referências:** design, seção 3 ("Menu").
- **Branch:** `bloco-14-build-final`
- **Entrega:** o menu sem o botão "Sair" quando o jogo roda no navegador.
- **Por que:** no build do itch.io, o "Sair" chama o `Application.Quit`, que no WebGL
  para o jogo e deixa a tela congelada.
- **Critérios de aceite:**
  - no navegador, o menu mostra "Nova jornada", "Continuar" e "Créditos", sem buraco
    entre eles; no editor e no Windows, o "Sair" continua;
  - as setas e o mouse passam pelos três botões sem cair num botão escondido.
- **Fora do escopo:** —
- **Plano:**
  - *Arquivos:* `Runtime/HiddenInBrowser.cs`, que desliga o próprio objeto no `Awake`
    quando `Application.platform == RuntimePlatform.WebGLPlayer`; o componente entra no
    `QuitButton` da `MainMenu.unity`, por script fora do Play. O "Sair" é o último da
    coluna (y −64, abaixo de "Créditos" em −47) e a navegação dos botões é automática,
    que pula botão desligado: os outros não precisam mudar de lugar. Sem lógica que
    pague teste: a regra é uma comparação com a plataforma.
  - *Design:* a seção 3, "Menu", passa a listar os botões e diz que o "Sair" não aparece
    no navegador.
  - *Prova:* console sem erro e `git diff` da cena só com o componente novo; um build WebGL
    local servido com o `Content-Encoding: gzip`, aberto no navegador, com a captura do
    menu sem o "Sair"; no editor, o "Sair" continua no menu.
  - *Commits:* `card SF-05: plano`; `card SF-05: Sair escondido no navegador`, que muda o
    estado para CONCLUÍDO.
- **Resultado:** num build WebGL local, servido com o `Content-Encoding: gzip` e aberto no
  Edge, o menu mostrou "Nova jornada", "Continuar" (desligado, sem save) e "Créditos", sem o
  "Sair" e sem buraco; o clique em "Créditos" abriu o painel. O console da página só teve o
  aviso do FSR, já conhecido. No editor, `Application.platform` é `WindowsEditor`, e o "Sair"
  continua. O menu não tem botão selecionado de início (`m_FirstSelected` vazio): as setas só
  andam depois de um clique, e a navegação automática pula botão desligado. O `git diff` da
  cena ficou só com o componente; a altura da câmera e o `disabledAlpha` que o editor
  regravou voltaram ao texto de antes. Suíte: 286 de 286.

### SF-07 · O altar cura e diz que salvou

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** SF-02
- **Referências:** design, seções 3 ("Sala segura") e 5.
- **Branch:** `bloco-14-build-final`
- **Entrega:** o altar de Jizō enche a vida do ninja, além dos onigiris, e mostra "Jogo
  salvo" na tela depois da fala.
- **Por que:** jogando o build do itch.io, o altar salvava sem dizer nada além da fala, e a
  vida ficava como estava.
- **Critérios de aceite:**
  - com o E no altar, a vida e os onigiris voltam cheios;
  - quando a fala de Jizō fecha, "Jogo salvo" aparece na tela e some sozinho, sem tecla;
  - sem caixa de diálogo na cena, o aviso aparece logo depois de salvar.
- **Fora do escopo:** —
- **Plano:**
  - *Arquivos:* `Runtime/ScreenNotice.cs`, um texto curto no `PixelCanvas` que aparece,
    fica e some pelo tempo sem escala, e que recomeça se outro aviso chegar no meio (o
    NI-10 usa o mesmo para o que o item deu); o objeto `Notice` entra na `Game.unity` por
    script fora do Play, com a `NormalFont` em 9 px e a cor creme do título das salas.
    `Runtime/JizoAltar.cs` chama o `HealFull` junto com o `RefillOnigiris` e mostra o
    aviso no fim da fala. Sem lógica nova que pague teste: a cura é o `Health.Heal`, já
    testado, e o aviso é tela.
  - *Design:* a seção 3 diz que o altar cura e mostra o aviso; a seção 5 ganha o tempo do
    aviso.
  - *Prova:* em Play, no santuário, o ninja com a vida em 2, o E apertado pelo teclado
    real e a fala avançada pelo clique real; a vida cheia no HUD e o aviso na captura, e
    a captura de 3 s depois sem ele; console sem erro e `git diff` sem ruído.
  - *Commits:* `card SF-07: plano`; `card SF-07: altar cura e diz que salvou`, que muda o
    estado para CONCLUÍDO.
- **Resultado:** em Play, no santuário, com a vida em 2/5, o E no altar encheu a vida (5/5)
  e os onigiris; quando a fala fechou, "Jogo salvo" apareceu embaixo, no centro, e 3 s
  depois o aviso tinha sumido. A tela do Windows estava bloqueada, e nenhuma tecla real chega
  ao Unity assim: o E e a fala foram acionados pelo `Interact` do altar e pelo `Click` da
  caixa, o mesmo caminho do teclado e do clique; a conferência pela entrada real vai para a
  lista do SF-04, no build. O salvar da cena regravou o `pivot` e o `oldSize` dos dois
  colisores do ninja, que voltaram ao texto de antes. Suíte: 286 de 286.

### NI-09 · Voltar ao menu pede confirmação

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** NI-06, SF-02
- **Referências:** design, seção 4 ("Pausa").
- **Branch:** `bloco-14-build-final`
- **Entrega:** o botão "Menu" da pausa pergunta antes de sair: "Voltar ao menu? O que não
  foi salvo no altar será perdido.", com "Sim" e "Não".
- **Por que:** jogando o build do itch.io, um clique no "Menu" da pausa jogava fora tudo o
  que não tinha passado pelo altar, sem aviso.
- **Critérios de aceite:**
  - "Menu" abre a pergunta por cima da pausa, e os botões de trás não respondem enquanto
    ela está aberta;
  - "Sim" volta ao menu como hoje; "Não" fecha a pergunta e deixa a pausa aberta;
  - o Esc com a pergunta aberta fecha só a pergunta; fechar e abrir a pausa não deixa a
    pergunta aberta.
- **Fora do escopo:** o "Menu" do Game Over, que não perde nada: a morte já voltou ao save.
- **Plano:**
  - *Arquivos:* `Runtime/PauseMenu.cs` ganha o `menuConfirm`, o `AskMenu` e o `CancelMenu`;
    o `Toggle` fecha a pergunta antes de fechar a pausa, e o `Pause` e o `Resume` a
    escondem. Na `Game.unity`, por script fora do Play, o `MenuConfirm` entra no
    `PausePanel`: um fundo de tela cheia meio escuro, que segura os cliques, com a janela
    do Game Over copiada sem o retrato; o "Sim" leva a chamada que hoje está no "Menu"
    (`SceneTransition.LoadScene("MainMenu")`), e o "Menu" passa a chamar o `AskMenu`.
    Sem lógica que pague teste fora do Unity: são três estados de um painel.
  - *Design:* a seção 4, "Pausa", diz que o "Menu" pergunta antes.
  - *Prova:* em Play, a pausa aberta pelo Esc, o "Menu", a captura da pergunta; "Não"
    fecha e a pausa fica; o Esc com a pergunta aberta fecha só ela; "Sim" leva ao menu;
    console sem erro e `git diff` sem ruído.
  - *Commits:* `card NI-09: plano`; `card NI-09: voltar ao menu pede confirmação`, que muda
    o estado para CONCLUÍDO.
- **Resultado:** em Play, a pausa abriu pelo Esc do teclado real; o "Menu" abriu a
  pergunta por cima, com o fundo escuro segurando os cliques; "Não" fechou a pergunta e a
  pausa ficou; com a pergunta aberta de novo, o Esc real fechou só a pergunta; "Sim" levou
  ao menu, com o tempo a 1 e a pausa fechada. Os botões foram acionados pelo `onClick`,
  porque a posição do mouse não muda por script no editor. Para gravar a cena sem o ruído
  dos colisores do ninja, a `Game` foi fechada antes de o texto voltar. Suíte: 286 de 286.

### CH-07 · Oni e Raijin com a vida da progressão

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** CH-03, CH-04, SA-03
- **Referências:** design, seções 5 e 6.
- **Branch:** `bloco-14-build-final`
- **Entrega:** a vida do Oni em 120 e a do Raijin em 70, para a dificuldade subir de um
  chefe para o outro.
- **Por que:** jogando o build do itch.io, o Oni caiu mais rápido que o Fujin. Medido nos
  assets: o dano do ninja soma a forja (+1 por nível, até 2) e a Força (Bandana +1 no
  Mundo 2, Máscara de Oni +2 no Mundo 3), e os chefes não têm tempo invulnerável. Com a
  katana, o Fujin (30) pede 30 golpes de 1; o Raijin (35), de 9 a 18 golpes de 2 a 4; o
  Oni (40), de 7 a 10 golpes de 4 a 6, com a segunda fase depois de 2 a 5.
- **Critérios de aceite:**
  - com a katana, o Raijin pede de 18 a 35 golpes e o Oni de 20 a 30, contra os 30 do
    Fujin; a segunda fase do Oni chega em 60 e a do Raijin em 35;
  - o dano dos chefes continua 1 por golpe.
- **Fora do escopo:** o dano do ninja, a forja e os itens.
- **Plano:**
  - *Arquivos:* `Settings/OniStats.asset` (`maxHealth` 40 para 120) e
    `Settings/RaijinStats.asset` (35 para 70); o valor inicial do campo em `OniStats.cs` e
    `RaijinStats.cs` acompanha o asset. A segunda fase é proporção (`phaseTwoThreshold`
    0,5) e a barra do chefe também (`72 × atual ÷ máxima`): nada mais muda. Sem lógica
    nova: os testes do `BossPhaseTracker` usam números próprios.
  - *Design:* a seção 5 passa a dizer 30 / 70 / 120 e o porquê.
  - *Prova:* os valores lidos dos assets, a suíte e o console; a luta inteira vai para a
    lista do SF-04, no build.
  - *Commits:* `card CH-07: plano`; `card CH-07: vida do Oni e do Raijin`, que muda o
    estado para CONCLUÍDO.
- **Resultado:** nos assets, Fujin 30, Raijin 70 e Oni 120, com o dano dos três em 1. Pelo
  `BossPhaseTracker` com os números dos assets, o Oni fica na fase 1 com 61 e entra na 2
  com 60; o Raijin, com 36 e 35. A luta inteira, no build, vai para a lista do SF-04.
  Suíte: 286 de 286.

### NI-10 · Descrição dos itens e do poder

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** NI-06, SA-04, SA-06, SF-07
- **Referências:** design, seções 4 ("Pausa", "Equipáveis e amuletos", "Poderes") e 5.
- **Branch:** `bloco-14-build-final`
- **Entrega:** os equipáveis e os amuletos dizem o que fazem na pausa, no chão e ao pegar,
  e o poder do botão direito diz na pausa o que faz, quanto Ki gasta e quanto dano dá.
- **Por que:** jogando o build do itch.io, só as armas diziam o que eram; um item ou um
  amuleto entrava sem o jogador saber o que tinha mudado.
- **Critérios de aceite:**
  - na pausa, embaixo do painel do ninja, os ícones dos equipáveis e dos amuletos; com o
    mouse num deles, a linha embaixo diz o nome e o efeito; fora deles, a linha descreve o
    poder do botão direito (custo em Ki e dano);
  - no chão, o item em foco do E mostra o nome e o efeito em cima, como a arma;
  - ao pegar, o aviso do SF-07 diz o que o item deu;
  - todo número sai dos assets: o efeito dos campos do `ItemStats`, o custo e o dano do
    poder do `PlayerStats`, que ganha o `shurikenCost` (hoje o 1 padrão do `TrySpend`).
- **Fora do escopo:** o Fūton, que vai no Shift, já tem nome nos controles e não é o poder
  do botão direito.
- **Plano:**
  - *TDD:* `Core/ItemDescription.cs`, com o `Effect(AttributeBonus)`, que escreve o efeito
    na ordem Vida máxima, Ki máximo, Força e Velocidade, com o sinal ("Força +2, Velocidade
    -1"). Casos em `ItemDescriptionTests.cs`: a Bandana; a máscara, com o negativo; o
    amuleto de vida; o de Ki; os quatro juntos, na ordem; nenhum bônus dá texto vazio. O
    esqueleto devolve vazio: só o último caso passa no RED.
  - *Arquivos:* `PlayerStats` ganha o `shurikenCost` e os textos dos dois poderes, com o
    custo e o dano no lugar de `{0}` e `{1}`; o `PlayerController` gasta o `shurikenCost`.
    `ItemPickup` mostra o aviso ao pegar. O `Hud` mostra o nome e o efeito do item em
    foco no texto da comparação. `Runtime/PauseItems.cs` monta os ícones e a linha quando
    a pausa abre, e `Runtime/PauseTip.cs` troca a linha com o mouse em cima do ícone. Na
    `Game.unity`, por script fora do Play, o `ItemsPanel` entra no `PausePanel`, embaixo
    do painel do ninja: quatro espaços de 24 px e uma linha de 9 px.
  - *Design:* a seção 4 diz o que aparece na pausa, no chão e ao pegar.
  - *Prova:* o RED e o GREEN; em Play, com a Bandana, a máscara, os dois amuletos e o
    Raiton, a captura da pausa com o mouse fora dos ícones (o poder) e a de cada ícone pela
    linha; a captura do item em foco no chão e a do aviso ao pegar; console sem erro e
    `git diff` sem ruído.
  - *Commits:* `card NI-10: plano`; `card NI-10: efeito dos itens em texto`;
    `card NI-10: descrições na pausa, no chão e ao pegar`, que muda o estado para CONCLUÍDO.
- **Resultado:** em Play, com a Bandana, a máscara, os dois amuletos e o Raiton, a pausa
  mostra os quatro ícones e a linha "Raiton: raio no cursor. 2 Ki, dano 3"; com o mouse
  em cada ícone, a linha dá o nome e o efeito, e volta ao poder ao sair. Sem o Raiton, a
  linha é "Shuriken: estrela na mira. 1 Ki, dano 1". A Tabi no chão mostra "Tabi Ninja:
  Velocidade +2" em cima, e ao pegar o aviso repete o texto. O passar do mouse foi
  chamado pelo código (o editor não move o mouse do jogo); o mouse de verdade vai para a
  lista do SF-04. Mudanças em relação ao plano, medidas em Play: o painel de controles
  cresce até os botões, e a linha embaixo dos ícones passaria por cima dele; os ícones
  ficaram numa grade de 2 por 2 e o texto ao lado, quebrando linha. Para "Velocidade" não
  ficar numa linha e "-1" na outra, entre o nome e o número vai o espaço inseparável (o
  sétimo caso de teste, cujo RED falhou sozinho). Perto da borda da sala, o texto em cima
  do item saía da tela; agora fica dentro dela, para a arma também. Suíte: 293 de 293.

### SA-10 · Falas do ferreiro por nível

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** SA-03
- **Referências:** design, seções 1 (falas do santuário) e 5 ("Ferreiro").
- **Branch:** `bloco-14-build-final`
- **Entrega:** o ferreiro oferece e entrega a forja com uma fala diferente em cada nível
  da arma.
- **Por que:** a oferta do primeiro nível perdeu o "Como você." do design para caber numa
  linha da pergunta, e as duas forjas repetiam as mesmas falas.
- **Critérios de aceite:**
  - com a arma no +0, a oferta é "Ferro fraco. Como você. Me dê 10 moedas." e a entrega
    "Agora corta. Não a desonre.";
  - com a arma no +1, a oferta é "Melhorou. Você, não. Mais 10 moedas." e a entrega
    "Mais que isso, só o kanabō do Oni. Vá.";
  - cada oferta cabe numa linha, sem cobrir a primeira opção; o preço sai do
    `PlayerStats`; no nível máximo e sem moedas, as falas de hoje continuam.
- **Fora do escopo:** o preço, o máximo e o dano da forja.
- **Plano:**
  - *TDD:* `Core/LinePerLevel.cs`, com o `Pick(lista, nível)`, que devolve a fala do nível
    e, com o nível além da lista, a última, para o ferreiro não quebrar se o máximo do
    `PlayerStats` subir. Casos em `LinePerLevelTests.cs`: o nível 0 dá a primeira; o 1, a
    segunda; um nível além da lista, a última; a lista vazia, texto vazio. O esqueleto
    devolve vazio: falham os três primeiros, e o último passa.
  - *Arquivos:* `Runtime/BlacksmithForge.cs` troca o `offer` e o `delivered` pelas listas
    `offers` e `deliveries`, escolhidas pelo nível da arma antes de forjar; as falas
    ficam também como valor inicial no código, para o prefab recriado pela reimportação da
    arte voltar com elas. O `Blacksmith.prefab` recebe as listas por script fora do Play.
  - *Design:* a fala do ferreiro na seção 1 passa a ser a oferta do +0.
  - *Prova:* o RED e o GREEN; em Play, no santuário, com 25 moedas postas por código e a
    conversa pelas teclas de verdade, a captura da oferta do +0, da entrega do +1, da
    oferta do +1, da entrega do +2 e da fala do nível máximo; console sem erro e
    `git diff` sem ruído.
  - *Commits:* `card SA-10: plano`; `card SA-10: fala pela ordem do nível`;
    `card SA-10: falas do ferreiro por nível`, que muda o estado para CONCLUÍDO.
- **Resultado:** RED com o esqueleto que devolve vazio: falharam os três primeiros casos,
  pelo texto vazio, e passou o da lista vazia, como previsto; GREEN com a suíte inteira em
  297. Em Play, no santuário, com 25 moedas, a conversa aberta pelo E do teclado real e a
  forja confirmada pelo E real: a oferta do +0 e a do +1 couberam numa linha, acima de
  "Forjar (10 moedas)"; a entrega do +1 deixou 15 moedas e o "+1" no quadro, e a do +2
  deixou 5 e o "+2", com o "ō" desenhado; no nível 2, a fala de hoje, sem as opções. As
  falas de apresentação e as entregas foram avançadas pelo `Click` da caixa, o mesmo do
  botão, porque a posição do mouse do jogo não acompanha o cursor do Windows no editor; o
  clique real fica na lista do SF-04. Capturas em `Temp/Captures`: `SA-10_oferta_0`,
  `SA-10_entrega_1`, `SA-10_oferta_1`, `SA-10_entrega_2` e `SA-10_nivel_maximo`. O
  `git diff` depois do Play não mostrou nada novo.

### SF-04 · Build final e conferência da rubrica

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** os outros cards dos
  Blocos 1 a 14, menos os cortados; EN-05 e EN-02, porque os nomes do grupo nos créditos
  entram no build
- **Referências:** design, seções 1 (nome do produto) e 2.
- **Branch:** `bloco-14-build-final`
- **Entrega:** o build final, no formato que o EN-00 escolheu, gerado sem erro.
- **Critérios de aceite:**
  - o build abre e chega ao menu sem erro; o arquivo fica sem acento
    (`Builds/EnmaNoCho/`), e o "Chō" fica no nome do produto;
  - jogar o build, e não o editor, do menu ao final, sem bug que impeça terminar;
  - a seção 2 do design conferida linha por linha contra o build.
- **Fora do escopo:** corrigir dentro deste card o que travar a entrega; isso vira card
  de correção na hora.
- **Plano:**
  - *Player Settings:* o nome do produto é "Enma no Chō", a compressão é gzip, sem a
    descompressão de reserva, como no EN-00. O `webGLTemplate` passa de
    `APPLICATION:Default` para `APPLICATION:Minimal`, que desenha só o canvas, sem a barra
    com a marca da Unity e sem o segundo botão de tela cheia; a página do itch.io tem o
    dela. A troca vai por script fora do Play (`PlayerSettings.WebGL.template`). No mesmo
    commit entra o bloco de batching do WebGL (`m_BuildTarget: WebGL`), que o próprio build
    grava no `ProjectSettings.asset` e que voltaria a cada build.
  - *Build:* WebGL, por `BuildPipeline.BuildPlayer`, com as duas cenas do Build Settings, em
    `Builds/EnmaNoCho/`, sem acento no nome da pasta e dos arquivos. O build antigo para
    Windows que ocupa essa pasta vai, sem apagar, para `Builds/EnmaNoCho-windows-2026-10-07/`.
    O conteúdo da pasta vai num `Builds/EnmaNoCho.zip`, com o `index.html` na raiz, para o
    itch.io. O build não entra em commit.
  - *Prova sem jogar:* o relatório do build sem erro; os nomes dos arquivos; o `index.html`
    do Minimal, com o nome do produto e sem a barra da Unity; a lista do zip com o
    `index.html` na raiz; o build servido localmente com o `Content-Encoding: gzip`,
    respondendo a cada arquivo; a seção 2 do design conferida linha por linha.
  - *Lista de conferência:* o que só dá para provar jogando o build, do menu ao final, em
    ordem, para o Enzo jogar; o que travar a entrega vira card de correção na hora.
  - *Commits:* `card SF-04: plano`; `card SF-04: template mínimo no navegador`;
    `card SF-04: conclusão`, depois da lista jogada, que muda o estado para CONCLUÍDO.
- **Resultado:** o build WebGL saiu sem erro (6 avisos), com as duas cenas, em
  `Builds/EnmaNoCho/`, sem acento nos nomes dos arquivos e com "Enma no Chō" no nome do
  produto; o `index.html` é o do Minimal, sem a barra da Unity, e o `Builds/EnmaNoCho.zip`
  tem o `index.html` na raiz. Servido localmente com o `Content-Encoding: gzip`, cada
  arquivo respondeu. Na página do itch.io, o build foi jogado do menu ao final, em
  2026-12-08, e todos os itens da lista passaram: o menu sem o "Sair", os nomes
  nos créditos, a imagem, o som, o teclado e o mouse, a pausa ao trocar de janela, a
  Vignette e o Color Adjustments iguais aos do editor, as descrições dos itens com o mouse,
  a vida dos três chefes, o altar curando e mostrando "Jogo salvo", as falas do ferreiro, a
  confirmação do "Menu", o save depois de recarregar a página, o final com os créditos e o
  "Continuar" depois do final voltando à última sala segura. A seção 2 do design ficou
  conferida contra o build; o que ela cobra fora do build (o PDF, a página pública e a
  apresentação) segue nos cards do Bloco 16. A página do itch.io é pública desde a manhã de
  2026-12-08, e o build no ar é este, com o template Minimal.

## Bloco 15 — Repositório e README (Enzo)

Feito na `bloco-14-build-final`: a limpeza do repositório e o README vêm antes do build final (SF-04).

### EN-05 · Repositório pronto para a avaliação

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** EN-00
- **Referências:** design, seções 2 e 11.
- **Branch:** `bloco-14-build-final`
- **Entrega:** o repositório sem assets sem uso, com o código comentado nas lógicas complexas, o
  design descrevendo o jogo e sem arquivo de configuração local.
- **Critérios de aceite:**
  - nada em `Assets/_Project` fica sem uso: cada asset é carregado por uma cena do build, por um
    prefab usado, por um asset de `Settings`, por um texto de sala ou por código;
  - depois de apagar, a suíte e o console sem erro e as duas cenas sem referência perdida;
  - os comentários dizem o porquê e o que quebra sem aquilo; o diff deles só tem comentário;
  - o design fala do que o jogo é, sem nomes de quem decide, sem datas de aprovação e sem
    histórico do que foi descartado.
- **Fora do escopo:** licenças e troca de arte de terceiros.
- **Plano:**
  - *Assets sem uso:* um script, fora de Play, marca como usado o que as duas cenas do build
    carregam (dependências recursivas), os prefabs alcançados por elas, os assets de `Settings` e
    as dependências deles, as pastas `Resources`, os nomes de adereços citados nos textos das
    salas (`Prefabs/Rooms/*.txt`), para o "Enma/Montar salas" continuar montando todas as salas, e
    os nomes e caminhos citados nos `.cs`, inclusive no Editor e nos Tests. O que sobra é a lista
    de candidatos, mostrada antes de apagar. Depois, `git rm` de cada um e do `.meta`.
  - *Comentários:* um commit por pasta (Core, Runtime, Editor e Tests). Saem as referências a
    cards, as datas de teste e o que só repete a linha; "design, seção N" fica onde aponta a
    origem de uma regra ou de um número. Prova: um script fora do repositório tira os comentários
    do antes e do depois de cada arquivo, respeitando as strings, e confere que o resto é igual;
    a suíte passa com a mesma contagem.
  - *Design:* saem os nomes de quem decide ou pede, as datas de aprovação, o histórico do que foi
    descartado, a lista "Fora do projeto", as menções a IA e os apontamentos para este plano; o
    resto da seção 11 fica como está.
  - *Configuração local:* `git rm --cached .claude/settings.json`, a pasta no `.git/info/exclude`
    e a linha dela fora do `.gitignore`; o arquivo continua no disco. O
    `tools/widen_font_space.py` fica: gera a fonte do jogo a partir da original do Ninja
    Adventure e documenta o que mudou nela.
  - *Varredura:* em todo o repositório, fora de `Library`, `Temp` e deste plano, pelos nomes de
    ferramentas, pelos nomes das pessoas e por referências a cards; a exceção esperada são os
    nomes do grupo nos créditos (`Settings/Credits.txt` e README).
  - *Commits:* `card EN-05: plano`; `card EN-05: assets sem uso`; `card EN-05: comentários do
    Core`; `card EN-05: comentários do Runtime`; `card EN-05: comentários do Editor`;
    `card EN-05: comentários dos testes`; `card EN-05: design descreve o jogo`;
    `card EN-05: configuração local fora do repositório`; `card EN-05: conclusão`, que muda o
    estado para CONCLUÍDO.
- **Resultado:** saíram 1585 arquivos sem uso de `Assets/_Project` (785 arquivos e os
  800 `.meta` deles e das pastas). Os comentários do Core, do Runtime, do
  Editor e dos testes deixaram de citar cards e datas, com mais dois commits para o que a
  varredura ainda achou (`comentários que sobraram da varredura` e `comentário do
  RoomLayout`). O cabeçalho dos poderes no `PlayerController` e três mensagens do
  `RoomLayoutTests` falam do jogo (`textos do código falam do jogo`). No design, a
  Japan Props 02, que saiu do jogo com os assets sem uso, deixou a seção 11 e a 12, e o
  aviso de repositório privado virou, na seção 12, o fato do histórico com a arte do chierit
  e do Cainos e a revisão das licenças pendente (`licenças sem a Japan Props 02 e o
  histórico do Git em aberto`). A varredura, por `git grep -I` nos arquivos versionados
  (pula binário, onde "IA" e "AI" aparecem por acaso), fora deste plano, não achou nada por
  Claude, Anthropic, ChatGPT ou PixelLab sem diferenciar maiúsculas, por IA ou AI como
  palavra, por Enzo ou Miguel, nem por referência a card; as mesmas buscas neste plano
  acham 2, 1, 201 e 497 linhas, prova de que o filtro funciona. Os nomes do grupo entram nos
  créditos no EN-02. Suíte: 297 de 297.


### EN-02 · README

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** EN-05
- **Referências:** design, seções 2, 8 e 11.
- **Branch:** `bloco-14-build-final`
- **Entrega:** o `README.md` na raiz: o que é o jogo, como clonar, abrir no Unity
  6000.5.9f1, compilar e rodar, as capturas de tela, o link da página, a estrutura de
  pastas e os créditos.
- **Critérios de aceite:**
  - alguém que nunca viu o projeto clona, compila e roda seguindo só o README (conferido
    numa pasta nova);
  - as lógicas complexas do código têm comentário que diz o porquê (o README aponta
    para as principais).
- **Fora do escopo:** a página do itch.io (EN-01) e o PDF (EN-03), que usam as mesmas
  capturas.
- **Plano:**
  - *Créditos:* no topo do `Settings/Credits.txt`, antes dos conjuntos de arte, "Feito por:"
    e, na linha seguinte, "Enzo Shimada Daun e Miguel Ribas Berlese.", como as outras
    entradas. O texto passa de 8 para 11 linhas (132 px) e não cabe nos 102 px entre o
    título e o "Voltar" do painel do menu: na `MainMenu.unity`, por script fora do Play, a
    janela dos créditos passa de 142 para 174 px de altura e o texto de 96 para 132 px; o
    título, o topo do texto e o "Voltar" ficam onde estão. A rolagem do final sobe o texto
    pela tela e não tem limite de altura.
  - *Capturas:* de 4 a 6, tiradas do jogo em Play pelo `ScreenCapture`, sem a interface do
    editor, em `docs/screenshots/`, em PNG: os três mundos, um chefe, o santuário e o
    final.
  - *README:* o que é o jogo; como jogar pelo link do itch.io, no navegador; como clonar,
    abrir no Unity 6000.5.9f1, compilar e rodar, passo a passo; os controles; a estrutura
    curta das pastas; onde estão as lógicas mais complexas do código; os créditos, com os
    nomes tirados do `Settings/Credits.txt` e os conjuntos de terceiros da seção 11 do
    design, cada um com autor, licença, link e o que vem dele; o resto da arte como arte
    original, feita para este jogo.
  - *Prova:* em Play, o painel de Créditos do menu e a rolagem do final com os nomes, sem
    passar da tela, com uma captura de cada; console sem erro e `git diff` sem ruído. Para
    "conferido numa pasta nova", sem push: um `git clone` do repositório local numa pasta
    fora do projeto, seguindo só o README; o Unity 6000.5.9f1 abre o clone em modo
    `-batchmode` e roda a suíte EditMode (`-runTests`), o que importa os assets, compila os
    scripts e passa os testes; a prova é o XML do resultado com a mesma contagem da suíte e
    o log sem erro de compilação.
  - *Commits:* `card EN-02: plano`; `card EN-02: nomes do grupo nos créditos`;
    `card EN-02: README e capturas da gameplay`; `card EN-02: conclusão`, que muda o estado
    para CONCLUÍDO.
- **Resultado:** os nomes do grupo entraram no topo dos créditos. Em Play, o painel do menu,
  com 174 px de altura, mostrou as 11 linhas acima do "Voltar", sem passar da tela, e a
  rolagem do final subiu os nomes dentro da largura da tela; capturas
  `EN-02_creditos_menu` e `EN-02_creditos_final`, em `Temp/Captures`. O README tem as seis
  capturas em `docs/screenshots/` (os três mundos, o Oni, o santuário e o final), tiradas
  do jogo em Play pelo `ScreenCapture`, em 1280 × 720 e só com os blocos de imagem do PNG.
  Para chegar a cada mundo, a sala e o ninja foram postos por código, com o ninja sem levar
  dano, só para as capturas. Os links da Crimson Fantasy GUI e dos Controller & Keyboard
  Icons foram conferidos numa busca na web em 2026-12-08; o do Ninja Adventure está no
  arquivo do pacote. Numa pasta nova, fora do projeto, um `git clone` do repositório local
  em `d8c448e` trouxe o README e as capturas; o Unity 6000.5.9f1 abriu o clone em
  `-batchmode -runTests -testPlatform EditMode`, importou os assets, compilou sem nenhum
  `error CS` no log e passou 297 de 297 testes, com saída 0. Suíte: 297 de 297.

### EN-06 · Revisão final do repositório

- **Estado:** CONCLUÍDO · **Responsável:** Enzo · **Depende de:** EN-05, EN-02
- **Referências:** design, seções 11 e 12.
- **Branch:** `bloco-14-build-final`
- **Entrega:** comentários que não apontam para arquivos fora do repositório, o projeto sem
  os restos do modelo do Unity, a seção 12 do design só com o que está em aberto e o README
  com a arte original antes da tabela de terceiros.
- **Critérios de aceite:**
  - nenhum comentário nem texto do Inspector em `Assets` cita os `LEIA.txt` ou a pasta
    `arte-propria`, que quem clona não tem; cada um diz o fato que eles davam;
  - os restos do modelo saem sem referência perdida: o console fica sem erro e as duas
    cenas do build abrem;
  - nada do que o jogo carrega muda: o build do SF-04, no itch.io, continua valendo e não é
    refeito.
- **Fora do escopo:** o build; o `Assets/Settings/InputSystem_Actions.inputactions`, que
  está nos `preloadedAssets` e entra no build; licenças.
- **Plano:**
  - *Comentários:* as 18 linhas de `git grep -n -I -E 'LEIA|arte-propria' -- Assets`, em 7
    arquivos (`ArtFrames`, `OwnArtImporter`, `FujinBrain`, `OniBrain`, `RaijinBrain`,
    `TrainingDummy` e `Whirlwind`), reescritas com o fato: o tempo por quadro, o lado
    desenhado, o pivô. O `Header` da volta da rajada no `FujinBrain` é texto do Inspector e
    muda junto. Prova: um script fora do repositório tira os comentários do antes e do
    depois de cada arquivo, respeitando as strings, e confere que o resto é igual, com o
    `Header` como única diferença; a suíte com a mesma contagem; no fim, o mesmo `git grep`,
    terminando com um `echo` que diz que a saída vazia é nenhuma referência.
  - *Restos do modelo:* `Assets/Scenes/SampleScene.unity`,
    `Assets/Settings/Lit2DSceneTemplate.scenetemplate` e
    `Assets/Settings/Scenes/URP2DSceneTemplate.unity`, com os `.meta`, e as pastas
    `Assets/Scenes` e `Assets/Settings/Scenes`, que ficam vazias, com os `.meta` delas.
    Antes, o `git grep` pelo guid de cada um acha só o próprio `.meta` e, para a cena
    URP2D, o `.scenetemplate` do mesmo modelo. Depois, console sem erro e a `MainMenu` e a
    `Game` abrindo.
  - *Design:* a seção 12 perde três linhas que não descrevem nada em aberto no jogo: as
    falas do tribunal e do final como rascunho, os valores da seção 5 a ajustar jogando e
    o `japan_pack`, que o jogo não usa. Ficam o histórico do Git e a água.
  - *README:* a frase da arte original vem antes da tabela de terceiros e diz que a maior
    parte das imagens do jogo é original, feita para este jogo, com a lista que já está
    lá. Na estrutura das pastas, o `tools/widen_font_space.py` diz que precisa do pacote
    original do Ninja Adventure e que a fonte gerada já está no projeto.
  - *Commits:* `card EN-06: plano`; `card EN-06: comentários sem arquivos de fora`;
    `card EN-06: sem os restos do modelo do Unity`; `card EN-06: em aberto do design`;
    `card EN-06: README com a arte original primeiro`; `card EN-06: conclusão`, que muda o
    estado para CONCLUÍDO.
- **Resultado:** as 18 linhas, em 7 arquivos, dizem o fato que os `LEIA.txt` davam (o tempo
  por quadro, o lado desenhado, o pivô, as variações do Mundo 2), e o `Header` do
  `FujinBrain` virou "Volta da rajada ao parado"; no `OwnArtImporter`, o mesmo comentário
  do boneco perdeu a frase que apontava para outro card. Sem os comentários, o código dos 7
  arquivos ficou igual antes e depois, com o `Header` como única diferença, e a mesma
  comparação acusa uma mudança de código feita de propósito; o `git grep` sai vazio, contra
  7 arquivos no commit anterior. Os restos do modelo saíram com os `.meta` e as pastas
  `Assets/Scenes` e `Assets/Settings/Scenes`; o guid de cada um só aparecia no próprio
  `.meta` e no par do modelo. Depois, console sem erro, e a `MainMenu` (74 objetos) e a
  `Game` (238) abriram sem script perdido. A seção 12 do design ficou com o histórico do
  Git e a água; o README diz primeiro que a maior parte das imagens é original e explica
  que o `widen_font_space.py` precisa do pacote original do Ninja Adventure. Nada que o
  jogo carrega mudou, e o build do SF-04 continua valendo. Suíte: 297 de 297.

## Bloco 16 — Entrega (Enzo)

A página, o PDF e a apresentação ficam fora do repositório: a branch deste bloco leva só
o estado dos cards.

### EN-01 · Página pública no itch.io

- **Estado:** PENDENTE · **Responsável:** Enzo · **Depende de:** SF-04, EN-00
- **Referências:** design, seção 2; `docs/capa.png`.
- **Branch:** `bloco-16-entrega`
- **Entrega:** a página pública, com a capa, a descrição, os controles e as capturas de
  tela, e o build do SF-04.
- **Critérios de aceite:**
  - o link abre numa janela anônima e o jogo roda (ou baixa e roda) de ponta a ponta;
  - os créditos dos conjuntos de arte da seção 11 do design estão na página.
- **Fora do escopo:** —
- **Plano:** a escrever quando o card entrar em andamento.

### EN-03 · Documentação em PDF

- **Estado:** PENDENTE · **Responsável:** Enzo · **Depende de:** SF-04
- **Referências:** design, seções 1 a 10; `docs/capa.png`.
- **Branch:** `bloco-16-entrega`
- **Entrega:** o PDF com a capa e a identificação (nome do jogo, Enzo Shimada Daun e
  Miguel Ribas Berlese, data), o GDD resumido (gênero, público-alvo, sinopse e
  objetivo), as mecânicas e os controles, a arquitetura e as tecnologias e a conclusão
  (os desafios técnicos e as soluções).
- **Critérios de aceite:**
  - tudo o que o PDF diz sai do design e bate com o build;
  - as mecânicas do PDF são as que funcionam no build: a rubrica confere uma contra a
    outra.
- **Fora do escopo:** —
- **Plano:** a escrever quando o card entrar em andamento.

### EN-04 · Apresentação e defesa

- **Estado:** PENDENTE · **Responsável:** Enzo · **Depende de:** EN-01, EN-02, EN-03
- **Referências:** design, seções 1 a 10.
- **Branch:** `bloco-16-entrega`
- **Entrega:** o roteiro da apresentação, com a demonstração jogada pelo link público e
  as perguntas prováveis com as respostas.
- **Critérios de aceite:**
  - o roteiro cabe no tempo da apresentação e foi ensaiado pelos dois;
  - cada um sabe explicar as decisões das partes que fez.
- **Fora do escopo:** —
- **Plano:** a escrever quando o card entrar em andamento.

---

## Fora deste plano

O que a seção 10 do design põe em "Fora, por enquanto" e nos opcionais.

## Correções achadas jogando (Miguel)

Branch `correcao-borda-e-ordem`, saindo da `camada-2`, com o próprio pull request, separado
dos blocos (pedido do Enzo em 2026-12-07).

### MU-09 · Borda do penhasco andável

- **Estado:** CONCLUÍDO · **Responsável:** Miguel · **Depende de:** MU-01
- **Referências:** design, seções 3 ("Salas") e 8 ("Formato das salas").
- **Branch:** `correcao-borda-e-ordem`
- **Entrega:** o colisor do penhasco e da água segue a beirada desenhada nas peças da grade
  dos cantos.
- **Por que** (achado jogando pelo Miguel, em 2026-12-07): com a grade dos cantos, todo
  tile com algum canto de penhasco ou de água ganhava colisor no tile inteiro. Na borda de
  baixo das salas, a peça de borda (a `t02` de cada conjunto) desenha o chão nas 12 a 13
  linhas de cima e o penhasco só nas 3 ou 4 de baixo: andando para baixo, o ninja parava
  0,75 de tile antes da beirada desenhada (medido na sala do baú), em todas as salas. As
  peças de água e de nuvem desenham a margem no meio do tile.
- **Critérios de aceite:**
  - andando para baixo, o ninja chega à beirada desenhada; as outras bordas continuam
    segurando;
  - o caminho dos inimigos (`RoomLayout.Blocks`) não muda.
- **Fora do escopo:** —
- **Plano:**
  - *Arquivos:* `Core/RoomLayout.cs` ganha o `RockParts` e o `WaterParts`: as partes do
    tile cujo canto é penhasco ou água. A divisa fica no meio, na horizontal; na vertical,
    a 1/4 do tile de baixo no penhasco e no meio na água (medido nas peças de borda dos três
    mundos e do santuário). Casos novos em `RoomLayoutTests.cs`. `Editor/RoomBuilder.cs`:
    nas salas com a grade dos cantos, os tilemaps `Walls` e `Water` desligam o colisor dos
    tiles e ganham caixas com essas partes, juntadas pela linha e unidas pelo
    `CompositeCollider2D` do tilemap; regravadas só se mudarem, como a `Border`. Sem
    nenhuma parte, o composite sai, porque guardava a forma antiga e não aceita ser
    desligado.
  - *Salas remontadas:* todas, menos as que o Bloco 12 do Enzo está mexendo (as três arenas
    e as salas do baú dos Mundos 2 e 3). Elas ganham a borda nova quando forem remontadas
    pelo "Enma/Montar salas" depois do merge.
  - *Prova:* o RED com o esqueleto que devolve a lista vazia (só os casos com penhasco ou
    água falham; o do tile de chão passa) e o GREEN; no jogo, até onde os pés do ninja
    descem na sala do baú, antes e depois; remontar duas vezes dá o mesmo arquivo.
  - *Commits:* `card MU-09: plano`; `card MU-09: partes do tile com penhasco`;
    `card MU-09: partes do tile com água`; `card MU-09: borda do penhasco andável`, que
    muda o estado para CONCLUÍDO.
- **Resultado:** no RED, com o esqueleto que devolve a lista vazia, falharam os três casos
  de penhasco e, depois, o da água; o do tile de chão passou. GREEN com a suíte em 221.
  No jogo, na sala do baú, os pés do ninja paravam 0,75 acima da beirada desenhada e
  passaram a parar nela (0,00) nas três colunas medidas, com a borda de cima segurando.
  Remontar duas vezes deu o mesmo md5. O composite de um tilemap sem nenhuma parte
  guardava a forma antiga e não aceita ser desligado: ele sai do objeto e volta quando há
  partes. As três arenas e as salas do baú dos Mundos 2 e 3 ficaram para depois do Bloco
  12; o Enzo as remontou no SA-03, ao trazer a correção (`a7d455a`), e remontar de novo no
  Bloco 13 deu o mesmo arquivo.

### IN-09 · Inimigos comuns ordenados pelo pé

- **Estado:** CONCLUÍDO · **Responsável:** Miguel · **Depende de:** IN-05
- **Referências:** design, seção 7 (item 6, ordenar pelo pé); CH-06, que faz o mesmo no
  Fujin e no Oni.
- **Branch:** `correcao-borda-e-ordem`
- **Entrega:** os inimigos comuns dos três mundos ordenados pelo pé, como os adereços.
- **Por que** (achado jogando pelo Miguel, em 2026-12-07): os inimigos pareciam atravessar
  os adereços. A física segura: nos pilares da Sala 1, o pé do monge, do kappa e da lanterna
  não entrou em colisor nenhum em 6 s de perseguição. O que falha é o desenho: os adereços
  se ordenam pelo pé (Pivot) e os inimigos pelo centro do sprite, uma unidade acima do pé;
  um inimigo até uma unidade à frente de um pilar era desenhado atrás dele. É o "outro card"
  que o CH-06 deixa para os inimigos comuns.
- **Critérios de aceite:** um inimigo na frente de um adereço é desenhado na frente dele, e
  atrás, atrás.
- **Fora do escopo:** o Fujin e o Oni (CH-06) e o ninja, que fica na `Game.unity`, aberta no
  Bloco 12 do Enzo.
- **Plano:**
  - *Arquivos:* o `Sprite Sort Point` vai para `Pivot` no corpo do `Monk`, `Lantern`,
    `Kappa` e `FlameOrange`; as variantes dos Mundos 2 e 3 herdam.
  - *Prova:* a captura de um monge logo à frente de um pilar da Sala 1, antes e depois.
  - *Commits:* `card IN-09: plano`; `card IN-09: inimigos ordenados pelo pé`, que muda o
    estado para CONCLUÍDO.
- **Resultado:** a física já segurava: o pé do monge, do kappa e da lanterna não entrou
  em colisor nenhum em 6 s de perseguição nos pilares da Sala 1. Com o pé, os monges
  logo à frente dos pilares passaram a ser desenhados na frente, e o de trás continuou
  atrás (capturas antes e depois). Só a linha do `Sprite Sort Point` mudou em cada
  prefab, trocada no texto: salvar pelo editor regravava campos de outros cards (a
  corrente da kusarigama no `SlashArc`). O ninja não mudou: o `SortingGroup` da raiz já o
  ordena pelo pé (CH-06).

