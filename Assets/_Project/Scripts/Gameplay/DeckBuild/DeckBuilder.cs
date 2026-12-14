using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace ShroomDefense.Gameplay
{
    public enum DraftPhase
    {
        Idle,
        ToolSelection,
        CardDrafting,
        Complete,
    }

    public enum DraftOutcome
    {
        Completed,
        Abandoned,
    }

    public class DeckBuilder : MonoBehaviour
    {
        private const int OfferSize = 3;
        private const int MaxToolOptions = 3;

        [SerializeField] [Required] private CardsDatabase _database;
        [SerializeField] [Required] private HeroToolsDatabase _heroToolsDB;
        [SerializeField] private int _draftedDeckSize = 10;

        [SerializeField] private List<LevelData> _levels;
        [SerializeField] private int _currentLevelIndex = 0;

        private DeckbuildResults _persistentDeck;

        private HeroTool _selectedTool;
        private readonly List<HeroTool> _toolOffer = new();
        private readonly List<Card> _cardOffer = new();
        private readonly List<Card> _selectedCards = new();
        private DraftPhase _currentPhase = DraftPhase.Idle;
        private TaskCompletionSource<DraftOutcome> _completionSource;

        public event Action OnSessionStarted;
        public event Action OnToolSelected;
        public event Action<Card> OnCardSelected;
        public event Action<DraftOutcome> OnSessionFinished;

        public DraftPhase CurrentPhase => _currentPhase;
        public IReadOnlyList<HeroTool> ToolOffer => _toolOffer;
        public IReadOnlyList<Card> CardOffer => _cardOffer;
        public HeroTool SelectedTool => _selectedTool;
        public IReadOnlyList<Card> SelectedCards => _selectedCards;
        public int SelectedCount => _selectedCards.Count;
        public int DeckSize => _draftedDeckSize;

        [Inject]
        public void Construct(DeckbuildResults persistentDeck)
        {
            _persistentDeck = persistentDeck;
            _persistentDeck.InitializeRun(_levels, _currentLevelIndex);
            _currentLevelIndex = _persistentDeck.CurrentLevelIndex;
        }

        public void CompleteLevel()
        {
            _persistentDeck.CompleteLevel();
            _currentLevelIndex = _persistentDeck.CurrentLevelIndex;
        }

        public bool IsLevelCompletionPending => _persistentDeck.IsLevelCompletionPending;

        public void StartDraftSession()
        {
            if (_currentPhase != DraftPhase.Idle && _currentPhase != DraftPhase.Complete)
            {
                throw new InvalidOperationException("A draft session is already in progress.");
            }

            // Каждый заход в DeckBuild начинает новый драфт: старый результат тихо выбрасывается.
            _persistentDeck.ResetDraft();
            _selectedTool = null;
            _selectedCards.Clear();
            _toolOffer.Clear();
            _cardOffer.Clear();

            _toolOffer.AddRange(PickDistinctRandom(_heroToolsDB.Tools, MaxToolOptions));

            if (_toolOffer.Count == 0)
            {
                Debug.LogError("HeroToolsDatabase is empty, so no hero tool can be offered.", this);
            }

            _completionSource = new TaskCompletionSource<DraftOutcome>(TaskCreationOptions.RunContinuationsAsynchronously);
            _currentPhase = DraftPhase.ToolSelection;
            OnSessionStarted?.Invoke();
        }

        public void SelectTool(HeroTool tool)
        {
            if (_currentPhase != DraftPhase.ToolSelection || tool == null || !_toolOffer.Contains(tool))
            {
                return;
            }

            _selectedTool = tool;
            RollCardOffer();
            _currentPhase = DraftPhase.CardDrafting;
            OnToolSelected?.Invoke();
        }

        public void SelectCard(Card card)
        {
            if (_currentPhase != DraftPhase.CardDrafting || card == null || !_cardOffer.Contains(card))
            {
                return;
            }

            _selectedCards.Add(card);
            RollCardOffer();
            OnCardSelected?.Invoke(card);

            if (_selectedCards.Count >= _draftedDeckSize)
            {
                FinishSession(DraftOutcome.Completed);
                return;
            }
        }

        public void AbortDraft()
        {
            FinishSession(DraftOutcome.Abandoned);
        }

        public UniTask<DraftOutcome> WaitForCompletionAsync()
        {
            if (_completionSource == null)
            {
                throw new InvalidOperationException("A draft session has not been started.");
            }

            return _completionSource.Task.AsUniTask();
        }

        public void CommitDraftToResults()
        {
            if (_selectedTool == null)
            {
                throw new InvalidOperationException("A hero tool must be selected before the draft is committed.");
            }
            if (_selectedCards.Count != _draftedDeckSize)
            {
                throw new InvalidOperationException($"The drafted deck must contain {_draftedDeckSize} cards.");
            }

            _persistentDeck.DraftedDeck.CardPrefabs.Clear();
            _persistentDeck.DraftedDeck.CardPrefabs.AddRange(_selectedCards);
            _persistentDeck.HeroTool = _selectedTool;
            _persistentDeck.MarkDeckDrafted();
        }

        private void RollCardOffer()
        {
            _cardOffer.Clear();
            _cardOffer.AddRange(PickDistinctRandom(_database.Cards, OfferSize));
        }

        // Рандомная выборка без повторов: перемешиваем кандидатов (Fisher–Yates) и берём первые maxCount.
        private static List<T> PickDistinctRandom<T>(IReadOnlyList<T> source, int maxCount)
        {
            List<T> candidates = new List<T>();
            foreach (T item in source)
            {
                if (item == null || candidates.Contains(item))
                {
                    continue;
                }

                candidates.Add(item);
            }

            for (int i = candidates.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                T temp = candidates[i];
                candidates[i] = candidates[j];
                candidates[j] = temp;
            }

            return candidates.GetRange(0, Mathf.Min(maxCount, candidates.Count));
        }

        private void FinishSession(DraftOutcome outcome)
        {
            if (_currentPhase != DraftPhase.ToolSelection && _currentPhase != DraftPhase.CardDrafting)
            {
                return;
            }

            _currentPhase = DraftPhase.Complete;
            _completionSource.TrySetResult(outcome);
            OnSessionFinished?.Invoke(outcome);
        }
    }
}
