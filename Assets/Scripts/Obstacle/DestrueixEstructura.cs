using UnityEngine;

public class DestrueixPont : MonoBehaviour, DestrueixObstacle
{

    public GameObject[] trossos;


    public void DestroyObstacle(bool esquerra)
    {
        for (int i = 0; i < trossos.Length; i++)
        {
            Rigidbody rb = trossos[i].GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                if (esquerra) rb.AddForce(transform.forward * 1500f + 600f * transform.right + (i - (trossos.Length - 1) / 2f) * 200f * transform.up);
                else rb.AddForce(transform.forward * 1500f - 600f * transform.right + (i - (trossos.Length - 1) / 2f) * 200f * transform.up);
                rb.AddTorque(transform.up * 100f + (i - (trossos.Length - 1) / 2f) * transform.right * 100f);
            }
        }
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
