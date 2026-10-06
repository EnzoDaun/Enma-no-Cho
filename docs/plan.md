# Demo boss rush ninja — Plano de Implementação (Camada 1)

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
cena de jogo, com as salas ativadas em sequência. Inimigos e chefe são máquinas de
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
- **Assets de origem:** a pasta `extraidos`, ao lado do repositório (em cada máquina). Copie
  para `Assets/_Project/Art/...` só o que a tarefa usa, nunca o pacote inteiro.

## Ordem e lotes

Ordem do que falta: **17 → 16 → 11 → 13**, e depois os opcionais da seção 10 do
design. As salas vêm antes do Oni porque ele entra no prefab da Arena e é testado
onde vai lutar; o build da 13 precisa do jogo inteiro.

| Lote | Tarefas |
|---|---|
| 1 | 14 e 15 |
| 2 | 17 (parte automática), 16 e 11, nessa ordem. A pintura das salas da 17 é do Enzo, depois do lote: o MCP e ele usariam o mesmo editor do Unity ao mesmo tempo |
| 3 | 13 |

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

### Tarefa 10: Kunoichi e kunai (opcional, seção 10 do design)

**Arquivos:** criar `Scripts/Runtime/KunoichiBrain.cs` e `Scripts/Runtime/Projectile.cs` (com `ObjectPool<T>`)

- [ ] A kunoichi mantém distância e arremessa, com aviso antes
- [ ] **Conferência (Enzo):** a kunai some ao bater em parede ou no ninja e volta para o pool (conferir no Hierarchy que não acumula)

### Tarefa 11: Oni

**Arquivos:** criar `Scripts/Runtime/OniStats.cs`, `Scripts/Runtime/OniBrain.cs`, o asset `Settings/OniStats.asset` e `Prefabs/Oni.prefab` (layer Enemy), com os sprites do GiantRedSamurai; colocar o Oni no prefab da Arena; modificar `Scripts/Runtime/GameFlow.cs` (a morte do Oni abre a Vitória)

- [x] `OniBrain` com `enum` de estados, no molde do `MonkBrain`: perto do ninja, **corte** (animação de ataque e um `SlashArc` maior); longe, **investida** (animação de carga como aviso), que dá dano no contato e atordoa o Oni se ele bater na layer `Wall`. Avisos e números na seção 6 do design.
- [x] Segunda fase com `BossPhaseTracker`: tinta vermelha e velocidade maior (seção 6 do design)
- [x] Expõe `Died` e a vida só para leitura, como o monge e o ninja: a morte dele abre a Vitória do `GameFlow`, e a vida alimenta a barra da Tarefa 13
- [ ] **Conferência (Enzo):** cada ataque avisa antes, tem esquiva e tem janela para atacar; jogar do menu à Vitória
- [ ] Opcional (seção 10 do design): pancada no chão (com o anel) e fogo da segunda fase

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

### Tarefa 13: HUD, música, créditos e build

**Arquivos:** criar `Scripts/Runtime/Hud.cs`; músicas em `Audio/Music/`; painel de créditos na `MainMenu.unity`; `ProjectSettings/ProjectSettings.asset` (nome do produto)

- [ ] Vida do ninja com os corações do pacote e barra de vida do Oni. O `Hud` lê a vida dos componentes e não guarda cópia dela.
- [ ] Música, escolhida entre as do pacote: uma para o menu e o tribunal, uma para as salas e uma para o Oni
- [ ] Botão Créditos no menu, com o Ninja Adventure (Pixel-boy e AAA, seção 11 do design)
- [ ] Nome do produto "Enma no Chō" (seção 1 do design); build de Windows gerado sem erros em `Builds/`, que o `.gitignore` já exclui
- [ ] **Conferência (Enzo):** a rubrica, linha por linha, contra a seção 2 do design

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
- [x] Pixel Perfect Camera e salas atuais com o piso e a parede do pacote, só para o jogo rodar (resolução na seção 4 do design; a forma final das salas é da Tarefa 17)
- [x] Volume de pós-processamento e luz 2D (seção 7 do design)
- [x] Arte antiga removida sem referência quebrada (console sem "Missing")
- [x] **Conferência (Enzo):** andar nas 4 direções sem correr de costas e atacar para os 4 lados. Fecha junto as conferências pendentes das tarefas 7 a 9 e 12.

### Tarefa 15: Golpe, impacto e sons

**Arquivos:** criar `Scripts/Runtime/HitFeedback.cs` e `Scripts/Runtime/CameraShake.cs`; modificar `Scripts/Runtime/SlashArc.cs`, `Scripts/Runtime/PlayerController.cs`, `Scripts/Runtime/MonkBrain.cs`, `Scripts/Runtime/PlayerStats.cs` e `Scripts/Runtime/EnemyStats.cs` (e os assets deles); `Scripts/Runtime/SceneTransition.cs` (devolve `Time.timeScale` a 1 ao trocar de cena); efeitos em `Art/NinjaAdventure/FX/`; flash branco em `Art/Shaders/SpriteFlash.shader` e o material dele; sons em `Audio/Sfx/`

- [x] Efeito de corte do pacote girado para a mira, alternando o lado a cada passo do combo, com o 3º golpe maior (seção 4 do design)
- [x] No acerto: pausa, inimigo branco por um quadro, empurrão e tremida de tela (valores na seção 5 do design, guardados nos stats)
- [x] Morte: quadro de morte, fumaça do pacote e o objeto some
- [x] Dash com a pose de pulo e rastro
- [x] Sons de golpe, acerto, dano, morte e dash, do próprio pacote
- [x] **Conferência (Enzo):** o combo é legível e cada acerto pesa

### Tarefa 16: Tribunal, diálogo e menu

**Arquivos:** criar `Scripts/Core/Typewriter.cs` (testar em `Tests/EditMode/TypewriterTests.cs`), `Scripts/Runtime/DialogBox.cs`, `Prefabs/Rooms/Tribunal.prefab` e a UI do pacote em `Art/NinjaAdventure/Ui/` (caixa, retrato, seta, fonte e botões); modificar `Scripts/Runtime/GameFlow.cs`, `Scenes/Game.unity` e `Scenes/MainMenu.unity`

- [x] `Typewriter` (TDD). Casos: começa sem letra visível; mostra mais letras conforme o tempo passa, no ritmo configurado; completar mostra o texto inteiro na hora; só termina com o texto inteiro visível; avançar depois de completar não esconde o texto de novo; texto vazio já começa terminado
- [x] `DialogBox` com a caixa e o retrato do pacote, o nome de quem fala e a seta de "tem mais"; um clique completa a fala e o seguinte avança (seção 3 do design)
- [x] Prefab do tribunal: piso vermelho, pilares, torii, a estátua de Enma e luzes (seções 3 e 7 do design)
- [x] Menu com o tribunal ao fundo, o título e os botões do tema do pacote, tingidos para o tom escuro; o logo desenhado é opcional (seção 10 do design)
- [ ] **Conferência (Enzo):** as falas entram letra a letra, o clique completa e avança, e o menu tem fundo e botões do jogo

### Tarefa 17: Salas com forma própria

**Arquivos:** criar `Prefabs/Rooms/Room1.prefab`, `Prefabs/Rooms/Room2.prefab`, `Prefabs/Rooms/Arena.prefab`, as Tile Palettes em `Art/NinjaAdventure/Palettes/` e os adereços em `Prefabs/Props/`; modificar `Scenes/Game.unity`

- [x] Sala 1, Sala 2 e Arena viram prefabs, sem mudar o comportamento da Tarefa 12
- [x] Tile Palettes de chão, parede e água; adereços com colisão (pilar, estátua, lanterna com luz e chama espiritual com luz)
- [x] A água do Sanzu, nas bordas da arena, bloqueia como parede
- [ ] Pintura de cada sala com a forma da seção 3 do design: trabalho manual no Tile Palette, fora do lote do Claude Code
- [ ] **Conferência (Enzo):** cada sala tem forma e tema próprios, e as portas continuam trancando e abrindo

---

## Fora deste plano

Tudo o que está na Camada 2 e em "Fora da demo" da seção 10 do design. Um plano
novo será escrito para a Camada 2 só depois que a Camada 1 estiver fechada.
