using UnityEngine;

public class Atirar : MonoBehaviour
{
    // A câmera do seu Mini First Person Asset
    public Camera cam; 
    // A distância máxima que o seu tiro alcança
    public float alcance = 100f; 

    void Update()
    {
        // Agora detecta se o jogador apertou a barra de Espaço ("Jump")
        if (Input.GetButtonDown("Jump"))
        {
            DispararTiro();
        }
    }

    void DispararTiro()
    {
        // Cria uma variável para armazenar as informações do que o laser atingiu
        RaycastHit hit;

        // Lança o laser a partir do centro da câmera para a frente
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, alcance))
        {
            // Mostra no console o nome do objeto que você acertou
            Debug.Log("Você acertou: " + hit.transform.name);
        }
    }
}