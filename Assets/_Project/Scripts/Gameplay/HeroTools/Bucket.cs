using UnityEngine;
using VContainer;


namespace ShroomDefense.Gameplay
{
    public class Bucket : MonoBehaviour
    {
        private PlayerController _player;

        [Inject]
        public void Construct(PlayerController player)
        {
            _player = player;
        }

        public void BucketUse() 
        {
            _player.DrawRandomCardFromDeck();
        }
    }
}
