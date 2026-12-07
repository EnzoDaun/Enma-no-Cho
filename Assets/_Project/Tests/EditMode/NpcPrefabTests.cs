using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    // Os NPCs do santuário são prefabs gerados pelo OwnArtImporter, que os recria do zero quando a arte muda; a fala
    // (SA-02) foi posta depois, à mão. Sem esta barreira, uma reimportação apagaria as falas sem aviso. O componente é
    // lido pelo nome: o assembly dos testes não referencia o Game.Runtime.
    public class NpcPrefabTests
    {
        const string Folder = "Assets/_Project/Prefabs/Props/SafeRoom/Npcs/";

        static Component Talk(string npc)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + npc + ".prefab");
            Assert.IsNotNull(prefab, $"sem o prefab {npc}");
            return prefab.GetComponent("NpcTalk");
        }

        [TestCase("Blacksmith")]
        [TestCase("Merchant")]
        [TestCase("Master")]
        public void TalkingNpc_HasLinesPortraitAndPrompt(string npc)
        {
            var talk = Talk(npc);
            Assert.IsNotNull(talk, $"o {npc} perdeu o NpcTalk: a reimportação da arte recriou o prefab");
            var so = new SerializedObject(talk);
            Assert.IsNotNull(so.FindProperty("prompt").objectReferenceValue, $"o {npc} fala sem o ícone do E");
            var lines = so.FindProperty("lines").objectReferenceValue;
            Assert.IsNotNull(lines, $"o {npc} não tem o asset das falas");

            var linesSo = new SerializedObject(lines);
            int count = linesSo.FindProperty("lines").arraySize;
            Assert.That(count, Is.InRange(2, 4), $"o {npc} tem {count} falas; o card pede de duas a quatro");
            Assert.IsNotNull(linesSo.FindProperty("portrait").objectReferenceValue, $"o {npc} fala sem retrato");
            Assert.IsNotEmpty(linesSo.FindProperty("displayName").stringValue, $"o {npc} fala sem nome na caixa");
        }

        // O boneco de palha (SA-08) leva golpe pelo filho Hurtbox, na camada que o arco, o shuriken e o Raiton procuram, e
        // pisca com os quadros do golpe; o hit_00 é o parado. A reimportação da arte o deixaria um adereço que não apanha.
        [Test]
        public void Dummy_TakesHitsAndShowsTheBlink()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "Dummy.prefab");
            Assert.IsNotNull(prefab, "sem o prefab Dummy");
            var dummy = prefab.GetComponent("TrainingDummy");
            Assert.IsNotNull(dummy, "o boneco perdeu o TrainingDummy: a reimportação da arte recriou o prefab");
            Assert.AreEqual(7, new SerializedObject(dummy).FindProperty("hitFrames").arraySize, "o boneco pisca com o hit_00 a hit_06");
            var hurtbox = prefab.transform.Find("Hurtbox");
            Assert.IsNotNull(hurtbox, "o boneco não tem o Hurtbox");
            Assert.AreEqual(LayerMask.NameToLayer("Enemy"), hurtbox.gameObject.layer, "o Hurtbox fica na camada Enemy");
        }

        // A forja (SA-03) também foi posta à mão no prefab do ferreiro, ao lado do NpcTalk, que a chama no fim das falas.
        [Test]
        public void Blacksmith_OffersTheForge()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "Blacksmith.prefab");
            Assert.IsNotNull(prefab.GetComponent("BlacksmithForge"), "o ferreiro perdeu a forja: a reimportação da arte recriou o prefab");
        }

        // O ensino dos poderes (SA-06) foi posto à mão no prefab do mestre, como a forja no do ferreiro.
        [Test]
        public void Master_TeachesThePowers()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "Master.prefab");
            Assert.IsNotNull(prefab.GetComponent("MasterTeaching"), "o mestre perdeu o ensino dos poderes: a reimportação da arte recriou o prefab");
        }

        // O sapo fica no chão ao lado do mestre e não fala (SA-02).
        [Test]
        public void Frog_DoesNotTalk()
        {
            Assert.IsNull(Talk("Frog"), "o sapo não fala");
        }
    }
}
