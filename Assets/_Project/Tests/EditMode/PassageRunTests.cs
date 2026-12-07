using System.Collections.Generic;
using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    // Quando o chefe morre, o selo abre só as caixas da borda de cima que ficam embaixo do torii. Os números são os das
    // arenas (medidos nos prefabs em 2026-12-07): o recuo do altar, de -1,5 a 1,5, também encosta na borda, e abri-lo
    // deixaria o ninja sair da sala por cima do altar.
    public class PassageRunTests
    {
        static readonly float[] FujinTop = { -1.5f, -0.5f, 0.5f, 1.5f, 6.5f };
        static readonly float[] RaijinTop = { -1.5f, -0.5f, 0.5f, 1.5f, 5.5f, 6.5f, 7.5f };

        static float[] Run(float[] centers, float sealX) =>
            PassageRun.Find(centers, sealX).Select(i => centers[i]).OrderBy(x => x).ToArray();

        [Test]
        public void FujinPassage_ComesAloneWithoutTheAltarRecess()
        {
            CollectionAssert.AreEqual(new[] { 6.5f }, Run(FujinTop, 6.5f));
        }

        [Test]
        public void RaijinPassage_ComesWholeWithItsThreeTiles()
        {
            CollectionAssert.AreEqual(new[] { 5.5f, 6.5f, 7.5f }, Run(RaijinTop, 6.5f));
        }

        [Test]
        public void SealOutsideEveryBox_OpensNothing()
        {
            CollectionAssert.IsEmpty(Run(RaijinTop, 3.5f));
        }

        [Test]
        public void BoxOrder_DoesNotChangeTheAnswer()
        {
            var shuffled = new[] { 7.5f, -0.5f, 6.5f, 1.5f, -1.5f, 5.5f, 0.5f };
            CollectionAssert.AreEqual(new[] { 5.5f, 6.5f, 7.5f }, Run(shuffled, 6.5f));
        }
    }
}
