using System;
using UnityEngine;
using static PlaHistoria;

[Serializable] public sealed class PlaMoll
{
    public Transform llocAmic, llocProtagonista, subInici, subFi, tentacleInici, agafar, enfonsar, salt;
    public Vector2 presa = new Vector2(0.16f, 0.34f), arrossegar = new Vector2(0.36f, 0.51f), capAigua = new Vector2(0.52f, 0.68f), embarcar = new Vector2(0.71f, 0.85f);
    public void Avaluar(PlaHistoria p, float t)
    {
        float temps = t * p.Dades.durada;
        p.submarí.gameObject.SetActive(true); p.submarí.position = Vector3.Lerp(subInici.position, subFi.position, Pas(t, 0.85f, 1)); p.submarí.rotation = subInici.rotation;
        p.amic.position = llocAmic.position; p.amic.rotation = llocAmic.rotation;
        p.captius.amic.Posar(t < presa.x ? GestPersona.Saludar : GestPersona.Agafat, temps, t < presa.x ? 1 : Pas(t, presa.x, presa.y));
        Vector3 contacte = Vector3.Lerp(tentacleInici.position + Vector3.up * 0.8f, p.captius.amic.cintura.position, Pas(t, presa.x, presa.y));
        contacte = Vector3.Lerp(contacte, agafar.position, Pas(t, arrossegar.x, arrossegar.y));
        contacte = Vector3.Lerp(contacte, enfonsar.position, Pas(t, capAigua.x, capAigua.y));
        p.tentacle.position = tentacleInici.position; p.tentacle.rotation = Quaternion.identity;
        p.tentacleActor.Posar(contacte, Pas(t, presa.x, presa.y), temps);
        if (t >= presa.y) p.captius.amic.ColocarCintura(p.tentacleActor.agafada.position);
        p.protagonista.position = Vector3.Lerp(llocProtagonista.position, salt.position, Pas(t, 0.5f, embarcar.x));
        p.protagonista.rotation = Quaternion.Slerp(llocProtagonista.rotation, salt.rotation, Pas(t, 0.48f, 0.62f));
        p.protagonistaActor.Posar(t < 0.25f ? GestPersona.Repos : t < 0.5f ? GestPersona.Espantat : GestPersona.Caminar, temps);
        if (t >= embarcar.x)
        {
            p.AssentarProtagonista(p.submarí); Vector3 desti = p.protagonista.position;
            float saltar = Pas(t, embarcar.x, embarcar.y);
            p.protagonista.position = Vector3.Lerp(salt.position, desti, saltar) + Vector3.up * Mathf.Sin(saltar * Mathf.PI) * 0.9f;
        }
    }
}

[Serializable] public sealed class PlaDrac
{
    public Transform sortidaAmic, tentacleInici, dracInici, dracBoca, dracFi, vehicleInici, vehicleFi;
    public Vector2 llançament = new Vector2(0.18f, 0.39f), transformacio = new Vector2(0.60f, 0.84f);
    public void Avaluar(PlaHistoria p, float t)
    {
        float temps = t * p.Dades.durada;
        p.drac.position = Vector3.Lerp(dracInici.position, dracBoca.position, Pas(t, 0.08f, llançament.y));
        p.drac.position = Vector3.Lerp(p.drac.position, dracFi.position, Pas(t, 0.53f, 1));
        p.drac.rotation = Quaternion.Slerp(dracBoca.rotation, dracFi.rotation, Pas(t, 0.57f, 0.95f));
        p.captius.drac.Posar(temps, t < llançament.y ? Pas(t, 0.17f, 0.3f) : 0.7f, 0, -8);
        Vector3 contacte = Vector3.Lerp(sortidaAmic.position - Vector3.up * 0.5f, sortidaAmic.position, Pas(t, 0, llançament.x));
        p.tentacle.position = tentacleInici.position;
        p.tentacleActor.Posar(contacte, 1 - Pas(t, llançament.x, llançament.x + 0.06f), temps);
        p.captius.amic.Posar(GestPersona.Agafat, temps); p.amic.rotation = Quaternion.Euler(0, 180, 0);
        if (t < llançament.x) p.captius.amic.ColocarCintura(p.tentacleActor.agafada.position);
        else if (t < llançament.y)
        {
            float vol = Pas(t, llançament.x, llançament.y);
            p.captius.amic.ColocarCintura(Vector3.Lerp(sortidaAmic.position, p.captius.drac.boca.position, vol) + Vector3.up * Mathf.Sin(vol * Mathf.PI) * 2.2f);
        }
        else p.captius.ColocarAmic(temps);
        p.tentacle.position -= Vector3.up * Pas(t, 0.45f, 0.68f) * 4;
        float sortida = Pas(t, 0.48f, 0.65f);
        Vector3 punt = Vector3.Lerp(vehicleInici.position, vehicleFi.position, Pas(t, 0.84f, 1)) + Vector3.up * sortida * 2.4f;
        p.submarí.position = p.avio.position = punt;
        p.submarí.rotation = p.avio.rotation = Quaternion.Slerp(vehicleInici.rotation, vehicleFi.rotation, sortida);
        p.Transformar(false, Pas(t, transformacio.x, transformacio.y));
    }
}

[Serializable] public sealed class PlaAbduccio
{
    public Transform dracInici, ovniInici, ovniFi, vehicleInici, vehicleFi;
    public Vector2 capturar = new Vector2(0.27f, 0.66f), transformacio = new Vector2(0.59f, 0.84f);
    public void Avaluar(PlaHistoria p, float t)
    {
        float temps = t * p.Dades.durada, captura = Pas(t, capturar.x, capturar.y), escapar = Pas(t, 0.7f, 1);
        p.ovni.position = Vector3.Lerp(ovniInici.position, ovniFi.position, escapar); p.ovni.rotation = ovniInici.rotation;
        p.drac.position = Vector3.Lerp(dracInici.position, p.ovniActor.badia.position, captura);
        p.drac.rotation = Quaternion.Slerp(dracInici.rotation, p.ovni.rotation * Quaternion.Euler(0, 180, 0), captura);
        p.captius.Posar(temps, captura * 0.9f);
        p.raig.enabled = t > 0.18f && t < 0.74f;
        p.raig.SetPosition(0, p.ovniActor.badia.position + p.ovni.up * 3.5f);
        p.raig.SetPosition(1, p.drac.position - Vector3.up * 0.8f);
        p.avio.position = p.nau.position = Vector3.Lerp(vehicleInici.position, vehicleFi.position, Pas(t, 0.84f, 1));
        p.avio.rotation = p.nau.rotation = Quaternion.Slerp(vehicleInici.rotation, vehicleFi.rotation, Pas(t, 0.66f, 1));
        p.Transformar(true, Pas(t, transformacio.x, transformacio.y));
    }
}

[Serializable] public sealed class PlaReencontre
{
    public Transform ovniInici, ovniFi, dracLliure, dracMarxa, capsulaFinal, protagonistaSalt, protagonistaFinal, vehicleFinal;
    public Vector2 alliberar = new Vector2(0.05f, 0.28f), sortirBoca = new Vector2(0.31f, 0.58f), retrobar = new Vector2(0.62f, 0.84f);
    public void Avaluar(PlaHistoria p, float t)
    {
        float temps = t * p.Dades.durada, lliure = Pas(t, alliberar.x, alliberar.y), eixir = Pas(t, sortirBoca.x, sortirBoca.y);
        p.nau.gameObject.SetActive(true); p.nau.SetPositionAndRotation(vehicleFinal.position, vehicleFinal.rotation);
        p.ovni.position = Vector3.Lerp(ovniInici.position, ovniFi.position, Pas(t, 0.12f, 0.5f));
        p.ovni.rotation = ovniInici.rotation * Quaternion.Euler(Pas(t, 0.1f, 0.5f) * 25, 0, Pas(t, 0.1f, 0.5f) * 38);
        p.drac.position = Vector3.Lerp(ovniInici.TransformPoint(p.ovniActor.badia.localPosition), dracLliure.position, lliure);
        p.drac.rotation = dracLliure.rotation;
        p.drac.position = Vector3.Lerp(p.drac.position, dracMarxa.position, Pas(t,0.65f,1));
        p.drac.rotation = Quaternion.Slerp(p.drac.rotation, dracMarxa.rotation, Pas(t,0.65f,0.94f));
        p.captius.drac.Posar(temps, 0.7f + Mathf.Sin(eixir * Mathf.PI) * 0.3f, 0.9f * (1 - lliure), Pas(t, 0.24f, 0.42f) * 35 * (1 - Pas(t, 0.65f, 0.92f)));
        p.capsula.SetPositionAndRotation(capsulaFinal.position, capsulaFinal.rotation);
        p.captius.ColocarAmic(temps);
        if (t >= sortirBoca.x)
        {
            Vector3 sortida = p.captius.amic.cintura.position;
            Vector3 desti = capsulaFinal.position + Vector3.up * (0.16f + p.captius.amic.cintura.localPosition.y);
            p.amic.rotation = Quaternion.Slerp(p.drac.rotation, Quaternion.Euler(0, 180, 0), eixir);
            p.captius.amic.Posar(t < sortirBoca.y ? GestPersona.Assegut : GestPersona.Aterrar, temps,
                t < sortirBoca.y ? 1 - eixir * 0.85f : 1 - Pas(t, sortirBoca.y, 0.69f));
            p.captius.amic.ColocarCintura(Vector3.Lerp(sortida, desti, eixir) + Vector3.up * Mathf.Sin(eixir * Mathf.PI) * 0.28f);
        }
        p.AssentarProtagonista(p.nau); Vector3 seient = p.protagonista.position;
        float baixar = Pas(t, 0.07f, 0.23f);
        p.protagonista.position = Vector3.Lerp(seient, protagonistaSalt.position, baixar) + Vector3.up * Mathf.Sin(baixar * Mathf.PI) * 0.4f;
        if (t > 0.23f)
        {
            p.protagonista.position = Vector3.Lerp(protagonistaSalt.position, protagonistaFinal.position, Pas(t, retrobar.x, retrobar.y));
            p.protagonista.rotation = protagonistaFinal.rotation;
            p.protagonistaActor.Posar(t < retrobar.x ? GestPersona.Saludar : GestPersona.Caminar, temps);
        }
        if (t >= retrobar.y)
        {
            p.protagonistaActor.Posar(GestPersona.Abraçar, temps); p.captius.amic.Posar(GestPersona.Abraçar, temps);
            p.protagonistaActor.MaAlPunt(true, p.captius.amic.bracDret.position + Vector3.back * 0.04f);
            p.captius.amic.MaAlPunt(false, p.protagonistaActor.bracEsquerre.position + Vector3.back * 0.04f);
        }
    }
}
