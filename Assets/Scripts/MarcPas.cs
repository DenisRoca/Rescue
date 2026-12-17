using System.Collections.Generic;
using UnityEngine;

// Abertura real. Les quatre barres comparteixen un únic cop per passada del jugador.
public sealed class MarcPas : MonoBehaviour
{
    public Vector2 centre, obertura = new Vector2(3.2f,2.4f);
    [Min(.1f)] public float gruix=1.2f;
    [HideInInspector] public int versioGeometria;
    public float profunditat = 6;
    private Jugador observat;
    private MeshFilter[] peces;
    private Collider[] barres;
    private void Awake(){barres=GetComponentsInChildren<Collider>();}
    private void FixedUpdate()
    {
        var sessio=SessioPartida.Instancia;var j=sessio.JugadorActual;
        if(!sessio.PermetControl||j==null||afectats.Contains(j))return;
        Vector3 p=transform.InverseTransformPoint(j.transform.position);
        if(Mathf.Abs(p.z-profunditat)>4||Mathf.Abs(p.x-centre.x)>5)return;
        if (j != observat)
        {
            observat = j;
            var cos = new List<MeshFilter>(j.Visual.GetComponentsInChildren<MeshFilter>(true));
            foreach (var motor in j.Visual.GetComponentsInChildren<PropulsioVisual>(true))
                if (motor.flama != null) cos.Remove(motor.flama.GetComponent<MeshFilter>());
            peces = cos.ToArray();
        }
        // Comprovem cada peça contra cada barra en coordenades de la barra.
        // Així ni un extrem llunyà ni l'espai entre ales fan gran tot el vehicle.
        foreach (var c in barres)
        {
            if (!(c is BoxCollider barra) || !c.enabled) continue;
            var limit = new Bounds(barra.center, barra.size);
            var inversa = barra.transform.worldToLocalMatrix;
            foreach (var f in peces)
            {
                if (f.sharedMesh == null || !f.TryGetComponent(out Renderer r) || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                var mat = inversa * f.transform.localToWorldMatrix;
                var b = f.sharedMesh.bounds;
                var extensio = Absolut(mat.MultiplyVector(Vector3.right * b.extents.x))
                    + Absolut(mat.MultiplyVector(Vector3.up * b.extents.y))
                    + Absolut(mat.MultiplyVector(Vector3.forward * b.extents.z));
                if (!limit.Intersects(new Bounds(mat.MultiplyPoint3x4(b.center), extensio * 2))) continue;
                if (f.sharedMesh.isReadable && !TocaBarra(f.sharedMesh, mat, limit)) continue;
                j.ContactarObstacle(c);
                return;
            }
        }
    }

    // En girar l'avió, les cantonades buides de la caixa d'una ala poden entrar a la barra.
    // Una segona passada acota cada triangle només quan les caixes se solapen.
    private readonly List<Vector3> punts = new List<Vector3>();
    private readonly List<int> indexs = new List<int>();
    private bool TocaBarra(Mesh m, Matrix4x4 mat, Bounds barra)
    {
        m.GetVertices(punts);
        for (int i=0;i<punts.Count;i++) punts[i]=mat.MultiplyPoint3x4(punts[i]);
        for (int k=0;k<m.subMeshCount;k++)
        {
            m.GetTriangles(indexs,k);
            for (int i=0;i<indexs.Count;i+=3)
            {
                var triangle = new Bounds(punts[indexs[i]],Vector3.zero);
                triangle.Encapsulate(punts[indexs[i+1]]);
                triangle.Encapsulate(punts[indexs[i+2]]);
                if (triangle.Intersects(barra)) return true;
            }
        }
        return false;
    }

    private static Vector3 Absolut(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
    private readonly HashSet<Jugador> afectats = new HashSet<Jugador>();
    public Vector3 CentreMon => transform.TransformPoint(new Vector3(centre.x,centre.y,profunditat));
    public bool IntentarDany(Jugador jugador, int dany, Vector3 origen)
    {
        if(afectats.Contains(jugador)||!jugador.RebreDany(dany,origen,empenta:false))return false;
        afectats.Add(jugador);return true;
    }
}
