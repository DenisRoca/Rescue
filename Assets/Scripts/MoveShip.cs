using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MoveShip : MonoBehaviour
{
    public float forwardSpeed, acceleracio, friccio, maxHoritzontalVel, maxVerticalVel, maxHoritzontalPos, maxVerticalPos, offsetHoritzontal, offsetVertical;
    public InputAction moveAction;
    Vector2 acc;
    Vector3 velocitat;
    float iniZ;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        acc.x = 0;
        acc.y = 0;
        velocitat = Vector3.zero;
        iniZ = transform.parent.InverseTransformPoint(transform.position).z;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();

        acc = input * acceleracio * Time.fixedDeltaTime;

        velocitat += acc.x * this.transform.right + acc.y * this.transform.up;

        if (velocitat.x > maxHoritzontalVel || velocitat.x > (maxHoritzontalPos + offsetHoritzontal - transform.localPosition.x)*10)
        {
            velocitat.x = Mathf.Min(maxHoritzontalVel, (maxHoritzontalPos + offsetHoritzontal - transform.localPosition.x)*10);
        }
        else if(velocitat.x < -maxHoritzontalVel || velocitat.x < (-maxHoritzontalPos + offsetHoritzontal - transform.localPosition.x)*10)
        {
            velocitat.x = Mathf.Max(-maxHoritzontalVel, (-maxHoritzontalPos + offsetHoritzontal - transform.localPosition.x)*10);
        }
        if(velocitat.y > maxVerticalVel || velocitat.y > (maxVerticalPos + offsetVertical - transform.localPosition.y)*10)
        {
            velocitat.y = Mathf.Min(maxVerticalVel, (maxVerticalPos + offsetVertical - transform.localPosition.y)*10);
        }
        else if(velocitat.y < -maxVerticalVel || velocitat.y < (-maxVerticalPos + offsetVertical - transform.localPosition.y)*10)
        {
            velocitat.y = Mathf.Max(-maxVerticalVel, (-maxVerticalPos + offsetVertical - transform.localPosition.y)*10);
        }

        Vector3 pos = transform.localPosition + velocitat * Time.fixedDeltaTime;
        pos.z = iniZ;
        transform.localPosition = pos;

        transform.localRotation = Quaternion.Euler(velocitat.y * -2, velocitat.x * 2, 0);

        velocitat *= friccio;
    }

    private void OnCollisionEnter(Collision collision)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }
}
