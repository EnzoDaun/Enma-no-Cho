# Enma no Chō — design da demo

Data da aprovação: 2026-09-29. Entrega na faculdade: 2026-10-06, prorrogável
por uma semana.
Este documento é o dono das decisões de design. O plano de execução fica em
[`plan.md`](plan.md) e aponta para cá.

## 1. Conceito

Título: **Enma no Chō**, "o tribunal de Enma": o lugar onde Enma julga os mortos
(dicionário Kotobank, consultado em 2026-09-29). No menu, o título vem com o
subtítulo *O Tribunal de Enma*. Em nome de arquivo e de repositório, sem o "ō":
`Enma-no-Cho`.

Um shinobi morre em batalha e acorda no tribunal de **Enma**, o juiz dos mortos.
Sua alma ainda não tem direito à travessia: ele precisa atravessar as salas do além
e vencer o **Oni**, guardião do rio **Sanzu**, para seguir para o pós-vida. Morrer
devolve a alma ao tribunal, e isso justifica recomeçar a tentativa.

Jogo 2D top-down em pixel art, de ação e boss rush, inspirado em Titan Souls,
Enter the Gungeon e The Binding of Isaac. O foco da demo é um combate rápido,
responsivo e legível, e não a quantidade de conteúdo.

Falas do tribunal (rascunho):

1. "Você caiu em batalha, shinobi."
2. "Eu sou Enma, juiz dos mortos. Sua alma ainda não tem direito à travessia."
3. "Vença o guardião do Sanzu, e o rio se abrirá para você."

## 2. Como a demo cobre a rubrica

| Critério (pontos) | Onde aparece |
|---|---|
| Regras (1) | vida em pontos, invulnerabilidade curta depois de levar dano, recarga do dash, portas que trancam até a sala ser limpa |
| Objetivos (1) | vencer o Oni para atravessar o Sanzu |
| Desafios e conflitos (1) | monges (corpo a corpo) e os ataques telegrafados do Oni (corte e investida), com segunda fase; os opcionais estão na seção 10 |
| UI — tela inicial com Start (0,5) | cena `MainMenu`, com Start e Sair |
| Passagem de cena (0,5) | `MainMenu` → `Game`, com fade |
| Mecânica básica (1) | mover, mirar, atacar em combo e dash |

## 3. Fluxo do jogo

```
MainMenu --Start/fade--> Game: Tribunal (falas) -> Sala 1 -> Sala 2 -> Arena do Oni -> Vitória
                                   ^                                                    |
                                   +------------------- Game Over <----- morte ---------+
```

- **Uma única cena de jogo** (`Game`), com as salas como objetos ativados uma de
  cada vez. A vida do ninja passa de uma sala para a outra sem nenhum sistema de
  salvamento. Descartamos uma cena por sala porque multiplicaria os carregamentos
  sem ganho para a demo.
- **Cada sala é um prefab** (o tribunal também). Pintar uma sala mexe só no arquivo
  dela, e não no da cena, então duas pessoas (ou o Enzo e o Claude Code) trabalham em
  salas diferentes ao mesmo tempo sem conflito.
- **Game Over** e **Vitória** são painéis de UI dentro da cena `Game`. O Game Over
  volta ao tribunal (Sala 1 com vida cheia). A Vitória mostra "Você cruzou o
  Sanzu", com as opções voltar ao menu ou sair.
- **Tribunal:** salão de piso vermelho, com pilares e torii; Enma é a estátua grande
  ao fundo. As falas aparecem numa caixa de diálogo com o retrato e o nome de quem
  fala; o texto entra letra a letra, um clique completa a fala e outro avança, e uma
  seta indica que há mais texto (How to Make an RPG, "What makes a good dialog box",
  consultado em 2026-10-05).
- **Salas:** cada uma tem forma e tema próprios, para que nenhuma se pareça com a
  outra. As portas trancam ao entrar e abrem quando o último inimigo morre.

| Sala | Forma | Inimigos |
|---|---|---|
| Sala 1, o portão | corredor comprido com pilares, que servem de cobertura | 2 monges |
| Sala 2, o pátio | anel em volta de uma estátua ou lago central | 3 monges (ou 2 monges e a kunoichi, se ela entrar; seção 10) |
| Arena do Sanzu | arena larga, com o rio nas bordas e chamas espirituais | só o Oni |

## 4. Controles e câmera

| Ação | Entrada |
|---|---|
| Mover (8 direções) | WASD |
| Mirar | posição do mouse |
| Atacar (combo de até 3 golpes) | botão esquerdo |
| Dash | Espaço |
| Pausa | Esc |

- **Mira pelo mouse**, no estilo Enter the Gungeon. Descartamos atacar na direção
  do movimento, como no Zelda, porque contra o chefe o jogador precisa fugir numa
  direção e atacar em outra.
- **Para onde o ninja olha** (4 direções, as do pacote de arte): andando, olha para
  onde anda; atacando, vira para a mira enquanto o golpe dura; parado, olha para a
  mira. Descartamos o corpo seguir sempre a mira: quando mira e movimento divergem,
  isso pede uma animação de andar de costas (doce.sh, "Twin-stick movement and
  directional animations", consultado em 2026-10-05), que o pacote não tem, e o
  ninja parecia correr de costas.
- **Golpe e impacto:** cada golpe mostra o efeito de corte do pacote girado para a
  mira, alternando o lado a cada passo do combo, com o 3º golpe maior. No acerto: o
  jogo para por um instante, o inimigo fica branco por um quadro, é empurrado na
  direção do golpe e a tela treme e assenta rápido; tudo com som. São as técnicas do
  Nuclear Throne descritas por Jan Willem Nijman em "The Art of Screenshake"
  (resumo em infovore.org, consultado em 2026-10-05). Os valores iniciais ficam na
  seção 5.
- **Câmera fixa por sala**: cada sala cabe inteira na tela, como no Isaac, sem
  rolagem. Resolução base de 320×180 com o componente Pixel Perfect Camera, o que
  dá 20×11 tiles de 16 px visíveis e escala inteira para 1280×720 (4×) e
  1920×1080 (6×).

## 5. Regras e números iniciais

Todos os números ficam em ScriptableObjects (seção 8) e **são valores iniciais,
para ajustar jogando**. O dono de cada número é o asset; este documento só dá o
ponto de partida.

| Regra | Valor inicial |
|---|---|
| Vida do ninja | 5 pontos; cada golpe recebido tira 1 |
| Invulnerabilidade depois de dano | 1,0 s, com o sprite piscando |
| Dash | 0,15 s de duração, invulnerável durante, recarga de 0,6 s |
| Combo | até 3 golpes; o combo volta ao início se passar 0,5 s sem atacar |
| Dano do ninja | 1 por golpe |
| Vida: monge / kunoichi / Oni | 3 / 2 / 40 |
| Pausa no acerto | 0,02 s (a fonte da seção 4 fala em 10 a 20 ms) |
| Tremida de tela no acerto | 0,1 s, assentando até parar |
| Empurrão no inimigo acertado | 0,1 s |

## 6. Inimigos e chefe

**Monge** (Monk e Monk2 do Ninja Adventure, corpo a corpo):
`Idle → Chase → Windup (0,4 s, pisca) → Attack → Recover (0,6 s) → Chase`.

**Kunoichi** (um ninja do Ninja Adventure, à distância; opcional, seção 10): mantém
distância média do ninja e arremessa uma kunai (projétil do próprio pacote), com um
aviso antes de cada arremesso.

**Oni** (GiantRedSamurai do Ninja Adventure: quadros de 96 px, animações de parado,
andar, ataque, carga e dano, só para a esquerda e a direita).

| Ataque | Aviso | Como se esquiva | Janela para atacar |
|---|---|---|---|
| Corte | primeiro quadro do ataque segurado por 0,5 s, com clarão | sair do arco na frente dele | logo depois do golpe |
| Investida | animação de carga e linha vermelha no chão por 0,8 s; depois corre a 2,5× a velocidade de andar | sair da linha | se ele bate na parede, fica atordoado por 1,5 s |
| Pancada no chão (opcional, seção 10) | quadros do corte + anel de onda de choque que se expande | atravessar o anel com o dash | enquanto o anel se afasta |

**Segunda fase** (vida ≤ 50%, dispara uma única vez): o Oni pisca em vermelho, fica
25% mais rápido e, se o opcional entrar (seção 10), deixa fogo no chão depois de
cada investida, com o efeito de fogo do pacote.

## 7. Arte: Ninja Adventure com tom do além

Toda a arte vem de um pacote só, o **Ninja Adventure** (Pixel-boy e AAA), em 16 px.
Misturar pacotes de densidades diferentes (16, 24, 32, 64 px) deixa o jogo com cara
de colagem (pixnote, "Pixel Art Resolution Guide", consultado em 2026-10-05).

1. **Personagens em 4 direções** (baixo, cima, esquerda, direita): parado, andar
   (4 quadros), ataque (pose única, completada pelo efeito de corte), pulo (vira a
   pose do dash, com rastro) e morte (quadro único, seguido de fumaça do pacote).
2. **Ninja:** NinjaDark, provisório (seção 12).
3. **Enma:** a estátua grande do `TilesetHouse` no fundo do tribunal, e o retrato do
   personagem "Master" na caixa de diálogo. Recolorir os dois no Aseprite (rosto
   vermelho, coroa de juiz) é opcional (seção 10).
4. **Tom do além:** pós-processamento do URP 2D (ajuste de cor puxando para o índigo,
   e vinheta), que o renderizador 2D suporta (manual do Unity 6, "2D Renderer asset",
   consultado em 2026-10-05), e luz 2D: ambiente fraco, luzes nas chamas e lanternas
   e uma luz suave que segue o ninja para ele não sumir no escuro. Os arquivos de
   arte não são recoloridos: descartamos isso porque cada ajuste de tom exigiria
   reprocessar todos, e o volume de pós-processamento se ajusta com o jogo rodando.
5. **Ponto de apoio e colisão nos pés**: um collider pequeno nos pés para bater em
   paredes e outro no corpo para receber dano.
6. **Ordenação pelo eixo Y**: quem está mais embaixo na tela é desenhado na frente
   (eixo de ordenação `(0, 1, 0)` no renderer 2D).
7. **Importação**: PPU 16 (1 tile = 1 unidade), filtro Point, sem compressão.
8. **UI do pacote:** caixa de diálogo, retratos, corações e botões. A fonte
   NinjaAdventure tem os acentos do português, menos "Í" e "ō" (conferido glifo por
   glifo em 2026-10-05); por isso o título "Enma no Chō" é uma imagem, e o texto do
   jogo evita o "Í" maiúsculo.

## 8. Arquitetura técnica

- **Lógica pura separada do Unity**: `Health`, `Cooldown`, `ComboCounter`,
  `RoomState`, `BossPhaseTracker`, `Facing` (para onde o ninja olha, seção 4) e
  `Typewriter` (texto letra a letra, seção 3) são classes C# comuns, sem `MonoBehaviour`.
  É isso que permite testá-las com testes automáticos. Os componentes do Unity só
  embrulham essas classes.
- **Máquina de estados**: cada cérebro (`MonkBrain`, `KunoichiBrain`, `OniBrain`)
  usa um `enum` de estados com `switch`. Um framework genérico de estados foi
  descartado: com três inimigos, ele custaria mais do que devolve.
- **ScriptableObjects**: `PlayerStats`, `EnemyStats` e `OniStats` guardam os
  números da seção 5.
- **Object pooling**: `UnityEngine.Pool.ObjectPool<T>`, do próprio Unity, para
  kunais, arcos de corte e efeitos. Não escrevemos um pool próprio.
- **Entrada**: Input System, com um asset de ações (Move, Aim, Attack, Dash, Pause).
- **Estrutura de pastas**: tudo do jogo em `Assets/_Project/` (`Art`, `Audio`,
  `Scenes`, `Scripts`, `Tests`), separado do que o Unity e os pacotes geram.

## 9. Testes

- **Testes automáticos (EditMode, Unity Test Framework)** para a lógica pura:
  vida, recarga, combo, sala concluída, troca de fase do chefe, orientação do
  ninja e texto letra a letra. O Claude Code
  escreve e roda; o Enzo recebe o resultado com o porquê de cada caso.
- **Teste jogando** para a sensação de jogo (movimento, golpe, dash, ataques do
  Oni), com uma lista de conferência por tarefa no plano.

## 10. Escopo

**Camada 1 (a entrega):** tudo o que está nas seções 2 a 9, menos os opcionais
abaixo.

**Opcionais da Camada 1**, nesta ordem: recolorir Enma no Aseprite, logo desenhado
(sem ele, o título usa uma fonte que tenha o "ō"), pancada no chão do Oni, fogo da
segunda fase e kunoichi. A ordem segue o custo: os dois primeiros são edição de
imagem; a pancada reaproveita os quadros do corte; a kunoichi precisa de cérebro,
projétil e pool novos.

**Camada 2, depois da Camada 1 fechada:** shuriken gastando Ki, moedas (mon),
recompensa entre salas (escolher 1 de 3 relíquias, com umas 4 no total), oferendas
de cura (onigiri e saquê) e um modelo próprio para o ninja (seção 12).

**Fora da demo:** outros chefes (Raijin, Fujin, Dragão), outras armas (katana,
kusarigama, foice, yari), ferreiro, mais regiões e arte desenhada do zero.

## 11. Assets e licenças

| Pacote | Uso | Licença |
|---|---|---|
| Pixel-boy e AAA — Ninja Adventure | toda a arte, efeitos, UI, fonte, sons e músicas | CC0: crédito opcional; o jogo credita mesmo assim |

**O repositório Git precisa continuar privado:** o histórico guarda sprites do
chierit e tiles do Cainos, usados antes da troca de arte, e o Cainos proíbe
redistribuir.

Fora do projeto, mesmo estando nas pastas do Enzo:

- **Mana Seed** (Seliel the Shaper): a licença proíbe o uso junto com qualquer
  conteúdo gerado por IA, inclusive código.
- **32rogues** (Seth Boyles): os personagens são um quadro só, sem animação e sem
  direções, então não servem para o jogo. A licença também proíbe o uso "em conjunto
  com projetos de IA generativa", cláusula de leitura ambígua para um jogo feito com
  ajuda de IA (página do autor no itch.io, consultada em 2026-10-05).

## 12. Em aberto

- As falas do tribunal (seção 1) são rascunho.
- Os valores da seção 5 serão ajustados jogando.
- O modelo do ninja (NinjaDark) é provisório: o Enzo não gosta dele. Trocar o
  sprite depois custa só o Animator, porque o código não depende do desenho.
