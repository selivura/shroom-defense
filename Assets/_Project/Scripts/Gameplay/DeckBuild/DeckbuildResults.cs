using ShroomDefense.Gameplay;
using System;
using System.Collections.Generic;

namespace ShroomDefense
{
    public class DeckbuildResults
    {
        public Deck DraftedDeck = new();
        public HeroTool HeroTool;
        private readonly List<LevelData> _levels = new();

        public int CurrentLevelIndex { get; private set; }
        public bool HasDraftedDeck { get; private set; }
        public bool IsLevelCompletionPending { get; private set; }
        public bool IsInitialized { get; private set; }
        public bool IsFinalLevel => IsInitialized && CurrentLevelIndex == _levels.Count - 1;

        public LevelData CurrentLevel
        {
            get
            {
                if (!IsInitialized || CurrentLevelIndex < 0 || CurrentLevelIndex >= _levels.Count)
                {
                    throw new InvalidOperationException("The current level is not configured.");
                }

                return _levels[CurrentLevelIndex];
            }
        }

        public void InitializeRun(IReadOnlyList<LevelData> levels, int startingLevelIndex)
        {
            if (IsInitialized)
            {
                return;
            }
            if (levels == null || levels.Count == 0)
            {
                throw new InvalidOperationException("At least one level must be configured.");
            }
            if (startingLevelIndex < 0 || startingLevelIndex >= levels.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(startingLevelIndex));
            }
            for (int i = 0; i < levels.Count; i++)
            {
                if (levels[i] == null)
                {
                    throw new InvalidOperationException($"Level at index {i} is not assigned.");
                }
            }

            _levels.AddRange(levels);
            CurrentLevelIndex = startingLevelIndex;
            IsInitialized = true;
            _ = CurrentLevel;
        }

        public void MarkLevelCompletionPending()
        {
            IsLevelCompletionPending = true;
        }

        public void CompleteLevel()
        {
            if (!IsLevelCompletionPending)
            {
                throw new InvalidOperationException("A level must be completed before advancing.");
            }
            if (CurrentLevelIndex >= _levels.Count - 1)
            {
                throw new InvalidOperationException("There is no next level to advance to.");
            }

            CurrentLevelIndex++;
            IsLevelCompletionPending = false;
        }

        public void MarkDeckDrafted()
        {
            HasDraftedDeck = true;
        }

        public void ResetDraft()
        {
            DraftedDeck.CardPrefabs.Clear();
            HeroTool = null;
            HasDraftedDeck = false;
        }

        public void ResetRun()
        {
            _levels.Clear();
            CurrentLevelIndex = 0;
            HasDraftedDeck = false;
            IsLevelCompletionPending = false;
            IsInitialized = false;
            DraftedDeck.CardPrefabs.Clear();
            HeroTool = null;
        }
    }
}
