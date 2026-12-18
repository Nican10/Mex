using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ativacaofinal2 : MonoBehaviour
{
    public controle jogador;
    public boss bossScript;
    public caixahit caixa;
    public barraVidaBoss barra;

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

        barra.Mostrar();
        bossScript.GetComponent<vidaBoss>().barra = barra;
    }

    IEnumerator EsperarCaixa()
    {
        yield return new WaitUntil(() => caixa == null);

        IniciarBatalha();

        Destroy(gameObject);
    }
}
