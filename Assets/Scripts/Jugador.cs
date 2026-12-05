using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Jugador : MonoBehaviour
{

    public int vides;
    public int escut;
    public GameObject textEscut;
    public float danyatTime;
    public Material materialDanyat;
    public InputAction moveAction;
    public float acceleracio, friccio, maxHoritzontalVel, maxVerticalVel, maxHoritzontalPos, maxVerticalPos;

    private int maxEscut;
    private Material materialNormal;
    private float danyatTimer;
    private Vector2 acc;
    private Vector3 velocitat;
    private float iniZ;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxEscut = escut;
        materialNormal = transform.GetChild(0).transform.GetChild(0).GetComponent<Renderer>().material;
        danyatTimer = 0f;
        acc.x = 0;
        acc.y = 0;
        velocitat = Vector3.zero;
        iniZ = transform.parent.InverseTransformPoint(transform.position).z;
        mostraEscut(escut);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();

        acc = input * acceleracio * Time.fixedDeltaTime;

        velocitat += acc.x * this.transform.right + acc.y * this.transform.up;

        if (velocitat.x > maxHoritzontalVel || velocitat.x > (maxHoritzontalPos - transform.localPosition.x)*10)
        {
            velocitat.x = Mathf.Min(maxHoritzontalVel, (maxHoritzontalPos - transform.localPosition.x)*10);
        }
        else if(velocitat.x < -maxHoritzontalVel || velocitat.x < (-maxHoritzontalPos - transform.localPosition.x)*10)
        {
            velocitat.x = Mathf.Max(-maxHoritzontalVel, (-maxHoritzontalPos - transform.localPosition.x)*10);
        }
        if(velocitat.y > maxVerticalVel || velocitat.y > (maxVerticalPos - transform.localPosition.y)*10)
        {
            velocitat.y = Mathf.Min(maxVerticalVel, (maxVerticalPos - transform.localPosition.y)*10);
        }
        else if(velocitat.y < -maxVerticalVel || velocitat.y < (-maxVerticalPos - transform.localPosition.y)*10)
        {
            velocitat.y = Mathf.Max(-maxVerticalVel, (-maxVerticalPos - transform.localPosition.y)*10);
        }

        Vector3 pos = transform.localPosition + velocitat * Time.fixedDeltaTime;
        pos.z = iniZ;
        transform.localPosition = pos;

        transform.localRotation = Quaternion.Euler(velocitat.y * -2, velocitat.x * 2, 0);

        velocitat *= friccio;

        if (danyatTimer > 0)
        {
            danyatTimer -= Time.fixedDeltaTime;
            if (danyatTimer <= 0)
            {
                transform.GetChild(0).transform.GetChild(0).GetComponent<Renderer>().material = materialNormal;
            }
        }
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Obstacle")
        {
            if (other.gameObject.TryGetComponent<DestrueixObstacle>(out var obstacle))
            {
                if (other.gameObject.transform.position.x < transform.position.x)
                {
                    obstacle.DestroyObstacle(false);
                    velocitat.x = maxHoritzontalVel;
                }
                else
                {
                    obstacle.DestroyObstacle(true);
                    velocitat.x = -maxHoritzontalVel;
                }
                Destroy(other.gameObject);
                perdEscut(10);
            }
        }
    }

    void perdEscut(int dany)
    {
        if (danyatTimer <= 0)
        {
            escut -= dany;
            if (escut <= 0)
            {
                --vides;
                if (vides <= 0)
                {
                    SceneManager.LoadScene("MainMenu");
                }
                else
                {
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                }
            }
            mostraEscut(escut);
            transform.GetChild(0).transform.GetChild(0).GetComponent<Renderer>().material = materialDanyat;
            danyatTimer = danyatTime;
        }
    }

    void recuperaEscut(int guany)
    {
        escut += guany;
        if (escut > maxEscut)
        {
            escut = maxEscut;
        }
        mostraEscut(escut);
    }

    void mostraEscut(int esc)
    {
        textEscut.GetComponent<TMPro.TextMeshProUGUI>().text = esc.ToString();
    }
}
