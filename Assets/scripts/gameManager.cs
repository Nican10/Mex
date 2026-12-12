using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class gameManager : MonoBehaviour
{
    public static gameManager instance;

    public int vidas = 3;
    public int score = 0;
    public int scoreInicioDaFase = 0;

    public AudioSource musicaMenu;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            musicaMenu.Play();
        }
        else
        {
            Destroy(gameObject);
        }

    }

    public void pararMusica()
    {
        musicaMenu.Stop();
    }

    public void ResetarJogo()
    {
        vidas = 3;
        score = 0;
    }
    public void RestaurarScoreInicioDaFase()
    {
        score = scoreInicioDaFase;
    }

    public void EntrarNaFase()
    {
        scoreInicioDaFase = score;
    }

    public void TocarMusica()
    {
        if(!musicaMenu.isPlaying)
        {
            musicaMenu.Play();
        }
    }
    
}
