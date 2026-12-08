# Enma no Chō — O Tribunal de Enma

Jogo 2D de ação em pixel art, com visão de cima e foco nos chefes, feito em Unity.

Um shinobi cai numa emboscada nas montanhas de Iga e acorda no tribunal de Enma Daiō, o
juiz dos mortos. O Oni que guarda o rio Sanzu se rebelou e devora as almas que tentam
atravessar. Enma oferece um trato: se o shinobi derrotar o Oni, será julgado digno e poderá
reencontrar a família do outro lado do rio. No caminho estão os irmãos Fujin, deus do
vento, e Raijin, deus do trovão, cada um no fim de um mundo. Morrer devolve a alma ao
tribunal, e a tentativa recomeça.

São três mundos, cada um com quatro salas e a arena de um chefe. Entre um mundo e outro, o
santuário de Jizō tem o ferreiro, que forja a arma, o mercador, o mestre, que ensina os
poderes dos chefes vencidos, e o altar, que salva o jogo.

![Mundo 1](docs/screenshots/mundo-1.png)

| | |
|---|---|
| ![Mundo 2](docs/screenshots/mundo-2.png) | ![Mundo 3](docs/screenshots/mundo-3.png) |
| ![O Oni do Sanzu](docs/screenshots/chefe-oni.png) | ![Santuário de Jizō](docs/screenshots/santuario.png) |

![A margem do Sanzu, no final](docs/screenshots/final.png)

## Jogar no navegador

O jogo está em <https://enzodaun.itch.io/enma-no-cho> e roda no navegador, sem instalar
nada. O save fica no próprio navegador.

## Controles

| Ação | Entrada |
|---|---|
| Mover (8 direções) | W, A, S, D |
| Mirar | posição do mouse |
| Atacar (combo da arma) | botão esquerdo do mouse |
| Poder: shuriken ou Raiton | botão direito do mouse |
| Dash | Espaço |
| Esquiva: Fūton, depois que o mestre ensina | Shift esquerdo |
| Interagir (baú, arma no chão, NPC, altar) | E |
| Comer onigiri (cura) | Q |
| Pausa, com os controles na tela | Esc |

Na conversa, o clique avança a fala; numa pergunta, W e S (ou as setas) trocam a opção, e
o E confirma.

## Clonar, abrir e rodar

### O que instalar

- [Git](https://git-scm.com/).
- [Unity Hub](https://unity.com/download) com o editor **Unity 6000.5.9f1**. Para gerar a
  versão do navegador, instale junto o módulo **Web Build Support**.

### Passo a passo

1. Clone o repositório:

   ```
   git clone https://github.com/EnzoDaun/Enma-no-Cho.git
   ```

2. No Unity Hub, em **Projects**, clique em **Add** › **Add project from disk** e escolha a
   pasta `Enma-no-Cho` que o clone criou.
3. Abra o projeto com o editor 6000.5.9f1. Na primeira abertura, o Unity baixa os pacotes
   listados em `Packages/manifest.json` e importa todos os assets, o que demora alguns
   minutos. O Console não deve mostrar erro de compilação.
4. Abra a cena `Assets/_Project/Scenes/MainMenu.unity` e aperte **Play**. O jogo começa
   pelo menu. O menu **Enma › Começar pelo menu**, ligado por padrão, faz o Play começar
   pelo menu mesmo com outra cena aberta.

### Testes

Os testes ficam em `Assets/_Project/Tests/EditMode`. Para rodar: **Window › General ›
Test Runner**, aba **EditMode**, **Run All**. Todos devem passar.

### Gerar o jogo

Em **File › Build Profiles**, escolha **Web** (a versão publicada) ou **Windows** e clique
em **Build**. As cenas do build já estão configuradas: `MainMenu` e `Game`, nessa ordem. Gere
o build numa pasta fora de `Assets`, por exemplo `Builds/`, que o Git ignora. A versão Web
sai compactada em gzip e precisa ser servida por um servidor web; abrir o `index.html`
direto do disco não funciona.

## Estrutura das pastas

```
Assets/_Project/
  Art/        sprites, tiles e animações (arte original e conjuntos de terceiros)
  Audio/      sons e músicas
  Plugins/    SaveSync.jslib, que grava o save no navegador
  Prefabs/    personagens, inimigos, chefes, itens e salas
    Rooms/    cada sala em texto (Room1.txt) e o prefab montado a partir dele
  Scenes/     MainMenu e Game
  Scripts/
    Core/     regras puras em C#, sem Unity, cobertas pelos testes
    Runtime/  componentes do Unity que usam as regras do Core
    Editor/   ferramentas do editor (montar as salas, importar a arte)
  Settings/   os números do jogo em ScriptableObjects, os créditos e os controles
  Tests/      testes EditMode do Unity Test Framework
docs/
  design.md   o documento de design: regras, números, arte e arquitetura
  screenshots/
tools/
  widen_font_space.py   gera a fonte do jogo a partir do pacote original do Ninja
                        Adventure, que precisa estar baixado; a fonte gerada já está
                        no projeto
```

A lógica pura fica em `Scripts/Core`, testável sem abrir uma cena; os componentes de
`Scripts/Runtime` só ligam essa lógica ao Unity. Os números (vida, dano, tempos) ficam nos
assets de `Settings`, e não no código.

## Onde estão as lógicas mais complexas

- `Scripts/Core/GridPath.cs`: o caminho dos inimigos pela grade da sala, um A* em 8
  direções que só corta na diagonal com os dois lados livres.
- `Scripts/Core/RoomLayout.cs` e `Scripts/Editor/RoomBuilder.cs`: cada sala é escrita em
  texto, lida pelo `RoomLayout` e montada num prefab pelo menu **Enma › Montar salas**.
- `Scripts/Runtime/FujinBrain.cs`, `RaijinBrain.cs` e `OniBrain.cs`: os chefes, máquinas de
  estados com `enum`; o Fujin e o Raijin atacam numa ordem fixa, o Oni escolhe o golpe pela
  distância, e o Raijin e o Oni mudam na segunda fase.
- `Scripts/Runtime/EnemyBrain.cs`: o que todo inimigo comum faz; cada tipo
  (`MonkBrain`, `ShooterBrain`, `TankBrain`, `ExplosiveBrain`) só decide o que fazer a cada
  quadro.
- `Scripts/Core/SaveData.cs`, `Scripts/Core/AtomicFile.cs` e `Scripts/Runtime/SaveFile.cs`:
  o save em JSON, com a leitura que descarta o save estragado e a gravação que não perde o
  arquivo se o jogo cair no meio.
- `Scripts/Runtime/GameFlow.cs`: a ordem do jogo, do tribunal às salas, aos chefes e ao
  santuário.

## Créditos

Feito por Enzo Shimada Daun e Miguel Ribas Berlese.

A maior parte das imagens do jogo é original, feita para este jogo: o ninja, os inimigos,
os chefes e os objetos dos golpes deles, o Enma, os NPCs, o santuário, os cenários e a água
das salas, a Máscara de Oni, a kusarigama e a arte do final.

A arte de terceiros usada no jogo:

| Conjunto | Autor | Licença | O que vem dele |
|---|---|---|---|
| [Ninja Adventure](https://pixel-boy.itch.io/ninja-adventure-asset-pack) | Pixel-boy e AAA | CC0 | efeitos, interface, fonte, sons, músicas e a ondulação do menu |
| [Crimson Fantasy GUI](https://byandrox.itch.io/crimson-fantasy-gui) | Androx | CC BY 4.0 | a moldura da barra do chefe e o enfeite do nome do mundo |
| [Controller & Keyboard Icons](https://vryell.itch.io/controller-keyboard-icons) | Vryell | uso pessoal e comercial, sem revender ou redistribuir os arquivos | as teclas e o mouse animados |
