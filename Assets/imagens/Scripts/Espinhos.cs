using UnityEngine;

public class Espinhos : MonoBehaviour
{
    private bool morreu = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (morreu) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            morreu = true;

            // desativa o jogador
            collision.gameObject.SetActive(false);

            // procura o GameManager na cena
            GameManager gm = Object.FindFirstObjectByType<GameManager>();

            if (gm != null)
            {
                gm.PlayerMorreu();
            }
            else
            {
                Debug.LogError("GameManager não encontrado na cena!");
            }
        }
    }
}