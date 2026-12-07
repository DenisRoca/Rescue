# Rescue

Projecte de VJ amb Unity **6000.5.0f1**. Actualment inclou el tram submarí, combat, tres tipus d'enemic, recompenses, obstacles, vides, pausa i reinici. El cel, l'espai, els checkpoints intermedis i el boss estan pendents. Arribar al final del riu encara no dona la victòria.

## Obrir i jugar

1. Afegir aquesta carpeta a Unity Hub i obrir-la amb Unity 6000.5.0f1.
2. Esperar la importació i obrir `Assets/Scenes/MainMenu.unity`.
3. Prémer Play i COMENÇAR. PRÀCTICA DE COMBAT obre una galeria de dianes amb avanç aturat.

El riu es genera en executar el joc. També es pot obrir Riu directament en Play Mode.

| Control | Acció |
| --- | --- |
| WASD | Desplaçament lateral i vertical |
| Ratolí | Apuntar |
| Clic esquerre mantingut | Làser |
| Clic dret | Una bomba per pulsació |
| Q / E | Roll amb protecció breu i recàrrega |
| Escape | Pausa / continuar |

Hi ha tres vides i escut màxim de 100. Morir consumeix una vida, torna al començament del riu, restaura l'escut i dues bombes, i elimina el làser doble. Màxim de cinc bombes. A la pràctica, T activa la millora, R reposa bombes, H prova dany i Maj+H prova dany letal; aquestes tecles no estan actives al recorregut normal.

Les sis onades presenten torreta, patruller i embestidor. Destruir-los deixa, respectivament, un anell d'escut (+35 fins al màxim), làser doble i una bomba. Les recompenses apareixen davant de la nau durant sis segons. Els ponts tenen pas lateral i es trenquen; les roques baixes exigeixen pujar i es mantenen senceres.

## Desenvolupament i proves

`CreaRiu` construeix el recorregut a partir dels prefabs i les entrades `[tipus, repeticions, obstacle]`; obstacle negatiu indica absència. Els mòduls necessiten un marcador `Fi`. `SequenciaRiu` programa les onades segons el progrés del raïl. Els recursos de combat i enemics estan guardats a `Assets/Combat` i `Assets/Enemics`.

Amb l'Editor tancat, en aquest Mac:

```sh
tools/unity_mac.sh playtest-menu
tools/unity_mac.sh playtest-combat
tools/unity_mac.sh playtest-enemies
python3 tools/verifica_base.py
```

Resultat actual en Unity 6000.5.0f1 a Mac: 21 comprovacions de menú/cicle de partida, 43 de combat i 42 d'enemics/recompenses/obstacles superades; vuit comprovacions de fitxers superades. Les proves de Play Mode inclouen posicions i entrades controlades. Unity Search pot generar una excepció interna d'indexació en batch, registrada separadament dels errors del joc.

Les compilacions Mac i Windows s'han generat correctament. Queden la prova en Windows, la revisió visual de les noves onades al joc compilat i l'escolta de la mescla d'àudio. El menú Mac s'ha obert; l'eina de control de finestres no ha permès completar aquesta revisió. No s'ha mesurat el rendiment ni la durada final del joc.

## Compilar

Per a Windows cal Windows Build Support de la mateixa versió. Aturar Play Mode i usar `Rescue > Build > Windows x64`; en Mac també es pot executar `tools/unity_mac.sh build-windows`. Copiar **tota** la carpeta `output/windows` i obrir `Rescue.exe` en Windows. Per a Mac: `tools/unity_mac.sh build-mac`.

Els menús `Rescue > Validacio` permeten executar les comprovacions des de l'Editor. Els recursos ja estan integrats; els generadors `Rescue > Preparar` serveixen per reconstruir les seves configuracions. Guardar les edicions de les escenes abans d'usar-los.

## Recursos i referències

Es conserven els models i recursos del projecte original. El MP3 existent s'ha recuperat del commit inicial amb el mateix GUID; falta confirmar-ne l'atribució i la llicència abans de completar els crèdits. Les llicències i els avisos dels paquets es conserven als seus fitxers.

Referències tècniques: [Splines 2.8](https://docs.unity3d.com/Packages/com.unity.splines@2.8/api/UnityEngine.Splines.SplineAnimate.html), [Input System 1.19](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.19/manual/Actions.html) i [Physics.SphereCastAll](https://docs.unity.com/en-us/engine/6000.5/script-reference/unityengine/physics/spherecastall).
