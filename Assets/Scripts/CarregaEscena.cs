using UnityEngine;

public class CarregaEscena : MonoBehaviour
{

    public void CarregarEscena(string escena)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(escena);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
