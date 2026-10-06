"""Alarga o espaço da fonte NinjaAdventure (design.md, seção 7).

A fonte do pacote é desenhada numa grade de 9 px e o espaço dela avança só 1 px:
como cada letra já traz 1 px de folga, entre palavras sobram 2 px e o texto gruda.
Este script lê o original em `extraidos` (sem alterá-lo), muda só o avanço do
espaço e grava a cópia do projeto. Rodar da raiz do projeto:

    uv run --with fonttools tools/widen_font_space.py
"""
import pathlib
import sys

from fontTools.ttLib import TTFont

PROJECT = pathlib.Path(__file__).resolve().parent.parent
SOURCE = (PROJECT.parent / "extraidos" / "Ninja Adventure - Asset Pack"
          / "Ninja Adventure - Asset Pack" / "Ui" / "Font" / "NormalFont.ttf")
TARGET = PROJECT / "Assets" / "_Project" / "Art" / "NinjaAdventure" / "Ui" / "NormalFont.ttf"

GRID = 9            # a fonte ocupa 9 px por em
SPACE_PIXELS = 3    # 3 px de espaço + 1 px de folga da letra = 4 px entre palavras


def main() -> int:
    if not SOURCE.is_file():
        print(f"origem não encontrada: {SOURCE}")
        return 1

    font = TTFont(SOURCE)
    unit = font["head"].unitsPerEm / GRID
    space = font.getBestCmap().get(ord(" "))
    if space is None:
        print("a fonte não tem o glifo de espaço")
        return 1

    advance, lsb = font["hmtx"][space]
    new_advance = round(SPACE_PIXELS * unit)
    font["hmtx"][space] = (new_advance, lsb)
    font.save(TARGET)

    check = TTFont(TARGET)["hmtx"][space][0]
    print(f"espaço: {advance} -> {check} unidades ({advance / unit:.2f} -> {check / unit:.2f} px)")
    print(f"gravado em {TARGET.relative_to(PROJECT)}")
    return 0 if check == new_advance else 1


if __name__ == "__main__":
    sys.exit(main())
