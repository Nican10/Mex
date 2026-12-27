using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.SceneManagement;

public class gameManager : MonoBehaviour
{
    public static gameManager instance;

    public int vidas = 3;
    public int score = 0;
    public int scoreInicioDaFase = 0;

    public AudioSource musicaMenu;
    public AudioSource musicaFases;
    public AudioSource somBotoes;
    public AudioClip musicaDia;
    public AudioClip musicaTarde;
    public AudioClip musicaNoite;
    public AudioClip musicaBoss;
    public AudioClip musicaSecreta;

    private AudioClip musicaAtual;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;

            somBotoes.ignoreListenerPause = true;

            DontDestroyOnLoad(gameObject);

            SceneManager.sceneLoaded += AoCarregarCena;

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

    public void TocarMusicaFase(AudioClip musica)
    {
        if (musica == null) return;

        if (musicaAtual == musica & musicaFases.isPlaying)
            return; 

        musicaAtual = musica;
        musicaFases.clip = musica;
        musicaFases.Play();

    }

    public void PararMusicaFase()
    {
        musicaFases.Stop();
        musicaAtual = null;
    }

    private void verificarMusicaFase(string nomeCena)
    {
        if (nomeCena == "fase01" ||
            nomeCena == "fase02" ||
            nomeCena == "fase03")
        {
            TocarMusicaFase(musicaDia);
        }

        else if (nomeCena == "fase04" ||
            nomeCena == "fase05" ||
            nomeCena == "fase06")
        {
            TocarMusicaFase(musicaTarde);
        }

        else if (nomeCena == "fase07" ||
            nomeCena == "fase08" ||
            nomeCena == "fase09")
        {
            TocarMusicaFase(musicaNoite);
        }

        else if (nomeCena == "fase10")
        {
            TocarMusicaFase(musicaBoss);
        }

        else if(nomeCena =="fasesecreta")

        {
            TocarMusicaFase(musicaSecreta);
        }
        else
        {
            musicaFases.Stop();
            musicaAtual = null;
        }
    }

    private void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        verificarMusicaFase(cena.name);
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= AoCarregarCena;
        }
    }

}
