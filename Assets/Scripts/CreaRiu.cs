using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Splines;


public class CreaRiu : MonoBehaviour
{

    public GameObject[] riuPrefabs;

    public Vector2[] riu;

    public SplineContainer cami;

    public Vector3 offsetSub;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {

        Vector3 pos = transform.position;
        Vector3 rot = transform.rotation.eulerAngles;
        foreach (Vector2 element in riu)
        {
            for (int i = 0; i < element.y; i++)
            {
                //Crear prefab
                GameObject prefab = Instantiate(riuPrefabs[(int)element.x]);
                prefab.transform.position = pos;
                prefab.transform.rotation = Quaternion.Euler(rot);
                prefab.transform.parent = transform;

                //Actualitzar pos i rot
                pos = prefab.transform.GetChild(0).transform.position;
                rot = prefab.transform.GetChild(0).transform.rotation.eulerAngles;

                //Afegir knot al spline
                Vector3 tangent = (pos - prefab.transform.position).normalized;
                cami.Spline.Add(new BezierKnot(prefab.transform.position + offsetSub));
            }
        }
        cami.Spline.SetTangentMode(TangentMode.AutoSmooth);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
