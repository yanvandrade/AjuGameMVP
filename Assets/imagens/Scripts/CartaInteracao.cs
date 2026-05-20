using UnityEngine;
using System.Collections;

public class CartaInteracao : MonoBehaviour
{
    public GameObject cartaUI;
    public GameObject textoInteracao; // 👈 NOVO
    public string playerTag = "Player";
    public float tempoVisivel = 8f;

    private bool playerPerto = false;

    void Update()
    {
        if(playerPerto && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(MostrarCarta());
        }
    }

    IEnumerator MostrarCarta()
    {
        cartaUI.SetActive(true);
        yield return new WaitForSeconds(tempoVisivel);
        cartaUI.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag(playerTag))
        {
            playerPerto = true;
            textoInteracao.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag(playerTag))
        {
            playerPerto = false;
            textoInteracao.SetActive(false);
        }
    }
}