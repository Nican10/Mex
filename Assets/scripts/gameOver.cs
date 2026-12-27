using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gameOver : MonoBehaviour
{
    public GameObject gameOverPanel;
    public GameObject restartButton;

    public AudioSource audioSource;
    public AudioClip musicaGameOver;

    public void MostrarGameOver()
    {
        gameManager.instance.PararMusicaFase();

        gameOverPanel.SetActive(true);

        audioSource.clip = musicaGameOver;
        audioSource.loop = true;
        audioSource.Play();

    }

    public void DesativarRestart()
    {
        restartButton.SetActive(false);         
    }
    public void Restart()
    {
        Time.timeScale = 1f;
        gameManager.instance.RestaurarScoreInicioDaFase();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void Sair()
    {
        gameManager.instance.TocarMusica();
        SceneManager.LoadScene("menu");
      
    }
}
