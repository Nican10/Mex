using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class vidaDoInimigo : MonoBehaviour
{
    public int vida = 100;

    Animator anim;

    public bool tomandoDano;

    public string animacaoHit;

    public AudioClip somDano;
    
    private void Start()
    {
        anim = GetComponentInChildren<Animator>();       
    }

    public void ReceberDano(int dano)
    {
        tomandoDano = true;

        AudioSource.PlayClipAtPoint(somDano, transform.position);

        anim.Play(animacaoHit);

        vida -= dano;

        Debug.Log("Vida do Inimigo: " + vida);

        Invoke("PararDano", 1f);

        if( vida <= 0 )
        {
            tomandoDano = true;
                       
            GetComponent<inimigoPatrulha>().enabled = false;

            MudarLayer(transform, LayerMask.NameToLayer("MobMorto"));

            anim.Play(animacaoHit);
                        
            Destroy(gameObject, 1f);
        }
    }

    void PararDano()
    {
        tomandoDano = false;
    }
   
    void MudarLayer(Transform objeto, int layer)
    {
        objeto.gameObject.layer = layer; 

        foreach (Transform filho in objeto)
        {
            MudarLayer(filho, layer);
        }
    }

}
