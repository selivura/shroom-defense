using Unity.Properties;
using UnityEngine;

namespace ShroomDefense.UI
{
    public class CardViewModel : MonoBehaviour
    {
        [CreateProperty] public int ResourceCost;
        [CreateProperty] public int Attack;
        [CreateProperty] public int Health;
        [CreateProperty] public Sprite Sprite;
        [CreateProperty] public string TooltipTitle;
        [CreateProperty] public string TooltipDescription;
    }
}
