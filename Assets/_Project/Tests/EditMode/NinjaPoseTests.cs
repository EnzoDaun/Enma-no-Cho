using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    // Uma arma só no golpe: a arma do golpe é a do jogo, na mão. Se a pose para a esquerda voltar com uma
    // arma desenhada, o ninja aparece com duas armas no golpe, até com a lança e o sai.
    public class NinjaPoseTests
    {
        [Test]
        public void AttackLeft_IsTheExactMirrorOfAttackRight()
        {
            Color32[] left = Load("attack_left.png", out int width, out int height);
            Color32[] right = Load("attack_right.png", out int rightWidth, out int rightHeight);
            Assert.AreEqual((rightWidth, rightHeight), (width, height), "as duas poses têm de ter o mesmo tamanho");

            int different = 0;
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    Color32 a = left[y * width + x];
                    Color32 b = right[y * width + (width - 1 - x)];
                    // Pixel transparente nos dois lados é igual, seja qual for a cor guardada nele.
                    bool same = (a.a == 0 && b.a == 0) || (a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a);
                    if (!same)
                        different++;
                }
            Assert.AreEqual(0, different, "pixels da attack_left que não são o espelho da attack_right");
        }

        static Color32[] Load(string file, out int width, out int height)
        {
            string path = Path.Combine(Application.dataPath, "_Project", "Art", "Ninja", file);
            var texture = new Texture2D(2, 2);
            try
            {
                Assert.IsTrue(texture.LoadImage(File.ReadAllBytes(path)), "não deu para ler " + file);
                width = texture.width;
                height = texture.height;
                return texture.GetPixels32();
            }
            finally
            {
                Object.DestroyImmediate(texture);
            }
        }
    }
}
