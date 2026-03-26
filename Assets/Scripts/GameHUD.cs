using UnityEngine;
using UnityEngine.UI;

namespace VegasPinball
{
    public class GameHUD : MonoBehaviour
    {
        private Text scoreText;

        private void Start()
        {
            ScoreManager scoreManager = GetComponent<ScoreManager>();

            var canvasGo = new GameObject("UI_Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.AddComponent<GraphicRaycaster>();

            var panel = new GameObject("TopBar");
            panel.transform.SetParent(canvasGo.transform, false);
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(0f, 90f);
            rect.anchoredPosition = Vector2.zero;

            var panelImage = panel.AddComponent<Image>();
            panelImage.color = new Color(0f, 0f, 0f, 0.45f);

            var scoreObj = new GameObject("ScoreText");
            scoreObj.transform.SetParent(panel.transform, false);
            var scoreRect = scoreObj.AddComponent<RectTransform>();
            scoreRect.anchorMin = new Vector2(0.5f, 0.5f);
            scoreRect.anchorMax = new Vector2(0.5f, 0.5f);
            scoreRect.sizeDelta = new Vector2(520f, 80f);

            scoreText = scoreObj.AddComponent<Text>();
            scoreText.alignment = TextAnchor.MiddleCenter;
            scoreText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            scoreText.fontSize = 44;
            scoreText.color = new Color(1f, 0.86f, 0.25f);
            scoreText.text = "SCORE 000000";

            var hintObj = new GameObject("HintText");
            hintObj.transform.SetParent(panel.transform, false);
            var hintRect = hintObj.AddComponent<RectTransform>();
            hintRect.anchorMin = new Vector2(1f, 0.5f);
            hintRect.anchorMax = new Vector2(1f, 0.5f);
            hintRect.pivot = new Vector2(1f, 0.5f);
            hintRect.anchoredPosition = new Vector2(-24f, 0f);
            hintRect.sizeDelta = new Vector2(360f, 80f);

            var hintText = hintObj.AddComponent<Text>();
            hintText.alignment = TextAnchor.MiddleRight;
            hintText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            hintText.fontSize = 20;
            hintText.color = new Color(0.35f, 0.8f, 1f);
            hintText.text = "SPACE: Launch  |  ← →: Flippers  |  R: Reset";

            if (scoreManager != null)
            {
                scoreManager.ScoreChanged += HandleScoreChanged;
                HandleScoreChanged(0);
            }
        }

        private void HandleScoreChanged(int score)
        {
            scoreText.text = $"SCORE {score:000000}";
        }
    }
}
