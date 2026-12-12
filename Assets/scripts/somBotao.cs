using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class somBotao : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public AudioClip somMenu;

    public void OnPointerEnter(PointerEventData eventData)
    {
        TocarSom();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        TocarSom();
    }

    void TocarSom()
    {
        if (gameManager.instance != null)
        {
            gameManager.instance.musicaMenu.PlayOneShot(somMenu);
        }
    }

}
