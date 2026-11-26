using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ativacaofinal1 : MonoBehaviour
{
    public GameObject spike;
    public GameObject bandeira;
    public controle jogador;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jogador.controlesAtivos = false;
            spike.SetActive(true);

            StartCoroutine(EsperarBandeira());
        }
    }

    IEnumerator EsperarBandeira()
    {
        yield return new WaitUntil(() => bandeira == null);

        jogador.controlesAtivos = true;

        Destroy(gameObject);
    }
}
