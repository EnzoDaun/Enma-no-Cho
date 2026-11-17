# Enma no Chō — Plano de Implementação

> **Para agentes:** execute tarefa por tarefa, na ordem do cronograma (que não é
> a ordem dos números). As etapas usam checkbox
> (`- [ ]`). Marque cada uma só com a evidência na mão (saída do teste, do console
> ou da compilação). Commit local por tarefa é do Claude Code, com a aprovação do
> Enzo no pedido de permissão; push, merge, reset e branch -d são só do Enzo
> (regras de execução).

**Objetivo:** construir a demo descrita em [`design.md`](design.md) (o dono das
decisões e dos números), cobrindo os 6 critérios da rubrica até a entrega (data no topo do design).

**Arquitetura:** a lógica pura fica em classes C# testáveis (`Game.Core`), e os
componentes do Unity só as embrulham (`Game.Runtime`). Há uma cena de menu e uma
cena de jogo; nela, as salas de cada mundo ficam lado a lado e são percorridas em
sequência. Inimigos e chefe são máquinas de
estados com `enum`.

**Tech stack:** Unity 6000.5.9f1, URP 2D 17.6, Input System 1.20, Unity Test
Framework 1.7 (EditMode), importador de Aseprite 5.0.3, MCP for Unity 10.0.0 (stdio).

---

## Regras de execução

- **TDD nas tarefas marcadas com (TDD):** escreva o teste, confirme que ele falha
  pelo motivo certo, escreva o mínimo para passar, rode a suíte inteira.
- **No começo de cada tarefa com testes**, escreva no relatório, em português
  simples, o que cada caso de teste verifica e por quê.
- **Tarefas sem lógica** (cena, importação, UI) se provam com o console do Unity
  sem erros e com a lista de conferência da tarefa, jogada pelo Enzo.
- **Lotes:** o Enzo pode pedir várias tarefas de uma vez. O Claude Code executa na
  ordem, faz o commit de cada uma ao terminá-la e segue para a próxima. Para no fim
  do lote ou no primeiro bloqueio: teste que não falha ou não passa pelo motivo
  esperado, erro no console sem causa clara, ou decisão fora do desenho aprovado.
- **Um commit por tarefa, feito pelo Claude Code:** com a suíte inteira passando e o
  console sem erro, um commit local só com os arquivos daquela tarefa. Cada
  `git commit` passa pelo pedido de permissão do `.claude/settings.json`, que o Enzo
  aprova. Push, merge, reset e branch -d continuam só do Enzo.
- **Conferência jogando depois do lote:** o que ela encontrar vira um commit de
  correção da mesma tarefa (`tarefa N: corrige ...`).
- **Mensagem de commit:** uma linha só, no formato `tarefa N: descrição curta`
  (ex.: `tarefa 1: health com testes`), sem corpo e sem trailer. Assim cada commit
  aponta para a tarefa deste plano.
- **Assets de origem:** as pastas `extraidos` (Ninja Adventure) e `assets novos que achei`
  (os complementos da seção 7 do design), ao lado do repositório (em cada máquina). Copie
  para `Assets/_Project/Art/...` só o que a tarefa usa, nunca um conjunto inteiro.

## Ordem e lotes

Os Lotes 1 a 4 e 7 a 9 (Tarefas 11, 14 a 21 e 28 a 45) estão feitos, e a Tarefa 25 do
Lote 6 também. O que falta segue a seção 10 do design, e cada lote termina com um jogo
apresentável. A conferência da Tarefa 25 (2026-10-07) pediu dois lotes novos, que vêm
antes do resto do Lote 6, porque o que ela achou aparece em qualquer partida. O Lote 10
corrige a Tarefa 25 e dá a cada arma um jeito próprio, com os stats na tela, que era o
que tinha reprovado a conferência; ele foi aprovado em 2026-10-07. O Lote 11 começa pelo
combo da lança (Tarefa 52), pequena, que conserta o 2º golpe dela, que nunca saía, e depois faz
os inimigos contornarem obstáculos, troca os avisos do Oni por fogo e fumaça, dá a ele
uma segunda fase de verdade e põe o cursor.
Depois vem o resto da estrutura da partida (Lote 6), que traz a sala segura e o save, e
por último a variedade (Lote 5). Enquanto a Sala 3 não existe, a sala do baú fica entre a
Sala 2 e a arena. O poder vem junto com o atirador porque os dois usam o mesmo projétil,
e o leque de fogo (Tarefa 24) vem depois dele pelo mesmo motivo. Se o tempo apertar, o
primeiro corte é a Tarefa 24: a transição, o combo de cortes e a pancada dupla já mudam
a segunda fase.

| Lote | Tarefas, nessa ordem |
|---|---|
| 10 (feito) | correção da 25, 46 e 47 |
| 11 | 52, 48, 49, 50 e 51 (feitas); correções da 11, 49 e 50, da conferência de 2026-10-07 |
| 12, o último | 13 (build de segurança), 22, 23, 26, 27, 24 e 13 (build final) |

**Lote 12 (2026-10-07):** a apresentação é hoje às 21:00, e o Miguel pediu uma rodada só
para o que falta, e depois só correções do que ele conferir jogando. O Lote 12 junta os
Lotes 6 e 5 e o build, na ordem do que a rubrica (seção 2 do design) mais pede: o
shuriken com Ki (regras e mecânica básica) e os três tipos de inimigo (desafios) vêm
antes da sala segura e do save, e o leque, que é o primeiro corte, fica por último. O
build de segurança sai antes de tudo, para haver um jogo para apresentar mesmo que o
lote não termine. Às 19:00, o Claude Code termina a tarefa em curso, não começa outra e
gera o build final; o que ficar de fora volta para depois da apresentação, até a
entrega.

As salas dos mundos e a sala segura são montadas pelo Claude Code a partir do texto
da Tarefa 41. Retocar uma sala à mão no Tile Palette é opcional, do Enzo, sempre com
o Claude Code fechado, porque o MCP e ele usariam o mesmo editor do Unity; o retoque
se perde quando a sala é remontada do texto.

---

### Tarefa 0: Estrutura e configuração do projeto

**Arquivos:**
- Criar: `Assets/_Project/Scripts/Core/Game.Core.asmdef`
- Criar: `Assets/_Project/Scripts/Runtime/Game.Runtime.asmdef` (referencia `Game.Core` e `Unity.InputSystem`)
- Criar: `Assets/_Project/Tests/EditMode/Game.Tests.EditMode.asmdef` (referencia `Game.Core`; plataforma Editor; NUnit)
- Configurar: renderer 2D do URP com Transparency Sort Mode = Custom Axis `(0, 1, 0)`
- Configurar: Player Settings → Active Input Handling = Input System (conferir o valor atual antes)

- [x] Criar as pastas `Art`, `Audio`, `Scenes`, `Scripts/Core`, `Scripts/Runtime`, `Tests/EditMode` em `Assets/_Project/`
- [x] Criar os três asmdefs
- [x] Console sem erros; preparar o commit

### Tarefa 1: `Health` (TDD)

**Arquivos:** criar `Scripts/Core/Health.cs`; testar em `Tests/EditMode/HealthTests.cs`

- [x] No RED, conferir que o nó `Game.Tests.EditMode` aparece na árvore de resultados
      com os casos abaixo falhando. Este é o primeiro momento em que o assembly de
      testes existe: o Unity não compila um asmdef sem script, então uma suíte com
      "0 testes" rodada antes disso passa sem provar nada.

Casos:
- dano reduz a vida pela quantidade recebida
- a vida nunca fica abaixo de zero
- o evento de morte dispara uma única vez, mesmo com dano depois de morto
- durante a invulnerabilidade, o dano é ignorado; o tempo é passado como parâmetro, e nunca lido do `Time`
- a cura não passa da vida máxima

### Tarefa 2: `Cooldown` (TDD)

**Arquivos:** criar `Scripts/Core/Cooldown.cs`; testar em `Tests/EditMode/CooldownTests.cs`

Casos:
- começa pronto
- depois de usado, não fica pronto antes da duração
- fica pronto exatamente ao completar a duração
- usar enquanto não está pronto não reinicia a contagem

### Tarefa 3: `ComboCounter` (TDD)

**Arquivos:** criar `Scripts/Core/ComboCounter.cs`; testar em `Tests/EditMode/ComboCounterTests.cs`

Casos:
- golpes seguidos avançam 1 → 2 → 3
- depois do 3º, volta ao 1
- se passar a janela (0,5 s) sem atacar, volta ao 1

### Tarefa 4: `RoomState` (TDD)

**Arquivos:** criar `Scripts/Core/RoomState.cs`; testar em `Tests/EditMode/RoomStateTests.cs`

Casos:
- a sala fica trancada enquanto houver inimigo vivo
- abre quando o último inimigo morre
- o evento "sala concluída" dispara uma única vez
- a sala sem inimigos já começa concluída

### Tarefa 5: `BossPhaseTracker` (TDD)

**Arquivos:** criar `Scripts/Core/BossPhaseTracker.cs`; testar em `Tests/EditMode/BossPhaseTrackerTests.cs`

Casos:
- começa na fase 1
- passa para a fase 2 quando a vida chega a 50% ou menos
- a troca de fase dispara uma única vez, mesmo com mais dano depois

### Tarefa 6: Importação dos sprites e das animações (arte substituída na Tarefa 14)

**Arquivos:** `Art/Characters/{Ninja,Monk,Kunoichi,Oni}/` (PNGs das animações usadas, seção 7 do design) e um Animator Controller por personagem

- [x] **Troca de paleta do ninja** (seção 7 do design): criar `tools/recolor_ninja.py`,
      que lê os PNGs do Wind Hashashin em `extraidos` (sem alterar os originais) e grava
      as versões recoloridas em `Art/Characters/Ninja/`. Rodar com
      `uv run --with pillow tools/recolor_ninja.py`.
      O script imprime quantas cores trocou e **lista as cores do sprite que não estão
      no mapa**. Lista vazia precisa aparecer escrita como "0 cores sem mapa", e não
      como saída vazia.
- [x] Gerar uma prancha antes/depois (parado, correr, `1_atk`, `roll`). O Claude Code
      confere a imagem, e o **Enzo aprova a prancha antes do commit**.
- [x] Importar com PPU 32, filtro Point, sem compressão, pivô nos pés
- [x] Criar os clipes: parado, correr, `1_atk`, `2_atk`, `3_atk`, `roll`, dano e morte (o Oni usa as 5 animações da versão grátis)
- [x] **Conferência (Enzo):** cada personagem em cena, animando, com o pivô nos pés e sem borrão

### Tarefa 7: Transição de cena e menu

**Arquivos:** criar `Scripts/Runtime/SceneTransition.cs` e `Scenes/MainMenu.unity`; incluir `MainMenu` e `Game` no Build Profile

- [x] Fade que usa um `CanvasGroup`, com `alpha` de 0 a 1, e depois carrega a cena
- [x] Menu com Start (vai para `Game` com fade) e Sair
- [x] **Conferência (Enzo):** Start leva à cena de jogo com fade (critérios de UI e de passagem de cena)

### Tarefa 8: Ninja (movimento, mira, combo e dash)

**Arquivos:** criar `Scripts/Runtime/PlayerController.cs`, `Scripts/Runtime/SlashArc.cs`, o asset de ações `Settings/GameInput.inputactions` e o asset `PlayerStats`

- [x] Mover com WASD; o corpo vira para o lado em que o mouse está
- [x] O arco de corte gira para a mira e aplica dano (usa `ComboCounter` e `Cooldown`)
- [x] O dash usa `roll`, fica invulnerável e respeita a recarga
- [x] **Conferência (Enzo):** andar nas 8 direções, atacar para cima e para baixo, dash atravessando o golpe do monge sem perder vida

### Tarefa 9: Monge

**Arquivos:** criar `Scripts/Runtime/MonkBrain.cs` e o asset `EnemyStats` do monge

- [x] Estados `Idle → Chase → Windup → Attack → Recover`, como na seção 6 do design
- [x] **Conferência (Enzo):** o monge avisa antes de bater e dá para esquivar

### Tarefa 10: Kunoichi e kunai (substituída pelas Tarefas 22 e 23)

**Arquivos:** criar `Scripts/Runtime/KunoichiBrain.cs` e `Scripts/Runtime/Projectile.cs` (com `ObjectPool<T>`)

- [ ] A kunoichi mantém distância e arremessa, com aviso antes
- [ ] **Conferência (Enzo):** a kunai some ao bater em parede ou no ninja e volta para o pool (conferir no Hierarchy que não acumula)

### Tarefa 11: Oni

**Arquivos:** criar `Scripts/Runtime/OniStats.cs`, `Scripts/Runtime/OniBrain.cs`, o asset `Settings/OniStats.asset` e `Prefabs/Oni.prefab` (layer Enemy), com os sprites do GiantRedSamurai; colocar o Oni no prefab da Arena; modificar `Scripts/Runtime/GameFlow.cs` (a morte do Oni abre a Vitória)

- [x] `OniBrain` com `enum` de estados, no molde do `MonkBrain`: perto do ninja, **corte** (animação de ataque e um `SlashArc` maior); longe, **investida** (animação de carga como aviso), que dá dano no contato e atordoa o Oni se ele bater na layer `Wall`. Avisos e números na seção 6 do design.
- [x] Segunda fase com `BossPhaseTracker`: tinta vermelha e velocidade maior (seção 6 do design)
- [x] Expõe `Died` e a vida só para leitura, como o monge e o ninja: a morte dele abre a Vitória do `GameFlow`, e a vida alimenta a barra da Tarefa 13
- [x] Correção (conferência do Lote 11, 2026-10-07): às vezes o Oni fica com a animação parada num quadro do ataque e segue cortando. Pela leitura do código, a causa é o `Play` do `OniBrain`, que não recomeça um estado que já está tocando: o corte segura o quadro com `animator.speed = 0`, e, com o ninja ainda no alcance, o Oni sai do Recover direto para outro corte sem passar pelo andar, então a animação nunca volta ao quadro 0. Todo começo de golpe (corte, pancada e investida) recomeça a animação do quadro 0 (seção 6 do design). Antes de mudar, reproduzir em Play com o ninja parado no alcance; depois, três cortes seguidos com a animação recomeçando a cada um, no relatório
- [ ] **Conferência (Enzo):** cada ataque avisa antes, tem esquiva e tem janela para atacar; jogar do menu à Vitória
- [ ] A pancada no chão é da Tarefa 21; o fogo depois da investida é opcional (seção 10 do design)

### Tarefa 12: Salas e fluxo do jogo

**Arquivos:**
- Modificar: `Scripts/Runtime/MonkBrain.cs` e `Scripts/Runtime/PlayerController.cs`
- Criar: `Scripts/Runtime/RoomController.cs` e `Scripts/Runtime/GameFlow.cs`
- Criar: `Art/Tiles/` só com `TX Tileset Stone Ground.png` e `TX Tileset Wall.png` do Cainos (PPU 32, Point, sem compressão)
- Modificar: `Scenes/Game.unity` e `ProjectSettings/TagManager.asset` (layer `Wall`)
- Modificar: `Scripts/Runtime/Game.Runtime.asmdef` (referência `UnityEngine.UI`, exigida pelo `Text` dos painéis)

- [x] `MonkBrain` e `PlayerController` repassam o `Health.Died` num `public event Action Died` e expõem a vida atual e a máxima só para leitura. Sem o evento, nem a sala nem o Game Over ficam sabendo da morte, que hoje só toca a animação.
- [x] `MonkBrain.Awake` registra `Debug.LogError` e desliga o componente quando faltar `stats` ou o ninja na cena, em vez de estourar `NullReferenceException` a cada quadro.
- [ ] `RoomController`: conta os inimigos filhos, cria o `RoomState`, assina o `Died` de cada um e, no `Cleared`, some com a porta e libera o gatilho de saída. Sala sem inimigo já entra aberta (o comentário do `RoomState` explica por quê).
- [ ] `GameFlow`: painel do tribunal com as falas (seção 1 do design; clique avança) → Sala 1 → Sala 2 → Arena. Só a sala atual fica ativa. Ao cruzar o gatilho de saída, ativa a próxima sala, leva o ninja ao ponto de entrada dela e centraliza a câmera nela (câmera fixa por sala, seção 4 do design).
- [ ] Morte do ninja, depois da animação: painel de Game Over com "Tentar de novo" (recarrega a cena `Game`, ou seja, o tribunal com vida cheia) e "Menu". Morte do Oni: painel de Vitória com "Menu" e "Sair". Os botões usam o `SceneTransition`.
- [x] Salas em Tilemap: chão sem collider; paredes com `TilemapCollider2D` + `CompositeCollider2D` na layer `Wall`; porta é um objeto com collider na layer `Wall`. Monges por sala na seção 3 do design; a arena fica vazia até a Tarefa 11.
- [x] Main Camera com Pixel Perfect Camera (resolução na seção 4 do design, PPU na seção 7)
- [x] **Conferência (Enzo):** jogar do menu até a arena e do menu à derrota (o Game Over volta ao tribunal com vida cheia). Fecha junto as conferências das tarefas 7 a 9.

### Tarefa 13: Nome do produto e build

**Arquivos:** `ProjectSettings/ProjectSettings.asset` (nome do produto); build em `Builds/`

- [x] Nome do produto "Enma no Chō" (seção 1 do design)
- [ ] Build de Windows gerado sem erros em `Builds/`, que o `.gitignore` já exclui, com o arquivo sem acento (`Builds/EnmaNoCho/EnmaNoCho.exe`); o "Chō" fica no nome do produto, que aparece na janela. No Lote 12 o build sai duas vezes: o de segurança, antes de tudo, e o final, no fim; os dois abrem e chegam ao menu sem erro
- [ ] **Conferência (Enzo):** a rubrica, linha por linha, contra a seção 2 do design, jogando o build e não o editor

### Tarefa 14: Arte nova e orientação do ninja

**Arquivos:**
- Criar: `Scripts/Core/Facing.cs`; testar em `Tests/EditMode/FacingTests.cs`
- Criar: `Art/NinjaAdventure/`, só com o que a tarefa usa (NinjaDark, Monk, Monk2, piso e parede de interior)
- Modificar: `Scripts/Runtime/PlayerController.cs`, `Scripts/Runtime/MonkBrain.cs`, `Scenes/Game.unity`, `Prefabs/Monk.prefab`, os assets do URP (volume de pós-processamento e luz 2D)
- Criar: `Prefabs/Monk2.prefab`, variante do monge com a arte do Monk2
- Remover: `Art/Characters/` e `Art/Tiles/` (arte antiga) e `tools/recolor_ninja.py`

- [x] `Facing` (TDD). Casos: andando, olha para onde anda; numa diagonal, vence o eixo de maior componente, e no empate vence o horizontal; atacando, olha para a mira mesmo andando; parado, olha para a mira; sem movimento e sem mira, mantém a última direção
- [x] Importar com PPU 16, filtro Point, sem compressão, pivô nos pés (seção 7 do design)
- [x] Animators de 4 direções para o ninja e o monge (parado, andar, ataque, pulo e morte), com os mesmos nomes de estado nos dois
- [x] `PlayerController` usa `Facing`; `MonkBrain` toca andar e ataque na direção do ninja
- [x] Pixel Perfect Camera e salas atuais com o piso e a parede do Ninja Adventure, só para o jogo rodar (resolução na seção 4 do design; a forma final das salas é da Tarefa 17)
- [x] Volume de pós-processamento e luz 2D (seção 7 do design)
- [x] Arte antiga removida sem referência quebrada (console sem "Missing")
- [x] **Conferência (Enzo):** andar nas 4 direções sem correr de costas e atacar para os 4 lados. Fecha junto as conferências pendentes das tarefas 7 a 9 e 12.

### Tarefa 15: Golpe, impacto e sons

**Arquivos:** criar `Scripts/Runtime/HitFeedback.cs` e `Scripts/Runtime/CameraShake.cs`; modificar `Scripts/Runtime/SlashArc.cs`, `Scripts/Runtime/PlayerController.cs`, `Scripts/Runtime/MonkBrain.cs`, `Scripts/Runtime/PlayerStats.cs` e `Scripts/Runtime/EnemyStats.cs` (e os assets deles); `Scripts/Runtime/SceneTransition.cs` (devolve `Time.timeScale` a 1 ao trocar de cena); efeitos em `Art/NinjaAdventure/FX/`; flash branco em `Art/Shaders/SpriteFlash.shader` e o material dele; sons em `Audio/Sfx/`

- [x] Efeito de corte do Ninja Adventure girado para a mira, alternando o lado a cada passo do combo, com o 3º golpe maior (seção 4 do design)
- [x] No acerto: pausa, inimigo branco por um quadro, empurrão e tremida de tela (valores na seção 5 do design, guardados nos stats)
- [x] Morte: quadro de morte, fumaça do Ninja Adventure e o objeto some
- [x] Dash com a pose de pulo e rastro
- [x] Sons de golpe, acerto, dano, morte e dash, do próprio Ninja Adventure
- [x] **Conferência (Enzo):** o combo é legível e cada acerto pesa

### Tarefa 16: Tribunal, diálogo e menu

**Arquivos:** criar `Scripts/Core/Typewriter.cs` (testar em `Tests/EditMode/TypewriterTests.cs`), `Scripts/Runtime/DialogBox.cs`, `Prefabs/Rooms/Tribunal.prefab` e a UI do Ninja Adventure em `Art/NinjaAdventure/Ui/` (caixa, retrato, seta, fonte e botões); modificar `Scripts/Runtime/GameFlow.cs`, `Scenes/Game.unity` e `Scenes/MainMenu.unity`

- [x] `Typewriter` (TDD). Casos: começa sem letra visível; mostra mais letras conforme o tempo passa, no ritmo configurado; completar mostra o texto inteiro na hora; só termina com o texto inteiro visível; avançar depois de completar não esconde o texto de novo; texto vazio já começa terminado
- [x] `DialogBox` com a caixa e o retrato do Ninja Adventure, o nome de quem fala e a seta de "tem mais"; um clique completa a fala e o seguinte avança (seção 3 do design)
- [x] Prefab do tribunal: piso vermelho, pilares, torii, a estátua de Enma e luzes (seções 3 e 7 do design)
- [x] Menu com o tribunal ao fundo, o título e os botões do tema do Ninja Adventure, tingidos para o tom escuro; o logo desenhado é opcional (seção 10 do design)
- [ ] **Conferência (Enzo):** as falas entram letra a letra, o clique completa e avança, e o menu tem fundo e botões do jogo

### Tarefa 17: Salas com forma própria

**Arquivos:** criar `Prefabs/Rooms/Room1.prefab`, `Prefabs/Rooms/Room2.prefab`, `Prefabs/Rooms/Arena.prefab`, as Tile Palettes em `Art/NinjaAdventure/Palettes/` e os adereços em `Prefabs/Props/`; modificar `Scenes/Game.unity`

- [x] Sala 1, Sala 2 e Arena viram prefabs, sem mudar o comportamento da Tarefa 12
- [x] Tile Palettes de chão, parede e água; adereços com colisão (pilar, estátua, lanterna com luz e chama espiritual com luz)
- [x] A água do Sanzu, nas bordas da arena, bloqueia como parede
- [x] Forma de cada sala da seção 3 do design: vem do texto da Tarefa 41
- [ ] **Conferência (Enzo):** cada sala tem forma e tema próprios, e as portas continuam trancando e abrindo

### Tarefa 18: Texto legível, Enma e fala do renascimento

**Arquivos:** criar `Scripts/Core/TribunalLines.cs` (testar em `Tests/EditMode/TribunalLinesTests.cs`); criar `Scripts/Runtime/RunProgress.cs` (contador de mortes da partida) e `Scripts/Runtime/IntegerCanvasScale.cs` (Canvas em escala inteira); `tools/widen_font_space.py` regrava `Art/NinjaAdventure/Ui/NormalFont.ttf` com o espaço de 3 px; modificar `Scripts/Runtime/DialogBox.cs`, `Scripts/Runtime/GameFlow.cs` e `Scenes/Game.unity`; retrato `Art/NinjaAdventure/Ui/SultanFaceset.png`

- [x] Medir antes de trocar: o tamanho em que a fonte é importada, o tamanho em que é exibida e a largura do espaço. Corrigir para a grade de 9 px e um espaço entre palavras maior (seção 7 do design); a ferramenta de texto escolhida se prova nessa medição.
- [x] `TribunalLines` (TDD). Casos: sem mortes, devolve as falas de abertura; com 1 morte, as de renascimento; com várias mortes, continuam as de renascimento. O contador de mortes sobrevive à recarga da cena e zera ao voltar ao menu.
- [x] Retrato de Enma trocado pelo do Sultan (seção 7 do design)
- [ ] **Conferência (Enzo):** o texto se lê sem esforço, e Enma muda de fala depois de morrer

### Tarefa 19: HUD

**Arquivos:** criar `Scripts/Runtime/Hud.cs` e `Scripts/Runtime/EnemyHealthBar.cs`; peças de UI do Ninja Adventure em `Art/NinjaAdventure/Ui/`; modificar `Scenes/Game.unity` e os prefabs dos inimigos

- [x] Corações de vida, acompanhando a vida máxima (que muda na Tarefa 26)
- [x] Barra do chefe no topo, com o nome dele, só na arena
- [x] Barrinha leve sobre cada inimigo, que só aparece depois do primeiro dano (seção 4 do design)
- [x] O `Hud` lê a vida dos componentes e não guarda cópia dela
- [ ] **Conferência (Enzo):** dá para ler a vida de todos sem poluir a tela

### Tarefa 20: Telas, controles e música

**Arquivos:** criar `Scripts/Runtime/PauseMenu.cs` e `Scripts/Runtime/MusicPlayer.cs`; músicas em `Audio/Music/`; ícones de entrada em `Art/NinjaAdventure/Ui/` e o painel de controles em `Prefabs/Ui/ControlsPanel.prefab`; modificar `Scripts/Runtime/GameFlow.cs`, `Scripts/Runtime/RoomController.cs` (música da sala), `Scripts/Runtime/HitFeedback.cs` (a pausa do acerto respeita a pausa do jogo), `Scenes/Game.unity` e `Scenes/MainMenu.unity`

- [x] Game Over e Vitória no estilo do Ninja Adventure (seção 3 do design)
- [x] Pausa no Esc, com os controles na tela; os mesmos ícones de teclado e mouse aparecem no tribunal (seção 4 do design)
- [x] Botão Créditos no menu, com o Ninja Adventure (Pixel-boy e AAA, seção 11 do design)
- [ ] Música por lugar: menu e tribunal, salas, Oni e sala segura (seção 7 do design). Menu, tribunal, salas e Oni feitos na Tarefa 20; a faixa da sala segura (`Audio/Music/9 - Quiet.ogg`) já está no projeto e é ligada na Tarefa 26
- [ ] **Conferência (Enzo):** as telas combinam com o resto do jogo, e as músicas combinam com cada lugar

### Tarefa 21: Oni justo e legível

**Arquivos:** modificar `Scripts/Runtime/OniBrain.cs`, `Scripts/Runtime/OniStats.cs`, `Settings/OniStats.asset` e `Prefabs/Oni.prefab`; criar `Scripts/Runtime/ShockwaveRing.cs` e `Scripts/Runtime/GroundMark.cs` (as marcas de aviso no chão, na cor única da seção 6 do design); o prefab perde a linha antiga da investida (`LineRenderer`)

- [x] Encostar no Oni não tira vida, exceto durante a investida (seções 4 e 6 do design)
- [x] A área que recebe golpes é o corpo, e não o quadro inteiro
- [x] Avisos no chão do tamanho exato do golpe: o arco do corte e a faixa da investida
- [x] Pancada no chão com o anel de onda de choque
- [ ] **Conferência (Enzo):** cada ataque se lê pelo aviso, e a esquiva volta a ter graça

### Tarefa 22: Projétil, Ki e shuriken

**Arquivos:** criar `Scripts/Core/KiMeter.cs` (testar em `Tests/EditMode/KiMeterTests.cs`) e `Scripts/Runtime/Projectile.cs` (com `ObjectPool<T>`); modificar `Scripts/Runtime/PlayerController.cs`, `Scripts/Runtime/PlayerStats.cs`, `Settings/GameInput.inputactions` (ação Power; a Interact entrou na Tarefa 25) e `Scripts/Runtime/Hud.cs`; sprites do shuriken e da bola de fogo

- [x] `KiMeter` (TDD). Casos: começa cheio; gastar tira 1 carga; sem carga não gasta e avisa; cada 3 acertos enchem 1 carga; nunca passa do máximo
- [x] `Projectile`: voa em linha reta, some ao bater em parede ou no alvo e volta ao pool; a camada que acerta é de quem atira (seção 8 do design)
- [x] Shuriken no botão direito, gastando Ki; cargas de Ki no HUD
- [x] A pausa é reorganizada para caber a linha do Poder: com ela, o painel de controles chega a 137 px e não cabe entre o título e os botões (relatório do Lote 10)
- [ ] **Conferência (Enzo):** o shuriken é útil sem substituir a espada; os projéteis não se acumulam no Hierarchy

### Tarefa 23: Atirador, tanque e Sala 3

**Arquivos:** criar `Scripts/Runtime/ShooterBrain.cs`, `Scripts/Runtime/TankBrain.cs`, os prefabs e os assets de stats deles; modificar `Prefabs/Rooms/Room2.prefab`, o prefab da Sala 3 (o formato vem da Tarefa 41) e `Settings/World1.asset`

- [ ] Atirador e tanque como na seção 6 do design, com a barrinha de vida da Tarefa 19
- [ ] Sala 2 com a mistura nova; Sala 3, montada do texto da Tarefa 41, entra no asset do Mundo 1 entre a sala do baú e a arena (seção 3 do design)
- [ ] **Conferência (Enzo):** cada sala pede uma tática diferente

### Tarefa 24: Leque de fogo do Oni

**Arquivos:** modificar `Scripts/Runtime/OniBrain.cs`, `Scripts/Runtime/OniStats.cs` e `Settings/OniStats.asset`

- [ ] Na segunda fase, o leque de 5 bolas de fogo, com as linhas marcadas no chão antes (seção 6 do design), usando o `Projectile` da Tarefa 22; entra junto dos ataques novos da Tarefa 50
- [ ] **Conferência (Enzo):** a segunda fase é mais difícil, mas continua justa

### Tarefa 25: Moedas, baús e armas

**Arquivos:** criar `Scripts/Core/Wallet.cs` (testar em `Tests/EditMode/WalletTests.cs`), `Scripts/Runtime/WeaponStats.cs` com os assets em `Settings/Weapons/` (katana, lança e sai), `Scripts/Runtime/Interactable.cs` (a regra do E), `Scripts/Runtime/Coin.cs`, `Scripts/Runtime/Chest.cs`, `Scripts/Runtime/WeaponPickup.cs`, os prefabs `Prefabs/Coin.prefab`, `Prefabs/WeaponPickup.prefab` e `Prefabs/Props/LanceChest.prefab` e `SaiChest.prefab`; copiar do conjunto de arte a moeda, o baú, as três armas e o `Coin.wav`; modificar `Scripts/Core/RoomLayout.cs` (`1` e `2` são os baús; teste em `RoomLayoutTests.cs`), `Scripts/Editor/RoomBuilder.cs`, `Prefabs/Rooms/ChestRoom.txt` e o prefab dela, `Settings/World1.asset`, `Scripts/Runtime/PlayerController.cs`, `Scripts/Runtime/PlayerStats.cs` e o asset (os números do ataque foram para as armas; entra o alcance do E), `Scripts/Runtime/EnemyStats.cs`, `Scripts/Runtime/MonkBrain.cs` e os prefabs dos monges, `Scripts/Runtime/HitFeedback.cs` (som da moeda), `Scripts/Runtime/Hud.cs`, `Settings/GameInput.inputactions` (ação Interact no E), a fatia do E em `Art/InputIcons/kb_dark_all.png.meta`, `Prefabs/Ui/ControlsPanel.prefab` (linha "Interagir"), `Tests/EditMode/ComboCounterTests.cs` (combos de 2 e 4 golpes) e `Scenes/Game.unity`. O `GameFlow` não mudou: ele já percorre o asset do mundo

- [x] `Wallet` (TDD). Casos: começa em 0; somar aumenta o saldo; gastar com saldo suficiente baixa e confirma; sem saldo suficiente devolve false e não muda nada; valor negativo em somar ou gastar é erro de programação e lança `ArgumentOutOfRangeException`
- [x] Moedas caem dos inimigos e aparecem no HUD (seção 5 do design)
- [x] `PlayerController` usa a `WeaponStats` da arma atual (seção 5 do design)
- [x] Sala do baú, montada do texto da Tarefa 41, com os dois baús, entra no asset do Mundo 1 entre a Sala 2 e a arena; pegar uma arma deixa a atual no chão (seções 3 e 4 do design)
- [x] **Conferência (Miguel, 2026-10-07):** reprovada. As três armas parecem a mesma (vira a Tarefa 46); o painel de controles quebra na pausa e na Sala 1, porque a linha "Interagir" entrou sem o painel crescer (print da pausa na conferência). O relatório da tarefa trouxe mais dois pontos: o ícone do E cobre o baú logo depois de abrir, e a moeda de 7 px não se lê como moeda
- [x] Correção (`tarefa 25: corrige ...`): o painel de controles, na pausa e na Sala 1, cresce com o número de linhas, e a coluna dos nomes cabe "Interagir" numa linha só; a arma sai do baú para a célula de chão ao lado dele, e não embaixo (seção 4 do design); a moeda passa à `Coin2` animada no chão e ao primeiro quadro dela no HUD (seção 4 do design). Capturas da pausa e da Sala 1 em 1280×720 e 1920×1080 no relatório. A causa: as duas instâncias do painel guardavam a altura antiga, e o prefab crescia sem elas verem. Agora o `Scripts/Runtime/PanelFit.cs` mede o painel pelos filhos, as linhas ficam a cada 16 px para a pausa caber entre o título e os botões, e o `ControlsHint` esconde o painel da Sala 1 enquanto a pausa está aberta, porque os dois se cobriam
- [x] Segunda correção (verificação das capturas do Lote 10, 2026-10-07): o painel ainda aparece com uma faixa marrom em L em cima e à esquerda. A causa está no `nine_path_panel.png`: o miolo dele (6×6 px) tem a linha de sombra de cima e da esquerda, e com a borda de 5 px essa linha fica no meio esticado e vira uma faixa de 1/6 do painel. A borda passa a 6 em cima e à esquerda (5 embaixo e à direita), e o relatório traz a captura de cada lugar que usa o sprite (pausa, Sala 1, painel da pausa da Tarefa 47, quadro da arma no HUD, menu e o que mais usar). O conteúdo fica a pelo menos 2 px da moldura de dentro em todos os lados: na Sala 1, "Interagir" encosta na borda direita. O `GoldCoin.png`, sem uso, sai do projeto
- [x] **Conferência da correção (Miguel, 2026-10-07):** aprovada. O painel cabe inteiro nas duas telas, o baú aberto fica à vista e a moeda se lê como moeda

### Tarefa 26: Recompensa e sala segura

**Arquivos:** criar `Scripts/Runtime/OniHeart.cs`, `Scripts/Runtime/Blacksmith.cs`, `Scripts/Runtime/Npc.cs`; modificar o prefab da sala segura (o formato vem da Tarefa 41), `Settings/World1.asset` e `Scripts/Runtime/GameFlow.cs`

- [ ] Coração do Oni ao fim da luta (seção 5 do design)
- [ ] Sala segura com o ferreiro, um NPC que usa a `DialogBox` e o santuário, ligada pela porta depois da arena; sair dela mostra a Vitória (seção 3 do design)
- [ ] O nível no ferreiro aparece no quadro da arma do HUD e na pausa, e a nota de Dano conta o ferreiro (Tarefa 47, seção 4 do design)
- [ ] **Conferência (Enzo):** jogar do menu até a Vitória passando pela sala segura

### Tarefa 27: Salvar e continuar

**Arquivos:** criar `Scripts/Core/SaveData.cs` (testar em `Tests/EditMode/SaveDataTests.cs`), `Scripts/Runtime/SaveSystem.cs` e `Scripts/Runtime/Shrine.cs`; modificar `Scenes/MainMenu.unity`

- [ ] `SaveData` (TDD). Casos: o que é salvo volta igual (nome, arma, nível no ferreiro, moedas, vida máxima); arquivo corrompido vira "sem save", sem exceção; valores fora da faixa são corrigidos ao carregar
- [ ] O nome carregado passa pelo mesmo filtro do campo do nome (`PlayerName` com o `NormalFontCharset.txt`): um save editado à mão não pode pôr na tela letra que a fonte não desenha
- [ ] O santuário salva e devolve os onigiris; "Continuar" no menu começa na sala segura e fica desligado sem save (seções 3 e 4 do design)
- [ ] **Conferência (Enzo):** salvar, fechar o jogo, abrir e continuar com tudo igual

### Tarefa 28: Fonte, título, botão e pausa

**Arquivos:** modificar `tools/widen_font_space.py`, `Art/NinjaAdventure/Ui/NormalFont.ttf`, `Scenes/Game.unity`, `Scenes/MainMenu.unity`, `Settings/GameInput.inputactions` e `Scripts/Runtime/PauseMenu.cs` (o `PlayerController` não muda: ele nunca usou a ação Pause); o script também cria o "ō" e o "Ō" e grava a imagem de antes e depois em `Temp/font_preview.png`

- [x] O script da fonte redesenha o "i" e o "í" como haste reta, sem base (seção 7 do design), e gera uma imagem de antes e depois para o Enzo aprovar
- [x] O botão do Game Over passa a dizer "Renascer" e cabe no botão (seção 3 do design)
- [x] Título do menu como texto normal na fonte do jogo, em tamanho grande, com o "ō" criado na fonte (seções 3 e 7 do design)
- [x] A pausa ganha um mapa de ações próprio, que não desliga com o ninja; sai o religar da ação a cada quadro (seção 8 do design)
- [ ] **Conferência (Enzo):** o "i" se lê como "i", o título combina com o resto, e o Esc pausa em qualquer momento

### Tarefa 29: Menu do Sanzu

**Arquivos:** modificar `Scenes/MainMenu.unity`; criar o cenário do menu com o tileset de água, o torii, as chamas espirituais e a névoa do Ninja Adventure

- [x] Fundo próprio: o rio Sanzu à noite, com a câmera andando devagar (seção 3 do design)
- [x] Botões "Nova jornada", "Créditos" e "Sair"; "Continuar" entra na Tarefa 27
- [ ] **Conferência (Enzo):** o menu tem cara própria e não repete o tribunal

### Tarefa 30: Abertura com prólogo, despertar e nome

**Arquivos:** criar `Scripts/Core/PlayerName.cs` (testar em `Tests/EditMode/PlayerNameTests.cs`), `Scripts/Runtime/CutscenePlayer.cs`, `Scripts/Runtime/CutsceneScript.cs`, o asset de passos da abertura (`Settings/Opening.asset`) e `Prefabs/Rooms/Prologue.prefab`; modificar `Scripts/Runtime/DialogBox.cs`, `Scripts/Runtime/GameFlow.cs`, `Scripts/Runtime/RunProgress.cs`, `Scripts/Runtime/MusicPlayer.cs` (silêncio da abertura), `Prefabs/Rooms/Tribunal.prefab` (olhos de Enma), `Scenes/Game.unity` e `tools/widen_font_space.py` (grava `Art/NinjaAdventure/Ui/NormalFontCharset.txt`, as letras que a fonte desenha, que o campo do nome usa como filtro); retrato do ninja, ninja vermelho, grama e som de voz do Ninja Adventure

- [x] `PlayerName` (TDD). Casos: espaços nas pontas saem; nome vazio vira "Shinobi"; nome longo é cortado em 12 letras; caracteres que a fonte não desenha são recusados (seção 1 do design)
- [x] `CutscenePlayer` roda os passos em ordem e pode ser pulado; só toca em jogo novo (seções 1 e 8 do design)
- [x] A `DialogBox` aceita quem fala em cada fala (Enma ou o shinobi, com o retrato de cada um) e troca {nome} pelo nome
- [x] Prólogo no campo com os ninjas inimigos, "ACORDE!" no escuro e o despertar no tribunal, como na seção 1 do design
- [x] O nome fica no `RunProgress` até o save existir (Tarefa 27)
- [ ] **Conferência (Enzo):** a abertura conta a história sem travar, dá para pular, e o nome aparece nas falas, inclusive nas de renascimento

### Tarefa 31: Í na fonte

**Arquivos:** modificar `tools/widen_font_space.py`, `Art/NinjaAdventure/Ui/NormalFont.ttf` e `Art/NinjaAdventure/Ui/NormalFontCharset.txt` (os dois gerados pelo script)

- [x] O script cria o "Í" a partir do "I", com o acento do "í" (seção 7 do design), e grava o antes e depois em `Temp/font_preview.png` para o Enzo aprovar
- [x] `NormalFontCharset.txt` passa a ter o "Í", conferido por contagem (uma letra a mais que antes) e por busca do caractere no arquivo
- [x] **Conferência (Enzo):** o nome "ÍTALO" entra no campo e aparece nas falas sem encostar na linha de cima

### Tarefa 32: Play no editor começa pelo menu

**Arquivos:** criar `Scripts/Editor/PlayFromMainMenu.cs` (a pasta `Editor`, sem asmdef, já fica fora do build)

- [x] Ao carregar o editor, o Play passa a abrir a primeira cena do Build Settings, lida de `EditorBuildSettings.scenes` e não escrita no código (seção 8 do design)
- [x] Item de menu "Enma/Começar pelo menu", ligado por padrão; desligado, o Play volta a abrir a cena aberta. A escolha fica nas preferências do editor da máquina, fora do repositório
- [x] Prova: com a `Game` aberta, o Play abre o `MainMenu`; com o item desligado, abre a `Game`; console sem erro nos dois casos
- [x] **Conferência (Enzo):** dar Play com qualquer cena aberta e cair no menu

### Tarefa 33: Passagem entre salas

**Arquivos:** criar `Scripts/Runtime/ScreenFader.cs`; modificar `Scripts/Runtime/CutscenePlayer.cs`, `Scripts/Runtime/GameFlow.cs`, `Scripts/Runtime/RoomController.cs` (nome da sala), `Scripts/Runtime/PauseMenu.cs` (não abre durante a passagem), os prefabs das salas, `Scenes/Game.unity` e os Créditos em `Scenes/MainMenu.unity`; copiar `GUISprite.png` do Crimson Fantasy GUI para `Art/CrimsonFantasy/`

- [x] `ScreenFader` é o único dono da camada preta; o `CutscenePlayer` usa ele nos passos de escurecer e piscar e, ao terminar (jogado ou pulado), deixa a tela preta em vez de apagar o preto na hora (seção 8 do design)
- [x] Toda troca de sala passa pelo mesmo caminho do `GameFlow`: preto, sala montada por trás, nome da sala com o enfeite por cerca de 1,2 s, fade de 0,8 s e o ninja ligado só no fim. O tempo de jogo fica parado enquanto o nome está na tela, com o fade em tempo sem escala, e a pausa não abre durante a passagem (seção 3 do design). As durações ficam em campos serializados
- [x] Cada sala de combate tem o nome da tabela da seção 3 do design num campo do `RoomController`
- [x] Créditos com Androx, Crimson Fantasy GUI, CC BY 4.0 (seção 11 do design)
- [x] **Conferência (Enzo):** jogar a abertura inteira, pular a abertura, e morrer e renascer: os três caminhos chegam à Sala 1 sem piscar, e a passagem da Sala 1 para a 2 e para a arena é igual

### Tarefa 34: Controles animados

**Arquivos:** criar `Scripts/Core/TutorialChecklist.cs` (testar em `Tests/EditMode/TutorialChecklistTests.cs`), `Scripts/Runtime/KeyPressAnimation.cs` e `Scripts/Runtime/ControlsHint.cs`; copiar para `Art/InputIcons/` só a folha de teclado escuro e a do mouse do Controller & Keyboard Icons; modificar `Prefabs/Ui/ControlsPanel.prefab`, `Scripts/Runtime/RoomController.cs` (evento `Cleared`, que encerra o painel com a sala limpa), `Scripts/Runtime/RunProgress.cs` (o painel aparece uma vez por partida), `Scenes/Game.unity` e os Créditos em `Scenes/MainMenu.unity`

- [x] `TutorialChecklist` (TDD). Casos: começa com tudo pendente; fazer uma ação marca só ela; repetir a ação não muda nada; só termina quando todas foram feitas; encerrar à força (sala limpa) termina mesmo com ações pendentes
- [x] Cada tecla e o mouse alternam o desenho solto e o apertado num ritmo fixo; no WASD, uma tecla acende por vez, em sequência
- [x] Painel da Sala 1 com mover, atacar e esquivar, só na primeira entrada da partida (seção 3 do design); cada linha some ao fazer a ação, e o painel some quando a lista termina
- [x] O `ControlsPanel` (tribunal e pausa) usa os mesmos ícones animados
- [x] Créditos com Vryell, Controller & Keyboard Icons (seção 11 do design)
- [x] **Conferência (Enzo):** dá para aprender a jogar só pelo painel, sem explicação de fora

### Tarefa 35: Barra do chefe

**Arquivos:** modificar `Scripts/Runtime/Hud.cs`, `Scripts/Runtime/OniBrain.cs` (expõe o limiar da fase 2 que já está no `OniStats`) e `Scenes/Game.unity`; a moldura vem do `Art/CrimsonFantasy/GUISprite.png` da Tarefa 33, fatiada em pontas, meio e enfeite central

- [x] Barra com a moldura, o nome "Oni do Sanzu" e a marca da fase 2 (seção 4 do design). A marca vem do `phaseTwoThreshold` do `OniStats`, e não de um 0,5 escrito no HUD. Largura em pixels inteiros, como hoje, e o meio repetido (Tiled), não esticado, para não borrar o pixel
- [x] A barra entra deslizando do topo, em cerca de 0,4 s, no fim do fade da arena (seção 4 do design)
- [x] Rastro: a parte perdida fica clara por cerca de 0,4 s e desce até o valor novo. O `Hud` continua lendo a vida do Oni a cada quadro, sem cópia; o rastro guarda só a própria posição
- [x] **Conferência (Enzo):** dá para ver quanto cada golpe tirou e onde começa a segunda fase

### Tarefa 36: Cura com onigiri

**Arquivos:** criar `Scripts/Core/Provisions.cs` (testar em `Tests/EditMode/ProvisionsTests.cs`); modificar `Scripts/Runtime/PlayerController.cs`, `Scripts/Runtime/PlayerStats.cs` e `Settings/PlayerStats.asset`, `Settings/GameInput.inputactions` (ação Heal no Q), `Scripts/Runtime/Hud.cs`, `Prefabs/Ui/ControlsPanel.prefab` e `Scenes/Game.unity`; copiar `Items/Food/Onigiri.png` e um efeito e um som de cura do Ninja Adventure

- [x] `Provisions` (TDD). Casos: começa com o máximo de onigiris; comer com vida faltando gasta 1 e diz quanto cura; com vida cheia não gasta; sem onigiri recusa sem mudar nada; reabastecer volta ao máximo; nunca passa do máximo nem fica negativo
- [x] Q começa a comer: o ninja fica parado pelo tempo do `PlayerStats`, com efeito e som; no fim gasta o onigiri e cura pelo `Health`. Dano ou dash no meio interrompem sem gastar (seções 4 e 5 do design)
- [x] Onigiris no HUD, embaixo dos corações; renascer recarrega, porque a cena recarrega; o santuário recarrega na Tarefa 27
- [x] Linha "Comer" com o Q no `ControlsPanel`
- [x] **Conferência (Enzo):** curar no meio da luta com o Oni é possível, mas tem risco

### Tarefa 37: Adereços e água animada

**Arquivos:** copiar `JapanProps-02.png` para `Art/JapanProps/` e fatiar; criar os prefabs em `Prefabs/Props/` (torii grande, duas nobori, suporte de katana, armadura, komainu, caixa de oferenda, poste com sino e banco); copiar a ondulação (`Backgrounds/Animated/Water Ripples`) e a cachoeira (`Backgrounds/Animated/Waterfall`) do Ninja Adventure para `Art/NinjaAdventure/Tiles/`; criar os tiles animados (`AnimatedTile`, do Tilemap Extras já instalado) e pô-los na palette de água em `Art/NinjaAdventure/Palettes/`

- [x] Adereços com pivô nos pés, colisão só na base e ordenação pelo eixo Y (seção 7 do design)
- [x] Ondulação e cachoeira animadas na palette de água
- [x] Nenhuma sala é pintada nesta tarefa; a pintura é do Enzo, com o Claude Code fechado
- [x] **Conferência (Enzo):** os adereços e a água combinam com o resto ao pintar o tribunal, a arena e o menu

### Tarefa 38: Pausa ao perder o foco

**Arquivos:** modificar `Scripts/Runtime/PauseMenu.cs`

- [x] Quando a janela do jogo perde o foco, a pausa abre sozinha, com as mesmas regras do Esc: não abre por cima do Game Over, da Vitória nem da entrada de um mundo
- [x] Prova: medir que o aviso de perda de foco chega antes de o jogo congelar (o projeto tem `runInBackground` desligado, e ele continua assim)
- [x] **Conferência (Enzo):** trocar de janela no meio da luta com o Oni e voltar com o jogo pausado

### Tarefa 39: Adereços antigos ordenados pelos pés

**Arquivos:** modificar `Prefabs/Props/Pillar.prefab`, `Torii.prefab`, `Statue.prefab` e os outros adereços antigos que medirem `Sprite Sort Point = Center`

- [x] Todos os adereços se ordenam pelo pivô nos pés, como os da Tarefa 37 (seção 7 do design); a lista dos que mudaram vai no relatório
- [x] **Conferência (Enzo):** o ninja passa na frente e atrás de pilar, torii e estátua na hora certa

### Tarefa 40: Controles curtos e pausa parada

**Arquivos:** modificar `Scripts/Runtime/ControlsHint.cs`, `Scripts/Runtime/KeyPressAnimation.cs`, `Prefabs/Ui/ControlsPanel.prefab`, `Scripts/Runtime/GameFlow.cs` (o tribunal deixa de mostrar o painel), `Settings/Opening.asset` (sai o passo que ligava o painel no tribunal), `Scripts/Runtime/RoomController.cs` (sai o evento `Cleared`, que só o painel antigo usava), `Art/InputIcons/kb_dark_all.png.meta` (saem as fatias das teclas apertadas) e `Scenes/Game.unity`; apagar `Scripts/Core/TutorialChecklist.cs` e `Tests/EditMode/TutorialChecklistTests.cs` (apagar aprovado pelo Enzo em 2026-10-06)

- [x] Antes de mudar: medir se o painel da pausa liga e desliga sozinho ou se o pisca é só a troca da tecla (seção 12 do design); a medição vai no relatório
- [x] Painel da Sala 1 com todos os comandos da seção 4 do design que já existem no jogo, por cerca de 6 s, na primeira entrada da partida, e depois some (seção 3 do design)
- [x] Na pausa, o mesmo painel sem animação; no tribunal, nenhum painel
- [x] A tecla apertada é o desenho solto descido 1 px, com a letra branca (seção 3 do design)
- [x] O `TutorialChecklist` e os 5 testes dele saem, e o que ficar sem uso por causa disso também; a suíte vai de 53 para 48
- [x] **Conferência (Enzo):** o painel some sozinho na Sala 1 e nada pisca na pausa

### Tarefa 41: Salas em texto

**Arquivos:** criar `Scripts/Core/RoomLayout.cs` (testar em `Tests/EditMode/RoomLayoutTests.cs`), `Scripts/Editor/RoomBuilder.cs` e um texto por sala; modificar `Prefabs/Rooms/Room1.prefab`, `Room2.prefab` e `Arena.prefab`; criar os prefabs da sala do baú, da Sala 3 e da sala segura, só com o formato

- [x] `RoomLayout` (TDD). Casos: lê cada caractere como um tipo de tile; recusa sala fora de 20×11 tiles (o tamanho da tela, seção 4 do design); recusa caractere desconhecido; acha a porta de entrada e a de saída e o lado de cada uma; sala com entrada e sem saída não tem saída (a arena só ganha saída na Tarefa 26); recusa porta fora da borda
- [x] O `RoomBuilder` monta chão, paredes, água e adereços de um prefab a partir do texto dele, e pode ser rodado de novo sem duplicar nada
- [x] Formatos da seção 3 do design para Sala 1, Sala 2, sala do baú, Sala 3, arena e sala segura; a fileira de baixo da arena é parede, para a barra do chefe (Tarefa 44)
- [x] A legenda dos caracteres fica num lugar só, o `RoomLayout`
- [x] **Conferência (Enzo):** cada sala tem formato próprio, e mudar um caractere no texto e remontar muda a sala

### Tarefa 42: Mundos

**Arquivos:** criar `Scripts/Runtime/WorldDefinition.cs` e `Settings/World1.asset`; modificar `Scripts/Runtime/GameFlow.cs`, `Scripts/Runtime/RoomController.cs` (sai o nome da sala da Tarefa 33), os prefabs de sala (perdem o campo do nome) e `Scenes/Game.unity`

- [x] O asset do mundo guarda o nome e as salas em ordem; o Mundo 1, "O Portão", começa com Sala 1, Sala 2 e arena; as Tarefas 25 e 23 põem a sala do baú e a Sala 3, e a Tarefa 26 liga a sala segura depois da arena (seções 3 e 8 do design)
- [x] O nome do mundo aparece só ao entrar no mundo, no caminho da Tarefa 33; as salas não mostram nome
- [x] **Conferência (Enzo):** sair do tribunal mostra "O Portão" uma vez, e trocar de sala não mostra nome

### Tarefa 43: Salas conectadas

**Arquivos:** criar `Scripts/Core/WorldLayout.cs` (testar em `Tests/EditMode/WorldLayoutTests.cs`); modificar `Scripts/Editor/RoomBuilder.cs` (põe as salas do mundo lado a lado), `Scripts/Runtime/GameFlow.cs` e `Scenes/Game.unity` (o `RoomController` não precisou mudar)

- [x] Antes de mudar: medir a posição do desenho do ninja quadro a quadro na troca de sala de hoje, para provar ou derrubar a hipótese da seção 12 do design; a medição vai no relatório
- [x] `WorldLayout` (TDD). Casos: a sala seguinte encosta no lado da saída da anterior; as portas ficam alinhadas; saída e entrada que não se encaram são recusadas; duas salas no mesmo lugar são recusadas
- [x] Ao cruzar a porta, o tempo para, a câmera desliza até a sala nova e o ninja aparece logo depois da porta; a porta de trás fecha (seção 3 do design)
- [x] A entrada no mundo continua com tela preta e nome; só a troca dentro do mundo desliza
- [x] **Conferência (Enzo):** da Sala 1 à arena sem ver o ninja deslizar ou teleportar, e as portas fazem sentido no mapa

### Tarefa 44: Barra do chefe embaixo

**Arquivos:** modificar `Scripts/Runtime/Hud.cs` e `Scenes/Game.unity`

- [x] A barra fica embaixo, centralizada, sobre a fileira de parede de baixo da arena (Tarefa 41), com no máximo metade da largura da tela (seção 4 do design)
- [x] Entra deslizando de baixo quando a câmera termina de chegar à arena
- [x] **Conferência (Enzo):** a barra não cobre a área de luta

### Tarefa 45: Água que parece água

**Arquivos:** criar `Scripts/Core/WaterAutotile.cs` (testar em `Tests/EditMode/WaterAutotileTests.cs`); modificar `Scripts/Editor/RoomBuilder.cs` (sai o `WaterPieces`, e o construtor pede a peça ao `WaterAutotile`), `Prefabs/Rooms/Room2.txt` (lago retangular; o `Arena.txt` não mudou), o prefab da Sala 2 remontado e as seções 7 (a água escolhida) e 12 do design

- [x] Antes de mudar: captura da Sala 2 e da arena no Unity, em 16:9, e a lista de qual
      célula da `TilesetWater` cada tile de água usa hoje. A medição vai no relatório e
      confirma ou derruba as causas da seção 12 do design
- [x] Conferir se as células c21 a c23 (linhas 6 a 9) do bloco roxo são cantos internos,
      montando-as ao lado do lago 3×3 numa cena de teste que não é salva
- [x] Prancha com os candidatos em `Temp/water_preview.png`, para o Enzo escolher antes de
      mudar o construtor: (a) lago retangular com as peças do lago 3×3 simples (cantos
      c13_r6, c15_r6, c13_r8, c15_r8; lados c14_r6, c14_r8, c13_r7, c15_r7; meio c14_r7),
      repetindo lados e meio; (b) o formato atual da Sala 2 com os cantos internos, se o
      item anterior confirmar que eles existem; para a arena, (c) o rio só nas laterais,
      sem curva, e (d) o anel com os cantos internos; (e) o meio com a ondulação animada
      da Tarefa 37; e, para a terra marrom que vem em toda peça, uma margem de terra em
      volta da água ou outro bloco da folha
- [x] `WaterAutotile` (TDD), no desenho escolhido, pela vizinhança de 8. Casos: o meio de
      um lago usa a peça do meio; cada lado e cada canto de um lago retangular usam a peça
      própria; a curva de um canal (a diagonal entre os dois lados seca) usa o canto sem
      arco; um canal de 1 tile, na vertical e na horizontal, e as pontas usam as cápsulas;
      água isolada, canto côncavo e formato sem peça na folha são recusados com a célula na
      mensagem, em vez de cair numa peça qualquer
- [x] O `RoomBuilder` monta a água pelo `WaterAutotile` e acusa no console a célula de um
      formato recusado, como já faz com inimigo em cima de parede
- [x] Salas remontadas com **Enma/Montar salas**, console sem erro e suíte inteira passando
- [x] **Conferência (Enzo):** a água da Sala 2 e o rio da arena se leem como água, sem
      quadrados de terra soltos nem arcos repetidos na margem

### Tarefa 46: Armas com jeito próprio

**Arquivos:** modificar `Scripts/Runtime/WeaponStats.cs` e os três assets em `Settings/Weapons/`, `Scripts/Runtime/SlashArc.cs` (a estocada acerta numa faixa), `Scripts/Runtime/PlayerController.cs` (passo à frente, andar enquanto ataca, arma na mão, som por arma), o prefab do ninja e, se o empurrão por arma pedir, o `IDamageable` com quem o implementa (`MonkBrain.cs`, `OniBrain.cs`); copiar do conjunto de arte os efeitos de `FX/Attack` da tabela da seção 4 do design que ainda não estão no projeto, o `SpriteInHand.png` da katana, da lança e do sai e um som de golpe por arma (`Audio/Sounds/Whoosh & Slash`)

- [x] Antes de mudar: dizer no relatório que efeito e que som o golpe usa hoje (era o `SlashCurved` e o `Slash.wav` para as três)
- [x] Cada arma com o efeito, o golpe final, a área e o ritmo da tabela da seção 4 do design e os números da seção 5, todos no asset da arma, sem número de arma no código
- [x] A lança acerta numa faixa reta (comprimento = alcance, largura da seção 5); o ninja para durante a estocada e dá o passo à frente, que não atravessa parede; o golpe final empurra longe
- [x] O sai empurra pouco e deixa andar; a katana anda mais devagar enquanto ataca (seção 5 do design)
- [x] A arma aparece na mão do ninja, girada para a mira, enquanto o golpe dura, e some depois
- [x] Um som de golpe por arma; o relatório diz qual foi para qual (katana `Slash.wav`, lança `Whoosh2.wav`, sai `Slash4.wav`)
- [x] Correção (verificação das capturas do Lote 10): no `Temp/t46_zoom.png`, o efeito da lança e o do sai aparecem do lado oposto ao da arma na mão, atrás da cabeça. Prancha das três armas mirando nas 8 direções, com a direção da mira marcada, mostrando efeito, arma na mão e área do golpe do mesmo lado. A arma na mão entra na ordem pelos pés junto com o ninja (um `SortingGroup` no ninja), em vez de ficar sempre por cima, como o pilar no relatório. O giro estava certo nas 8 direções; o defeito era a posição: as folhas do conjunto de arte desenham parte do golpe na metade de trás da célula, e com a célula centrada no ninja o começo do sai (e o do arco da katana) caía atrás dele. O `effectForward` de cada arma empurra o desenho para a frente (katana 0,3, lança 1,2, sai 0,45)
- [x] **Conferência (Miguel, 2026-10-07):** aprovada. Ficou a observação de que a lança só estoca, sem combo; o 2º golpe dela nunca saía, e o combo novo dela é a Tarefa 52

### Tarefa 47: Stats na tela

**Arquivos:** criar `Scripts/Core/WeaponRating.cs` (testar em `Tests/EditMode/WeaponRatingTests.cs`) e `Scripts/Runtime/PauseStats.cs` (o painel do ninja e da arma na pausa); modificar `Scripts/Runtime/WeaponStats.cs` (as notas saem dos números), `Scripts/Runtime/WeaponPickup.cs`, `Scripts/Runtime/Interactable.cs` (o objeto do E neste quadro), `Scripts/Runtime/Hud.cs` (o quadro da arma e a comparação da arma no chão) e `Scenes/Game.unity`. O `PauseMenu` não mudou: o painel novo se atualiza sozinho ao abrir

- [x] `WeaponRating` (TDD), sem Unity: recebe dano, alcance, recarga, se a área é faixa e o arco, e devolve as quatro notas pelas faixas da seção 5 do design. Casos: as pontas de cada faixa dão 1 e 5; fora delas, 1 ou 5; o ,5 arredonda para cima (o `Math.Round` padrão do C# arredonda para o par, e 2,5 viraria 2); a faixa da lança vale 1 de Área; as três armas dão katana 1/2/3/3, lança 2/5/1/1 e sai 1/1/5/4 (Dano/Alcance/Velocidade/Área); a diferença entre duas armas devolve só as notas que mudam, com o sinal
- [x] HUD: a arma equipada num quadro ao lado dos corações, que troca junto com a arma (seção 4 do design); o nível no ferreiro entra com a Tarefa 26
- [x] Pausa: o ninja (vida, onigiris e moedas) e a arma (ícone, nome e as quatro notas em quadradinhos), sem cobrir os controles nem quebrar o painel da correção da Tarefa 25
- [x] Arma no chão: com ela no foco do E, o nome e as notas que mudam, em verde ou vermelho; sem diferença, "igual" (seção 4 do design)
- [x] Capturas da pausa e da comparação da lança no chão, em 1280×720 e 1920×1080, no relatório
- [x] Correção (verificação das capturas do Lote 10): no painel da pausa, as linhas ficam com o mesmo espaçamento, sem o buraco entre o nome da arma e o Dano, e os quadradinhos começam depois do rótulo mais largo, com folga ("Velocidade" encosta neles). A comparação no chão quebra em até duas linhas de notas, o que melhora numa e o que piora na outra, e nunca cobre o HUD: na sala do baú, "Dano +1" fica embaixo do quadro da arma. O ícone da arma foi para o canto de cima do painel, ao lado das linhas do ninja, porque a lança tem 23 px e quebraria o espaçamento numa linha própria; o quadro da arma no HUD acompanha o tamanho dela, pela mesma razão; e a comparação anda para a direita do HUD quando encosta nele
- [x] **Conferência (Miguel, 2026-10-07):** aprovada. Dá para decidir a troca de arma lendo a comparação no chão, sem abrir a pausa

### Tarefa 48: Inimigos contornam obstáculos

**Arquivos:** criar `Scripts/Core/GridPath.cs` (testar em `Tests/EditMode/GridPathTests.cs`); modificar `Scripts/Core/RoomLayout.cs` (que tipos de tile bloqueiam, junto da legenda; teste em `RoomLayoutTests.cs`), `Scripts/Runtime/RoomController.cs` (lê o texto da sala ao começar), `Scripts/Editor/RoomBuilder.cs` (liga o texto ao prefab da sala), `Scripts/Runtime/MonkBrain.cs`, `Scripts/Runtime/EnemyStats.cs` e os prefabs das salas remontados

- [x] Antes de mudar: reproduzir o monge parado no pilar da Sala 1 e no lago da Sala 2, com captura no relatório
- [x] `GridPath` (TDD), A* na grade da sala. Casos: caminho reto sem obstáculo; contorna um pilar; contorna o lago da Sala 2; não corta quina na diagonal (diagonal só com os dois lados livres); destino cercado devolve caminho vazio, sem exceção; começo igual ao destino devolve só a célula; começo ou destino numa célula bloqueada (os pés na beira de um pilar) usam a célula livre mais perto
- [x] O `RoomLayout` diz se um tipo de tile bloqueia; o relatório confere essa lista contra os colliders de cada sala montada (2026-10-07: as 4 salas montadas batem 220 de 220 células; só o chão deixa passar, porque todo adereço tem colisor sólido na layer Wall)
- [x] O monge vai reto com o ninja à vista e, sem vista, segue o caminho, recalculado no intervalo da seção 5 do design
- [x] **Conferência (Miguel, 2026-10-07):** aprovada. Escondido atrás de um pilar da Sala 1 ou do outro lado do lago da Sala 2, os monges dão a volta e chegam

### Tarefa 49: Avisos de fogo e fumaça

**Arquivos:** criar `Scripts/Runtime/FxSprite.cs` (os efeitos de quadros, reaproveitados); modificar `Scripts/Runtime/ShockwaveRing.cs` (o anel vira fogo), `Scripts/Runtime/GroundMark.cs` (as setas da investida), `Scripts/Runtime/OniBrain.cs`, `Scripts/Runtime/MonkBrain.cs`, `Scripts/Runtime/SlashArc.cs` (sai a linha do aviso do monge), `Prefabs/Oni.prefab` e os prefabs dos monges; copiar do conjunto de arte `FX/Elemental/Explosion`, `FX/Elemental/Flam` e as fumaças de `FX/Smoke`; a seta é um sprite pequeno desenhado por script na cor dos avisos, porque o conjunto não tem seta

- [x] Pancada: explosão de chamas em volta do Oni ao bater e um anel de fogo que se expande; o fogo desenha exatamente a faixa que machuca (seção 6 do design)
- [x] Investida: setas correndo dentro da faixa, no sentido da corrida, mais opacas que ela
- [x] Corte do Oni: fumaça nos pés durante o aviso; o golpe é um corte grande do tamanho do arco, com poeira (o `SlashArc` do Oni estava sem quadros de efeito desde a Tarefa 21: o corte dele nunca aparecia)
- [x] Monge: o aviso é o arco no chão (`GroundMark`) e o golpe levanta fumaça no arco
- [x] Captura de cada aviso no meio dele, no relatório
- [x] **Conferência (Miguel, 2026-10-07):** reprovada. Os avisos do Oni ainda têm um "rastro amarelo": a mancha do `GroundMark` (laranja com 50% de transparência) fica bege no chão escuro. No anel, as chamas pequenas (escala 0,35, no máximo 64) ficam espaçadas quando ele cresce, e o que se lê é a faixa bege. Na investida, as setas de 7 px laranja sobre a faixa laranja viram rabiscos. O desenho mandava manter as faixas; ele mudou na seção 6 do design
- [x] Correção (`tarefa 49: corrige ...`), pela seção 6 do design: nenhum aviso com mancha parada. O `GroundMark` desenha o contorno fino e opaco da área. No arco (corte do Oni e golpe do monge), por dentro, um preenchimento cresce do corpo até a borda durante o aviso e enche quando o golpe sai. Na investida, sem preenchimento: setas largas e opacas, da largura da faixa, correndo no sentido da corrida. Na pancada, sem marca no chão: o anel é só de chamas, encostadas umas nas outras e sem buraco em nenhum raio (sem teto de quantidade que abra buracos), do tamanho da faixa que machuca; a faixa só cresce se as chamas ficarem pequenas demais para ler, e o dash continua atravessando. Prancha com cada aviso no começo, no meio e no fim, e o anel pequeno e grande, no relatório
- [ ] **Conferência da correção (Enzo):** nenhum aviso deixa rastro no chão, e cada um diz o que vai acontecer e onde

### Tarefa 50: Segunda fase do Oni

**Arquivos:** modificar `Scripts/Runtime/OniBrain.cs`, `Scripts/Runtime/OniStats.cs`, `Settings/OniStats.asset`, `Scripts/Runtime/PlayerController.cs` (o empurrão sem dano) e `Prefabs/Oni.prefab`; um som grave do conjunto de arte para o rugido (`Audio/Sfx/Roar.wav`, que é o `Magic5.wav`: o conjunto não tem rugido, e este é o som curto mais grave dele)

- [x] Transição (seção 6 do design): o Oni para, ruge, a tela treme e a explosão de chamas empurra o ninja para longe, sem dano; não leva golpe durante a transição; depois, tom vermelho e chamas nos pés até morrer
- [x] Mais rápido e com avisos mais curtos na segunda fase (seção 5 do design)
- [x] Combo de cortes: corte, corte e investida, cada um com o próprio aviso; o segundo corte mira de novo
- [x] Pancada dupla, com o segundo anel no intervalo da seção 5 do design
- [x] Os ataques novos entram na escolha de ataque que o Oni já usa, só na segunda fase; cada golpe continua tirando 1 (perto, o combo de cortes entra no lugar do corte; no meio, a pancada dupla entra no lugar da pancada; longe, a investida continua)
- [x] **Conferência (Miguel, 2026-10-07):** aprovada, com uma observação: as chamas nos pés parecem fogo solto embaixo dele
- [x] Correção (`tarefa 50: corrige ...`): saem as chamas nos pés; no lugar, uma luz 2D vermelha em volta do Oni, que pulsa devagar e avermelha o chão perto dele, da virada até a morte (seção 6 do design). Ela some com ele ao morrer e quando a arena é desligada. Captura do Oni na segunda fase no relatório
- [ ] **Conferência da correção (Enzo):** a segunda fase se reconhece pela luz, sem fogo solto embaixo dele

### Tarefa 51: Cursor de shuriken

**Arquivos:** criar `Scripts/Runtime/GameCursor.cs`, o sprite `Art/Ui/Cursor.png` (o quadro 0 do `FX/Projectile/Shuriken.png`, 16 px, clareado e com contorno claro de 1 px: 18 px) e o prefab `Prefabs/Ui/GameCursor.prefab`, com uma instância em `Scenes/MainMenu.unity` e outra em `Scenes/Game.unity`

- [x] Sprite: um quadro do shuriken de `FX/Projectile/Shuriken`, clareado e com contorno de 1 px; imagem de antes e depois em `Temp/cursor_preview.png`, sobre o chão escuro e sobre a UI
- [x] O jogo desenha o cursor na UI, acima de tudo, na escala inteira da tela, com a mira no centro; o cursor do sistema some enquanto o jogo tem o foco e volta ao perder o foco (Tarefa 38)
- [x] Vale no menu, na abertura, na pausa, no Game Over e na Vitória; ao atacar, giro curto, que não trava na pausa do acerto (seção 5 do design)
- [x] **Conferência (Miguel, 2026-10-07):** aprovada. O cursor não some em nenhuma tela e acompanha o mouse sem atraso visível

### Tarefa 53: Play sem foco no editor

**Arquivos:** criar `Scripts/Editor/PlayWithoutFocus.cs`; modificar `Scripts/Runtime/PauseMenu.cs`

O "Run In Background" está desligado no projeto (`runInBackground: 0`), então o Play congela quando o Unity perde o foco, e o `PauseMenu` abre a pausa sozinho ao perder o foco (Tarefa 38): quem testa não podia usar o computador com o jogo rodando.

- [x] Item "Enma/Rodar sem foco", só do editor, no molde do "Enma/Começar pelo menu" (marca e desmarca, guardado no EditorPrefs). Marcado, ao entrar no Play: `Application.runInBackground` ligado só naquele Play e o `PauseMenu` sem a pausa ao perder o foco. O Player Settings e o build não mudam, e no build a pausa ao perder o foco continua
- [x] Prova (2026-10-07), com outra janela na frente: o Play rodou 696 quadros em 5 s, a perda de foco não abriu a pausa e o D simulado pelo Input System chegou (o ninja andou 4,90 em 1 s), sem mudar nada no Input System; com a pausa por foco ligada de novo, ela abre. O Player Settings continua com `runInBackground: 0`

### Tarefa 52: Combo da lança

**Arquivos:** modificar `Scripts/Core/ComboCounter.cs` (testar em `Tests/EditMode/ComboCounterTests.cs`), `Scripts/Runtime/PlayerController.cs`, `Scripts/Runtime/WeaponStats.cs` e `Settings/Weapons/Lance.asset`, e o `SlashArc.cs` se o giro pedir; copiar do conjunto de arte `FX/Attack/CircularSlash`

- [x] Antes de mudar: provar o defeito em Play. Com a lança, clicar no ritmo da recarga e anotar no relatório em que golpe do combo cada clique caiu. Medido em 2026-10-07: os 6 cliques caíram no 1º golpe, com 0,51 a 0,52 s entre eles. Pela leitura do código: o `ComboCounter` zera quando passam 0,5 s do golpe anterior, e a recarga da lança também é 0,5 s
- [x] `ComboCounter` (TDD): a janela conta a partir de quando o próximo golpe fica pronto, e a regra fica no Core, e não na conta de quem cria o contador (seção 5 do design). Casos: com recarga igual à janela (a lança, 0,5 e 0,5), o golpe dado assim que a recarga acaba continua o combo, e é este o caso que falha hoje; passada a recarga mais a janela, o combo volta ao 1º; os casos de hoje continuam passando
- [x] A lança tem 3 golpes: estocada, estocada e giro (seção 4 do design), com os números da seção 5 no asset dela, sem número de arma no código. O giro acerta em volta toda e não segue a regra do 1,5 vez maior; a katana e o sai não mudam
- [x] Captura do giro no meio, com a área desenhada por cima, no relatório
- [x] **Conferência (Miguel, 2026-10-07):** aprovada. Com a lança, o combo inteiro sai clicando no ritmo, e o giro afasta quem chegou perto

---

## Fora deste plano

A versão final (seção 10 do design) ganha um plano próprio quando as decisões abertas
na seção 12 do design forem tomadas; as tarefas e as conferências abertas deste plano
vêm antes dela. O plano novo é organizado em cards agrupados em blocos, com uma branch e
um pull request por bloco, e cada card com um responsável (Enzo ou Miguel); a arte é do
Enzo. Também fica fora o que a seção 10 do design põe em "Fora,
por enquanto".
