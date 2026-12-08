using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace ShroomDefense.Composition
{
    public class MainMenuController : MonoBehaviour
    {
        private PanelRenderer _panelRenderer;
        private Button _playButton;
        private Button _quitButton;
        private bool _isStartingGame;

        private void OnEnable()
        {
            _panelRenderer = GetComponent<PanelRenderer>();
            if (_panelRenderer == null)
            {
                throw new InvalidOperationException("Main menu is missing its PanelRenderer.");
            }

            _panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        private void OnDisable()
        {
            if (_panelRenderer != null)
            {
                _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            }

            UnbindButtons();
        }

        private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
        {
            if (root == null || root.childCount == 0)
            {
                return;
            }

            UnbindButtons();
            _playButton = RequireElement<Button>(root, "playButton");
            _quitButton = RequireElement<Button>(root, "quitButton");
            _playButton.clicked += OnPlayClicked;
            _quitButton.clicked += OnQuitClicked;
        }

        private void OnPlayClicked()
        {
            if (_isStartingGame)
            {
                return;
            }

            _isStartingGame = true;
            _playButton.SetEnabled(false);
            _quitButton.SetEnabled(false);
            StartGameAsync().Forget();
        }

        private void OnQuitClicked()
        {
            Application.Quit();
        }

        private async UniTask StartGameAsync()
        {
            await SceneManager.LoadSceneAsync("DeckBuild", LoadSceneMode.Additive).ToUniTask();
            await SceneManager.UnloadSceneAsync(gameObject.scene).ToUniTask();
        }

        private void UnbindButtons()
        {
            if (_playButton != null)
            {
                _playButton.clicked -= OnPlayClicked;
                _playButton = null;
            }

            if (_quitButton != null)
            {
                _quitButton.clicked -= OnQuitClicked;
                _quitButton = null;
            }
        }

        private static T RequireElement<T>(VisualElement root, string elementName) where T : VisualElement
        {
            T element = root.Q<T>(elementName);
            if (element == null)
            {
                throw new InvalidOperationException($"Main menu is missing the required '{elementName}' element.");
            }

            return element;
        }
    }
}
