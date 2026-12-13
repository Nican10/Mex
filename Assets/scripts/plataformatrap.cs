using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class plataformatrap : MonoBehaviour
{
    private Animator anim;

    private bool ativou;

    public float tempo;

    public AudioClip somHelice;

    void Start()
    {
        anim = GetComponent<Animator>();
        AudioSource.PlayClipAtPoint(somHelice, transform.position);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !ativou)
        {
            ativou = true;

            anim.Play("plataformasumindo");

            Destroy(gameObject, tempo);
        }
    }
}
