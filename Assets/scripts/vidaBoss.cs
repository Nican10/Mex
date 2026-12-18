using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class vidaBoss : MonoBehaviour
{
    public barraVidaBoss barra;
    public int vidaMaxima = 10000;

    public int vida = 10000;

    Animator anim;

    public bool vulneravel = false;

    public float tempoVulneravel;

    public GameObject[] serras;

    public trofeu gerenciadorVitoria;

    
    private void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }

    public void ReceberDano(int dano)
    {
        if (!vulneravel)
        {
            return;
        }

        anim.Play("bosshit");

        vida -= dano;
        vida = Mathf.Max(0, vida);

        barra.AtualizarVida(vida, vidaMaxima);

        Debug.Log("Vida do Boss: " + vida);
        
        if (vida <= 0)
        {
            foreach(GameObject serra in serras)
            {
                serra.SetActive(false);
            }

            GetComponent<boss>().enabled = false;

            anim.Play("bossdie");

            gerenciadorVitoria.IniciarRecompensa();

            Destroy(gameObject, 1f);
        }

    }   

    public void AtivarVulnerabilidade()
    {
        if (vulneravel)
        {
            return;
        }
        vulneravel = true;

        Debug.Log("Boss vulnerável");

        
        Invoke(nameof(DesativarVulnerabilidade), tempoVulneravel);

        
    }

    void DesativarVulnerabilidade()
    {
        vulneravel = false;

        Debug.Log("Boss protegido novamente");
    }

}
