using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Splines;


public class CreaRiu : MonoBehaviour
{

    public GameObject[] riuPrefabs;

    public GameObject aiguaPrefab;

    public GameObject submari;

    public int segmentsInicials;

    public Vector2[] riu;

    public SplineContainer cami;

    public Vector3 offsetSub;

    private int seguentSegment = 0;
    private Vector3 pos, rot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake() //Awake millor perque es crida abans que Start
    {

        pos = transform.position;
        rot = transform.rotation.eulerAngles;
        for(seguentSegment = 0; seguentSegment < segmentsInicials; seguentSegment++)
        //foreach (Vector2 element in riu)
        {
            Vector2 element = riu[seguentSegment];
            for (int i = 0; i < element.y; i++)
            {
                /*    //Crear prefab
                    GameObject prefab = Instantiate(riuPrefabs[(int)element.x]);
                    prefab.transform.position = pos;
                    prefab.transform.rotation = Quaternion.Euler(rot);
                    prefab.transform.parent = transform;

                    //Superfície d'aigua
                    for(int j = 0; j < 11; j++)
                    {
                        for(int k = 0; k < 12; k++)
                        {
                            GameObject aiguaCube = Instantiate(aiguaPrefab);
                            aiguaCube.transform.position = pos + (-5 + j)*prefab.transform.right + 5*prefab.transform.up + k*prefab.transform.forward;
                            aiguaCube.transform.parent = prefab.transform;
                        }
                    }

                    //Actualitzar pos i rot
                    pos = prefab.transform.GetChild(0).transform.position;
                    rot = prefab.transform.GetChild(0).transform.rotation.eulerAngles;

                    //Afegir knot al spline
                    Vector3 tangent = (pos - prefab.transform.position).normalized;
                    cami.Spline.Add(new BezierKnot(prefab.transform.position + offsetSub));*/
                creaSegment((int)element.x, ref pos, ref rot);
            }
        }
        cami.Spline.SetTangentMode(TangentMode.AutoSmooth);
    }

    // Update is called once per frame
    void Update()
    {
        if((pos - submari.transform.position).magnitude < 230 && seguentSegment != riu.Length)
        {
            Vector2 element = riu[seguentSegment];
            for (int i = 0; i < element.y; i++)
                creaSegment((int)element.x, ref pos, ref rot);
            seguentSegment++;
            cami.Spline.SetTangentMode(TangentMode.AutoSmooth);
        }
    }

    void creaSegment(int tipus, ref Vector3 pos, ref Vector3 rot)
    {
        GameObject prefab = Instantiate(riuPrefabs[tipus]);
        prefab.transform.position = pos;
        prefab.transform.rotation = Quaternion.Euler(rot);
        prefab.transform.parent = transform;

        //Superfície d'aigua
        for (int j = 0; j < 11; j++)
        {
            for (int k = 0; k < 12; k++)
            {
                GameObject aiguaCube = Instantiate(aiguaPrefab);
                aiguaCube.transform.position = pos + (-5 + j) * prefab.transform.right + 5 * prefab.transform.up + k * prefab.transform.forward;
                aiguaCube.transform.GetChild(0).GetComponent<Animator>().Play("aigua", 0, Random.Range(0.7f, 1.3f) - k/12f);
                aiguaCube.transform.parent = prefab.transform;
            }
        }

        //Actualitzar pos i rot
        pos = prefab.transform.GetChild(0).transform.position;
        rot = prefab.transform.GetChild(0).transform.rotation.eulerAngles;

        //Afegir knot al spline
        Vector3 tangent = (pos - prefab.transform.position).normalized;
        cami.Spline.Add(new BezierKnot(prefab.transform.position + offsetSub));
    }

}
