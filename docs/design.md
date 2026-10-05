# Enma no Chō — design da demo

Data da aprovação: 2026-09-29. Entrega na faculdade: 2026-10-06.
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
- **Game Over** e **Vitória** são painéis de UI dentro da cena `Game`. O Game Over
  volta ao tribunal (Sala 1 com vida cheia). A Vitória mostra "Você cruzou o
  Sanzu", com as opções voltar ao menu ou sair.
- **Salas:** a Sala 1 tem 2 monges; a Sala 2 tem 3 monges (ou 2 monges e a
  kunoichi, se ela entrar; seção 10); a arena tem só o Oni. As portas trancam ao entrar e abrem quando o último inimigo morre.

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
- **Câmera fixa por sala**: cada sala cabe inteira na tela, como no Isaac, sem
  rolagem. Resolução base de 480×270 com o componente Pixel Perfect Camera, o que
  dá cerca de 15×8 tiles de 32 px visíveis.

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

## 6. Inimigos e chefe

**Monge** (Ground Monk, corpo a corpo):
`Idle → Chase → Windup (0,4 s, pisca) → Attack → Recover (0,6 s) → Chase`.

**Kunoichi** (Metal Bladekeeper, à distância; opcional, seção 10): mantém distância média do ninja e
arremessa uma kunai (o arquivo de projétil do próprio pacote), com um aviso antes
de cada arremesso.

**Oni** (Demon Slime; o sprite tem cerca de 105 px, quase 3 vezes o ninja).
Na versão gratuita, o único ataque animado é o corte. Os outros dois ataques são
feitos em código em cima das animações que já existem:

| Ataque | Aviso | Como se esquiva | Janela para atacar |
|---|---|---|---|
| Corte | clarão por 0,5 s | sair do arco na frente dele | logo depois do golpe |
| Investida | linha vermelha no chão por 0,8 s; depois corre a 2,5× a velocidade de andar | sair da linha | se ele bate na parede, fica atordoado por 1,5 s |
| Pancada no chão (opcional, seção 10) | quadros do corte + anel de onda de choque que se expande | atravessar o anel com o dash | enquanto o anel se afasta |

**Segunda fase** (vida ≤ 50%, dispara uma única vez): o Oni pisca em vermelho, fica
25% mais rápido e, se o opcional entrar (seção 10), deixa fogo no chão depois de
cada investida, usando as explosões do pacote Ansimuz.

## 7. Arte: da visão lateral para o top-down

Os personagens do chierit foram desenhados para jogo de plataforma, de lado.
Eles viram top-down assim:

1. **O corpo só vira para a esquerda ou para a direita** (`flipX`), conforme a mira.
   O golpe é um **arco de corte rotacionado** para qualquer uma das 8 direções, com
   a área de acerto junto. É o mesmo esquema do Rafael Matos, cujos personagens
   também só olham para os lados.
2. **Ponto de apoio e colisão nos pés**: um collider pequeno nos pés para bater em
   paredes e outro no corpo para receber dano, mais uma sombra oval embaixo.
3. **Ordenação pelo eixo Y**: quem está mais embaixo na tela é desenhado na frente
   (eixo de ordenação `(0, 1, 0)` no renderer 2D).
4. **Animações aproveitadas**: parado, correr, `1_atk`/`2_atk`/`3_atk` para o combo,
   `roll` para o dash, dano e morte. Pulo, parede e ataque aéreo ficam de fora.
5. **Importação**: PPU 32 (1 tile = 1 unidade), filtro Point, sem compressão.
6. **Paleta do ninja (Camada 1)**: a rampa bege do Wind Hashashin vira preta e
   índigo, na mesma ordem de claro para escuro; pele e joias do cinto continuam como
   estão. A troca é feita por `tools/recolor_ninja.py`, cor por cor, igual em todos os
   quadros; os originais não são alterados. O cachecol, o capuz, a calça, o rastro da
   lâmina e os redemoinhos de vento usam as mesmas cores bege, então trocam juntos:
   um cachecol de outra cor ou uma lâmina clara exigiriam pintar quadro a quadro
   (Camada 2). O resto do elenco troca de paleta na Camada 2.

Tamanhos medidos (altura real do personagem): ninja 37 px, monge 34, kunoichi 42,
Oni 105. Não há marca d'água em nenhum dos pacotes (conferido em 2026-09-29).

## 8. Arquitetura técnica

- **Lógica pura separada do Unity**: `Health`, `Cooldown`, `ComboCounter`,
  `RoomState` e `BossPhaseTracker` são classes C# comuns, sem `MonoBehaviour`.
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
  vida, recarga, combo, sala concluída e troca de fase do chefe. O Claude Code
  escreve e roda; o Enzo recebe o resultado com o porquê de cada caso.
- **Teste jogando** para a sensação de jogo (movimento, golpe, dash, ataques do
  Oni), com uma lista de conferência por tarefa no plano.

## 10. Escopo

**Camada 1 (a entrega):** tudo o que está nas seções 2 a 9, menos os opcionais
abaixo.

**Opcionais da Camada 1**, só depois do build de entrega, nesta ordem: pancada no
chão do Oni, fogo da segunda fase e kunoichi. A ordem segue o custo: a pancada
reaproveita os quadros do corte, e a kunoichi precisa de cérebro, projétil e pool
novos.

**Camada 2, depois da Camada 1 fechada:** shuriken gastando Ki, moedas
(mon), recompensa entre salas (escolher 1 de 3 relíquias, com umas 4 no total),
oferendas de cura (onigiri e saquê), cachecol vermelho e lâmina clara do ninja
pintados quadro a quadro, troca de paleta do resto do elenco para o tom
do mundo espiritual (o ninja já troca na Camada 1), luz 2D, sensação de golpe (pausa no impacto, tremida de tela, brilho) e
sons.

**Fora da demo:** outros chefes (Raijin, Fujin, Dragão), outras armas (katana,
kusarigama, foice, yari), ferreiro, mais regiões e arte desenhada do zero.

## 11. Assets e licenças

| Pacote | Uso | Licença |
|---|---|---|
| chierit — Elementals (Wind Hashashin, Ground Monk, Metal Bladekeeper, Leaf Ranger, Water Priestess) e Boss Demon Slime | personagens | CC-BY 4.0: **crédito a "chierit" obrigatório** |
| Rafael Matos — Epic RPG World Ancient Ruins (demo) | tiles e props | uso livre em projetos; proibido redistribuir |
| Cainos — Pixel Art Top Down Basic | tiles e props | uso livre em projetos; proibido redistribuir |
| Ansimuz — Explosion Pack e Fantasy Weapons | efeitos e ícones | CC0 |
| Helton Yan — Pixel Combat | sons | CC-BY 4.0: **crédito obrigatório** |
| Pixel-boy — Ninja Adventure | música e ícones de comida | CC0 |
| Deep-Fold — Space Background Generator | fundo do menu | imagens geradas liberadas para uso em jogos |

Como a maioria proíbe redistribuir, **o repositório Git precisa ser privado**.
O jogo precisa de uma tela de créditos com os autores CC-BY.

Os pacotes **Mana Seed** (Seliel the Shaper) estão fora do projeto: a licença deles
proíbe o uso junto com qualquer conteúdo gerado por IA, inclusive código.

## 12. Em aberto

- As falas do tribunal (seção 1) são rascunho.
- Os valores da seção 5 serão ajustados jogando.
