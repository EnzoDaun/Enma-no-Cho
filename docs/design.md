# Enma no Chō — design

Demo aprovada em 2026-09-29 e apresentada em 2026-10-07. Versão final, para a
avaliação final da disciplina: três mundos, aprovados em 2026-11-16 (seção 10); a
avaliação final é em 2026-12-08 (seção 2).
Este documento é o dono das decisões de design. O plano de execução fica em
[`plan.md`](plan.md) e aponta para cá.

## 1. Conceito

Título: **Enma no Chō**, "o tribunal de Enma": o lugar onde Enma julga os mortos
(dicionário Kotobank, consultado em 2026-09-29). No menu, o título vem com o
subtítulo *O Tribunal de Enma*. Em nome de arquivo e de repositório, sem o "ō":
`Enma-no-Cho`.

Um shinobi cai numa emboscada nas montanhas de Iga e acorda no tribunal de **Enma
Daiō**, o juiz dos mortos. O **Oni** que guarda o rio **Sanzu** se rebelou e devora
as almas que tentam atravessar. Enma oferece um trato: se o shinobi derrotar o Oni,
será julgado digno e poderá reencontrar a família do outro lado do rio. Morrer
devolve a alma ao tribunal, e isso justifica recomeçar a tentativa. Os outros chefes
também são guardiões rebelados: os irmãos Fujin, deus do vento, e Raijin, deus do
trovão, nos dois mundos antes do Sanzu (seção 3).

Jogo 2D top-down em pixel art, de ação e boss rush, inspirado em Titan Souls,
Enter the Gungeon e The Binding of Isaac. O foco da demo é um combate rápido,
responsivo e legível, e não a quantidade de conteúdo.

**Abertura** (rascunho), só em jogo novo e com opção de pular:

1. Prólogo num campo aberto ao entardecer, sem o jogador controlar nada. Texto na
   tela: "Nas montanhas de Iga, uma emboscada." O shinobi está cercado por ninjas
   inimigos, cai, a tela pisca vermelha e escurece.
2. No escuro e em silêncio, "ACORDE!" em letras grandes, com tremor de tela e voz.
3. No tribunal, o shinobi se levanta: "Onde... onde estou?" Enma, sentado à mesa de
   juiz ao fundo, abre os olhos. Enma: "No meu tribunal. Eu sou Enma Daiō, juiz dos mortos."
4. Enma: "Diga seu nome, alma." O campo do nome aparece dentro da cena.
5. Enma: "{nome}. O Oni que guarda o rio Sanzu se rebelou e devora as almas que
   tentam atravessar." / "Uma alma forte como a sua pode detê-lo. Cumpra esse
   trabalho e será julgado digno." / "Do outro lado do rio, sua família te espera." /
   "Quando um guardião cair, procure o torii que se abrir. Jizō guarda quem caminha."
6. A tela pisca branco, como uma lembrança. O shinobi: "...Minha família. Eu aceito."

O nome tem até 12 letras, só com caracteres que a fonte desenha; vazio vira
"Shinobi". Ele aparece nas falas no lugar de {nome} e é guardado no save.

Falas do renascimento (rascunho), ditas no tribunal depois de cada morte:

1. "De volta, {nome}? A morte não te livra do julgamento."
2. "O Sanzu ainda espera. Vá."

Falas do santuário de Jizō (rascunho), uma de cada, para dar o tom (seção 3):

- Ferreiro: "Esse ferro é fraco. Como você. Me dê dez moedas."
- Tanuki: "Moedas de alma morta são as que mais brilham, sabia?"
- Mestre: "O vento que te empurrou agora te obedece. Respire."
- Altar de Jizō, ao salvar: "Jizō guarda o caminho que você já andou."

**Final** (rascunho, aprovado em 2026-11-19), depois do Oni:

1. O Oni cai com a animação de morte, e as almas que ele devorou saem do corpo dele e
   sobem. No chão ficam as seis moedas da travessia: a alma paga seis mon para cruzar o
   Sanzu, e por isso os funerais japoneses põem esse valor no caixão (Wikipedia, "Sanzu
   River", consultada em 2026-11-18). O Oni guardava o pedágio das almas que devorava.
2. Pegar as moedas escurece a tela e leva ao tribunal. Enma: "O Oni caiu, {nome}. As
   almas voltam a atravessar." / "Você foi julgado digno."
3. A tela pisca branco, como na lembrança da abertura, e a cena vai para a margem do
   Sanzu. O shinobi caminha até a beira; do outro lado, a família espera em silhueta na
   névoa.
4. "Fim", e os créditos sobem, com o mesmo conteúdo do botão Créditos do menu (seção
   11). Depois, o jogo volta ao menu.

Descartamos só a tela de Vitória com os créditos, que deixava sem resposta a promessa
da abertura, e a travessia de barco com a família desenhada, que pedia tileset e
animações novos para uma cena só.

## 2. Avaliação final

A avaliação final é em 2026-12-08, pelos critérios que o professor enviou em 2026-11-26:
três entregas (a documentação em PDF, o repositório no GitHub e o jogo publicado num
link público) e a apresentação.

| Critério (pontos) | O que se cobra |
|---|---|
| Documentação (2,0) | PDF com capa e identificação (nome do jogo, integrantes e data), GDD resumido (gênero, público-alvo, sinopse e objetivo), mecânicas e controles, arquitetura e tecnologias (motor, linguagens e bibliotecas) e conclusão (desafios técnicos e soluções) |
| Repositório (2,5) | qualidade do código, com comentário nas lógicas complexas; README com como clonar, compilar e rodar e com capturas de tela; versionamento contínuo; organização |
| Hospedagem e funcionalidade (3,5) | o jogo acessível pelo link público, com descrição e instruções, sem bugs críticos e com as mecânicas descritas no PDF |
| Apresentação e defesa (2,0) | a apresentação do jogo e as respostas sobre ele |

O jogo vai para o itch.io. A capa da página e do PDF é `docs/capa.png`, em 630×500, o
tamanho que o itch.io recomenda (consultado em 2026-11-27). Este documento é a fonte do
PDF, e por isso as mecânicas que o PDF descreve são as que o jogo tem.

## 3. Fluxo do jogo

```
MainMenu --Nova jornada-->   Prólogo -> Tribunal -> Mundo 1 -> Sala segura -> Mundo 2 -> Sala segura -> Mundo 3 -> final
Mundo 1, "O Portão":         Sala 1 -> Sala 2 -> Sala do baú -> Sala 3 -> Arena do Fujin
Mundo 2, "A Montanha":       Sala 1 -> Sala 2 -> Sala do baú -> Sala 3 -> Arena do Raijin
Mundo 3, "A Margem do Sanzu": Sala 1 -> Sala 2 -> Sala do baú -> Sala 3 -> Arena do Sanzu, com o Oni
MainMenu --Continuar/fade--> Sala segura, com o que o santuário guardou
Morte em qualquer sala de combate -> Game Over -> Tribunal -> começo do mundo em que morreu
```

- **Uma única cena de jogo** (`Game`), com as salas como objetos ativados conforme
  o ninja avança; na troca, a sala atual e a próxima ficam ativas enquanto a câmera
  desliza (veja "Salas conectadas"). A vida do ninja passa de uma sala para a outra. Descartamos uma cena por
  sala porque multiplicaria os carregamentos sem ganho para a demo.
- **Cada sala é um prefab** (o tribunal e a sala segura também). As salas dos mundos
  e a sala segura são montadas a partir de um texto com o formato delas (seção 8);
  mudar uma sala mexe só no texto e no prefab dela, e não na cena.
- **Tribunal:** salão de piso de tijolo claro e paredes de pedra escura, com quatro
  pilares e duas lanternas na parede do fundo; Enma fica sentado à mesa de juiz, ao fundo
  e no meio, na metade de cima da sala (seção 7). As falas (seção 1) aparecem numa caixa de diálogo com o retrato e o nome
  de quem fala; o texto entra letra a letra, um clique completa a fala e outro
  avança, e uma seta indica que há mais texto (How to Make an RPG, "What makes a good
  dialog box", consultado em 2026-10-05). Na primeira vez, Enma diz as falas de
  abertura; depois de cada morte, as de renascimento.
- **Mundos**, como os andares do The Binding of Isaac: um mundo é uma sequência de
  salas de combate, uma sala do baú e a sala do chefe. O jogo tem três, cada um com um
  chefe da mitologia japonesa, e a dificuldade sobe nessa ordem; um mundo novo é um
  asset novo (seção 8).

| Mundo | Chefe | Golpe próprio, e o que ele ensina |
|---|---|---|
| 1, "O Portão" | Fujin, deus do vento | o vento empurra: posicionar-se e usar o dash |
| 2, "A Montanha" | Raijin, deus do trovão | o raio cai do alto, com o aviso no chão, e pune mais |
| 3, "A Margem do Sanzu" | Oni, o chefe final | os ataques da seção 6, com segunda fase |

Cada chefe luta sozinho. Descartamos Raijin e Fujin juntos numa luta de dupla: dois
chefes com avisos ao mesmo tempo são muito mais difíceis de deixar justos e legíveis.
Descartamos também Gozu e Mezu, os carcereiros de Enma, pouco conhecidos, e o
Shinigami, uma figura recente e sem um golpe próprio claro (escolha do Enzo em
2026-11-17). Os ataques do Fujin e do Raijin estão na seção 6.

- **Entrar num mundo:** a tela fica preta, a primeira sala é montada por trás, o
  nome do mundo aparece em letras grandes com o enfeite do Crimson Fantasy GUI
  (seção 7), e a tela abre num fade. Vale para a saída da abertura (jogada ou
  pulada) e para a do tribunal depois de renascer. O tempo de jogo fica parado
  enquanto o nome está na tela, e o ninja só ganha o controle depois do fade. As
  salas não têm nome na tela; quem tem nome é o mundo e o santuário (abaixo).
- **Salas conectadas:** dentro de um mundo, as salas ficam lado a lado no mapa, e a
  porta de saída de uma encosta na porta de entrada da próxima. A sala segura não
  encosta na arena: as arenas saem pelo alto, e o pátio aprovado tem o torii da chegada
  à esquerda e o da saída à direita. Da arena ao santuário se chega por um fade, como na
  troca de mundo, com o nome "Santuário de Jizō" na tela. Ao cruzar a porta, o tempo para, a câmera desliza até a
  sala nova (cerca de 0,5 s, a ajustar jogando) e o ninja aparece logo depois da
  porta. Entre salas do mesmo mundo não há tela preta. Só se anda para a frente: a
  porta de trás fecha, porque voltar a uma sala limpa não teria o que fazer e pediria
  guardar o estado de cada sala. Descartamos um mapa contínuo com a câmera rolando:
  contraria a câmera fixa por sala (seção 4) e custa mais.
- **Controles na primeira sala:** na primeira vez da partida que o jogador entra na
  Sala 1, um painel mostra todos os comandos, com as teclas e o mouse animados, por
  cerca de 6 s, e some. Na pausa, a mesma lista aparece parada: ali ela é consulta, e
  o movimento distrai. A tecla "apertada" é o desenho solto descido 1 px, com a letra
  ainda branca; trocar a cor da letra a cada batida faz a tecla parecer piscar.
- **Salas de combate:** cada uma tem forma, tema e mistura de inimigos próprios. As
  portas trancam ao entrar e abrem quando o último inimigo morre. A porta trancada é a
  corda do selo com shide, a mesma do torii das arenas, para que a primeira sala já
  ensine a regra da arena. Ficaram de fora a cerca de bambu (vista de lado, vira um
  pau em pé, sem ligação com a história), a cortina de fogo-fátuo (no Mundo 3 o fogo é
  ataque, e a porta pareceria dano) e uma peça de outro conjunto de arte (traz de
  volta o visual de caixa).

| Sala | Forma | Inimigos |
|---|---|---|
| Sala 1, o corredor | corredor comprido com pilares, que servem de cobertura | 2 tengus |
| Sala 2, o pátio | anel em volta de um lago central | 2 tengus e 1 lanterna |
| Sala do baú | pequena e fechada, sem inimigos | dois baús, um com a lança e outro com o sai (seção 4) |
| Sala 3, o cemitério | aberta, com os túmulos em fileiras e o meio livre | 1 kappa e 2 lanternas |
| Arena do Fujin | aberta, com quatro pilares fora do centro, dois de cada lado | só o Fujin |

**Salas dos Mundos 2 e 3** (aprovadas em 2026-11-19): a mesma estrutura do Mundo 1, com
a sala do baú no mesmo lugar (o que cada baú tem está na seção 4), e mais inimigos por
sala: de 3 a 6, contra 2 a 3 no Mundo 1. O explosivo estreia no Mundo 2, e a sala 3 de
cada mundo junta os quatro papéis. A vida dos inimigos sobe junto com o dano do ninja,
que vai de 1 no Mundo 1 a 2 ou 3 no Mundo 2 e de 3 a 5 no Mundo 3 (seção 5): assim o
lutador e o atirador continuam caindo com dois ou três golpes. O tanque pede mais golpes e
o explosivo cai com um, pelo papel de cada um (seção 6); e com a lança o atirador do Mundo
1 cai com um golpe, porque a lança é a arma de longe (seção 4) (decisão do Enzo em
2026-12-03). O desenho exato de cada sala sai na montagem, com a regra da altura dos
penhascos (seção 8).

| Sala | Mundo 2, "A Montanha" | Mundo 3, "A Margem do Sanzu" |
|---|---|---|
| Sala 1 | a trilha entre penhascos: 2 tengus de máscara escura e 1 lanterna verde | o leito de pedras com as pilhas: 2 esqueletos (ashigaru e ronin) e 2 caveiras azuis |
| Sala 2 | o planalto com a mesa de rocha no meio: 1 kappa vermelho e 2 tengus de máscara escura | o rio com duas passagens: 1 esqueleto-demônio, 1 caveira azul e 2 almas brancas |
| Sala 3 | a encosta aberta: 1 tengu de máscara escura, 1 lanterna verde, 1 kappa vermelho e 2 chamas laranja | os Jizō: 1 esqueleto-demônio, 2 esqueletos (samurai e ronin), 1 caveira azul e 2 almas brancas |

O esqueleto samurai, de kabuto, só aparece na Sala 3, ao lado do esqueleto-demônio, como o
oficial dos soldados; as três variações estão na seção 6.

Descartamos só pôr mais inimigos, sem subir a vida, porque com o dano triplicado eles
cairiam num golpe, e inimigos que tiram 2 por golpe, que puniriam sem ensinar (seção 5).

**Arenas do Fujin e do Raijin** (aprovadas em 2026-11-19). Na do Fujin, ficar atrás de
um pilar segura o empurrão da rajada: o vento só pega o ninja que não tem adereço
entre ele e o começo da faixa, contra o vento, e todo adereço tem colisor sólido. A
física sozinha não basta: atrás do pilar, o empurrão afastaria o ninja dele (medido no
CH-02, em 2026-12-06). É uma
terceira resposta ao vento, além de sair da faixa ou atravessá-la com o dash, e é de
posição, que é o que o Fujin ensina; o risco é ficar preso no pilar com um redemoinho
chegando. Os pilares ficam fora do centro para o Fujin flutuar livre no meio. A do
Raijin, no Mundo 2, é aberta, com lanternas só nos cantos: os ataques dele são marcas no
chão de onde é preciso sair, e um obstáculo ao lado de um círculo deixaria a esquiva
injusta. O visual dela é o do Mundo 2 (seção 7). As duas têm saída para a sala
segura, que só abre com o chefe morto. Descartamos as duas abertas, que reduziam o
vento do Fujin a uma faixa para desviar, e arenas montadas em volta de uma mecânica
(uma borda de onde o vento derruba, água que conduz o raio), que pedem código novo e
misturam empurrão com queda.

**Arena do Fujin** (visual aprovado em 2026-11-25): o palco de madeira do templo sobre
um mar de nuvens, à noite, como o palco de Kiyomizu-dera, que se projeta à frente do
salão principal sobre pilares de mais de 13 metros (página oficial de Kiyomizu-dera,
consultada em 2026-11-25). As nuvens ficam em volta do palco e bloqueiam como a água
(seção 7): não há queda. No alto, no centro, fica o altar com o pedestal vazio onde
ficava a estátua do Fujin, entre duas bandeiras. Nos templos, Fujin e Raijin guardam o
portão, como no Kaminarimon do Sensō-ji, cujo nome oficial é Fūraijin-mon (Wikipedia,
"Kaminarimon", consultada em 2026-11-25); o guardião rebelado deixou o posto. As fitas
nos pilares tremulam com o vento, e rajadas cruzam a arena. A entrada é uma passarela à
esquerda. A saída sobe por uma passarela no alto, à direita, e passa por um torii de
frente, selado por uma shimenawa com shide, a corda que marca o espaço sagrado
(Wikipedia, "Shimenawa", consultada em 2026-11-25): é o selo da sala segura (abaixo), e
a corda queima quando o Fujin cai. As bandeiras são lisas: um redemoinho com braços em
gancho lembrava uma suástica. Descartamos o pátio de pedra do Mundo 1 com os pilares,
que deixava a arena igual a uma sala comum, e o torii de lado numa passarela lateral,
que não se lia como passagem.

**Arena do Raijin** (visual aprovado em 2026-11-25): o cume da montanha, no fim da
trilha, cercado de rochedos, na chuva. No alto, num recorte da rocha, fica o santuário
do topo, com um cone de areia de cada lado, como no Kamigamo, o santuário do deus do
trovão em Kyoto, onde os dois cones (tatesuna) representam o monte em que o deus desceu
à terra (MLIT, placa "Shrine Grounds (2)" do Kamo Wakeikazuchi Jinja, consultada em
2026-11-25). O meio é livre, com 16×7 tiles de chão; só o pé do santuário entra na
primeira linha. As lanternas ficam nos quatro cantos, fora da área da luta. A saída sobe
por outro recorte, à direita, e passa por um torii de pedra de frente, com o selo da
sala segura (abaixo), como na Arena do Fujin. O relâmpago fica atrás do cume e só
clareia o alto dos rochedos: no chão, clarão é golpe do Raijin. No chão há marcas
queimadas de raios antigos e não há poças, que fariam pensar que a água conduz o raio (o
chão elétrico foi descartado na seção 6). Descartamos o pátio dos tambores, com os
tambores nos cantos e o emblema dele pintado no chão, porque o desenho ficaria debaixo
dos círculos e os cantos perderiam a luz, e uma sala do Mundo 2 maior, que ficaria
genérica.

**Arena do Sanzu** (aprovada em 2026-11-22), a do Mundo 3, com o Oni: o rio corre em
três bordas, estreito nas laterais e em cima, e embaixo fica a faixa de rocha com a
porta, debaixo da barra do chefe (seção 4). O meio é aberto, com 16×7 tiles de chão,
como a arena da demo, porque os golpes do Oni pedem espaço livre. As lanternas de chama
azul ficam nos cantos de baixo, e as chamas espirituais, sobre o rio. O rio é a parede
da investida: a água fica na camada `Wall`, e o Oni fica atordoado quando bate nela
correndo (conferido no código em 2026-11-22). Descartamos a água nos quatro lados com
uma ponte de entrada: a ponte virava um corredor onde a investida e o anel de fogo
encurralavam o ninja, e a barra do chefe a cobriria. Descartamos também o rio só em
cima, que tirava o rio das bordas, e um torii dentro da água, que roubava altura da
arena: o foco é o Oni.

- **Recompensa do chefe:** quando o chefe morre, surge a recompensa dele, e a saída da
  arena leva à sala segura. O Fujin deixa o amuleto de vida e o Raijin, o amuleto de Ki
  (seção 4). O Oni deixa as seis moedas da travessia, que abrem o final (seção 1), e por
  isso a arena dele não leva à sala segura.
- **Sala segura: o santuário de Jizō** (história aprovada em 2026-11-21), sempre
  idêntico, sem inimigos, depois de cada chefe. Jizō protege as almas que viajam pelo
  caminho dos mortos, e o santuário dele fica fora dos mundos, como refúgio. Os
  guardiões rebelados selaram a passagem; quando um cai, o selo se rompe e um torii se
  abre para o santuário. Por isso a sala é sempre a mesma, alcançada de qualquer mundo,
  e é segura: os rebeldes não cruzam o torii. Enma avisa na abertura (seção 1), e por
  isso o ninja sabe procurar o torii.
  - **O altar de Jizō** é o santuário de salvar, que também devolve os onigiris (seção 4).
  - **O ferreiro** é Amenomahitotsu, o deus ferreiro de um olho só: fala pouco, tem
    orgulho do ofício e julga pela lâmina. Foi ele quem forjou o kanabō do Oni, e por
    isso forja para detê-lo.
  - **O mercador** é um tanuki de chapéu de palha, com o saquê e a caderneta das
    estátuas na frente das lojas: brincalhão e ganancioso, pechincha tudo. Junta as
    moedas que as almas perdem no caminho para um dia pagar a própria travessia (as seis
    moedas do final, seção 1).
  - **O mestre** é o Gama Sennin, o eremita que, na lenda, ensina a magia do sapo a
    Jiraiya: sereno, fala por enigmas e testa antes de ensinar. Ensina a usar o poder dos
    guardiões vencidos, o vento do Fujin no Fūton e o trovão do Raijin no Raiton (seção
    4). O sapo dele, no chão, é mal-humorado e faz dupla cômica com o tanuki.
  - **O boneco de palha**, no centro de um ringue de areia, serve para testar armas,
    Força e poderes antes do mundo seguinte: leva golpe, mostra o número do dano por
    cima, pisca ao ser acertado e nunca morre. O número de dano só aparece nele, para não
    poluir a luta.

  Os três NPCs falam pela caixa de diálogo, com o E. Sair do santuário leva ao mundo
  seguinte. Descartamos um acampamento de outras almas, que soltava os NPCs da trama, e
  ajudantes mandados por Enma, que só ajudariam por ordem.
- **Final:** a cena da seção 1. A margem do Sanzu é uma sala montada por texto, como as
  outras, com o rio e a margem do Mundo 3 (seção 7), aprovada em 2026-11-22: a margem de
  cá embaixo, por onde o shinobi entra e caminha até a beira, entre duas lanternas; o
  rio largo no meio; e a margem de lá no alto, na névoa mais densa, com a família num
  vão entre as higanbanas, que a emolduram. A cena tem um foco só, a família. O final
  não mexe no save: "Continuar" volta à última sala segura, e dá para enfrentar o Oni de
  novo.
- **Game Over:** tela no estilo do Ninja Adventure, com o fundo escurecido, o retrato de
  Enma, a frase "Sua alma voltou ao tribunal" e os botões "Renascer" (volta ao
  tribunal com vida cheia) e "Menu". Morrer zera as moedas e volta à katana: o que
  passa de uma vida para a outra é só o que o santuário salvou. Guardar moedas e arma
  fora do save deixaria morrer de graça e criaria um segundo jeito de salvar, que
  brigaria com o santuário. A sala do baú volta com os dois baús fechados, então a
  arma perdida pode ser achada de novo.
- **Onde se renasce** (aprovado em 2026-11-17): depois do tribunal, o ninja volta ao
  começo do mundo em que morreu, com vida cheia e com o que o santuário salvou. Chefe
  vencido continua vencido, e as salas desse mundo voltam do zero, com inimigos e baús.
  Descartamos voltar ao Mundo 1 zerando tudo: uma morte no Oni jogaria fora a partida
  inteira, e o santuário perderia a função. Renascer na porta da arena de quem morre na
  luta do chefe fica como candidata, se a volta até a arena cansar jogando.
- **Salvar:** o santuário guarda o nome, a arma, o nível dela no ferreiro, as moedas,
  os equipáveis, os amuletos, os poderes aprendidos, o poder de ataque escolhido e em que
  mundo o ninja está. A vida máxima vem dos amuletos (seção 4) e por isso não é guardada
  à parte (escolha do Enzo em 2026-12-06): guardar as duas e corrigir a vida pela faixa só
  esconderia qual das duas vale quando discordam. "Continuar", no menu, começa na sala segura com
  o que foi salvo.
- **Menu:** o rio Sanzu à noite, com um torii dentro da água, chamas espirituais
  flutuando, névoa e a câmera andando devagar; o fundo não repete o tribunal. O
  título é texto normal na fonte do jogo, em tamanho grande; o "ō" faz parte da fonte
  (seção 7).

## 4. Controles, câmera e combate

| Ação | Entrada |
|---|---|
| Mover (8 direções) | WASD |
| Mirar | posição do mouse |
| Atacar (combo da arma) | botão esquerdo |
| Poder: shuriken ou Raiton | botão direito |
| Dash | Espaço |
| Esquiva: Fūton, depois que o mestre ensina | Shift esquerdo |
| Interagir (baú, ferreiro, NPC, santuário) | E |
| Comer onigiri (cura) | Q |
| Pausa, com os controles na tela | Esc |

- **Mira pelo mouse**, no estilo Enter the Gungeon. Descartamos atacar na direção
  do movimento, como no Zelda, porque contra o chefe o jogador precisa fugir numa
  direção e atacar em outra.
- **Para onde o ninja olha** (4 direções, as do Ninja Adventure): andando, olha para
  onde anda; atacando, vira para a mira enquanto o golpe dura; parado, olha para a
  mira. Descartamos o corpo seguir sempre a mira: quando mira e movimento divergem,
  isso pede uma animação de andar de costas (doce.sh, "Twin-stick movement and
  directional animations", consultado em 2026-10-05), que o Ninja Adventure não tem.
- **Golpe e impacto:** cada golpe mostra o efeito de corte da arma (tabela abaixo) girado
  para a mira, alternando o lado a cada passo do combo, com o último golpe maior, e a arma
  aparece na mão do ninja enquanto o golpe dura. No acerto:
  o jogo para por um instante, o inimigo fica branco por um quadro, é empurrado na
  direção do golpe e a tela treme e assenta rápido; tudo com som. São as técnicas do
  Nuclear Throne descritas por Jan Willem Nijman em "The Art of Screenshake"
  (resumo em infovore.org, consultado em 2026-10-05).
- **Só ataque machuca.** Encostar num inimigo ou no chefe não tira vida; só os
  ataques avisados tiram. Dano por encostar vem de quando o inimigo nem tinha
  animação de ataque, e tira a graça da esquiva (TV Tropes, "Collision Damage",
  consultado em 2026-10-05).
- **Poderes** (aprovado em 2026-11-18): dois espaços, cada um com um poder por vez,
  e todos gastam Ki. O Ki enche com acertos de espada, o que premia lutar de perto em
  vez de só atirar.
  - **Ataque, no botão direito:** começa com o shuriken, que voa em linha reta até
    bater. Depois do Raijin, o mestre da sala segura ensina o Raiton: o raio cai no
    ponto do cursor, com o círculo no chão antes, e acerta quem estiver dentro; é o
    círculo e o raio do próprio Raijin. A troca entre o shuriken e o Raiton se faz com
    o mestre, na sala segura, e não no meio da luta.
  - **Esquiva, no Shift esquerdo:** começa vazio. Depois do Fujin, o mestre ensina o
    Fūton, a lufada: empurra para longe os inimigos em volta e apaga os projéteis perto,
    sem dano, para abrir espaço quando o ninja fica cercado; usa o mesmo empurrão dos
    inimigos acertados, e por isso o tanque, os chefes e o boneco não saem do lugar.
  - **O mestre ensina um poder por conversa**, o do guardião que caiu; quem volta
    depois dos dois aprende o vento antes do trovão. Ensinar não troca o botão direito:
    com o Raiton aprendido, o mestre pergunta, a cada conversa, qual poder vai nele
    ("Raiton" ou "Shuriken"). As falas dele não escrevem "Fūton", porque a fonte do
    jogo não tem o "ū"; o painel de controles chama o espaço de "Esquiva".
  - Cada chefe ensina o poder do próprio elemento, e os ícones são os do Ninja
    Adventure. Descartamos um poder só, trocado a cada novo: ataque e fuga disputariam o
    mesmo espaço. Descartamos três poderes com uma tecla de troca: trocar no meio da luta
    atrapalha. Descartamos também um teleporte curto como Fūton: pediria conferir parede e
    água no ponto de chegada.
- **Cura:** o ninja carrega onigiris, que voltam ao renascer e no santuário. Comer
  deixa o ninja parado por um instante, então curar no meio da luta é um risco
  calculado. Os números ficam na seção 5. Descartamos o inimigo deixar comida ao
  morrer: na arena do Oni não há outros inimigos, e depender de sorte não dá para
  planejar. Descartamos também curar gastando Ki: o Ki é do shuriken, e os dois
  disputariam o mesmo recurso.
- **Armas:** a espada inicial e mais quatro, achadas em baú (aprovadas em 2026-11-18; onde
  cada uma aparece está em "Como se ganha cada coisa", abaixo). Pegar uma arma deixa a
  atual no chão, para o jogador poder voltar atrás. Os números ficam na seção 5.
  Trocar de arma recria o combo com o tamanho da arma nova, e o golpe maior é sempre o
  último dele. Cada arma muda o jeito de lutar, e não só os números: tem efeito, som,
  área e ritmo próprios. Com o mesmo dano e o mesmo efeito de corte, as três pareciam
  uma arma só (conferência da Tarefa 25 em 2026-10-07).
- **Interagir (E):** abre o baú, troca a arma no chão e, depois, fala com o ferreiro,
  o NPC e o santuário. Vale o objeto mais perto dentro do alcance (seção 5), que mostra
  o ícone do E em cima; se ali o ícone ficar embaixo do HUD, que é desenhado por cima
  do mundo, ele vai para o lado direito do objeto (NI-08). Abrir o baú só põe a arma no chão, ao lado dele, onde o ícone do
  E da arma não cobre o baú; equipar é outro E, para o jogador ver a arma antes de
  trocar.
- **Moedas:** caem sempre, na quantidade da seção 5, e se pegam encostando, sem o E.
  Uma tecla por moeda no meio da luta atrapalharia. O HUD mostra o total embaixo dos
  onigiris. A moeda é a `Coin2` do Ninja Adventure, redonda e girando no chão, e parada
  no HUD: a `GoldCoin` é um quadrado de 7 px que não se lê como moeda (relatório da
  Tarefa 25).

| Arma | Papel | Golpe | Golpe final | Combo |
|---|---|---|---|---|
| Katana (inicial) | equilibrada | corte em arco (`SlashCurved`) | corte duplo em arco (`SlashDoubleCurved`) | 3 golpes |
| Lança | alcance e dano, mas lenta: o ninja para na estocada e dá um passo à frente; o giro afasta quem chegou perto | estocada reta (`Cut`); acerta numa faixa estreita, e não num arco | giro em volta toda (`CircularSlash`), que joga os inimigos para a distância da estocada | 3 golpes: estocada, estocada e giro |
| Sai | rapidez colada no inimigo: empurra pouco, para ele continuar ao alcance | corte curto duplo (`CutDouble`) | corte em X (`CutX`) | 4 golpes |
| Ōdachi | força parada: arco largo e dano alto, mas lenta; o ninja quase para no golpe e empurra muito | corte largo em arco (`SlashCurved`, maior) | corte duplo em arco (`SlashDoubleCurved`) | 2 golpes |
| Kusarigama | ataca de longe e fecha de perto | a corrente sai em linha reta até o alcance longo, como um traço desenhado pelo jogo | corte curto da foice em arco (`SlashCurved`) | 2 golpes: corrente e foice |

Os efeitos são da pasta `FX/Attack` do Ninja Adventure, e a arma na mão é o
`SpriteInHand` de cada uma (a ōdachi é a `BigSword` do conjunto; a kusarigama é arte
própria, com a lâmina para baixo na folha, como as do conjunto). Descartamos uma arma só
no Mundo 3, que ficaria no limite do pedido, e uma terceira arma nova, a kama, com papel
parecido com o do sai. Os números ficam na seção 5.

A lança ganhou o giro como 3º golpe (escolha do Miguel em 2026-10-07): com 2 estocadas
ela parecia não ter combo, e o 2º golpe nem saía (seção 5, linha do combo). As duas
estocadas primeiro mantêm o papel de arma de longe: o lutador cai com duas. O giro
resolve o ponto fraco dela, o inimigo que chega perto ou pelo lado. Descartamos
estocada, balanço e giro: o balanço no meio dá menos dano, o lutador passaria a pedir 3
golpes, e o combo de todas as armas teria de ser escrito golpe a golpe. Descartamos
também abrir com balanço: com alcance 2,2 num arco largo, a lança vira uma katana mais
longa.

Cada arma tem um papel, e é ele que as mantém equilibradas, e não golpes novos em
todas. A katana anda enquanto ataca e fica no meio-termo; a lança controla a
distância, com menos dano por segundo contra um alvo só; o sai tem o maior dano por
segundo, mas obriga a ficar colado. A katana e o sai não mudaram com o giro. Se uma
arma dominar jogando, o ajuste é nos números dela (seção 5) antes de golpe novo; o sai
é o candidato, e o número a mexer é a recarga.

- **Stats das armas:** quatro notas de 1 a 5 (Dano, Alcance, Velocidade e Área),
  calculadas dos números da arma pelas faixas da seção 5, e não gravadas à parte: uma
  nota escrita no asset ficaria errada no primeiro ajuste. Nota se lê de relance na
  fonte de 9 px; descartamos mostrar os números reais (alcance 2,2, recarga 0,5 s), que
  ninguém compara no meio da luta (escolha do Miguel em 2026-10-07). As notas são do golpe
  normal, o que não é o último do combo: o giro da lança fica fora delas, e na kusarigama
  conta a corrente, e não a foice (escolha do Enzo em 2026-12-06). Contando a foice, a arma
  que ataca de longe mostraria Alcance 2, e a nota desmentiria o papel dela.
  - **Pausa:** ao lado dos controles, o ninja (vida atual e máxima, os quatro atributos,
    onigiris e moedas) e a arma equipada (ícone, nome com o nível no ferreiro, "Katana +1",
    e as quatro notas em quadradinhos). O nível fica na arma, e não no ninja, porque é
    guardado por arma (SA-03).
  - **Arma no chão:** quando é o objeto do E, mostra em cima o nome e só as notas que
    mudam em relação à arma da mão, cada uma com o nível dela no ferreiro, verde para
    mais e vermelho para menos ("Dano +1 Vel -2"); sem diferença, "igual". A fonte tem
    o "+" e o "-" (conferido no `NormalFontCharset.txt` em 2026-10-07). Se em cima ela
    encostar no HUD, vai para o lado direito da arma, depois do ícone do E, e desce até
    sair de baixo dele (NI-08): empurrada só para a direita, com a arma no canto de cima
    à esquerda, ela ia parar a 10 tiles da arma.
- **Atributos** (aprovado em 2026-11-17): Vida, Ki, Força e Velocidade, cada um um
  número inteiro pequeno, que os itens equipados somam aos valores de partida (seção 5).
  A Força soma ao dano de cada golpe de arma, e não ao shuriken, que é poder de Ki. A
  Velocidade aumenta a velocidade de andar, e não o dash, porque a esquiva dos chefes foi
  ajustada em cima dele. Os quatro aparecem na pausa (acima); Vida e Ki continuam no HUD.
  Descartamos itens mexendo direto nos números, sem nome na tela: o jogador não veria o
  que ganhou. Descartamos também atributos de RPG, com nível e pontos para distribuir:
  pediriam experiência e uma tela de distribuição, fora do pedido e do prazo.
- **Equipáveis e amuletos** (aprovado em 2026-11-18): o ninja tem 2 espaços de
  equipável, e qualquer equipável cabe em qualquer um. Achar um terceiro com os dois
  cheios funciona como a troca de arma: com o E, o novo vai para o espaço e o antigo fica
  no chão. Sai o mais antigo, e o novo entra no lugar dele, para os quadrinhos do HUD não
  trocarem de posição; quem quiser tirar o outro pega o antigo de volta, com mais um E
  (escolha do Enzo em 2026-12-06). Descartamos o jogador escolher o espaço: pediria a tela
  de inventário que esta seção descarta logo abaixo. Cada amuleto achado soma 1 ao atributo dele para sempre, sem ocupar espaço.
  O equipável muda só o máximo da vida e do Ki: pôr não enche, e tirar corta o que passar
  do novo máximo, para que trocar a Contas de Oração no chão não encha o Ki. O amuleto
  soma ao máximo e enche o que somou. Os equipáveis são a escolha de montagem; os amuletos, o
  crescimento ao longo dos mundos. Os ícones são do Ninja Adventure. Descartamos um
  espaço de amuleto com troca: vida e Ki virariam troca em vez de crescimento, com mais
  um quadro na tela. Descartamos também um inventário genérico, que pediria uma tela
  própria.
- **Como se ganha cada coisa** (aprovado em 2026-11-18): tudo é fixo por mundo, sem
  sorteio, em três fontes. Os números ficam na seção 5.

  | Fonte | Mundo 1 | Mundo 2 | Mundo 3 |
  |---|---|---|---|
  | Baús da sala do baú | lança e sai | Bandana, Tabi Ninja e ōdachi | kusarigama e Máscara de Oni |
  | Chefe | amuleto de vida (Fujin) | amuleto de Ki (Raijin) | as seis moedas da travessia, que abrem o final (seção 1) |
  | Mercador na sala segura | — | Contas de Oração | a que faltar entre a Máscara de Oni e as Contas |

  Os equipáveis são quatro: Bandana, Tabi Ninja, Contas de Oração e Máscara de Oni. A
  máscara é a escolha arriscada, que soma Força e tira Velocidade; é ela que faz os dois
  espaços virarem decisão no Mundo 3. O mercador é um NPC da sala segura, e com ele as
  moedas competem entre o ferreiro e a compra. Os ícones são os do Ninja Adventure
  (capacete para a Bandana, bota para o Tabi, anel para as Contas e amuleto para os
  amuletos); a máscara, que o conjunto não tem, tem um ícone de arte própria no molde
  dos dele, com fundo roxo e 32×32: reduzida a 24×24, ela perdia os olhos e as
  sobrancelhas. Os espaços de equipamento têm 32, e os ícones de 24 do conjunto ficam no
  tamanho deles, centralizados, sem esticar. Descartamos o sorteio, como no Isaac: é
  difícil de equilibrar e de testar no prazo, e uma partida azarada chegaria ao Oni sem
  nada. Descartamos também pôr tudo na loja: acabaria com a descoberta nos baús e
  obrigaria a juntar moeda.

- **Câmera fixa por sala**: cada sala cabe inteira na tela, como no Isaac, sem
  rolagem; a câmera só se move na troca de sala, deslizando até a vizinha (seção 3). Resolução base de 320×180 com o componente Pixel Perfect Camera, o que
  dá 20×11 tiles de 16 px visíveis e escala inteira para 1280×720 (4×) e
  1920×1080 (6×).
- **HUD:** corações de vida, onigiris e cargas de Ki no canto superior esquerdo,
  moedas abaixo deles, a arma equipada num quadro depois do último coração ou da última
  carga de Ki, o que acabar mais à direita, porque o quadro desce até a linha das cargas
  (com o nível do ferreiro, +1 ou +2, no canto do quadro), os dois equipáveis em
  quadrinhos ao lado da arma, barra do chefe embaixo e uma barrinha leve sobre cada
  inimigo, que só aparece depois do primeiro dano para não poluir a tela. Os amuletos aparecem nos próprios
  corações e cargas de Ki. Corações, onigiris e moedas são do Ninja Adventure.
- **Barra do chefe:** moldura vermelha e dourada do Crimson Fantasy GUI, com o nome
  "Oni do Sanzu". Fica embaixo, centralizada, sobre a fileira de parede de baixo da
  arena, e ocupa no máximo metade da largura da tela: no topo e larga, ela cobria a
  área de luta. Entra deslizando de baixo quando a câmera termina de chegar à arena
  e o ninja ganha o controle. Depois de cada golpe, a parte perdida fica clara por
  um instante e desce devagar até o valor novo, para o jogador ver quanto tirou. Uma
  marca nos 50% avisa onde começa a segunda fase (seção 6).
- **Cursor:** o shuriken do Ninja Adventure, clareado e com contorno de 1 px para não
  sumir no chão escuro, com a mira no centro (escolha do Miguel em 2026-10-07). O jogo o
  desenha numa camada da UI, na mesma escala inteira da tela, em todas as telas, e
  esconde o cursor do sistema enquanto tem o foco; ao atacar, o shuriken dá um giro
  curto. Descartamos só trocar a imagem do cursor do sistema (`Cursor.SetCursor`): ele
  não passa pela câmera do jogo, e cada escala (4×, 6×) pediria um arquivo próprio.

## 5. Regras e números iniciais

Todos os números ficam em ScriptableObjects (seção 8) e **são valores iniciais,
para ajustar jogando**. O dono de cada número é o asset; este documento só dá o
ponto de partida.

| Regra | Valor inicial |
|---|---|
| Vida do ninja | 5 pontos de partida (atributo Vida); cada golpe recebido tira 1 |
| Invulnerabilidade depois de dano | 1,0 s, com o sprite piscando |
| Dash | 0,15 s de duração, invulnerável durante, recarga de 0,6 s |
| Combo | o tamanho é da arma (seção 4); volta ao início se passar 0,5 s depois que o próximo golpe já podia sair, e não 0,5 s depois do golpe anterior: contada assim, a janela era igual à recarga da lança, e o 2º golpe dela nunca saía (achado em 2026-10-07). O último golpe sai 1,5 vez maior e empurra 1,5 vez mais, menos na lança, cujo último golpe é o giro (abaixo) |
| Dano do ninja | o da arma (abaixo), mais o ferreiro, mais a Força |
| Força | 0 de partida; cada ponto soma 1 ao dano de cada golpe de arma |
| Velocidade | 0 de partida; cada ponto dá +5% na velocidade de andar, sem mudar o dash |
| Vida: lutador / atirador / tanque / explosivo / Fujin / Raijin / Oni | 3 / 2 / 6 / 1 / 30 / 35 / 40; nos Mundos 2 e 3, a vida dos inimigos comuns dobra e triplica (lutador 3/6/9, atirador 2/4/6, tanque 6/12/18, explosivo 1/2/3) e os avisos deles ficam 10% e 20% mais curtos, a régua da segunda fase dos chefes; cada golpe continua tirando 1 |
| Ki | 3 cargas de partida (atributo Ki); o shuriken gasta 1; cada 3 acertos de espada enchem 1 |
| Shuriken | 1 Ki; dano 1, 10 unidades/s |
| Raiton | 2 Ki; o raio cai no ponto do cursor 0,3 s depois do círculo; dano 3 em quem estiver no círculo, de raio 1 |
| Fūton | 1 Ki; empurra os inimigos num raio de 3 com 3 vezes o empurrão do golpe, e apaga os projéteis nesse raio; sem dano |
| Ōdachi | dano 3; alcance 1,8; arco de 180°; recarga 0,7 s; empurrão 1,8 vez o normal; anda enquanto ataca a 30% da velocidade; 2 golpes |
| Kusarigama | 1º golpe, a corrente: dano 1 numa faixa de 0,4 de largura até 3,2 de alcance, parado; 2º golpe, a foice: dano 2 num arco de 140° de alcance 1,2; recarga 0,6 s |
| Katana / lança / sai | dano 1 / 2 / 1; alcance 1,4 / 2,2 / 1,1; área: arco de 120° / faixa de 0,5 de largura / arco de 160°; recarga 0,25 / 0,5 / 0,18 s; empurrão no inimigo 1 / 1,6 / 0,5 vez o normal; passo à frente 0 / 0,35 / 0, dado em 0,1 s; anda enquanto ataca a 60% / 0% / 100% da velocidade |
| Giro da lança (3º golpe) | em volta toda, alcance 1,7, dano 1 em cada inimigo, empurrão 2 vezes o normal, sem passo à frente, parado; contra um alvo só, o combo inteiro dá 5 de dano a cada 1,5 s, e a katana dá 6 |
| Notas dos stats (1 a 5) | Dano: o dano da arma, com o ferreiro; Alcance: 1,0 vale 1 e 2,2 vale 5; Velocidade: 2 golpes/s vale 1 e 6 golpes/s vale 5 (golpes/s = 1 ÷ recarga); Área: a faixa vale 1, e o arco vai de 30° (1) a 180° (5). Entre as pontas, linear e arredondado para o inteiro mais perto, com o ,5 subindo; fora delas, 1 ou 5. Com os números acima: katana 1/2/3/3, lança 2/5/1/1, sai 1/1/5/4. As notas são do golpe normal; o giro da lança não entra nelas |
| Moedas por inimigo: lutador / atirador / tanque / explosivo | 1 / 2 / 3 / 1 |
| Ferreiro | +1 de dano na arma atual por 10 moedas, até 2 níveis |
| Alcance do E | 1 unidade do ninja até o objeto |
| Morrer | zera as moedas e volta à katana (seção 3) |
| Amuleto de vida / amuleto de Ki | +1 de Vida / +1 de Ki, para sempre |
| Bandana / Tabi Ninja / Contas de Oração / Máscara de Oni | Força +1 / Velocidade +2 / Ki +1 / Força +2 e Velocidade -1 |
| Mercador | Contas de Oração por 15 moedas depois do Fujin; no Mundo 3, a que faltar por 20 moedas |
| Onigiri | 2 por vida; cada um cura 2; comer leva 0,6 s, parado; levar dano ou dar dash interrompe sem gastar o onigiri |
| Pausa no acerto | 0,02 s (a fonte da seção 4 fala em 10 a 20 ms) |
| Tremida de tela no acerto | 0,1 s, assentando até parar |
| Empurrão no inimigo acertado | 0,1 s |
| Caminho dos inimigos (seção 6) | recalculado a cada 0,25 s; "à vista" é um círculo da largura dos pés do inimigo, lançado até o ninja, que não bate em nada da sala |
| Segunda fase do Oni | com vida ≤ 50%, uma vez; transição de 1,2 s sem levar golpe; a explosão empurra o ninja 3 unidades, sem dano; 25% mais rápido; avisos 20% mais curtos; na pancada dupla, o segundo anel sai 0,8 s depois do primeiro, mais que a recarga do dash |

## 6. Inimigos e chefe

Cada inimigo tem um papel diferente, e as salas misturam os papéis: é a combinação
que cria o desafio, e não inimigos iguais em maior número (Wayline, "Designing
Engaging Enemy Archetypes", consultado em 2026-10-05).

Os inimigos são yokai, um por papel e com uma variação por mundo (aprovado em
2026-11-17), em arte própria de 32 px, o tamanho do ninja (aprovado em 2026-11-19): em
16 px eles ficavam simples demais perto dos cenários (seção 7). Gerar as quatro direções
e a caminhada de um personagem custou 5 gerações (medido em 2026-11-19). O tengu tem a
cara da máscara tradicional, vermelha e de nariz comprido, com cabelo branco, roupa
branca de yamabushi e cajado; no Mundo 2, a variação é o mesmo tengu de máscara escura.

No Mundo 3, o esqueleto tem três variações de roupa: o samurai de kabuto vermelho, o
ashigaru de jingasa e o ronin de quimono rasgado, com o mesmo comportamento e os mesmos
números; a sala diz qual aparece (seção 3). O esqueleto-demônio veste armadura de samurai
e luta com os punhos: a ōdachi é do ninja e o kanabō, do Oni (aprovado em 2026-11-21).

| Papel | Mundo 1 | Mundo 2 | Mundo 3 |
|---|---|---|---|
| Lutador | tengu | tengu de máscara escura | esqueleto, em três variações |
| Atirador | lanterna vermelha (chōchin-obake) | lanterna verde | caveira azul |
| Tanque | kappa verde | kappa vermelho | esqueleto-demônio de armadura |
| Explosivo | — (estreia no Mundo 2) | chama laranja | alma branca (hitodama) |

Atiradores, tanques e explosivos têm só a animação de andar: o aviso do
golpe deles é o piscar e a marca no chão, que já são o aviso que vale no jogo, e a morte
é a fumaça (seção 7).

**Lutador** (corpo a corpo, o que pressiona):
`Idle → Chase → Windup (0,4 s, pisca) → Attack → Recover (0,6 s) → Chase`. O aviso
é o arco do golpe no chão, como o do corte do Oni (abaixo): o contorno, e por dentro um
preenchimento que enche até o golpe sair. O golpe levanta fumaça no arco.

**Atirador** (à distância, o que obriga a se mexer): mantém
distância média, brilha por 0,5 s e lança uma bola de fogo em linha reta; se o
ninja chega perto, recua antes de atirar de novo.

**Tanque** (o que bloqueia o caminho; no folclore, o kappa é o lutador forte): lento, 6 de
vida, não é empurrado pelos golpes; pisca por 0,8 s com o contorno de um arco largo no
chão à frente e acerta o arco. A janela para atacar é depois do golpe.

**Explosivo** (o que pede o dash): vem flutuando até o ninja, para, pisca por 0,6 s com um
círculo no chão e explode; tem 1 de vida. O círculo é o mesmo dos raios do Raijin, e a
explosão é a do Ninja Adventure (`FX/Elemental/Explosion`).

**Navegação** (todos os inimigos comuns usam a mesma): com o ninja à vista,
o inimigo vai reto até ele; com parede, água ou adereço no meio, segue o caminho mais
curto pela grade da sala, lida do mesmo texto que montou a sala (seção 8), e contorna o
obstáculo. Indo sempre reto, os inimigos travavam nos pilares da Sala 1 e no lago da Sala
2 (conferência da Tarefa 25 em 2026-10-07). Descartamos uma patrulha quando o ninja some
da vista: a sala cabe na tela, o ninja nunca está longe, e patrulhar tiraria a pressão
da sala. Descartamos também ir só até o último ponto onde o viu: chegando lá sem vê-lo,
o inimigo pararia de novo. O Oni não usa a grade: a arena é aberta.

**Oni** (arte própria, seção 7: um oni azul de chifres com o kanabō, a clava de ferro com
tachas; desenhado de frente, com a versão da esquerda espelhada; animações de parado,
andar, varrida, clava erguida, dano e morte). A varrida é o corte, a clava erguida é o
aviso da pancada e da investida, e a morte abre o final (seção 1). A área que recebe golpes é
o corpo dele, e não o quadro inteiro da animação. Cada golpe recomeça a animação do
primeiro quadro, mesmo quando repete o golpe anterior.

Todo aviso mostra no chão exatamente a área que machuca, na mesma cor laranja em todos
os avisos, que se destaca do tom índigo do Mundo 1 e do violeta do Mundo 3 (prancha da
Arena do Sanzu, 2026-11-22) e não recebe a luz 2D (o valor exato fica no `GroundMark`).
No chão do Mundo 2, mais claro, ele se destaca também pelo brilho: com a luz do mundo, o
contorno fica com 138 e o chão com 106, numa escala de 0 a 255 (medido no jogo em
2026-12-05). Aviso maior ou mais apagado que o golpe obriga a
decorar o padrão em vez de reagir (nex-3, "Hades II Has a Legibility Problem",
consultado em 2026-10-05). A área é um contorno fino e opaco, sem mancha parada por
dentro: a mancha translúcida ficava bege no chão escuro e parecia um rastro (conferência
do Lote 11, 2026-10-07). Por dentro do contorno vai o que mostra o tempo: no arco, um
preenchimento que cresce do corpo até a borda e enche quando o golpe sai; na investida,
setas que correm no sentido da corrida. Descartamos só trocar a cor da mancha para
vermelho: ela continuaria parada no chão.

| Ataque | Aviso | Como se esquiva | Janela para atacar |
|---|---|---|---|
| Corte | primeiro quadro do ataque segurado por 0,5 s, com clarão, fumaça nos pés e o contorno do arco no chão, que enche do corpo até a borda; quando enche, sai o golpe: um corte grande do tamanho do arco, que levanta poeira | sair do arco na frente dele | logo depois do golpe |
| Investida | animação de carga e o contorno da faixa da largura dele por 0,8 s, com setas largas e opacas, da largura da faixa, correndo no sentido da corrida; depois corre a 2,5× a velocidade de andar; é o único momento em que encostar machuca | sair da faixa | se ele bate na parede, fica atordoado por 1,5 s |
| Pancada no chão | ergue a arma por 0,6 s; ao bater, uma explosão de chamas em volta dele e um anel só de fogo, sem marca no chão, que se expande: as chamas, encostadas umas nas outras e sem buraco, são a faixa que machuca | atravessar o anel com o dash | enquanto o anel se afasta |
| Leque de fogo (só na segunda fase) | brilha por 0,6 s e marca com contorno as 5 linhas | ficar entre as linhas ou atravessar com o dash | depois do disparo |

As setas da investida são da mesma cor dos avisos, opacas, e não vermelhas: uma cor por
aviso obrigaria a decorar o que cada cor quer dizer (escolha do Miguel em 2026-10-07).
O anel da pancada não tem marca no chão porque ele é o próprio golpe, e o aviso dele é
o Oni erguer a arma. O fogo e a fumaça são dos efeitos do Ninja Adventure
(`FX/Elemental/Explosion`, `FX/Elemental/Flam`, `FX/Smoke`).

**Segunda fase** (vida ≤ 50%, dispara uma única vez; números na seção 5): a virada é
um momento, e não só uma troca de cor. O Oni para, ruge, a tela treme e uma explosão de
chamas em volta dele empurra o ninja para longe, sem dano; durante a transição ele não
leva golpe. Depois fica com o tom vermelho e uma luz vermelha em volta dele, que pulsa
devagar e avermelha o chão perto dele até morrer, mais rápido e com avisos mais curtos,
e ganha três ataques. A luz substituiu as chamas nos pés, que pareciam fogo solto
embaixo dele (conferência do Lote 11, 2026-10-07, escolha do Miguel); ela usa a luz 2D
que o jogo já tem nas chamas e lanternas (seção 7). Os ataques novos:

- **Combo de cortes:** corte, corte e investida em sequência, cada um com o próprio
  aviso; o segundo corte mira de novo.
- **Pancada dupla:** dois anéis de fogo, o segundo pouco depois do primeiro, que pedem
  dois dashes ou um dash na hora certa.
- **Leque de fogo** (tabela acima), que usa o projétil do shuriken (seção 8).

Cada golpe continua tirando 1 de vida: a segunda fase fica mais difícil pela pressão, e
não por dano maior, que encurtaria a luta e puniria sem ensinar (escolha do Miguel em
2026-10-07).

**Fujin** (arte própria, seção 7: pele verde, cabelo vermelho, chifres, o saco de vento
arqueado sobre a cabeça e uma nuvem no lugar dos pés; animações de parado, flutuar,
rajada, chamar redemoinho, lançar lâmina, dano e morte; ataques e aparência aprovados em
2026-11-17). É o primeiro chefe, e
o papel dele é ensinar o que o Oni cobra no fim: sair da área marcada e usar o dash. O
vento empurra o ninja para dentro do perigo. São três golpes, sem segunda fase, todos
com avisos que o jogo já tem:

| Ataque | Aviso | Como se esquiva | Janela para atacar |
|---|---|---|---|
| Rajada | abre o saco de vento; uma faixa larga no chão por 0,8 s, com as setas da investida do Oni no sentido do vento; depois o vento empurra o ninja pela faixa por cerca de 1,5 s, sem dano, somado ao andar e ao dash dele e mais devagar que o andar: o empurrão da explosão do Oni toma o lugar do movimento, e por 1,5 s deixaria o ninja sem as duas esquivas (CH-02) | sair da faixa pelo lado ou atravessá-la com o dash | parado 1,5 s, recuperando o fôlego |
| Redemoinhos | um círculo no chão onde cada um vai surgir; surgem 2 ou 3, pequenos, que andam devagar pela arena e ricocheteiam nas paredes e nos pilares; encostar tira 1 | manter distância; a rajada empurra o ninja na direção deles, e é essa combinação que faz o desafio | enquanto eles andam longe do ninja |
| Lâminas de vento | o leque de 3 linhas, com o mesmo projétil e o mesmo aviso do leque de fogo do Oni | ficar entre as linhas ou atravessar com o dash | depois do disparo |

A lâmina de vento é arte própria, branca e azul-clara (`wind_blade`), e sai de um corte
de 4 quadros (`wind_blade_slash_sheet`); o redemoinho também é arte própria: um funil
branco que gira em laço de 6 quadros. Os dois ficam fora do laranja, que é a cor dos avisos (prancha dos objetos,
2026-11-25). A rajada volta para o parado pelos quadros 02, 01 e 00 dela, de trás para a
frente, e o saco sobe de novo sobre a cabeça: indo direto para o parado, ele pulava de
uma vez.

Descartamos puxar e empurrar (o saco sugando o ninja e soltando um anel de vento de
perto): uma sucção mais forte que o andar do ninja vira frustração e pede muito ajuste;
fica como candidata a segunda fase, se sobrar tempo. Descartamos também voar alto e
ficar intocável por um tempo: tempo sem poder atacar vira espera, e o jogo é de reação.

**Raijin** (arte própria, seção 7: pele vermelha, cabelo branco, chifres dourados, uma
baqueta em cada mão, o anel de tambores com tomoe atrás e uma nuvem de tempestade embaixo;
o tomoe é desenhado à parte, como a arma dos chefes; animações de parado, flutuar, tocar
tambores, batida forte, apontar a baqueta, rugido da troca de fase, dano e morte; ataques
e aparência aprovados em 2026-11-17). É o chefe do Mundo 2 e pune mais que o Fujin pela pressão, com menos tempo
para reagir, e não por dano maior: cada golpe continua tirando 1. São três golpes, todos
com avisos que o jogo já tem:

| Ataque | Aviso | Como se esquiva | Janela para atacar |
|---|---|---|---|
| Raios marcados | toca os tambores; 3 círculos no chão, um em cima do ninja e dois em volta, que se enchem em 0,8 s; quando enchem, cai o raio | sair do círculo | logo depois do raio |
| Anel de trovão | uma batida forte; 3 anéis elétricos saem dele, 0,8 s um depois do outro, como o anel da pancada do Oni | atravessar cada anel com o dash; os 0,8 s são mais que a recarga do dash, como na pancada dupla | enquanto os anéis se afastam |
| Linha de raios | aponta a baqueta; uma fila de 6 círculos corre pelo chão até onde o ninja estava, um a cada 0,15 s | sair da linha pelo lado | parado 1,5 s depois da linha |

O raio é arte própria: alto, branco no meio e azul-claro na borda, com o clarão no ponto
do impacto, que é o centro do círculo. O anel de trovão também é arte própria, a
`thunder_ring_sheet`: chamas azuis e brancas em 8 quadros, espalhadas pelo anel como as
do Oni. Descartamos o raio
do Ninja Adventure (`FX/Elemental/Thunder`): tem 28 px de altura e é amarelo-laranja,
perto da cor dos avisos, e se misturaria ao círculo.

**Segunda fase do Raijin** (vida ≤ 50%, uma vez): ele para e ruge por 1,2 s, sem levar
golpe, como na transição do Oni, e depois os avisos ficam 20% mais curtos e os raios
marcados ganham um círculo. Não ganha golpe novo: a segunda fase com golpes novos é a do
Oni, e a dificuldade sobe nessa ordem (Fujin sem segunda fase, Raijin com uma só de
números, Oni com golpes novos).

Descartamos o teleporte (virar raio e reaparecer em outro ponto): pediria um aviso novo
para ser justo, e um chefe que some atrapalha a leitura que o Fujin ensina. Descartamos
também o chão elétrico (poças que conduzem o raio): pede uma arena desenhada em volta da
mecânica e código novo para a água conduzir.

## 7. Arte: Ninja Adventure com tom do além

A base da UI e dos efeitos é o **Ninja Adventure** (Pixel-boy e AAA), em 16 px; os
personagens e os cenários são arte própria (abaixo). Misturar conjuntos de arte
de densidades diferentes deixa o jogo com cara de colagem (pixnote, "Pixel Art
Resolution Guide", consultado em 2026-10-05), então tudo segue a mesma densidade, um
pixel do desenho para um pixel do jogo, e de outros conjuntos só entram complementos
para o que o Ninja Adventure não tem:

- **Crimson Fantasy GUI** (Androx): a moldura da barra do chefe e o enfeite do nome
  do mundo (seções 3 e 4).
- **Controller & Keyboard Icons** (Vryell): teclas e mouse com o desenho solto e o
  apertado, que permitem animar o "aperte" nos controles. As teclas do Ninja
  Adventure têm um desenho só.
- **Japan Props 02**: adereços japoneses (torii grande, bandeiras nobori, suporte de
  katana, armadura, komainu, caixa de oferenda, poste com sino e banco).

A ondulação roxa animada do Ninja Adventure fica no fundo do menu (seção 3); a água das
salas é arte própria (abaixo, "Água das salas").

**Chefes: arte própria** (caminho aprovado em 2026-11-17). Os chefes do Ninja Adventure
ficam parados, só andam de frente e não têm morte, e nenhum é o Fujin, o Raijin ou um
oni. A arte deles é própria e segue o estilo do conjunto:

1. a densidade e o acabamento do Samurai do Ninja Adventure, que é a referência;
2. só as 53 cores da paleta do conjunto, com o contorno escuro dele;
3. a arma de cada chefe é desenhada à parte e colada por cima, igual em todos os
   quadros, para a forma dela não mudar no meio do golpe (o kanabō do Oni, aprovado em
   2026-11-17);
4. cada personagem é conferido no fundo de onde vai aparecer, com o visual daquela
   área, antes de entrar no projeto; enquanto a área não tem visual, num fundo escuro e
   num claro, sem filtro.

Descartamos montar o chefe com pedaços de sprites prontos, que ficou longe do
personagem, e a cor chapada, sem sombra nem textura, que ficou plana ao lado do resto
do conjunto.

**Sala segura: arte própria**, pelo mesmo caminho (aprovado em 2026-11-18): o ferreiro,
o mercador, o mestre e o boneco de palha (seção 3). Os NPCs têm 32 px e o boneco,
24 px, na mesma densidade do conjunto: um pixel do desenho é um pixel do jogo. Em 24 px,
o olho único do ferreiro e a caderneta do tanuki quase somem (medido em 2026-11-18). O
sapo do mestre fica no chão, ao lado dele, com 24 px. Os NPCs têm a animação de parado,
e o boneco, a de levar golpe.

**O pátio do santuário** (montagem aprovada em 2026-11-21, numa sala de teste):
cascalho varrido com um caminho de pedra em T, do torii da chegada ao torii da saída,
com o ramo que sobe até o altar de Jizō, no centro do fundo, entre duas lanternas de
pedra. Cada NPC fica numa estação que diz o que ele faz: o ferreiro na frente da oficina
coberta, com a forja; o tanuki ao lado da barraca; o mestre no degrau de musgo, entre o
lago das carpas e o bordo vermelho; o boneco no ringue de areia. O meio fica vazio, para
andar. Luz quente de entardecer, com brilho no altar, na forja e nas lanternas, e
vaga-lumes: é o contraste com os mundos escuros que diz que ali é seguro.

**Final: arte própria**, pelo mesmo caminho (aprovado em 2026-11-19): o ícone das seis
moedas e a família em silhueta (seção 1). A família são dois adultos e uma criança entre
eles, de mão dada com a mãe, na altura dos personagens (31 px) e numa cor escura só; a
névoa da outra margem a apaga (aprovada em 2026-11-22). As seis moedas ficam em duas
fileiras de três, como no rokumonsen, o brasão das seis moedas da travessia (MLIT, texto
sobre o mausoléu de Sanada Nobuyuki, consultado em 2026-11-25), douradas e com contorno
escuro, para aparecer no chão do Mundo 3 com o tom violeta.

**Cenários: arte própria** (aprovado em 2026-11-19), em todos os mundos, com o Mundo 1
refeito. Os tiles do conjunto deixavam cada sala com cara de caixa: um chão repetido, a
borda de um tile só e nenhum relevo. Cada mundo ganha:

1. **terreno gerado**: um tileset de penhasco, com o chão, o planalto e a parede de rocha,
   que ocupa duas linhas, como um penhasco visto de cima; a sala ganha planaltos de
   alturas diferentes e rochas altas no meio, e o chão ganha manchas e poças para não
   repetir;
2. **adereços gerados com detalhe**, na mesma densidade: árvores, lanternas, santuários,
   rochas e capim;
3. **vida**: partículas (chuva, névoa, folhas, brasas), luz 2D nas fontes de luz e o
   ajuste de cor do mundo no pós-processamento.

O Mundo 2, "A Montanha", é uma trilha de pedra na tempestade, com pinheiros tortos,
torii de pedra, lanternas de chama clara, como as do Mundo 1, hokora, a rocha sagrada
com shimenawa e o taiko do Raijin. O Mundo 3, "A Margem do Sanzu", é o Sai no Kawara, o
leito de pedras onde as almas de crianças empilham pedrinhas e os demônios as derrubam
(japan-guide, "Osorezan", consultada em 2026-11-19): chão de pedras lisas, planalto e
penhasco de rocha vulcânica escura e o rio violeta-escuro do Sanzu. Os adereços vêm de
Osorezan: o Jizō de gorro e babador vermelhos com pilhas de pedrinhas aos pés, os
cata-ventos vermelhos espetados entre as pedras e a fumarola de enxofre amarelo (MLIT,
"Audio Guide: Sai no Kawara"; Yomiuri Shimbun e SoraNews24 sobre Osorezan; consultados
em 2026-11-22). As higanbanas ficam ao longo da margem de lá: são a "flor do higan", a
outra margem do Sanzu (Wikipedia, "Lycoris radiata", consultada em 2026-11-22).
Completam o kit a árvore seca, a lanterna de pedra de chama azul, a rocha vulcânica, a
ponte de tábuas e as pedras de travessia. A vida vem da névoa baixa, das chamas
espirituais subindo, do vapor da fumarola, dos cata-ventos girando e do tom violeta. O
chão é cinza médio, para a alma branca e o esqueleto-demônio escuro aparecerem nele: num
chão claro, a alma sumia. As rochas não têm amarelo nas rachaduras: com ele, pareciam
lava, um perigo que não existe. O Mundo 1, "O Portão", é o templo à noite: o portão de
templo marca a fronteira entre o espaço sagrado e o mundo comum, e não tem portas (MLIT,
placa do Sanmon do templo Kenchōji, consultada em 2026-11-22). Por isso ele é a entrada
do além, o primeiro mundo depois do tribunal. O chão é um calçamento de pedra com musgo
nas juntas, o penhasco é um muro de blocos de pedra e, por cima, fica terra escura com
capim. O portão de madeira vermelha emoldura a saída da Sala 1, e os pilares vermelhos
são a cobertura da Sala 1 e da Arena do Fujin. O salgueiro fica na beira do lago da Sala
2: é a árvore das pinturas de fantasma (R. G. Smith, *Ancient Tales and Folk-lore of
Japan*, 1918, consultado em 2026-11-22). O cemitério da Sala 3 tem túmulos de pedra com
as tabuletas de madeira (sotoba) atrás (Wikipedia, "Japanese funeral", consultada em
2026-11-22). As lanternas de pedra têm chama clara, e não laranja, porque o laranja é a
cor dos avisos (seção 6). O mundo mantém o tom índigo (item 4, abaixo). Cada mundo é
conferido numa sala de teste antes de entrar no projeto (a do Mundo 2 em 2026-11-19, e
as dos Mundos 3 e 1, na Sala 2 de cada um, em 2026-11-22). Cada sala é composta em volta
de um eixo e de um ponto de foco, com espaço vazio onde se joga, e cada adereço tem
lugar e função na cena: espalhados sem ordem, eles pareceram jogados na sala (primeira
sala segura de teste, 2026-11-21). Descartamos montar as salas com os tiles do conjunto,
que davam o visual de caixa, e o gerador de objetos de mapa, que devolveu peças
minúsculas e sem forma (2026-11-19).

**Água das salas** (escolhida na sala de teste do Mundo 3, acima): arte própria, um
tileset plano por mundo, com a água e uma margem desenhada a partir do chão daquele
mundo, para as duas casarem. A peça sai dos quatro cantos, como a do terreno, e o
tileset tem as 16 combinações, inclusive o canto côncavo, então lago e rio podem ter
qualquer forma. O Mundo 3 tem o rio violeta-escuro do Sanzu, que serve também à Arena do
Sanzu e à margem do final. O Mundo 1 tem o lago escuro da Sala 2, com a margem do
calçamento dele e pelo menos 2 tiles de chão em volta, por onde os inimigos circulam. As
nuvens da Arena do Fujin (seção 3) seguem a mesma regra: um tileset de 16 peças, com o
palco de tábuas como margem, e bloqueiam como a água. Descartamos a água roxa do Ninja
Adventure (`TilesetWater`): as bordas dela foram desenhadas para encontrar a grama do
conjunto, e ao lado do terreno gerado voltaria o visual de caixa.


1. **Personagens em 4 direções** (baixo, cima, esquerda, direita): parado, andar,
   ataque (pose única, completada pelo efeito de corte), pulo (vira a
   pose do dash, com rastro) e morte (quadro único, seguido de fumaça do Ninja Adventure).
2. **Ninja e inimigos:** arte própria em 32 px (aprovado em 2026-11-19). O ninja tem
   capuz cinza, máscara, olhos vermelhos e cachecol vermelho. O retrato de 38×38 da
   caixa de diálogo é o do mesmo ninja, feito pelo mesmo caminho e com o mesmo fundo do
   retrato do Enma (item 3). A área do corpo que leva golpe e os alcances crescem com o
   tamanho, ajustados jogando (seção 5); a colisão nos pés não muda. Os chefes, de 64 a
   96 px, foram conferidos na arena ao lado do ninja novo, nas pranchas das três arenas
   (2026-11-22 e 2026-11-25).
3. **Enma:** arte própria, pelo mesmo caminho dos chefes: sentado à mesa de juiz no
   fundo do tribunal, com o rosto vermelho, a barba preta, a coroa de juiz com o
   caractere 王 (rei) e o shaku na mão; animações de parado (respira e pisca) e falando
   (gesto com o shaku). O retrato de 38×38 da caixa de diálogo e do Game Over usa o
   mesmo rosto, com o fundo escuro dos retratos do conjunto (aprovado em 2026-11-17).
   Descartamos uma estátua de Enma e trocar só o retrato: o juiz ficaria parado no lugar
   aonde o jogador volta a cada morte.
4. **Tom do além, no Mundo 1:** pós-processamento do URP 2D (ajuste de cor puxando para o índigo,
   e vinheta), que o renderizador 2D suporta (manual do Unity 6, "2D Renderer asset",
   consultado em 2026-10-05), e luz 2D: ambiente fraco, luzes nas chamas e lanternas
   e uma luz suave que segue o ninja para ele não sumir no escuro. Os arquivos de
   arte não são recoloridos: descartamos isso porque cada ajuste de tom exigiria
   reprocessar todos, e o volume de pós-processamento se ajusta com o jogo rodando.
   Nem toda área é escura: este é o visual do Mundo 1; o dos Mundos 2 e 3 está em
   "Cenários", acima, e o da sala segura, um entardecer quente, em "O pátio do
   santuário". O volume é um só, nos três mundos e no santuário: a cor dos avisos é
   calibrada contra ele, e um volume por mundo mudaria o laranja de um mundo para o
   outro (seção 6). O tom dos Mundos 2 e 3 vem de uma luz 2D do tamanho da sala, uma por
   mundo, que clareia só os sprites com luz; os números ficam nos prefabs dela.
5. **Ponto de apoio e colisão nos pés**: um collider pequeno nos pés para bater em
   paredes e outro no corpo para receber dano.
6. **Ordenação pelo eixo Y**: quem está mais embaixo na tela é desenhado na frente
   (eixo de ordenação `(0, 1, 0)` no renderer 2D).
7. **Importação**: PPU 16 (1 tile = 1 unidade), filtro Point, sem compressão.
8. **UI do Ninja Adventure:** caixa de diálogo, retratos, corações e botões. A fonte
   NinjaAdventure tem os acentos do português, menos o "Í" (conferido glifo por
   glifo em 2026-10-05). O "Í", o "ō" e o "Ō" não existem no original: o
   `tools/widen_font_space.py` os cria a partir do "I", do "o" e do "O" (o "Í" com o
   acento do "í", os outros com um traço de 1 px acima), e por isso "Enma no Chō" e
   "Enma Daiō" são texto normal e um nome com "Í" passa no campo do nome. O mesmo
   script grava `NormalFontCharset.txt`, as letras que a fonte desenha, e é por ela
   que o campo do nome filtra: a fonte é dinâmica e o Unity completa a letra ausente
   com uma fonte do sistema, então `Font.HasCharacter` diz sim para qualquer letra
   (medido em 2026-10-06). A fonte é desenhada numa grade de 9 px e o espaço dela
   tem só 1 px (medido nas métricas do arquivo em 2026-10-06): o texto usa o tamanho
   em múltiplos de 9 e um espaço entre palavras maior que o da fonte, senão as
   palavras grudam e letras como o "i" perdem pixels. O próprio "i" (e o "í") vem
   com um buraco no meio da base e parece ":"; ele é redesenhado como uma haste
   reta, sem base (comparação de três variantes em 2026-10-06).
9. **Música:** do próprio Ninja Adventure, uma faixa para o menu e o tribunal, uma para as
   salas, uma para o Oni e uma para a sala segura.

## 8. Arquitetura técnica

- **Lógica pura separada do Unity**: `Health`, `Cooldown`, `ComboCounter`,
  `RoomState`, `BossPhaseTracker`, `Facing` (para onde o ninja olha, seção 4),
  `Typewriter` (texto letra a letra, seção 3), `RoomLayout` (o formato de uma sala,
  lido do texto), `WorldLayout` (onde cada sala do mundo fica, para as portas se
  encostarem), `Provisions` (os onigiris, seção 4), `KiMeter` (cargas de Ki), `Wallet` (moedas), `Attributes` (os atributos do ninja e o que os itens somam, seção 4), `PlayerName` (regras do nome, seção 1), `WeaponRating` (as notas
  das armas, seção 4), `GridPath` (o caminho dos inimigos pela grade, seção 6) e
  `SaveData` (o que o santuário guarda) são classes C# comuns, sem `MonoBehaviour`.
  É isso que permite testá-las com testes automáticos. Os componentes do Unity só
  embrulham essas classes.
- **Máquina de estados**: cada cérebro (`MonkBrain`, `ShooterBrain`, `TankBrain`,
  `OniBrain`) usa um `enum` de estados com `switch`. Um framework genérico de estados
  foi descartado: com quatro inimigos, ele custaria mais do que devolve.
- **ScriptableObjects**: `PlayerStats`, `EnemyStats`, `OniStats` e `WeaponStats`
  (uma por arma) guardam os números da seção 5.
- **Projétil único**: o mesmo `Projectile`, com `UnityEngine.Pool.ObjectPool<T>`, serve
  à bola de fogo do atirador, ao leque do Oni e ao shuriken do ninja; a camada que
  ele acerta é configurada por quem atira. Não escrevemos um pool próprio.
- **Salvar**: `SaveData` vira JSON num arquivo em `Application.persistentDataPath`.
  Descartamos o `PlayerPrefs`, que serve para preferências soltas, e não para um
  conjunto de dados que muda junto.
- **Entrada**: Input System, com um asset de ações (Move, Aim, Attack, Power, Evade,
  Dash, Interact, Heal; Evade é o poder de esquiva) e um mapa separado para a pausa, que não desliga junto com o ninja.
- **Cenas roteirizadas**: um executor roda uma lista de passos em ordem (escurecer,
  esperar, fala, mover personagem, animação, tremor, letra grande, pedir nome), com
  os textos num asset editável fora do código. Descartamos o Timeline do Unity: traz
  um módulo novo e é difícil de editar pelo MCP, para poucos tipos de passo.
- **Mundos em asset**: um ScriptableObject por mundo guarda o nome e as salas em
  ordem; o `GameFlow` percorre o asset, e não uma lista fixa na cena.
- **Salas em texto**: o formato de cada sala fica num arquivo de texto, um caractere
  por tile (parede, chão, água, portas de entrada e de saída, adereços). Um script de
  editor monta o Tilemap e põe os adereços a partir dele, e coloca as salas do mundo
  lado a lado com as portas alinhadas. O `RoomLayout` lê e confere cada sala, e o
  `WorldLayout` confere que as salas vizinhas se encaixam, os dois com testes.
  Com o terreno gerado (seção 7), o arquivo ganha, depois de uma linha em branco, a
  grade dos cantos: 12 linhas de 21 caracteres, um por canto de tile, com `.` chão, `^`
  planalto, `~` água e `:` chão com o caminho de pedra do santuário. Com ela, `#` e `~` não valem na grade dos tiles, porque parede e
  água vêm dos cantos; a sala sem ela monta como as da demo. O canto de chão logo abaixo
  de um de planalto vira parede, e por isso a parede do penhasco ocupa as duas linhas de
  tiles abaixo da borda. Cada tile recebe a peça do `meta.json` do tileset do mundo cujo
  padrão casa com os 4x4 cantos em volta dele, com a borda da sala repetida para fora
  dela; se mais de uma casa, fica a que casa mais valores, e sem nenhuma a sala é
  recusada com a linha e a coluna do tile. É assim que dois penhascos vizinhos com uma
  linha só de diferença entre as bordas são recusados: o tileset não tem a peça do canto
  (medido na sala de teste do Mundo 2 em 2026-11-19). A água vem de outro tileset,
  escolhida do mesmo jeito (no `meta.json` dela, o `lower` é a água), e nenhuma peça
  junta água e penhasco: o tile que toca a água precisa dos quatro cantos de chão, e o
  `RoomLayout` recusa a sala que os encosta (medido na sala de teste do Mundo 3, seção
  7). Um tile bloqueia, no colisor e no caminho dos inimigos, se algum canto dele não é
  chão. A escolha pelos quatro cantos não sabe que é água: serve também à trilha do Mundo
  2, ao caminho do santuário e às nuvens da Arena do Fujin. Conferido em 2026-12-02 com a
  Sala 2 do Mundo 1 montada pela grade dos cantos: bordas, parede e lago iguais aos da
  sala aprovada, canto a canto. O caminho (`:`) é chão e não bloqueia; ele vem de um
  tileset de 16 peças, como a água, com o cascalho no `lower`, e só o tile que toca um `:`
  e tem os quatro cantos de chão sai dele: o que toca o penhasco fica com a peça do
  penhasco, porque nenhuma peça junta os dois. Descartamos marcar o planalto só na grade dos tiles, com
  um caractere: a borda de um tileset de cantos cai no meio do tile, e toda borda ficava
  meio tile deslocada em relação às salas aprovadas.
  De 1 a 3 `E` ou `S` seguidos na mesma borda são uma porta só, do tamanho da abertura,
  e o `WorldLayout` recusa portas vizinhas de comprimentos diferentes. O tile da porta
  precisa dos quatro cantos de chão, e por isso a abertura no planalto começa uma linha
  de cantos acima da porta. Todo tile de chão da borda fora da porta ganha uma parede
  invisível na layer `Wall`, que fecha os recuos e as saídas das arenas até o CH-05.
  Depois da grade dos cantos e de outra linha em branco vem a lista dos adereços, um por
  linha: o caminho da arte e a posição em pixel da cena aprovada, de 320x176, com as
  palavras opcionais `espelhado`, `chão` (marca sem colisor, debaixo dos personagens),
  `acima` (desenhado por cima de outro adereço, sem colisor), `passagem` (ponte ou pedras
  sobre a água, sem colisor, desenhada acima da água e da parede e debaixo de todo adereço
  de pé; cada tile de água que a tela da arte cobre sai do tilemap com colisor e vai para
  um sem colisor, com a mesma peça, e o caminho dos inimigos passa por ele, lido da sala
  montada) e `sobre` (desenho por cima da água e da parede, na altura da passagem e sem
  colisor, como a margem molhada; a água debaixo dele continua bloqueando). Descartamos marcar a passagem na grade dos cantos: a água em volta viraria
  chão, e a margem desenhada apareceria debaixo da ponte. O pixel vira sala por
  x = px/16 − 10 e y = 5,5 − py/16: o x é o centro da tela da arte, e o y é a borda de
  baixo da linha mais baixa do desenho, que é o pivô do adereço (medido com 100% dos
  pixels opacos iguais nas cenas aprovadas do Mundo 1). A exceção é a marca no chão
  (`chão`), que lê o y pelo centro da tela da arte. Cada adereço sólido tem uma caixa
  na layer `Wall` por trecho do desenho nas 4 linhas de baixo, e o caminho dos inimigos
  bloqueia todo tile que uma caixa toca, lido dos colisores da sala montada. A linha
  `terreno <pasta>` dá à sala um tileset só, como as nuvens da Arena do Fujin, e aí `^` é
  recusado. A sala fora dos mundos, o santuário e a margem do final, diz a própria arte,
  porque o montador escolhe os tilesets pelo mundo que lista a sala: `penhasco <pasta>` dá
  o tileset do penhasco, `caminho <pasta>`, o do `:`, e `água <pasta>`, o da água; a grade
  com `:` e sem `caminho` é recusada. O tileset não tem a peça em que o planalto desce ao lado da frente de um
  penhasco (os cantos `1220`): a frente do penhasco não pode ficar na mesma linha em que
  o planalto vizinho desce (medido nas Salas 1 e do baú do Mundo 1 em 2026-12-03).
  Descartamos um caractere por adereço na grade: cada arte nova gastaria uma letra, e a
  posição ficaria presa ao tile, quando as cenas aprovadas põem os adereços no pixel.
  Descartamos a pintura à mão no Tile Palette como caminho principal: são seis salas,
  com horas de aprendizado, e o formato ficaria preso no desenho. Descartamos também
  pintar tile a tile pelo MCP, sem texto: ninguém conseguiria alterar depois. Retocar uma sala à mão continua possível, mas o retoque se perde quando a
  sala é remontada do texto.
- **Grade de caminho lida do texto**: a sala guarda o texto dela, e o `RoomController`
  lê o `RoomLayout` ao começar; o `RoomLayout` diz, junto da legenda, que tipos de tile
  bloqueiam o caminho. Descartamos gravar a grade pronta no prefab: seria uma cópia do
  texto, que ficaria velha na primeira sala remontada sem ela. O `GridPath` (A*) anda em
  8 direções, mas só corta na diagonal com os dois lados livres, para o inimigo não
  raspar na quina.
- **Tela preta única**: o mesmo `ScreenFader` escurece e clareia a tela na abertura e
  na entrada de cada mundo (seção 3). Dois donos da mesma camada preta brigariam pelo
  valor dela, e foi um deles apagando o preto na hora que fazia a tela só piscar.
- **Play no editor começa pelo menu**: um script de editor faz o Play abrir a
  primeira cena do Build Settings (hoje o `MainMenu`), seja qual for a cena aberta,
  porque o Unity começa pela cena aberta e o jogo parecia abrir direto na abertura.
  A primeira cena é lida do Build Settings, que é o dono dessa ordem. Um item de menu
  desliga isso para testar uma sala direto.
- **Estrutura de pastas**: tudo do jogo em `Assets/_Project/` (`Art`, `Audio`,
  `Scenes`, `Scripts`, `Tests`), separado do que o Unity e os módulos instalados geram.

## 9. Testes

- **Testes automáticos (EditMode, Unity Test Framework)** para a lógica pura:
  vida, recarga, combo, sala concluída, troca de fase do chefe, orientação do
  ninja, texto letra a letra, regras do nome, formato das salas e encaixe delas no
  mundo, onigiris, Ki, moedas, notas das armas, caminho dos inimigos e o ida e volta do
  que é salvo. O Enzo confere o resultado de cada caso e o porquê dele.
- **Teste jogando** para a sensação de jogo (movimento, golpe, dash, ataques do
  Oni), com uma lista de conferência por tarefa no plano.

## 10. Escopo

**Versão final (escopo aprovado em 2026-11-16):** o professor disse ao Enzo que vai
cobrar o que o Enzo pediu, e por isso o escopo é esse pedido:

- três mundos, com chefes da mitologia japonesa e o Oni como chefe final, com drop e
  animação de morte (seção 3);
- a sala segura depois de cada chefe, com NPCs, o ferreiro e bonecos de treino;
- inimigos variados;
- mais poderes e mais armas;
- dois equipáveis ao mesmo tempo (por exemplo, a Bandana dá +1 de força e o Tabi Ninja,
  +2 de velocidade) e amuletos de atributo (mais Ki, mais vida).

As decisões da versão final estão nas seções acima, a última tomada em 2026-11-21; o
plano de execução dela fica no `plan.md`.

**Camada 1 (feita):** a demo jogável do menu à Vitória, com arte, combate, salas,
tribunal e Oni.

**Semana extra (a entrega, prorrogada):** tudo o que as seções 2 a 9 descrevem, em
lotes, na ordem do plano: polir o que existe; a abertura; a passagem entre salas,
os controles animados, a barra do chefe, a cura e os adereços; os mundos, as salas
conectadas e montadas a partir de texto; a estrutura da partida (baú, armas, moedas,
recompensa, sala segura e salvar); o que a conferência de 2026-10-07 pediu (armas com
jeito próprio, stats na tela, inimigos que contornam obstáculos, avisos de fogo e
fumaça, segunda fase do Oni e cursor); a variedade de inimigos e o poder.

**Opcionais:** logo desenhado (sem ele, o título é texto na fonte do jogo) e fogo no
chão depois da investida.

**Fora, por enquanto:** mais de três mundos, e as relíquias (escolher 1 de 3): os
equipáveis e os amuletos (seção 4) cobrem esse papel.

## 11. Assets e licenças

| Conjunto de arte | Uso | Licença |
|---|---|---|
| Pixel-boy e AAA — Ninja Adventure | efeitos, UI, fonte, sons, músicas e a ondulação do menu | CC0: crédito opcional; o jogo credita mesmo assim |
| Androx — Crimson Fantasy GUI | moldura da barra do chefe e enfeite do nome do mundo | CC BY 4.0: crédito **obrigatório** nos Créditos (página do itch.io, consultada em 2026-10-06) |
| Vryell — Controller & Keyboard Icons | teclas e mouse animados | uso pessoal e comercial, crédito opcional, proibido revender ou redistribuir os arquivos (página do itch.io, consultada em 2026-10-06) |
| Japan Props 02 | adereços japoneses | não conferida (seção 12); a Japan Props 01 de optimal-daklen permite uso comercial e proíbe NFT, jogos de azar e conteúdo adulto (página do itch.io, consultada em 2026-10-06) |
| Arte própria do grupo | os chefes novos e os objetos dos golpes deles (o raio e o redemoinho), a Máscara de Oni e a kusarigama, o Enma, os NPCs, o boneco e o pátio da sala segura, a arte do final, os cenários e a água das salas, o ninja e os inimigos (seções 6 e 7) | do grupo |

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
- **Super Retro World** (Gif, Noiracide e Romi; as pastas dungeon, exterior,
  personagens e água): a licença proíbe o uso num "projeto de IA", a mesma leitura
  ambígua do 32rogues, e o Ninja Adventure já tem água, baús e moedas na mesma
  paleta (LICENCE.txt da pasta, lido em 2026-10-06).
- **Harvest Summer** (SnowHex, versão grátis): só para projeto não comercial, e o
  estilo é de floresta.
- **Retro Pixel Ribbons, Banners and Frames 2** (bdragon1727): as cores, amarelo e
  rosa, não combinam com o jogo.

## 12. Em aberto

- As falas do tribunal e do final (seção 1) são rascunho.
- Os valores da seção 5 serão ajustados jogando.
- A licença da Japan Props 02 não foi conferida: a página dela não abriu na busca
  de 2026-10-06. Conferir na página de onde o arquivo foi baixado.
- O `japan_pack` (lago com carpas e samurai, assinado "endymeion") se diz CC0, mas o
  autor e a página não aparecem na busca (2026-10-06). Só entra no jogo com a origem
  confirmada, e a paleta dele é outra.
- A água das salas é parada: o tileset não tem animação. Se ela precisa se mexer,
  decide-se vendo no jogo.
- Se o jogo roda no navegador (WebGL) ou vai como download para Windows sai do teste de
  publicação (plano, card EN-00).
