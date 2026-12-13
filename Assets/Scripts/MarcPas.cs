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
        if(j!=observat){observat=j;peces=j.Visual.GetComponentsInChildren<MeshFilter>(true);}
        bool primer=true;Bounds volum=new Bounds();Matrix4x4 inversa=transform.worldToLocalMatrix;
        foreach(var f in peces)
        {
            var rend=f.GetComponent<Renderer>();if(f.sharedMesh==null||rend==null||!rend.enabled||!rend.gameObject.activeInHierarchy)continue;
            Bounds b=f.sharedMesh.bounds;Matrix4x4 mat=inversa*f.transform.localToWorldMatrix;
            for(int i=0;i<8;i++)
            {
                Vector3 v=mat.MultiplyPoint3x4(b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1)));
                if(primer){volum=new Bounds(v,Vector3.zero);primer=false;}else volum.Encapsulate(v);
            }
        }
        if(primer||volum.min.z>profunditat+gruix*.5f||volum.max.z<profunditat-gruix*.5f)return;
        if(volum.min.x>=centre.x-obertura.x/2&&volum.max.x<=centre.x+obertura.x/2
            &&volum.min.y>=centre.y-obertura.y/2&&volum.max.y<=centre.y+obertura.y/2)return;
        // La silueta visible també compta en aquest marc, sense ampliar la hitbox de bales del jugador.
        Collider proper=null;float distancia=float.PositiveInfinity;
        foreach(var c in barres)if(c.enabled){float d=(c.ClosestPoint(j.transform.position)-j.transform.position).sqrMagnitude;if(d<distancia){distancia=d;proper=c;}}
        if(proper!=null)j.ContactarObstacle(proper);
    }
    private readonly HashSet<Jugador> afectats = new HashSet<Jugador>();
    public Vector3 CentreMon => transform.TransformPoint(new Vector3(centre.x,centre.y,profunditat));
    public bool IntentarDany(Jugador jugador, int dany, Vector3 origen)
    {
        if(afectats.Contains(jugador)||!jugador.RebreDany(dany,origen,empenta:false))return false;
        afectats.Add(jugador);return true;
    }
}
