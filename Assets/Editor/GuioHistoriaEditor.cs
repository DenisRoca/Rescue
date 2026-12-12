using UnityEditor;
using UnityEngine;

public static class GuioHistoriaEditor
{
    public static GuioHistoria Crear()
    {
        const string path = "Assets/Historia/GuioHistoria.asset";
        var guio = AssetDatabase.LoadAssetAtPath<GuioHistoria>(path); if (guio != null) return guio;
        guio = ScriptableObject.CreateInstance<GuioHistoria>();
        guio.plans = new[] {
            new GuioHistoria.Pla { moment = MomentHistoria.Muelle, durada = 7.5f, titol = "UN DIA TRANQUIL...", relat = "...fins que alguna cosa es mou sota l'aigua.",
                preses = new[] {
                    Presa(0, new Vector3(-1,3.8f,-10),new Vector3(-1,3.4f,-9),FocusHistoria.Escenari,new Vector3(-1,0.8f,0),48),
                    Presa(0.25f,new Vector3(-1,2.4f,-6.8f),new Vector3(0,2.7f,-7.2f),FocusHistoria.Amic,new Vector3(0,0.2f,0),46),
                    Presa(0.67f,new Vector3(-3.2f,2.6f,-7.5f),new Vector3(-1,3.0f,-9),FocusHistoria.Protagonista,new Vector3(0,-0.25f,0),49) },
                sons = new[] { So(0.18f,SoHistoria.Aigua,FocusHistoria.Amic),So(0.34f,SoHistoria.Agafar,FocusHistoria.Amic),So(0.61f,SoHistoria.Aigua,FocusHistoria.Amic),So(0.82f,SoHistoria.Motor,FocusHistoria.Protagonista) } },
            new GuioHistoria.Pla { moment = MomentHistoria.Drac, durada = 7.5f, titol = "UNA SORPRESA AL CEL", relat = "No et perdré!", preses = new[] {
                    Presa(0,new Vector3(-1,3.7f,-11),new Vector3(-0.5f,3.9f,-10),FocusHistoria.Escenari,new Vector3(0,1.8f,1),50),
                    Presa(0.30f,new Vector3(-2.2f,3.2f,-6.4f),new Vector3(-1,3.1f,-6.7f),FocusHistoria.Drac,new Vector3(-0.1f,-0.1f,0.2f),48),
                    Presa(0.58f,new Vector3(-5,3.2f,-7.5f),new Vector3(-5,4.7f,-10),FocusHistoria.Protagonista,new Vector3(0,-0.1f,0),49) },
                sons = new[] { So(0.16f,SoHistoria.Llancar,FocusHistoria.Amic),So(0.39f,SoHistoria.Boca,FocusHistoria.Drac),So(0.57f,SoHistoria.Motor,FocusHistoria.Protagonista),So(0.65f,SoHistoria.Canvi,FocusHistoria.Protagonista) } },
            new GuioHistoria.Pla { moment = MomentHistoria.Abduccio, durada = 6.5f, titol = "RUMB A LES ESTRELLES", relat = "Això encara no s'ha acabat.", preses = new[] {
                    Presa(0,new Vector3(-3,6.2f,-16),new Vector3(-2,6.7f,-14),FocusHistoria.Escenari,new Vector3(1.2f,4.5f,4),50),
                    Presa(0.31f,new Vector3(-2,6.7f,-8),new Vector3(-1,7.2f,-10),FocusHistoria.Drac,new Vector3(0,0.1f,0),51),
                    Presa(0.63f,new Vector3(-5,3.8f,-8),new Vector3(-5,5,-11),FocusHistoria.Protagonista,new Vector3(0,-0.1f,0),48) },
                sons = new[] { So(0.18f,SoHistoria.Raig,FocusHistoria.Ovni),So(0.40f,SoHistoria.Boca,FocusHistoria.Drac),So(0.66f,SoHistoria.Canvi,FocusHistoria.Protagonista),So(0.87f,SoHistoria.Motor,FocusHistoria.Protagonista) } },
            new GuioHistoria.Pla { moment = MomentHistoria.Reencontre, durada = 8, titol = "DE TORNADA JUNTS", relat = "Ja som aquí. Tots dos.", preses = new[] {
                    Presa(0,new Vector3(-4,4.4f,-13),new Vector3(-3.2f,4,-12),FocusHistoria.Escenari,new Vector3(1.5f,2.0f,2),51),
                    Presa(0.31f,new Vector3(-2.5f,3.4f,-7.5f),new Vector3(-2,2.8f,-6.5f),FocusHistoria.Amic,new Vector3(0,-0.1f,0),46),
                    Presa(0.71f,new Vector3(-1.6f,2.5f,-5.7f),new Vector3(-1,2.1f,-4.8f),FocusHistoria.Reunio,new Vector3(0,-0.18f,0),46) },
                sons = new[] { So(0.04f,SoHistoria.Avaria,FocusHistoria.Ovni),So(0.25f,SoHistoria.Raig,FocusHistoria.Drac),So(0.58f,SoHistoria.Aterrar,FocusHistoria.Amic),So(0.87f,SoHistoria.Reunio,FocusHistoria.Reunio) } }
        };
        AssetDatabase.CreateAsset(guio,path); return guio;
    }
    private static GuioHistoria.Presa Presa(float inici, Vector3 a, Vector3 b, FocusHistoria focus, Vector3 mira, float fov)
        => new GuioHistoria.Presa { inici = inici, cameraInici = a, cameraFi = b, focus = focus, mira = mira, campVisual = fov };
    private static GuioHistoria.So So(float progres, SoHistoria tipus, FocusHistoria origen)
        => new GuioHistoria.So { progres = progres, tipus = tipus, origen = origen };
}
