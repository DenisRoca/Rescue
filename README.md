# Rescue

Projecte de VJ amb Unity **6000.5.0f1**. Inclou un recorregut connectat de riu, cel i espai amb els models originals de submarí, avió i nau; combat, tres tipus d'enemic, recompenses, obstacles, vides i dos checkpoints. El final inclou el combat contra l'OVNI, el rescat de l'amic, victòria, derrota i reinici. El menú permet consultar ajuda i crèdits. La història es mostra en quatre seqüències breus: segrest al moll, captura del drac, abducció i retrobament final.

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
| Escape | Pausa / continuar; ometre durant cinemàtiques |
| Espai | Ometre cinemàtiques |
| 0 / 1 / 2 / 3 | Inici / cel (CP1) / espai (CP2) / boss |

Hi ha tres vides i escut màxim de 100. Morir consumeix una vida, torna a l'últim checkpoint (inici, cel o espai), restaura l'escut i dues bombes, i elimina el làser doble. Morir al planeta torna a espai; no hi ha un tercer checkpoint. Els canvis normals de vehicle conserven escut, vides, bombes i millora. Màxim de cinc bombes. A la pràctica, T activa la millora, R reposa bombes, H prova dany i Maj+H prova dany letal; aquestes tecles no estan actives al recorregut normal.

Riu té sis onades, cel nou i espai set, amb torreta, patruller i embestidor. Destruir-los deixa, respectivament, un anell d'escut (+35 fins al màxim), làser doble i una bomba. Les recompenses apareixen davant de la nau durant sis segons. Cel i espai reutilitzen els patrons i inclouen obstacles amb pas lateral o superior; els elements de fons no tenen collider. Els ponts tenen pas lateral i es trenquen; les roques baixes exigeixen pujar i es mantenen senceres.

Les cinemàtiques duren 27 s en conjunt i no es repeteix la introducció en morir. Els accessos entren directament al joc, sense introducció.

Els accessos 0–3 funcionen al menú i durant joc, pausa, mort o càrrega, també a la build. Cadascun crea tres vides, escut complet, dues bombes i làser bàsic; l'accés 3 fixa CP2 per a la mort posterior. Si es prem una altra tecla mentre carrega, s'aplica l'últim destí abans de retornar el control.

## Combat final

L'OVNI té un nucli frontal cian vulnerable i una cuirassa que atura els trets. Alterna ràfegues dirigides a una posició fixada i un escombrat amb passadís mòbil; durant l'escombrat tanca el nucli. A mitja vida augmenta la pressió, mantenint avisos i un pas segur. La barra superior indica la vida i l'estat del nucli.

Només es guanya reduint la vida del boss a zero. Els atacs s'aturen i l'amic surt de la càpsula abans de mostrar la victòria. Morir al boss torna a CP2. Nova partida torna a l'inici amb recursos bàsics i tres vides. Si coincideixen impactes letals, el primer resultat vàlid bloqueja l'altre.

## Desenvolupament i proves

`CreaRiu` construeix el recorregut a partir dels prefabs i les entrades `[tipus, repeticions, obstacle]`; obstacle negatiu indica absència. Els mòduls necessiten un marcador `Fi`. `SequenciaRiu` programa les onades segons el progrés del raïl. Els recursos estan guardats a `Assets/Combat`, `Assets/Enemics`, `Assets/Nivell`, `Assets/Boss` i `Assets/Historia`; el prefab narratiu és a `Assets/Resources`. `TramNivell` defineix el següent entorn i el checkpoint; `SessioPartida` serialitza les càrregues i conserva l’estat. Objectius configurats de temps jugable: 85 s riu, 85 s cel i 65 s espai, més el combat final, mesurat automàticament en uns 70 s amb làser bàsic.

Amb l'Editor tancat, en aquest Mac:

```sh
tools/unity_mac.sh playtest-menu
tools/unity_mac.sh playtest-combat
tools/unity_mac.sh playtest-enemies
tools/unity_mac.sh playtest-level
tools/unity_mac.sh playtest-boss
tools/unity_mac.sh playtest-history
python3 tools/verifica_base.py
```

Resultat actual en Unity 6000.5.0f1 a Mac: 21 comprovacions de menú/cicle de partida, 43 de combat i 42 d'enemics/recompenses/obstacles superades; vuit comprovacions de fitxers superades. El nivell supera 72 comprovacions més, incloent checkpoints, recursos, accessos i victòria final; el boss supera una bateria de 34 comprovacions. La història supera 26 comprovacions de càmeres, omissió, recursos, checkpoints, cancel·lació i rescat. El recorregut automàtic sense salts registra 85/85/65 s de joc més 35,71 s de boss amb la millora recollida durant el nivell (~4,5 min jugables, més cinemàtiques). El pilot usa teclat/ratolí i pickups reals, sense curació artificial ni modificar salut; accelera el joc a ×4. Amb làser bàsic el boss es mesura també per separat en aproximadament 70 s. Aquestes mesures no substitueixen una partida manual. Les proves de Play Mode inclouen posicions i entrades controlades. Unity Search pot generar una excepció interna d'indexació en batch, registrada separadament dels errors del joc.

Les compilacions Mac i Windows s'han generat correctament. A l'aplicació Mac s'han revisat cel/avió, espai/nau, HUD, roll, pausa i arena de l'OVNI, a més de menú, ajuda i crèdits amb navegació de teclat. Els clics de l'eina de control fallen amb `noWindowsAvailable`; la victòria i el rescat estan comprovats en Play Mode, sense completar-los manualment a l'executable. L'ajuda actualitzada s'ha revisat a Mac; queden la prova Windows, una partida manual completa amb totes les cinemàtiques, les recollides amb ratolí i l'escolta de la mescla d'àudio. El rendiment i la dificultat del recorregut final encara necessiten una partida manual completa.

## Compilar

Per a Windows cal Windows Build Support de la mateixa versió. Aturar Play Mode i usar `Rescue > Build > Windows x64`; en Mac també es pot executar `tools/unity_mac.sh build-windows`. Copiar **tota** la carpeta `output/windows` i obrir `Rescue.exe` en Windows. Per a Mac: `tools/unity_mac.sh build-mac`.

Per reconstruir només els recursos narratius i la seva integració: `tools/unity_mac.sh prepare-history`, guardant abans les edicions.

Els menús `Rescue > Validacio` permeten executar les comprovacions des de l'Editor. Els recursos ja estan integrats; els generadors `Rescue > Preparar` serveixen per reconstruir les seves configuracions. Guardar les edicions de les escenes abans d'usar-los.

## Recursos i referències

Es conserven els models i recursos del projecte original. El MP3 existent s'ha recuperat del commit inicial amb el mateix GUID; la pista s’acredita com [«Mesmerizing Galaxy» de Kevin MacLeod](https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN2300011), amb llicència [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Les llicències i els avisos dels paquets es conserven als seus fitxers.

Referències tècniques: [Splines 2.8](https://docs.unity3d.com/Packages/com.unity.splines@2.8/api/UnityEngine.Splines.SplineAnimate.html), [Input System 1.19](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.19/manual/Actions.html) i [Physics.SphereCastAll](https://docs.unity.com/en-us/engine/6000.5/script-reference/unityengine/physics/spherecastall).
