using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{

    [SerializeField] private int score;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private GameObject gameWinUI;

    bool isGameOver;

    void Start()
    {
        score = 0;
    }

  
    void Update()
    {
        
    }

    public void AddScore(int point)
    {
        score += point;
        UpdateScore();
    }

    public void UpdateScore()
    {
        scoreText.text = score.ToString();
    }

    public void RePlay()
    {
        isGameOver = false;
        score = 0;
        Time.timeScale = 1;
        SceneManager.LoadScene("Game");
    }

    public void GameOver()
    {
        score = 0;
        isGameOver = true;
        Time.timeScale = 0;
        gameOverUI.SetActive(true);

    }
    public void GameWin()
    {
        isGameOver = false;
        Time.timeScale = 0;
        gameWinUI.SetActive(true);
    }



}
