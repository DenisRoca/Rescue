using System;
using UnityEngine;

// Decoració sense col·lisions, vinculada als marcs reals de la ruta i al seu culling.
public sealed class FitesRecorregut : MonoBehaviour
{
    [Serializable] public struct Fita
    {
        [Range(0, 1)] public float progres;
        public GameObject prefab;
        public Vector3 posicio;
        public Vector3 rotacio;
    }
    public CreaRiu recorregut;
    public Fita[] fites = Array.Empty<Fita>();
    private void Start()
    {
        if (recorregut == null || !recorregut.Preparat) return;
        foreach (Fita fita in fites)
        {
            if (fita.prefab == null) continue;
            int index = Mathf.Clamp(Mathf.RoundToInt(fita.progres * (recorregut.NombreSegments - 1)), 0, recorregut.NombreSegments - 1);
            GameObject obj = Instantiate(fita.prefab, recorregut.Segments[index], false);
            obj.transform.localPosition = fita.posicio;
            obj.transform.localRotation = Quaternion.Euler(fita.rotacio);
        }
    }
}
