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
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private TMP_Text experienceText;
        [Space] [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text scoreText;

        private Character _currentPlayer;


        protected override void OpenStart()
        {
            base.OpenStart();
            ApplyPortraitLayout();
            EnsureProgressionTexts();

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
            GameManager.Instance.ProgressionManager.OnProgressChanged += UpdateProgressionVisual;

            UpdateProgressionVisual();
            UpdateTimer();
        }

        protected override void CloseStart()
        {
            base.CloseStart();

            GameManager.Instance.ScoreManager.OnScoreChanged -= ScoreChangeHandler;
            GameManager.Instance.ProgressionManager.OnProgressChanged -= UpdateProgressionVisual;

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

        private void UpdateProgressionVisual()
        {
            ProgressionManager progressionManager = GameManager.Instance.ProgressionManager;
            if (progressionManager == null)
                return;

            if (levelText != null)
                levelText.text = "LV " + progressionManager.CurrentLevel;

            if (progressionManager.IsMaxLevel)
            {
                if (experienceSlider != null)
                {
                    experienceSlider.maxValue = 1;
                    experienceSlider.value = 1;
                }

                if (experienceText != null)
                    experienceText.text = "MAX";

                return;
            }

            int currentValue = progressionManager.ExperienceIntoCurrentLevel;
            int maxValue = progressionManager.ExperienceRequiredForNextLevel;
            if (experienceSlider != null)
            {
                experienceSlider.maxValue = Mathf.Max(1, maxValue);
                experienceSlider.value = Mathf.Clamp(currentValue, 0, experienceSlider.maxValue);
            }

            if (experienceText != null)
                experienceText.text = progressionManager.CurrentExperience + "/" + progressionManager.NextLevelRequiredExperience;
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

            RectTransform experienceRoot = experienceSlider != null ? experienceSlider.transform as RectTransform : null;
            if (experienceRoot != null)
            {
                experienceRoot.anchorMin = new Vector2(0.5f, 1f);
                experienceRoot.anchorMax = new Vector2(0.5f, 1f);
                experienceRoot.pivot = new Vector2(0.5f, 1f);
                experienceRoot.anchoredPosition = new Vector2(0f, -56f);
                experienceRoot.sizeDelta = new Vector2(420f, 56f);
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

        private void EnsureProgressionTexts()
        {
            if (experienceSlider == null)
                return;

            TMP_FontAsset fontAsset = timerText != null ? timerText.font : healthText != null ? healthText.font : null;
            Material fontMaterial = timerText != null ? timerText.fontSharedMaterial : healthText != null ? healthText.fontSharedMaterial : null;

            if (levelText == null)
            {
                levelText = CreateProgressionText("LevelText", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(12f, -8f), TextAlignmentOptions.TopLeft, fontAsset, fontMaterial);
            }

            if (experienceText == null)
            {
                experienceText = CreateProgressionText("ExperienceText", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-12f, -8f), TextAlignmentOptions.TopRight, fontAsset, fontMaterial);
            }
        }

        private TMP_Text CreateProgressionText(
            string objectName,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            TextAlignmentOptions alignment,
            TMP_FontAsset fontAsset,
            Material fontMaterial)
        {
            GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(experienceSlider.transform, false);

            RectTransform rectTransform = textObject.GetComponent<RectTransform>();
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.pivot = pivot;
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = new Vector2(180f, 36f);

            TextMeshProUGUI tmpText = textObject.GetComponent<TextMeshProUGUI>();
            tmpText.font = fontAsset;
            tmpText.fontSharedMaterial = fontMaterial;
            tmpText.fontSize = timerText != null ? timerText.fontSize * 0.75f : 28f;
            tmpText.color = timerText != null ? timerText.color : Color.white;
            tmpText.alignment = alignment;
            tmpText.raycastTarget = false;

            return tmpText;
        }
    }
}
