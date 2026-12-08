using NaughtyAttributes;
using UnityEngine;
using VContainer;

namespace ShroomDefense.Gameplay
{
    public class DeckBuilder : MonoBehaviour
    {
        [SerializeField] [Required] private CardsDatabase _database;
        [SerializeField] [Required] private HeroToolsDatabase _heroToolsDB;
        [SerializeField] private int _draftedDeckSize = 10;
        private DeckbuildResults _persistentDeck;

        [Inject]
        public void Construct(DeckbuildResults persistentDeck)
        {
            _persistentDeck = persistentDeck;
        }

        public void DraftCardsDummy()
        {
            // TODO: Add actual card drafting
            // TODO: Add actual hero tool selection
            _persistentDeck.HeroTool = _heroToolsDB.Tools[Random.Range(0, _heroToolsDB.Tools.Count)];

            int drafted = 0;
            while (drafted < _draftedDeckSize)
            {
                int randomIndex = Random.Range(0, _database.Cards.Count);
                var cardPrefab = _database.Cards[randomIndex];
                _persistentDeck.DraftedDeck.CardPrefabs.Add(cardPrefab);
                drafted++;
            }
        }
    }
}
