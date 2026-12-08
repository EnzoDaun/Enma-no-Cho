using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    // O que cada sala do baú dá é a tabela da seção 4 do design ("Como se ganha cada coisa"). Os baús entram pela lista de
    // adereços do texto da sala, e a sala é remontada pelo RoomBuilder: sem esta barreira, um baú perdido ou trocado só
    // apareceria jogando. O baú é lido pelo nome do componente: o assembly dos testes não referencia o Game.Runtime.
    public class ChestRoomTests
    {
        const string Rooms = "Assets/_Project/Prefabs/Rooms/";

        [TestCase("ChestRoom", new[] { "Lance", "Sai" })]
        [TestCase("World2ChestRoom", new[] { "Bandana", "Odachi", "Tabi" })]
        [TestCase("World3ChestRoom", new[] { "Kusarigama", "OniMask" })]
        public void ChestRoom_HasTheTableContents(string room, string[] expected)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Rooms + room + ".prefab");
            Assert.IsNotNull(prefab, $"sem o prefab {room}");
            var found = new List<string>();
            foreach (var chest in prefab.GetComponentsInChildren(System.Type.GetType("Game.Runtime.Chest, Game.Runtime"), true))
            {
                var so = new SerializedObject(chest);
                var content = so.FindProperty("item").objectReferenceValue ?? so.FindProperty("contents").objectReferenceValue;
                found.Add(content != null ? content.name : "(vazio)");
            }
            found.Sort();
            CollectionAssert.AreEqual(expected, found, $"os baús de {room} não batem com a tabela da seção 4");
        }
    }
}
