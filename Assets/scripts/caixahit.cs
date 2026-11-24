using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class caixahit : MonoBehaviour
{
    private Animator anim;
    private bool foiAtingida = false;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (foiAtingida) return;

        if (collision.gameObject.CompareTag("Inimigo"))
        {
            foiAtingida = true;
            anim.Play("caixahit");
        }
    }
    public void DestruirCaixa()
    {
        Destroy(gameObject);
    }
}
