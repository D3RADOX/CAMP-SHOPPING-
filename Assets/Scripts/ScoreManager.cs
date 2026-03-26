using System;
using UnityEngine;

namespace VegasPinball
{
    public class ScoreManager : MonoBehaviour
    {
        public int Score { get; private set; }

        public event Action<int> ScoreChanged;

        public void AddScore(int amount)
        {
            Score = Mathf.Max(0, Score + amount);
            ScoreChanged?.Invoke(Score);
        }
    }
}
