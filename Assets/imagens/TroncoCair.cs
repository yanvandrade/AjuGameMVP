using UnityEngine;

public class TroncoCair : MonoBehaviour
{
    public bool cair = false;
    public float velocidade = 80f;

    void Update()
    {
        if (cair == true)
        {
            transform.Rotate(0, 0, velocidade * Time.deltaTime);
        }
    }
}