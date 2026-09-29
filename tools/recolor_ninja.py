"""Troca a paleta do Wind Hashashin para o ninja (design.md, seção 7).

Lê os PNGs originais em `extraidos` sem alterá-los e grava as versões recoloridas em
`Assets/_Project/Art/Characters/Ninja/<animação>/`. Rodar da raiz do projeto:

    uv run --with pillow tools/recolor_ninja.py
"""
import pathlib
import sys
from collections import Counter

from PIL import Image

PROJECT = pathlib.Path(__file__).resolve().parent.parent
SOURCE = (PROJECT.parent / "extraidos" / "elementals_wind_hashashin_FREE_v1.1"
          / "elementals_wind_hashashin_FREE_v1.1" / "PNG")
TARGET = PROJECT / "Assets" / "_Project" / "Art" / "Characters" / "Ninja"

# Só as animações que a seção 7 aproveita; pulo, parede e ataque aéreo ficam de fora.
ANIMATIONS = ["idle", "run", "1_atk", "2_atk", "3_atk", "roll", "take_hit", "death"]

# Rampa bege → preto e índigo, na mesma ordem de claro para escuro. Manter a ordem
# preserva o volume do desenho; inverter faria o ninja virar uma mancha sem forma.
RECOLOR = {
    (0xF5, 0xDD, 0xA6): (0x5A, 0x5C, 0x8F),
    (0xF5, 0xC1, 0x87): (0x3D, 0x3D, 0x6B),
    (0x9C, 0x75, 0x52): (0x2B, 0x2A, 0x4A),
    (0x40, 0x30, 0x22): (0x1A, 0x17, 0x26),
    (0x2A, 0x1D, 0x0D): (0x0D, 0x0B, 0x14),
}

# Pele e joias do cinto ficam como estão. Estão listadas para que "cor sem mapa"
# signifique só cor desconhecida, e não cor mantida de propósito.
KEEP = {
    (0xAD, 0x5B, 0x40), (0x57, 0x2B, 0x10),
    (0x75, 0xF4, 0xC1), (0x39, 0x7C, 0x82), (0x2B, 0x3D, 0x52),
}


def main() -> int:
    if not SOURCE.is_dir():
        print(f"origem não encontrada: {SOURCE}")
        return 1

    swapped = Counter()
    unmapped = Counter()
    frames = 0

    for animation in ANIMATIONS:
        out_dir = TARGET / animation
        out_dir.mkdir(parents=True, exist_ok=True)
        for path in sorted((SOURCE / animation).glob("*.png")):
            image = Image.open(path).convert("RGBA")
            pixels = []
            for r, g, b, a in image.get_flattened_data():
                rgb = (r, g, b)
                if a and rgb in RECOLOR:
                    swapped[rgb] += 1
                    rgb = RECOLOR[rgb]
                elif a and rgb not in KEEP:
                    unmapped[rgb] += 1
                pixels.append((*rgb, a))
            image.putdata(pixels)
            image.save(out_dir / path.name)
            frames += 1

    print(f"{frames} quadros gravados em {TARGET.relative_to(PROJECT)}")
    print(f"{len(swapped)} de {len(RECOLOR)} cores do mapa trocadas")
    print(f"{len(unmapped)} cores sem mapa")
    for (r, g, b), count in unmapped.most_common():
        print(f"  #{r:02x}{g:02x}{b:02x}: {count} pixels")
    return 1 if unmapped else 0


if __name__ == "__main__":
    sys.exit(main())
