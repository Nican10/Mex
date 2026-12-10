using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class buff : MonoBehaviour
{
    public bool coletado;

    public AudioClip somBoost;

    private void OnTriggerEnter2D(Collider2D collision) 
    {
        if (collision.gameObject.CompareTag("Player") && !coletado)
        {
            coletado = true;

            AudioSource.PlayClipAtPoint(somBoost, transform.position);

            collision.GetComponent<controle>().buffAtivo = true;
            collision.GetComponent<controle>().Invoke("DesativarBuff", 6f);

            Destroy(gameObject);
        }
    }
}
