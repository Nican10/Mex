using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class trofeu : MonoBehaviour
{
    public GameObject trofeuVisual;

    public GameObject mensagemParabens;
public void IniciarRecompensa()
    {

        StartCoroutine(AtivarTrofeu());
    }
    
    IEnumerator AtivarTrofeu()
    {
        yield return new WaitForSeconds(1.1f);

        trofeuVisual.SetActive(true);
    }

    public void MostrarMensagem()
    {
        mensagemParabens.SetActive(true);
    }
}
