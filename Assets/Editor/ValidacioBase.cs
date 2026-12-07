using System;
using UnityEditor;
using UnityEngine;

public static class ValidacioBase
{
    [MenuItem("Rescue/Validacio/Comprovar estat i moviment")]
    public static void Executar()
    {
        var estat = new EstatPartida();
        Comprovar(estat.Fase == FasePartida.Menu && !estat.IniciarMort(), "El menú no consumeix vides.");
        estat.NovaPartida();
        for (int restants = 2; restants >= 0; --restants)
        {
            Comprovar(estat.ComencarTram(), "Es pot començar o reapareixer.");
            Comprovar(estat.IniciarMort(), "Primera notificació de mort acceptada.");
            Comprovar(!estat.IniciarMort() && estat.Vides == restants, "Una mort només consumeix una vida.");
            Comprovar(!estat.Pausar() && !estat.AcabarTram(), "La mort bloqueja pausa i fi de tram.");
            Comprovar(estat.CompletarMort(), "Es completa la seqüència de mort.");
            Comprovar(!estat.CompletarMort(), "No es completa dues vegades.");
        }
        Comprovar(estat.Fase == FasePartida.Derrota && !estat.ComencarTram(), "Zero vides porta a derrota.");
        estat.NovaPartida();
        Comprovar(estat.Vides == 3 && estat.Checkpoint == PuntControl.Inici, "Nova partida neta.");
        estat.ComencarTram();
        Comprovar(estat.MarcarCheckpoint(PuntControl.Cel), "Checkpoint futur acceptat per l'estat.");
        Comprovar(!estat.MarcarCheckpoint(PuntControl.Inici) && !estat.MarcarCheckpoint((PuntControl)99), "No retrocedeix ni accepta un checkpoint invàlid.");
        Comprovar(estat.Pausar() && !estat.IniciarMort() && !estat.AcabarTram(), "La pausa bloqueja mort i final.");
        Comprovar(estat.Continuar() && !estat.Continuar(), "Continuar és una transició única.");
        estat.IniciarMort(); estat.CompletarMort();
        Comprovar(estat.Checkpoint == PuntControl.Cel && estat.Vides == 2, "El punt i les vides persisteixen entre intents.");
        estat.ComencarTram();
        Comprovar(estat.AcabarTram() && !estat.IniciarMort() && !estat.AcabarTram(), "Final de tram únic, sense victòria ni mort tardana.");
        estat.TornarAlMenu();
        Comprovar(estat.Vides == 0 && estat.Checkpoint == PuntControl.Inici, "Sortir elimina la sessió anterior.");
        estat.NovaPartida(0);
        Comprovar(estat.Vides == 1, "Configuració invàlida no crea una partida sense vides.");

        Vector3 pos = Jugador.LimitarPosicio(Vector3.zero, new Vector2(100, 100), 1f, 2.5f, 1.4f, 0f);
        Comprovar(pos == new Vector3(2.5f, 1.4f, 0f), "Diagonal limitada en X/Y i Z fixa.");
        foreach (float angle in new[] { 0f, 90f, 180f })
        {
            Quaternion rot = Quaternion.Euler(0, angle, 0);
            Vector3 local = Jugador.LimitarPosicio(Vector3.zero, Vector2.right, 0.1f, 2.5f, 1.4f, 0);
            Vector3 mon = rot * local;
            Comprovar(Vector3.Dot(mon, rot * Vector3.right) > 0.099f, $"D segueix a la dreta local a {angle} graus.");
        }
        Vector3 limit = Jugador.LimitarPosicio(new Vector3(-2.5f, -1.4f, 7), new Vector2(-1, -1), 0.02f, 2.5f, 1.4f, 0);
        Comprovar(limit == new Vector3(-2.5f, -1.4f, 0), "No surt pels límits negatius.");
        foreach (string nom in new[] { "Rec", "Esq", "Dre" })
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{nom}.prefab");
            Comprovar(prefab != null && prefab.transform.Find("Fi") != null, $"{nom} conserva marcador explícit.");
        }
        GameObject esq = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Esq.prefab");
        GameObject dre = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Dre.prefab");
        Debug.Log($"Marcadors: Esq local={esq.transform.Find("Fi").localRotation.eulerAngles} "
            + $"mon={esq.transform.Find("Fi").rotation.eulerAngles} forward={esq.transform.Find("Fi").forward}; "
            + $"Dre local={dre.transform.Find("Fi").localRotation.eulerAngles} "
            + $"mon={dre.transform.Find("Fi").rotation.eulerAngles} forward={dre.transform.Find("Fi").forward}");
        Comprovar(esq.transform.Find("Fi").forward.x < 0 && dre.transform.Find("Fi").forward.x > 0,
            "Els marcadors apunten en direccions oposades malgrat l'escala reflectida.");
        AudioClip audio = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Mesmerizing Galaxy Loop.mp3");
        Comprovar(audio != null && audio.length > 1f, "Unity pot importar l'àudio recuperat.");
        Debug.Log("Rescue: comprovacions de base superades. Encara cal jugar i provar la build Windows.");
    }
    private static void Comprovar(bool resultat, string missatge)
    {
        if (!resultat) throw new InvalidOperationException("Rescue: " + missatge);
    }

    [MenuItem("Rescue/Validacio/Comprovar rius curts en Play Mode")]
    private static void ComprovarRiusCurts()
    {
        foreach (int quantitat in new[] { 0, 1, 2, 10 })
        {
            GameObject prova = new GameObject("ProvaRiu" + quantitat);
            prova.SetActive(false);
            try
            {
                prova.transform.SetPositionAndRotation(new Vector3(10000, 0, 10000), Quaternion.Euler(0, 90, 0));
                CreaRiu riu = prova.AddComponent<CreaRiu>();
                GameObject contenidor = new GameObject("CamiProva");
                contenidor.transform.SetParent(prova.transform, false);
                contenidor.transform.localPosition = new Vector3(3, 1, -7);
                contenidor.transform.localRotation = Quaternion.Euler(0, 30, 0);
                riu.cami = contenidor.AddComponent<UnityEngine.Splines.SplineContainer>();
                riu.riuPrefabs = new[] { AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Rec.prefab") };
                riu.aiguaPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/AiguaUnitat 1.prefab");
                riu.segmentsInicials = 20;
                riu.offsetSub = new Vector3(0, 2, 2);
                riu.riu = quantitat == 0 ? new Vector3[0] : new[] { new Vector3(0, quantitat, -1) };
                prova.SetActive(true);
                Comprovar(riu.NombreSegments == quantitat, "Nombre correcte de segments en recorregut curt.");
                Comprovar(riu.Preparat == (quantitat > 0), "Riu buit aturat i trams no buits preparats.");
                Comprovar(riu.cami.Spline.Count == (quantitat == 0 ? 0 : quantitat + 1), "Sense knot inicial duplicat i amb extrem final.");
                if (quantitat > 0)
                {
                    Vector3 local = riu.cami.Spline[0].Position;
                    Vector3 mon = riu.cami.transform.TransformPoint(local);
                    Vector3 esperat = prova.transform.position + prova.transform.rotation * riu.offsetSub;
                    Comprovar(Vector3.Distance(mon, esperat) < 0.01f, "Coordenades correctes amb contenidor mogut i girat.");
                }
            }
            finally { UnityEngine.Object.Destroy(prova); }
        }
        Debug.Log("Rescue: rius de 0, 1, 2 i 10 segments comprovats; finestra 20. L'avís de riu buit és esperat.");
    }
    [MenuItem("Rescue/Validacio/Comprovar rius curts en Play Mode", true)]
    private static bool PotComprovarRius() => Application.isPlaying;

    [MenuItem("Rescue/Proves/Impacte letal al jugador")]
    private static void ImpacteLetal()
    {
        Jugador jugador = UnityEngine.Object.FindAnyObjectByType<Jugador>();
        if (!Application.isPlaying || jugador == null)
        {
            Debug.LogWarning("Obre Riu en Play Mode i espera que acabi la reentrada.");
            return;
        }
        jugador.SendMessage("ProvarMort", SendMessageOptions.RequireReceiver);
    }
    [MenuItem("Rescue/Proves/Impacte letal al jugador", true)]
    private static bool PotImpactar() => Application.isPlaying;
}
