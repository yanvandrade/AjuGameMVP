using UnityEngine;

public class TroncoCaindoTriggerZona : MonoBehaviour
{
    public TroncoCair tronco; // arraste aqui o tronco que já tem script

    public string playerTag = "Player";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag(playerTag))
        {
            Debug.Log("Player entrou no trigger!");
            if(tronco != null)
            {
                tronco.ActivateFall();
            }
            else
            {
                Debug.LogError("Tronco não atribuído no Trigger!");
            }
        }
    }
}