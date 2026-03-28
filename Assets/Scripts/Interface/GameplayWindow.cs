using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OmniumLessons
{
    public class GameplayWindow : Window
    {
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private Slider healthSlider;
        [Space] [SerializeField] private Slider experienceSlider;
        [Space] [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text scoreText;

        private Character _currentPlayer;


        protected override void OpenStart()
        {
            base.OpenStart();
            ApplyPortraitLayout();

            if (_currentPlayer != null && _currentPlayer.LiveComponent != null)
                _currentPlayer.LiveComponent.OnCharacterHealthChange -= UpdateHealthVisual;

            var player = GameManager.Instance.CharacterFactory.Player;
            if (player != null && player.LiveComponent != null)
            {
                _currentPlayer = player;
                UpdateHealthVisual(player);
                player.LiveComponent.OnCharacterHealthChange += UpdateHealthVisual;
            }

            ScoreChangeHandler(GameManager.Instance.ScoreManager.GameScore);
            GameManager.Instance.ScoreManager.OnScoreChanged += ScoreChangeHandler;

            UpdateTimer();
        }

        protected override void CloseStart()
        {
            base.CloseStart();

            GameManager.Instance.ScoreManager.OnScoreChanged -= ScoreChangeHandler;

            if (_currentPlayer != null && _currentPlayer.LiveComponent != null)
            {
                _currentPlayer.LiveComponent.OnCharacterHealthChange -= UpdateHealthVisual;
                _currentPlayer = null;
            }
        }

        private void UpdateHealthVisual(Character character)
        {
            int health = (int)character.LiveComponent.Health;
            int healthMax = character.LiveComponent.MaxHealth;

            healthText.text = health + "/" + healthMax;
            healthSlider.maxValue = healthMax;
            healthSlider.value = health;
        }

        private void ScoreChangeHandler(int score)
        {
            scoreText.text = score.ToString();
        }

        private void UpdateTimer()
        {
            var min = (int)(GameManager.Instance.GameTime / 60);
            var sec = (int)(GameManager.Instance.GameTime % 60);
            timerText.text = GetTime(min) + ":" + GetTime(sec);

            string GetTime(int value)
            {
                return value < 10 ? "0" + value : value.ToString();
            }
        }

        private void UpdateExperience(int value, int maxValue)
        {
            experienceSlider.maxValue = maxValue;
            experienceSlider.value = value;
        }

        private void Update()
        {
            UpdateTimer();
        }

        private void ApplyPortraitLayout()
        {
            CanvasScaler canvasScaler = GetComponent<CanvasScaler>();
            if (canvasScaler != null)
            {
                canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                canvasScaler.referenceResolution = new Vector2(1080, 1920);
                canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                canvasScaler.matchWidthOrHeight = 1f;
            }

            RectTransform healthRoot = healthSlider != null ? healthSlider.transform as RectTransform : null;
            if (healthRoot != null)
            {
                healthRoot.anchorMin = new Vector2(0f, 1f);
                healthRoot.anchorMax = new Vector2(0f, 1f);
                healthRoot.pivot = new Vector2(0f, 1f);
                healthRoot.anchoredPosition = new Vector2(48f, -72f);
                healthRoot.sizeDelta = new Vector2(360f, 72f);
            }

            RectTransform healthValueRect = healthText != null ? healthText.rectTransform : null;
            if (healthValueRect != null)
            {
                healthValueRect.anchorMin = new Vector2(0.5f, 0.5f);
                healthValueRect.anchorMax = new Vector2(0.5f, 0.5f);
                healthValueRect.pivot = new Vector2(0.5f, 0.5f);
                healthValueRect.anchoredPosition = Vector2.zero;
                healthValueRect.sizeDelta = new Vector2(260f, 48f);
            }

            RectTransform timerRoot = timerText != null ? timerText.rectTransform.parent as RectTransform : null;
            if (timerRoot != null)
            {
                timerRoot.anchorMin = new Vector2(1f, 1f);
                timerRoot.anchorMax = new Vector2(1f, 1f);
                timerRoot.pivot = new Vector2(1f, 1f);
                timerRoot.anchoredPosition = new Vector2(-48f, -52f);
                timerRoot.sizeDelta = new Vector2(280f, 84f);
            }

            RectTransform scoreRoot = scoreText != null ? scoreText.rectTransform.parent as RectTransform : null;
            if (scoreRoot != null)
            {
                scoreRoot.anchorMin = new Vector2(1f, 1f);
                scoreRoot.anchorMax = new Vector2(1f, 1f);
                scoreRoot.pivot = new Vector2(1f, 1f);
                scoreRoot.anchoredPosition = new Vector2(-48f, -150f);
                scoreRoot.sizeDelta = new Vector2(280f, 84f);
            }

            StickMover stickMover = GetComponentInChildren<StickMover>(true);
            if (stickMover != null)
            {
                RectTransform stickRoot = stickMover.GetComponent<RectTransform>();
                stickRoot.anchorMin = new Vector2(0.5f, 0f);
                stickRoot.anchorMax = new Vector2(0.5f, 0f);
                stickRoot.pivot = new Vector2(0.5f, 0.5f);
                stickRoot.anchoredPosition = new Vector2(0f, 240f);
                stickRoot.sizeDelta = new Vector2(320f, 320f);
            }
        }
    }
}
