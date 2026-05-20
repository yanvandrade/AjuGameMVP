using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Fade Settings")]
    public Image fadeImage;         // Arraste a Image preta do Canvas aqui
    public float fadeSpeed = 1.5f;  // Velocidade do fade

    private void Start()
    {
        // Começa a cena com fade in (preto -> transparente)
        if(fadeImage != null)
        {
            fadeImage.color = new Color(0, 0, 0, 1); // começa preto
            fadeImage.raycastTarget = false;          // não bloqueia cliques
            StartCoroutine(FadeIn());
        }
    }

    // Chamado quando o player morre
    public void PlayerMorreu()
    {
        if(fadeImage != null)
        {
            fadeImage.raycastTarget = true; // bloqueia interações durante o fade out
            StartCoroutine(FadeAndRestart());
        }
        else
        {
            // Se não tiver imagem, apenas reinicia
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    // Fade in: preto -> transparente
    private IEnumerator FadeIn()
    {
        float alpha = 1f;
        while (alpha > 0f)
        {
            alpha -= Time.deltaTime * fadeSpeed;
            fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        fadeImage.color = new Color(0, 0, 0, 0);
        fadeImage.raycastTarget = false;
    }

    // Fade out: transparente -> preto + reinicia cena
    private IEnumerator FadeAndRestart()
    {
        float alpha = 0f;
        while (alpha < 1f)
        {
            alpha += Time.deltaTime * fadeSpeed;
            fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        // Recarrega a cena
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}