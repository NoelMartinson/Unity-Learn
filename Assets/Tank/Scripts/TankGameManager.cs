using System;
using System.Collections;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TankGameManager : MonoBehaviour
{
    [SerializeField] GameObject titlePanel;
    [SerializeField] GameObject gamePanel;
    [SerializeField] GameObject winPanel;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text finalScoreText;
    [SerializeField] bool debug = false;

    static TankGameManager instance;
    public static TankGameManager Instance 
    { 
        get
        {
            if (instance == null) instance = FindFirstObjectByType<TankGameManager>();
            return instance;
        }
    }

    public int Score { get; set; } = 0;

    void Start()
    {
        Time.timeScale = (debug) ? 1.0f : 0.0f;
        titlePanel.SetActive(!debug);
        gamePanel.SetActive(false);
    }

    void Update()
    {
        scoreText.text = Score.ToString("00000");   
    }

    public void OnGameStart()
    {
        print("start game");
        titlePanel.SetActive(false);
        gamePanel.SetActive(true);
        Time.timeScale = 1.0f;
    }

    public void OnGameWin()
    {
        winPanel.SetActive(true);
        //finalScoreText.text = ;
        Time.timeScale = 0.0f;
    }

    public void EndGame()
    {
       Application.Quit();
       EditorApplication.isPlaying = false;
    }

    public void OnPlayerDeath()
    {
        StartCoroutine(ResetGameCR(2.0f));
    }

    IEnumerator ResetGameCR(float time)
    {
        yield return new WaitForSeconds(time);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
