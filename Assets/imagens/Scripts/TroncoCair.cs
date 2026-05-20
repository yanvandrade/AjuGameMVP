using UnityEngine;
using System.Collections;

public class TroncoCair : MonoBehaviour
{
    [Header("Configurações do tronco")]
    public float delayBeforeFall = 0.3f;
    public float gravidadeQueda = 15f;
    public string playerTag = "Player";
    public float shakeDuration = 0.5f;   // duração do efeito de balanço
    public float shakeMagnitude = 0.2f;  // amplitude do balanço

    private Rigidbody2D rb;
    private bool hasFallen = false;
    private GameManager gameManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        gameManager = FindAnyObjectByType<GameManager>();
        if(gameManager == null)
        {
            Debug.LogError("GameManager não encontrado!");
        }
    }

    // Chamado pelo trigger
    public void ActivateFall()
    {
        if(!hasFallen)
        {
            hasFallen = true;
            StartCoroutine(ShakeAndFall());
        }
    }

    // Coroutine com balanço antes de cair
    private IEnumerator ShakeAndFall()
    {
        Vector3 startPos = transform.position;
        float timer = 0f;

        // efeito de balanço
        while(timer < shakeDuration)
        {
            float xOffset = Mathf.Sin(timer * 20f) * shakeMagnitude;
            transform.position = startPos + new Vector3(xOffset, 0f, 0f);
            timer += Time.deltaTime;
            yield return null;
        }

        // reset posição antes de cair
        transform.position = startPos;

        // cai de verdade
        rb.gravityScale = gravidadeQueda;
        rb.freezeRotation = false;
        Debug.Log("Tronco caiu!");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag(playerTag))
        {
            Debug.Log("Player atingido pelo tronco!");
            if(gameManager != null)
            {
                gameManager.PlayerMorreu();
            }
        }
    }
}