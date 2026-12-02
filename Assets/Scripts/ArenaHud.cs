using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OrbitRoll
{
    public sealed class ArenaHud : MonoBehaviour
    {
        [SerializeField] private TMP_Text score;
        [SerializeField] private TMP_Text clock;
        [SerializeField] private Image clockFill;
        [SerializeField] private RectTransform clockFillRect;
        [SerializeField] private TMP_Text controls;
        [SerializeField] private GameObject result;
        [SerializeField] private TMP_Text resultTitle;
        [SerializeField] private TMP_Text resultDetail;
        [SerializeField] private Image resultAccent;

        private static readonly Color Normal = new Color32(102, 241, 219, 255);
        private static readonly Color Warning = new Color32(255, 151, 120, 255);
        private static readonly Color Paper = new Color32(233, 246, 242, 255);
        private int displayedSeconds = -1;

        public void SetScore(int collected, int total)
        {
            score.text = $"{collected:00} / {total:00}";
        }

        public void SetTime(float remaining, float limit)
        {
            clockFillRect.anchorMax = new Vector2(Mathf.Clamp01(remaining / limit), 1f);
            int seconds = Mathf.CeilToInt(remaining);
            if (seconds == displayedSeconds)
                return;

            displayedSeconds = seconds;
            clock.text = $"{seconds / 60:00}:{seconds % 60:00}";
            bool lowTime = seconds <= 10;
            clock.color = lowTime ? Warning : Paper;
            clockFill.color = lowTime ? Warning : Normal;
        }

        public void StartRound()
        {
            controls.text = "WASD / PANAH / STIK KIRI   |   R / START UNTUK ULANG";
        }

        public void ShowResult(string title, string detail, bool won)
        {
            resultTitle.text = title;
            resultDetail.text = detail;
            resultAccent.color = won ? Normal : Warning;
            result.SetActive(true);
        }
    }
}
