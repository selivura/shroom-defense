using Cysharp.Threading.Tasks;
using ShroomDefense.Gameplay;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace ShroomDefense
{
    public class DeckbuildComposer : IStartable
    {
        private DeckBuilder _deckBuilder;

        public DeckbuildComposer(DeckBuilder deckBuilder)
        {
            _deckBuilder = deckBuilder;
        }

        public void Start()
        {
            if (_deckBuilder.IsLevelCompletionPending)
            {
                _deckBuilder.CompleteLevel();
            }

            _deckBuilder.StartDraftSession();
            RunDraftAsync().Forget();
        }

        private async UniTask RunDraftAsync()
        {
            DraftOutcome outcome = await _deckBuilder.WaitForCompletionAsync();
            if (outcome != DraftOutcome.Completed)
            {
                // Пользователь вернулся в меню; переход между сценами уже обработан со стороны вида.
                return;
            }

            _deckBuilder.CommitDraftToResults();
            await LoadIntoGameplayAsync();
        }

        private async UniTask LoadIntoGameplayAsync()
        {
            await SceneManager.LoadSceneAsync("Gameplay", LoadSceneMode.Additive).ToUniTask();
            await SceneManager.UnloadSceneAsync("DeckBuild").ToUniTask();
        }
    }
}
