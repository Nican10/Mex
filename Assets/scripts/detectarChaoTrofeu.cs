using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class detectarChaoTrofeu : MonoBehaviour
{
    public trofeu gerenciador;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Chao"))
        {
            GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;

            gerenciador.MostrarMensagem();
        }
    }
}
