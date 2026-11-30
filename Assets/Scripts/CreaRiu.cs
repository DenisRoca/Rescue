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

    private Vector3 pos, rot;

    private List<GameObject> segments = new List<GameObject>();
    private int idLlista;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake() //Awake millor perque es crida abans que Start
    {
        Destroy(this.transform.GetChild(0).gameObject);

        pos = transform.position;
        rot = transform.rotation.eulerAngles;
        int segmentsAigua = 0;
        for (int i = 0; i < riu.Length; i++)
        {
            for (int j = 0; j < riu[i].y; j++)
            {
                Vector2 element = riu[i];
                creaSegment((int)element.x, ref pos, ref rot, segmentsAigua < segmentsInicials);
                segmentsAigua++;
            }
        }
        cami.Spline.SetTangentMode(TangentMode.AutoSmooth);
        idLlista = segmentsInicials;
    }

    // Update is called once per frame
    void Update()
    {
        if ((idLlista != segments.Count) && ((segments[idLlista].transform.position - submari.transform.position).magnitude < ((segmentsInicials-2)*12)))
        {
            mouSegment();
        }
    }

    void creaSegment(int tipus, ref Vector3 pos, ref Vector3 rot, bool aigua)
    {
        GameObject prefab = Instantiate(riuPrefabs[tipus]);
        prefab.transform.position = pos;
        prefab.transform.rotation = Quaternion.Euler(rot);
        prefab.transform.parent = transform;
        prefab.GetComponent<DestrueixRiu>().destructor = submari;
        if (aigua)
        {
            GameObject cjtAigua = new GameObject();
            cjtAigua.transform.parent = prefab.transform;
            cjtAigua.transform.localPosition = Vector3.zero;
            cjtAigua.transform.localRotation = Quaternion.identity;

            //Superfície d'aigua
            for (int j = 0; j < 5; j++)
            {
                for (int k = 0; k < 12; k++)
                {
                    GameObject aiguaCube = Instantiate(aiguaPrefab);
                    aiguaCube.transform.rotation = prefab.transform.rotation;
                    aiguaCube.transform.position = pos + (-2 + j) * 2 * prefab.transform.right + 5 * prefab.transform.up + k * prefab.transform.forward;
                    aiguaCube.transform.GetChild(0).GetComponent<Animator>().Play("aigua", 0, Random.Range(0.7f, 1.3f) - k / 12f);
                    aiguaCube.transform.parent = cjtAigua.transform;
                }
            }
        }

        //Actualitzar pos i rot
        pos = prefab.transform.GetChild(0).transform.position;
        rot = prefab.transform.GetChild(0).transform.rotation.eulerAngles;

        //Afegir knot al spline
        Vector3 tangent = (pos - prefab.transform.position).normalized;
        cami.Spline.Add(new BezierKnot(prefab.transform.position + offsetSub));

        //Afegir a la llista de segments
        segments.Add(prefab);
    }



    void mouSegment()
    {
        GameObject prefab = segments[idLlista - segmentsInicials];

        GameObject cjtAigua = prefab.transform.GetChild(prefab.transform.childCount - 1).gameObject;
        cjtAigua.transform.parent = segments[idLlista].transform;
        cjtAigua.transform.localPosition = Vector3.zero;
        cjtAigua.transform.localRotation = Quaternion.identity;

        idLlista++;
    }
}
