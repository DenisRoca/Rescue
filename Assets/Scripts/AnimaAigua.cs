using UnityEngine;
using Unity.Mathematics;

public class AnimaAigua : MonoBehaviour
{

    public float offset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void FixedUpdate()
    {
        transform.localPosition = Mathf.Sin(offset*2*math.PI) * 0.2f * Vector3.up;
        offset += Time.fixedDeltaTime;
    }
}
