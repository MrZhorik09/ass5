using UnityEngine;
using UnityEngine.UI;

namespace OmniumLessons
{
    public class MainMenuWindow : Window
    {
        // Компонент Button - это кнопка. Ей можно настраивать визуал, анимации, а самое главное - добавлять реакции на нажатия
        [SerializeField] private Button startGameButton;
        [SerializeField] private Button optionsGameButton;


        public override void Initialize()
        {
            startGameButton.onClick.AddListener(StartGameHandler);
            optionsGameButton.onClick.AddListener(OpenOptionsHandler);
        }

        protected override void OpenEnd()
        {
            base.OpenEnd();
            // Кнопки, как и многие другие элементы интерфейса, можно делать интерактивными и не интерактивными.
            // Это значит переключать состояние возможности взаимодействовать с ними в игре.
            startGameButton.interactable = true;
            optionsGameButton.interactable = true;
        }

        protected override void CloseStart()
        {
            base.CloseStart();
            startGameButton.interactable = false;
            optionsGameButton.interactable = false;
        }

        private void StartGameHandler()
        {
            GameManager.Instance.StartGame();
            Hide(false);
        }

        private void OpenOptionsHandler()
        {
            //Hide(false);
        }
    }
}