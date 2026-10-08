"""Ajusta a fonte NinjaAdventure para o jogo (design.md, seção 7).

A fonte do Ninja Adventure é desenhada numa grade de 9 px. Este script lê o original
em `extraidos` (sem alterá-lo), faz só os ajustes abaixo e grava a cópia do projeto:

- espaço: o original avança 1 px; como cada letra já traz 1 px de folga, entre
  palavras sobravam 2 px e o texto grudava. Passa a avançar 3 px.
- "i" e "í": o original tem contornos sobrepostos que se cancelam e deixam um buraco
  no meio da base, e a letra parece ":". Viram uma haste reta, sem base.
- "ō" e "Ō": não existem no original. São cópias do "o" e do "O" com um traço de
  1 px acima, para o título "Enma no Chō" e o nome "Enma Daiō".
- "Í": também falta no original. É cópia do "I" com o acento do "í", 1 px acima da
  letra como nas outras maiúsculas acentuadas, para um nome com "Í" passar no campo.

Também grava `NormalFontCharset.txt` ao lado da fonte, com as letras que ela desenha: a fonte
é dinâmica e o Unity completa a letra ausente com uma fonte do sistema, então `Font.HasCharacter`
diz sim para qualquer letra e não serve de filtro para o nome do jogador.

E grava `Temp/font_preview.png`, com frases de antes e depois para conferir.
Rodar da raiz do projeto:

    uv run --with fonttools --with pillow tools/widen_font_space.py
"""
import pathlib
import sys

from fontTools.pens.boundsPen import BoundsPen
from fontTools.pens.recordingPen import DecomposingRecordingPen
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.ttLib import TTFont
from PIL import Image, ImageDraw, ImageFont

PROJECT = pathlib.Path(__file__).resolve().parent.parent
SOURCE = (PROJECT.parent / "extraidos" / "Ninja Adventure - Asset Pack"
          / "Ninja Adventure - Asset Pack" / "Ui" / "Font" / "NormalFont.ttf")
TARGET = PROJECT / "Assets" / "_Project" / "Art" / "NinjaAdventure" / "Ui" / "NormalFont.ttf"
CHARSET = TARGET.with_name("NormalFontCharset.txt")
PREVIEW = PROJECT / "Temp" / "font_preview.png"

GRID = 9            # a fonte ocupa 9 px por em
SPACE_PIXELS = 3    # 3 px de espaço + 1 px de folga da letra = 4 px entre palavras

# Células acesas (coluna, linha a partir da base) e avanço em px. A haste fica encostada
# à esquerda com 1 px de folga, a mesma convenção do "l" da fonte. O "í" avança 3 px
# porque, com 2, o acento ficava igual ao pingo do "i".
STEM = [(0, 0), (0, 1), (0, 2)]
REDRAWN = {
    "i": (STEM + [(0, 4)], 2),
    "í": (STEM + [(0, 4), (1, 4), (1, 5), (2, 5)], 3),
}
# Letra com traço -> letra base. O traço fica 1 px acima do topo da letra base.
MACRONS = {"ō": "o", "Ō": "O"}
# O acento do "í" (as células acima da haste em REDRAWN), com a base na coluna 0.
ACUTE = [(0, 0), (1, 0), (1, 1), (2, 1)]
# Letra acentuada -> letra base e a coluna onde o acento começa. Na coluna 2 ele fica
# sobre a haste do "I" (colunas 2 e 3), subindo para a direita como o do "Á".
ACUTES = {"Í": ("I", 2)}

SAMPLES = ["início juiz Iga tribunal", "família morrer é ícone",
           "Enma no Chō, Enma Daiō", "ŌNI ÔNIBUS óculos", "ÍTALO Ícaro ÉDEN ÁGUA"]


def cells_glyph(cells, unit):
    # Um quadrado por pixel e nenhum sobreposto: sobreposição foi o que furou o "i" original.
    pen = TTGlyphPen(None)
    for column, row in cells:
        x0, y0 = round(column * unit), round(row * unit)
        x1, y1 = round((column + 1) * unit), round((row + 1) * unit)
        pen.moveTo((x0, y0))
        pen.lineTo((x0, y1))
        pen.lineTo((x1, y1))
        pen.lineTo((x1, y0))
        pen.closePath()
    return pen.glyph()


def macron_glyph(font, base, unit):
    glyph_set = font.getGlyphSet()
    recording = DecomposingRecordingPen(glyph_set)
    glyph_set[base].draw(recording)
    bounds = BoundsPen(glyph_set)
    glyph_set[base].draw(bounds)
    x_min, _, x_max, y_max = bounds.bounds

    pen = TTGlyphPen(None)
    recording.replay(pen)
    # Traço da largura da tinta da letra, com 1 px de vão acima dela.
    y0 = round(y_max + unit)
    pen.moveTo((x_min, y0))
    pen.lineTo((x_min, round(y0 + unit)))
    pen.lineTo((x_max, round(y0 + unit)))
    pen.lineTo((x_max, y0))
    pen.closePath()
    return pen.glyph()


def acute_glyph(font, base, column, unit):
    glyph_set = font.getGlyphSet()
    recording = DecomposingRecordingPen(glyph_set)
    glyph_set[base].draw(recording)
    bounds = BoundsPen(glyph_set)
    glyph_set[base].draw(bounds)
    # 1 linha de vão acima do topo da letra, como no "É" e no "Á" da fonte.
    first_row = round(bounds.bounds[3] / unit) + 1

    pen = TTGlyphPen(None)
    recording.replay(pen)
    for dx, dy in ACUTE:
        x0, y0 = round((column + dx) * unit), round((first_row + dy) * unit)
        x1, y1 = round((column + dx + 1) * unit), round((first_row + dy + 1) * unit)
        pen.moveTo((x0, y0))
        pen.lineTo((x0, y1))
        pen.lineTo((x1, y1))
        pen.lineTo((x1, y0))
        pen.closePath()
    return pen.glyph()


def add_glyph(font, char, name, glyph, advance):
    order = font.getGlyphOrder()
    if name not in order:
        font.setGlyphOrder(order + [name])
    font["glyf"][name] = glyph
    font["hmtx"][name] = (advance, 0)
    for table in font["cmap"].tables:
        if table.isUnicode():
            table.cmap[ord(char)] = name


def write_charset(cmap):
    # Fora: controle (quebra de linha não é letra de nome) e acima de U+FFFF, que no C# vira
    # par de metades; com uma metade na lista, o filtro deixaria passar meio emoji.
    chars = sorted(chr(code) for code in cmap if 0x20 <= code <= 0xFFFF and not 0x7F <= code < 0xA0)
    CHARSET.write_text("".join(chars), encoding="utf-8", newline="")
    print(f"{CHARSET.name}: {len(chars)} letras")


def render_preview(before_path, after_path):
    # 15 px: 10 acima da base, 2 de descida (g, j) e margem; com menos, a imagem corta a letra.
    scale, width, height = 6, 200, 15
    rows = []
    for label, path in (("antes", before_path), ("depois", after_path)):
        face = ImageFont.truetype(str(path), GRID)
        for text in SAMPLES:
            image = Image.new("L", (width, height), 0)
            draw = ImageDraw.Draw(image)
            draw.fontmode = "1"  # sem suavização: mostra os pixels como o jogo desenha
            draw.text((2, 2), text, font=face, fill=255)
            rows.append((label, image))
    out = Image.new("RGB", (width * scale + 90, len(rows) * (height * scale + 6) + 6), (40, 36, 60))
    draw = ImageDraw.Draw(out)
    y = 6
    for label, image in rows:
        draw.text((6, y + 30), label, fill=(255, 255, 255))
        big = image.resize((width * scale, height * scale), Image.NEAREST)
        out.paste(Image.new("RGB", big.size, (240, 235, 220)), (84, y), big)
        y += height * scale + 6
    PREVIEW.parent.mkdir(parents=True, exist_ok=True)
    out.save(PREVIEW)


def main() -> int:
    if not SOURCE.is_file():
        print(f"origem não encontrada: {SOURCE}")
        return 1

    font = TTFont(SOURCE)
    unit = font["head"].unitsPerEm / GRID
    cmap = font.getBestCmap()

    space = cmap.get(ord(" "))
    if space is None:
        print("a fonte não tem o glifo de espaço")
        return 1
    font["hmtx"][space] = (round(SPACE_PIXELS * unit), font["hmtx"][space][1])

    for char, (cells, advance) in REDRAWN.items():
        name = cmap[ord(char)]
        font["glyf"][name] = cells_glyph(cells, unit)
        font["hmtx"][name] = (round(advance * unit), 0)

    for char, base in MACRONS.items():
        if ord(char) in cmap:
            print(f"'{char}' já existe na fonte; nada a criar")
            continue
        base_name = cmap[ord(base)]
        name = "omacron" if char == "ō" else "Omacron"
        add_glyph(font, char, name, macron_glyph(font, base_name, unit), font["hmtx"][base_name][0])

    for char, (base, column) in ACUTES.items():
        if ord(char) in cmap:
            print(f"'{char}' já existe na fonte; nada a criar")
            continue
        base_name = cmap[ord(base)]
        add_glyph(font, char, base + "acute", acute_glyph(font, base_name, column, unit), font["hmtx"][base_name][0])

    font.save(TARGET)

    check = TTFont(TARGET)
    check_cmap = check.getBestCmap()
    for char in [" ", "i", "í", "ō", "Ō", "Í"]:
        name = check_cmap.get(ord(char))
        if name is None:
            print(f"'{char}': SEM GLIFO")
            return 1
        print(f"'{char}' ({name}): avanço {check['hmtx'][name][0] / unit:.0f} px")
    write_charset(check_cmap)
    render_preview(SOURCE, TARGET)
    print(f"gravado em {TARGET.relative_to(PROJECT)}, {CHARSET.name} e {PREVIEW.relative_to(PROJECT)}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
