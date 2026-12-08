using System.IO;
using System.Linq;
using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    // A barreira de metadados na suíte: nenhuma imagem do conjunto de arte do jogo entra com procedência
    // embutida ou com o programa que a gravou. Limpar a imagem é de quem importa.
    public class ArtMetadataTests
    {
        [Test]
        public void NoImageInArt_CarriesForbiddenMetadata()
        {
            string art = Path.Combine(Application.dataPath, "_Project", "Art");
            string[] pngs = Directory.GetFiles(art, "*.png", SearchOption.AllDirectories);
            Assert.IsNotEmpty(pngs, "sem nenhum PNG o teste passaria sem olhar nada");

            var problems = pngs
                .Select(path => (name: path.Substring(art.Length + 1).Replace('\\', '/'), found: PngMetadata.Forbidden(File.ReadAllBytes(path))))
                .Where(image => image.found.Count > 0)
                .Select(image => image.name + ": " + string.Join(", ", image.found))
                .ToList();
            Assert.IsEmpty(problems, "imagens com bloco proibido em Assets/_Project/Art:\n" + string.Join("\n", problems));
        }
    }
}
