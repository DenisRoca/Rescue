using UnityEngine;

// Restes visuals sense dany, propietat del contenidor de combat de l'escena.
public sealed class RetiradaEnemic : MonoBehaviour
{
    private Transform[] parts;private Vector3[] inicis,escales;private float inici;private TipusEnemic tipus;
    public void Preparar(Transform[] fragments,TipusEnemic familia)
    {
        parts=fragments;tipus=familia;inici=Time.time;inicis=new Vector3[parts.Length];escales=new Vector3[parts.Length];
        for(int i=0;i<parts.Length;i++){inicis[i]=parts[i].localPosition;escales[i]=parts[i].localScale;}
        foreach(var c in GetComponentsInChildren<Collider>())Destroy(c);
    }
    private void Update()
    {
        float t=(Time.time-inici)/0.55f;if(t>=1){Destroy(gameObject);return;}
        for(int i=0;i<parts.Length;i++)
        {
            float signe=i%2==0?-1:1;
            Vector3 direccio=tipus==TipusEnemic.Torreta?new Vector3(signe*0.7f,-t,0.2f*i):tipus==TipusEnemic.Patruller?new Vector3(signe*2,0.4f,0):new Vector3(signe,0.8f,-2);
            parts[i].localPosition=inicis[i]+direccio*t;parts[i].localScale=escales[i]*(1-t*t);
            parts[i].Rotate(new Vector3(40,70*signe,110*signe)*Time.deltaTime,Space.Self);
        }
    }
}
