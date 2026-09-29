# Demo boss rush ninja — Plano de Implementação (Camada 1)

> **Para agentes:** execute tarefa por tarefa, na ordem. As etapas usam checkbox
> (`- [ ]`). Marque cada uma só com a evidência na mão (saída do teste, do console
> ou da compilação). Commit, push e qualquer outra escrita no git são do Enzo:
> prepare o comando e pare.

**Objetivo:** construir a demo descrita em [`design.md`](design.md) (o dono das
decisões e dos números), cobrindo os 6 critérios da rubrica até 2026-10-03.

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
- **Antes de começar cada tarefa com testes**, explique ao Enzo, em português
  simples, o que cada caso de teste verifica e por quê.
- **Tarefas sem lógica** (cena, importação, UI) se provam com o console do Unity
  sem erros e com a lista de conferência da tarefa, jogada pelo Enzo.
- **Um commit por tarefa**, recortado por arquivo. Mostre `git status --short` e a
  mensagem proposta; quem roda o commit é o Enzo.
- **Mensagem de commit:** uma linha só, no formato `tarefa N: descrição curta`
  (ex.: `tarefa 1: health com testes`), sem corpo e sem trailer. Assim cada commit
  aponta para a tarefa deste plano.
- **Assets de origem:** a pasta `extraidos`, ao lado do repositório (em cada máquina). Copie
  para `Assets/_Project/Art/...` só o que a tarefa usa, nunca o pacote inteiro.

## Cronograma

| Data | Tarefas |
|---|---|
| 2026-09-30 | 0 a 6 |
| 2026-10-01 | 7 a 10 |
| 2026-10-02 | 11 |
| 2026-10-03 | 12 e 13: Camada 1 fechada |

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

### Tarefa 6: Importação dos sprites e das animações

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

- [ ] Fade que usa um `CanvasGroup`, com `alpha` de 0 a 1, e depois carrega a cena
- [ ] Menu com Start (vai para `Game` com fade) e Sair
- [ ] **Conferência (Enzo):** Start leva à cena de jogo com fade (critérios de UI e de passagem de cena)

### Tarefa 8: Ninja (movimento, mira, combo e dash)

**Arquivos:** criar `Scripts/Runtime/PlayerController.cs`, `Scripts/Runtime/SlashArc.cs`, o asset de ações `Settings/GameInput.inputactions` e o asset `PlayerStats`

- [ ] Mover com WASD; o corpo vira para o lado em que o mouse está
- [ ] O arco de corte gira para a mira e aplica dano (usa `ComboCounter` e `Cooldown`)
- [ ] O dash usa `roll`, fica invulnerável e respeita a recarga
- [ ] **Conferência (Enzo):** andar nas 8 direções, atacar para cima e para baixo, dash atravessando um projétil de teste

### Tarefa 9: Monge

**Arquivos:** criar `Scripts/Runtime/MonkBrain.cs` e o asset `EnemyStats` do monge

- [ ] Estados `Idle → Chase → Windup → Attack → Recover`, como na seção 6 do design
- [ ] **Conferência (Enzo):** o monge avisa antes de bater e dá para esquivar

### Tarefa 10: Kunoichi e kunai

**Arquivos:** criar `Scripts/Runtime/KunoichiBrain.cs` e `Scripts/Runtime/Projectile.cs` (com `ObjectPool<T>`)

- [ ] A kunoichi mantém distância e arremessa, com aviso antes
- [ ] **Conferência (Enzo):** a kunai some ao bater em parede ou no ninja e volta para o pool (conferir no Hierarchy que não acumula)

### Tarefa 11: Oni

**Arquivos:** criar `Scripts/Runtime/OniBrain.cs` e o asset `OniStats`

- [ ] Corte, investida (com a linha de aviso e o atordoamento ao bater na parede) e pancada no chão (com o anel), como na seção 6 do design
- [ ] Segunda fase com `BossPhaseTracker`
- [ ] **Conferência (Enzo):** cada ataque avisa antes, tem esquiva e tem janela para atacar

### Tarefa 12: Salas e fluxo do jogo

**Arquivos:** criar `Scripts/Runtime/RoomController.cs`, `Scripts/Runtime/GameFlow.cs` e `Scenes/Game.unity`

- [ ] Tribunal com as falas → Sala 1 → Sala 2 → Arena, com as portas usando `RoomState`
- [ ] Game Over volta ao tribunal com a vida cheia; Vitória mostra o painel final
- [ ] **Conferência (Enzo):** jogar do menu à vitória e do menu à derrota

### Tarefa 13: HUD, créditos e build

**Arquivos:** criar `Scripts/Runtime/Hud.cs` e o painel de créditos

- [ ] Vida do ninja em pontos e barra de vida do Oni
- [ ] Créditos com os autores CC-BY (seção 11 do design)
- [ ] Build de Windows gerado sem erros
- [ ] **Conferência (Enzo):** a rubrica, linha por linha, contra a seção 2 do design

---

## Fora deste plano

Tudo o que está na Camada 2 e em "Fora da demo" da seção 10 do design. Um plano
novo será escrito para a Camada 2 só depois que a Camada 1 estiver fechada.
