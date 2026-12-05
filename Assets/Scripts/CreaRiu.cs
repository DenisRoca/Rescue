using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Splines;


public class CreaRiu : MonoBehaviour
{

    public GameObject[] riuPrefabs;

    public GameObject[] obstaclePrefabs;

    public GameObject aiguaPrefab;

    public GameObject submari;

    public int segmentsInicials;

    public Vector3[] riu;

    public SplineContainer cami;

    public Vector3 offsetSub;

    private Vector3 pos, rot;

    private List<Transform> segments = new List<Transform>();
    private int idLlista;

    private Vector3 nextSegmentPos;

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
                Vector3 element = riu[i];
                if (j > 0) element.z = -1;
                creaSegment((int)element.x, ref pos, ref rot, segmentsAigua < segmentsInicials, (int)element.z);
                segmentsAigua++;
            }
        }
        cami.Spline.SetTangentMode(TangentMode.AutoSmooth);
        idLlista = segmentsInicials;
        nextSegmentPos = segments[idLlista].position;
    }

    void FixedUpdate()
    {
        if ((idLlista != segments.Count) && ((nextSegmentPos - submari.transform.position).magnitude < ((segmentsInicials-2)*12)))
        {
            mouSegment();
        }
    }

    void creaSegment(int tipus, ref Vector3 pos, ref Vector3 rot, bool aigua, int obstacle)
    {
        GameObject prefab = Instantiate(riuPrefabs[tipus]);
        prefab.transform.position = pos;
        prefab.transform.rotation = Quaternion.Euler(rot);
        prefab.transform.parent = transform;
        if (obstacle >= 0)
        {
            GameObject obstaclePrefab = Instantiate(obstaclePrefabs[obstacle]);
            obstaclePrefab.transform.parent = prefab.transform;
            obstaclePrefab.transform.localPosition = Vector3.zero;
            obstaclePrefab.transform.localRotation = Quaternion.identity;
        }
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
                    aiguaCube.transform.GetChild(0).GetComponent<AnimaAigua>().offset = Random.Range(0.7f, 1.3f) - k / 12f;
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
        segments.Add(prefab.transform);
    }



    void mouSegment()
    {
        Transform prefabTransform = segments[idLlista - segmentsInicials];

        GameObject cjtAigua = prefabTransform.GetChild(prefabTransform.childCount - 1).gameObject;
        cjtAigua.transform.parent = segments[idLlista];
        cjtAigua.transform.localPosition = Vector3.zero;
        cjtAigua.transform.localRotation = Quaternion.identity;

        prefabTransform.gameObject.SetActive(false);

        idLlista++;
        if(idLlista != segments.Count) nextSegmentPos = segments[idLlista].position;
    }
}
