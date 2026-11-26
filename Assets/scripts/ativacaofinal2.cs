using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ativacaofinal2 : MonoBehaviour
{
    public controle jogador;
    public boss bossScript;
    public caixahit caixa;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jogador.controlesAtivos = false;
                
            bossScript.gameObject.SetActive(true);
            bossScript.IniciarEntrada();
            StartCoroutine(EsperarCaixa());
        }
    }

    private void IniciarBatalha()
    {
        jogador.controlesAtivos = true;
        bossScript.aguardandoInicio = true;
        bossScript.timerIntroducao = 2f;
        bossScript.batalhaIniciada = true;  
    }

    IEnumerator EsperarCaixa()
    {
        yield return new WaitUntil(() => caixa == null);

        IniciarBatalha();

        Destroy(gameObject);
    }
}
