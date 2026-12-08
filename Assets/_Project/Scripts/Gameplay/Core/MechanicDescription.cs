using UnityEngine;

namespace ShroomDefense.Gameplay
{
    [CreateAssetMenu(fileName = "MechanicDescription", menuName = "Shroom Defense/Mechanic Description")]
    public class MechanicDescription : ScriptableObject
    {
        [TextArea(2, 6)] public string Description;
    }
}
