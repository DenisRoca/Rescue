using UnityEngine;
using UnityEngine.UI;
using static EstilInterficie;

// Dibuix vectorial en unitats del Canvas. Cap icona intercepta el ratolí.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class InstrumentCabina : Image
{
    public InstrumentCabina() { useLegacyMeshGeneration = false; }
    public enum Forma { Placa, Portada, Boto, Seleccio, Escut, Nau, Bomba, Lluny, Mur, Objectiu, Alerta, Punt, Premi, Laser }
    private Forma model;
    public void Dibuixar(Forma f, Color tint)
    {
        if (model != f) { model = f; SetVerticesDirty(); }
        color = tint;
    }

    public static InstrumentCabina FonsDe(Transform pare, Forma forma = Forma.Placa, float marge = 0)
    {
        var r = Nou(pare, "Carena", Vector2.zero, Vector2.zero, Vector2.one*.5f);
        Omplir(r);
        r.offsetMin = Vector2.one * -marge;
        r.offsetMax = Vector2.one * marge;
        r.SetAsFirstSibling();
        if (pare.TryGetComponent(out Image im)) im.color = Color.clear;
        return Afegir(r, forma);
    }

    public static InstrumentCabina Icona(Transform pare, Forma f, Vector2 pos, float mida)
    {
        var r = Nou(pare, "Indicador", pos, Vector2.one*mida, Vector2.up);
        return Afegir(r, f);
    }

    static InstrumentCabina Afegir(RectTransform r, Forma f)
    {
        var g = r.gameObject.AddComponent<InstrumentCabina>();
        g.raycastTarget = false;
        g.Dibuixar(f, Cian);
        return g;
    }

    protected override void OnPopulateMesh(VertexHelper v)
    {
        v.Clear();
        Rect r = rectTransform.rect;
        float w = r.width, h = r.height;
        if (w < 1 || h < 1) return;
        Vector2 P(float x, float y) => r.min + new Vector2(x,y);
        void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color baix, Color alt)
        {
            int k = v.currentVertCount;
            v.AddVert(a,baix,Vector2.zero); v.AddVert(b,baix,Vector2.right);
            v.AddVert(c,alt,Vector2.one); v.AddVert(d,alt,Vector2.up);
            v.AddTriangle(k,k+2,k+1); v.AddTriangle(k,k+3,k+2);
        }
        void Linia(float x, float y, float x2, float y2, float ample, Color col)
        {
            var a=P(x,y); var b=P(x2,y2);
            var n=Vector2.Perpendicular(b-a).normalized*(ample*.5f);
            Quad(a-n,b-n,b+n,a+n,col,col);
        }
        void Xapa(float m, float tall, Color baix, Color alt)
        {
            float x=w-m, y=h-m;
            Quad(P(m+tall,m),P(x-tall,m),P(x-tall,y),P(m+tall,y),baix,alt);
            Quad(P(m,m+tall),P(m+tall,m),P(m+tall,y),P(m,y),baix,alt);
            Quad(P(x-tall,m),P(x,m),P(x,y-tall),P(x-tall,y),baix,alt);
        }

        Color or = new Color(1,.74f,.25f);
        if (model <= Forma.Seleccio)
        {
            bool boto = model == Forma.Boto || model == Forma.Seleccio;
            bool actiu = model == Forma.Seleccio;
            float tall = Mathf.Min(h*.26f,model == Forma.Portada ? 34 : 18);
            Xapa(0,tall,actiu ? or : new Color(.13f,.32f,.4f,.91f),actiu ? or : new Color(.27f,.58f,.64f,.9f));
            var baix = actiu ? new Color(.026f,.23f,.30f) : new Color(.014f,.043f,.095f,.99f);
            var alt = actiu ? new Color(.03f,.42f,.47f) : boto ? new Color(.067f,.22f,.30f) : new Color(.035f,.138f,.19f,.99f);
            Xapa(actiu?2:1,tall,baix,alt);
            var accent = actiu ? or : color;
            Linia(1,h-1,Mathf.Min(w*.36f,125),h-1,2,accent);
            if (boto)
            {
                float x = actiu ? 29 : 22;
                Linia(x-6,h/2+7,x+2,h/2-1,3,accent);
                Linia(x-6,h/2-7,x+2,h/2+1,3,accent);
                if (actiu) Linia(w-28,h/2,w-14,h/2,4,or);
            }
            else
            {
                for(int i=0;i<3;i++) Linia(w-33+i*7,4,w-29+i*7,10,3,i==2 ? accent : Suau);
                if (model==Forma.Portada)
                {
                    Linia(29,h-155,w-29,h-155,1,Suau);
                    Linia(29,h-155,114,h-155,5,or);
                    for(int i=0;i<5;i++) Linia(30+13*i,h-31,39+13*i,h-18,7,i==0?or:color);
                    Linia(w-114,h-155,w-29,h-155,5,color);
                    Linia(29,82,w-29,82,1,Suau);
                }
            }
            return;
        }
        float s = w/20;
        void L(float x,float y,float a,float b,float gruix=2) => Linia(x*s,y*s,a*s,b*s,gruix*s,color);
        switch (model)
        {
            case Forma.Escut:
                L(2,17,18,17); L(2,18,4,7); L(18,18,16,7); L(4,7,10,2); L(16,7,10,2); L(10,14,10,7,3); break;
            case Forma.Nau:
                L(1,4,11,18,3); L(19,4,9,18,3); L(1,4,10,7); L(19,4,10,7); L(10,4,10,1,3); break;
            case Forma.Laser:
                L(3,3,10,17,3); L(10,3,17,17,3); break;
            case Forma.Alerta:
                L(1,2,10,18); L(19,2,10,18); L(1,2,19,2); L(10,12,10,7); L(10,6,10,4); break;
            case Forma.Punt:
                L(4,1,4,19); L(4,16,17,16,5); L(4,11,14,11,3); break;
            case Forma.Premi:
                L(2,10,18,10,4); L(10,2,10,18,4); break;
            case Forma.Objectiu:
                L(1,10,10,19); L(1,10,10,1); L(19,10,10,19); L(19,10,10,1); L(10,8,10,12,4); break;
            case Forma.Mur:
                L(2,5,18,5,3); L(2,11,18,11,3); L(10,15,10,20,3); break;
            default:
                L(10,5,10,15,8); L(10,15,10,18,4); L(4,1,10,7,3); L(16,1,10,7,3);
                if (model==Forma.Lluny) Linia(s,s,w-s,h-s,3*s,Coral);
                break;
        }
    }
}
