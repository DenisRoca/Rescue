using UnityEditor;
using UnityEngine;
using static ArtRescueAssets;

// Migració acotada als sis obstacles de les llistes de CreaRiu.
public static class PrepararPassos
{
    const string Fosc = "DetallsGrafit", Llum = "EnergiaCian", Marfil = "MetallIvori", Or = "AvisObstacle";
    static string Coberta(int zona) => zona == 0 ? "MetallPetroli" : zona == 1 ? Marfil : "CuirassaVioleta";
    public static void Executar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new System.InvalidOperationException();
        string[] passos = { "Enemics/RocaBaixa", "Nivell/RocaVolBaixa", "Nivell/BarreraRestes" };
        string[] pilars = { "Prefabs/Pont", "Nivell/AgullaCel", "Nivell/PilarRestes" };
        for (int i = 0; i < passos.Length; i++)
        {
            InstalLar(passos[i], i);
            InstalLar(pilars[i], i);
        }
        AssetDatabase.SaveAssets();
    }

    static void InstalLar(string nom, int zona)
    {
        string path = "Assets/" + nom + ".prefab";
        var root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            if (root.GetComponent<ObstacleSuperat>() != null) return;
            var pas = root.GetComponent<MarcPas>();
            var control = root.AddComponent<ObstacleSuperat>();
            if (pas == null && zona == 0)
            {
                control.centre = root.transform.Find("Cube").localPosition;
                control.semigruix = .5f;
                Pont(root.transform, control.centre);
            }
            else
            {
                var visual = root.GetComponent<ZonaDany>().visual;
                control.centre = visual.localPosition;
                foreach (var r in root.GetComponentsInChildren<MeshRenderer>())
                    if (r.GetComponent<TMPro.TMP_Text>() == null) r.enabled = false;
                var cos = Node("Carrosseria", visual, Vector3.zero);
                if (pas != null)
                {
                    control.semigruix = pas.gruix / 2;
                    Marc(cos, zona, pas);
                }
                else
                {
                    control.semigruix = .9f;
                    Pilar(cos, zona);
                    var text = root.GetComponentInChildren<TMPro.TMP_Text>();
                    if (text != null) text.transform.localPosition = control.centre + new Vector3(0, 3, -.9f);
                }
                CombinarDecoracio(cos, "Pas" + root.name);
            }
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    static Material Pintura(string nom) => AssetDatabase.LoadAssetAtPath<Material>(Arrel + "/Materials/" + nom + ".mat");

    static void Placa(Transform t, string mat, float x, float y, float z, float w, float h, float f, float angle = 0)
    {
        var g = Forma("Placa", PrimitiveType.Cube, t, Pintura(mat), new Vector3(x,y,z), new Vector3(w,h,f));
        g.transform.localRotation = Quaternion.Euler(0,0,angle);
    }

    static void Disc(Transform t, string mat, float x, float y, float z, float d, float f, bool vertical = false)
    {
        var g = Forma("Disc", PrimitiveType.Cylinder, t, Pintura(mat), new Vector3(x,y,z), new Vector3(d,f/2,d));
        if (!vertical) g.transform.localRotation = Quaternion.Euler(90,0,0);
    }

    static void Turbina(Transform t, float x, float y, float z, float d)
    {
        Disc(t, Fosc, x,y,z,d,.16f);
        Disc(t, Llum, x,y,z-.084f,d*.83f,.04f);
        Disc(t, Fosc, x,y,z-.11f,d*.67f,.03f);
        for (int i = 0; i < 4; i++) Placa(t, Marfil, x,y,z-.13f,d*.61f,d*.06f,.025f,i*45);
        Disc(t, Or, x,y,z-.15f,d*.29f,.05f);
    }

    static void Fletxa(Transform t, float x, float y, float z, int sentit, string mat)
    {
        for (int i = -1; i <= 1; i+=2) Placa(t, mat, x,y+i*.082f,z,.25f,.075f,.035f,-i*sentit*45);
    }

    static void Marc(Transform t, int zona, MarcPas pas)
    {
        pas.obertura = zona == 0 ? new Vector2(2.65f,2.16f) :
            zona == 1 ? new Vector2(3.02f,2.36f) : new Vector2(2.94f,2.32f);
        pas.versioGeometria = 2;
        float x = pas.obertura.x/2, y = pas.obertura.y/2;
        string mat = Coberta(zona);
        for (int i = -1; i <= 1; i+=2)
        {
            float a = i*(x+.225f), b = i*(y+.225f);
            var col = t.parent.Find(i<0 ? "Esquerra" : "Dreta");
            col.localPosition = new Vector3(a,0,0);
            col.localScale = new Vector3(.45f,2*y+.9f,pas.gruix);
            col = t.parent.Find(i<0 ? "Inferior" : "Superior");
            col.localPosition = new Vector3(0,b,0);
            col.localScale = new Vector3(2*x,.45f,pas.gruix);
            Placa(t,Fosc,a,0,0,.445f,y*2+.84f,.59f);
            Placa(t,Fosc,0,b,0,2*x,.44f,.56f);
            Placa(t,mat,0,b,-.16f,1.98f*x,.37f,.31f);
            Placa(t,Llum,0,i*(y+.038f),-.325f,2*x,.064f,.05f);
            Placa(t,Llum,i*(x+.035f),0,-.335f,.06f,2*y,.04f);
            for (int k = -2; k <= 2; k++)
            {
                Placa(t,Fosc,k*.21f,b,-.33f,.116f,.26f,.04f,-25);
                if (k!=0) Placa(t,mat,a,k*y*.36f,-.21f,.33f,y*.32f,.22f);
            }
            Fletxa(t,a,0,-.38f,-i,Llum);
            for (int j = -1; j <= 1; j+=2)
            {
                Placa(t,Or,a,j*.26f,-.36f,.3f,.065f,.04f);
                Placa(t,mat,a,j*(y+.225f),0,.46f,.46f,.65f);
                Placa(t,Or,j*x*.72f,b,-.34f,.45f,.13f,.06f);
                if (zona == 0) // Corrioles i cadenes de la resclosa
                {
                    Disc(t,"MetallRuines",a,j*(y+.225f),-.37f,.418f,.13f);
                    Disc(t,Or,a,j*(y+.225f),-.46f,.21f,.055f);
                    for (int k = 1; k < 6; k++) Placa(t,"MetallRuines",a+i*.148f,j*k*.19f,-.32f,.09f,.14f,.08f);
                }
                else if (zona == 1) Turbina(t,a,j*(y+.225f),-.33f,.455f);
                else
                {
                    Placa(t,Fosc,a,j*(y+.225f),-.35f,.34f,.34f,.12f,45);
                    Placa(t,Llum,a,j*(y+.225f),-.42f,.22f,.22f,.04f,45);
                    for(int k=0;k<4;k++) Placa(t,Marfil,a,j*(.43f+.16f*k),-.35f,.25f,.05f,.04f,22*i*j);
                }
            }
        }
        if (zona == 1)
            for(int i=-1;i<=1;i+=2) Disc(t,Llum,i*(x+.22f),-y-.435f,0,.4f,.09f,true);
    }

    static void Pilar(Transform t, int zona)
    {
        Placa(t,Fosc,0,0,0,.91f,4.76f,1.61f);
        for(int i=-1;i<=1;i+=2)
        {
            Placa(t,Coberta(zona),i*.44f,0,0,.15f,3.8f,1.72f);
            Placa(t,Or,i*.468f,0,-.882f,.077f,3.6f,.06f);
            Fletxa(t,i*.25f,0,-.956f,i,Or);
            float y=i*2;
            if(zona==1)
            {
                Disc(t,Marfil,0,y,0,1.05f,1,true);
                Disc(t,Fosc,0,y+i*.48f,0,.93f,.18f,true);
                Disc(t,Llum,0,y+i*.59f,0,.81f,.08f,true);
                Placa(t,Marfil,0,y,-.55f,.89f,.88f,.45f);
                Turbina(t,0,y,-.8f,.876f);
                for(int k=0;k<5;k++) Placa(t,Marfil,0,i*(.56f+k*.197f),-.835f,.68f,.125f,.1f,i*8);
            }
            else
            {
                Placa(t,"CuirassaVioleta",0,y,0,1.05f,1.15f,1.76f);
                Placa(t,Fosc,0,y,-.903f,.68f,.68f,.09f,45);
                Placa(t,Llum,0,y,-.957f,.43f,.43f,.05f,45);
                for(int k=0;k<6;k++)
                    for(int j=-1;j<=1;j+=2) Placa(t,"DefensaOrbital",j*.197f,i*(.46f+.162f*k),-.87f,.36f,.135f,.11f);
            }
            for(int k=0;k<3;k++) Placa(t,Or,(k-1)*.224f,i*1.41f,-.925f,.116f,.185f,.065f,-28);
        }
    }

    static void Pont(Transform root, Vector3 centre)
    {
        for(int i=-1;i<=1;i+=2)
        {
            var part = root.Find(i<0 ? "Avall" : "Amunt");
            var t = Node("Balisa",part,centre-part.localPosition+Vector3.up*i*.61f);
            Placa(t,"MetallRuines",0,0,0,1.025f,.48f,1.05f);
            Placa(t,Fosc,0,0,-.55f,1,.43f,.08f);
            for(int j=-1;j<=1;j+=2) Fletxa(t,j*.29f,0,-.62f,j,Or);
            Disc(t,Llum,0,0,-.635f,.15f,.05f);
            CombinarDecoracio(t,"BalisaPont");
        }
    }
}
