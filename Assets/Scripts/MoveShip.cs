using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MoveShip : MonoBehaviour
{
    public float forwardSpeed, horizontalSpeed, verticalSpeed, maxHoritzontal, maxVertical;
    public InputAction moveAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();

        Vector3 velocity = input.x * horizontalSpeed * transform.right + input.y * verticalSpeed * transform.up;

        Vector3 pos = transform.position + velocity * Time.fixedDeltaTime;
        //check if the ship is out of bounds relative to the parent object, if so, clamp the position to the bounds
        if (transform.parent != null)
        {
            Vector3 localPos = transform.parent.InverseTransformPoint(pos);
            localPos.x = Mathf.Clamp(localPos.x, -maxHoritzontal, maxHoritzontal);
            localPos.y = Mathf.Clamp(localPos.y, -maxVertical-0.15f, maxVertical-0.15f);
            pos = transform.parent.TransformPoint(localPos);
        }

        transform.position = pos;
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
