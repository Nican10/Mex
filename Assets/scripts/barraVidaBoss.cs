using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class barraVidaBoss : MonoBehaviour
{

    public  Image imagemVida;
    public CanvasGroup canvasGroup;

    public float duracaoEntrada = 1f;

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        canvasGroup.alpha = 0f;
        rectTransform.localScale = new Vector3 (0.1f, 1f, 1f );

        imagemVida.fillAmount = 1f;
    }
    
    public void Mostrar()
    {
        StopAllCoroutines();
        StartCoroutine(AnimarEntrada());
    }

    IEnumerator AnimarEntrada()
    {
        float tempo = 0f;

        Vector3 escalaInicial = new Vector3(0.1f, 1f, 1f);
        Vector3 escalaFinal = Vector3.one;

        while(tempo < duracaoEntrada)
        {
            tempo += Time.deltaTime;

            float progresso = Mathf.Clamp01(tempo / duracaoEntrada);
            float suavizacao = Mathf.SmoothStep(0f, 1f, progresso);

            canvasGroup.alpha = suavizacao;
            rectTransform.localScale = Vector3.Lerp(escalaInicial, escalaFinal, suavizacao);

            yield return null;
        }

        canvasGroup.alpha = 1f;
        rectTransform.localScale = escalaFinal;
    }

    public void AtualizarVida(float vidaAtual, float vidaMaxima)
    {
        imagemVida.fillAmount = Mathf.Clamp01(vidaAtual / vidaMaxima);
    }

}
