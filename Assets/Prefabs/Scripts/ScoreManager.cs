using System.Collections;
using UnityEngine;
using TMPro;
public class ScoreManager : MonoBehaviour
{
    private float MainScore;
    public float deductScore;
    private float highScore;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private TextMeshProUGUI comboText;
    [SerializeField] private float textSpeed;
    private float comboNumber = 1f;
    [SerializeField] private bool resetScore;
    private void Start()
    {
        highScore = PlayerPrefs.GetFloat("HighScore", 0);
        highScoreText.text = highScore.ToString("F2");
    }
    private void Update()
    {
        if(resetScore)
        {
            ResetHighScore();
            resetScore = false;
        }
    }
    public IEnumerator UpScore(float plusScore,bool combo)
    {
        if(combo)
        {
            comboNumber += 1f;
            deductScore += plusScore * comboNumber;
            comboText.text = comboNumber.ToString() +"x";
        }
        else
        {
            deductScore += plusScore;
        }

        while (!Mathf.Approximately(MainScore, deductScore))
        {
            if (MainScore > deductScore)
            {
                MainScore = Mathf.Floor(deductScore);
                break;
            }
            MainScore += textSpeed * Time.deltaTime;
            if (Mathf.Abs(MainScore - deductScore) < 0.03f)
            {
                MainScore = deductScore;
                break;
            }
            if (MainScore > highScore)
            {
                highScore = MainScore;
                PlayerPrefs.SetFloat("HighScore", highScore);
                highScoreText.text = highScore.ToString("F2");
            }
            scoreText.text = MainScore.ToString("F2");
            yield return null;
        }
        if (MainScore > highScore)
        {
            highScore = MainScore;
            PlayerPrefs.SetFloat("HighScore", highScore);
            highScoreText.text = highScore.ToString("F2");
        }
        comboNumber = 1f;
        comboText.text = comboNumber.ToString() + "x";
        MainScore = deductScore;
        scoreText.text = MainScore.ToString("F2");
    }
    public void ResetHighScore()
    {
        PlayerPrefs.DeleteKey("HighScore");
        highScore = 0;
        highScoreText.text = highScore.ToString("F2");
    }
}