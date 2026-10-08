using System.Collections.Generic;
using UnityEngine;

namespace Game.Runtime
{
    // Um mundo (design, seções 3 e 8): o nome que aparece na entrada e as salas em ordem, como os
    // andares do The Binding of Isaac. Um mundo novo é um asset novo; o GameFlow percorre este asset.
    [CreateAssetMenu(menuName = "Enma/World")]
    public class WorldDefinition : ScriptableObject
    {
        [SerializeField] string displayName;
        // Os prefabs das salas, em ordem: o asset é o dono da ordem; a cena só tem as instâncias.
        [SerializeField] List<RoomController> rooms = new List<RoomController>();

        public string DisplayName => displayName;
        public IReadOnlyList<RoomController> Rooms => rooms;
    }
}
