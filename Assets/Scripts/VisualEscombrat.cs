using UnityEngine;

// Les vores visibles deriven dels mateixos volums que calculen el dany.
public sealed class VisualEscombrat : MonoBehaviour
{
    public BossFinal boss;
    public LineRenderer esquerra,dreta,corredor;
    private static readonly int[,] vertexs={{-1,-1,-1},{1,-1,-1},{1,-1,1},{-1,-1,1},{-1,-1,-1},{-1,1,-1},{1,1,-1},{1,-1,-1},{1,1,-1},{1,1,1},{1,-1,1},{1,1,1},{-1,1,1},{-1,-1,1},{-1,1,1},{-1,1,-1}};
    private MaterialPropertyBlock bloc;
    private readonly Vector3[] punts=new Vector3[16];
    private void LateUpdate()
    {
        bool mostrar=boss.feixEsquerre.gameObject.activeSelf&&boss.feixDret.gameObject.activeSelf;
        if(!mostrar){Ocultar();return;}
        bool actiu=boss.feixEsquerre.enabled;
        Color c=actiu?new Color(1,0.2f,0.12f,0.85f):new Color(1,0.72f,0.1f,0.65f);
        Caixa(esquerra,boss.feixEsquerre,c);Caixa(dreta,boss.feixDret,c);
        var marc=boss.transform.parent;float x=boss.CentreCorredor,w=boss.AmpladaCorredor*0.5f;
        // Guia al terra: el marge lateral resta espai per a mitja hitbox i frenada.
        Tint(corredor,new Color(.1f,1,.75f));
        corredor.enabled=true;corredor.positionCount=5;
        corredor.SetPosition(0,marc.TransformPoint(new Vector3(x-w,-1.95f,-2)));
        corredor.SetPosition(1,marc.TransformPoint(new Vector3(x-w,-1.95f,30)));
        corredor.SetPosition(2,marc.TransformPoint(new Vector3(x+w,-1.95f,30)));
        corredor.SetPosition(3,marc.TransformPoint(new Vector3(x+w,-1.95f,-2)));
        corredor.SetPosition(4,corredor.GetPosition(0));
    }
    private void Caixa(LineRenderer linia,BoxCollider col,Color color)
    {
        Vector3 e=col.size*0.5f,c=col.center;
        Vector3 Punt(float x,float y,float z)=>col.transform.TransformPoint(c+Vector3.Scale(e,new Vector3(x,y,z)));
        // Contorn de base, sostre i muntants; cap pla opac davant del jugador.
        for(int i=0;i<16;i++)punts[i]=Punt(vertexs[i,0],vertexs[i,1],vertexs[i,2]);
        Tint(linia,color);
        linia.enabled=true;linia.positionCount=16;linia.SetPositions(punts);linia.startColor=linia.endColor=color;
    }
    private void Tint(Renderer renderer,Color c)
    {
        if(bloc==null)bloc=new MaterialPropertyBlock();renderer.GetPropertyBlock(bloc);
        bloc.SetColor("_BaseColor",c);bloc.SetColor("_EmissionColor",c*.6f);renderer.SetPropertyBlock(bloc);
    }
    public void Ocultar(){esquerra.enabled=dreta.enabled=corredor.enabled=false;}
}
