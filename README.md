# Rescue

Projecte de VJ amb Unity **6000.5.0f1**. Inclou un recorregut connectat de riu, cel i espai amb els models originals de submarí, avió i nau; combat, tres tipus d'enemic, recompenses, obstacles, vides i dos checkpoints. El final inclou el combat contra l'OVNI, el rescat de l'amic, victòria, derrota i reinici. El menú permet consultar ajuda i crèdits. La història es mostra en quatre seqüències breus: segrest al moll, captura del drac, abducció i retrobament final.

Els escenaris incorporen aigua contínua, vegetació submergida, illes amb relleu, núvols compostos, restes orbitals i una arena amb cristalls. Els vehicles comparteixen una família de materials i detalls, amb hèlixs, cabines i motors; joc i història utilitzen els mateixos prefabs visuals.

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

Riu té 12 aparicions en 9 grups, cel 16 en 10 grups i espai 14 en 9 grups, amb torreta, patruller i embestidor. Destruir-los deixa, respectivament, un anell d'escut (+35 fins al màxim), làser doble i una bomba. Les recompenses s’apropen pel pla del raïl durant vuit segons i busquen una franja accessible lliure d’obstacles. Cel i espai reutilitzen els patrons i inclouen obstacles amb pas lateral o superior; els elements de fons no tenen collider. Els ponts tenen pas lateral i es trenquen; les roques baixes exigeixen pujar i es mantenen senceres.

Les cinemàtiques duren 29,5 s en conjunt i no es repeteix la introducció en morir. Els accessos entren directament al joc, sense introducció.

Els accessos 0–3 funcionen al menú i durant joc, pausa, mort o càrrega, també a la build. Cadascun crea tres vides, escut complet, dues bombes i làser bàsic; l'accés 3 fixa CP2 per a la mort posterior. Si es prem una altra tecla mentre carrega, s'aplica l'últim destí abans de retornar el control.

## Combat final

L'OVNI té un nucli frontal cian vulnerable i una cuirassa que atura els trets. Alterna ràfegues dirigides a una posició fixada i un escombrat amb passadís mòbil; durant l'escombrat tanca el nucli. A mitja vida augmenta la pressió, mantenint avisos i un pas segur. La barra superior indica la vida i l'estat del nucli.

Només es guanya reduint la vida del boss a zero. Els atacs i el camp de captura s'aturen; el drac queda lliure, deixa l'amic sobre un suport i els protagonistes es retroben abans de mostrar la victòria. Morir al boss torna a CP2. Nova partida torna a l'inici amb recursos bàsics i tres vides. Si coincideixen impactes letals, el primer resultat vàlid bloqueja l'altre.

## Història i personatges

Els actors articulats d’`Assets/Historia` es reutilitzen a les cinemàtiques, les aparicions de persecució i el boss. L’amic porta jaqueta blava i bufanda groga; el pilot, jaqueta coral, gorra i ulleres. El tentacle té una pell contínua i agarre; el drac, mandíbula, ales amb articulació i cua. Els ancoratges de boca, cintura, mans, cabines i presó estan assignats als prefabs.

`GuioHistoria.asset` defineix durades, enquadraments, textos i senyals de so: moll 7,5 s, drac 7,5 s, abducció 6,5 s i retrobament 8 s (29,5 s totals). La derrota del boss afegeix 0,65 s d’avaria abans del rescat. Els punts i intervals d’acció s’editen al prefab `Assets/Resources/HistoriaRescue.prefab`. `PlaHistoria` dirigeix les seqüències; `SessioPartida` decideix càrregues, cancel·lació i victòria.

`tools/unity_mac.sh prepare-history` integra només recursos narratius absents i les connexions necessàries. Conserva els actors, el guió, l’art dels nivells i les edicions existents. No cal preparar res per jugar o compilar. `check-history` valida referències i persistència; `review-history` exporta fotogrames dels quatre moments a `output/captures/6b-frames`, amb poses en 16:9/16:10. Aquesta revisió de càmera no inclou Canvas ni àudio i no substitueix jugar.

## Desenvolupament i proves

`CreaRiu` construeix el recorregut a partir dels prefabs i les entrades `[tipus, repeticions, obstacle]`; obstacle negatiu indica absència. Els mòduls necessiten un marcador `Fi`. `SequenciaRiu` programa les onades segons el progrés del raïl. Els recursos estan guardats a `Assets/Combat`, `Assets/Enemics`, `Assets/Nivell`, `Assets/Boss` i `Assets/Historia`; el prefab narratiu és a `Assets/Resources`. `TramNivell` defineix el següent entorn i el checkpoint; `SessioPartida` serialitza les càrregues i conserva l’estat. Durades configurades i comprovades a ×1: 100 s riu, 100 s cel i 80 s espai, més el combat final. El recorregut amb millora recollida ha registrat uns 315 s de joc actiu (5 min 15 s), separat de cinemàtiques i càrregues.

Amb l'Editor tancat, en aquest Mac:

```sh
tools/unity_mac.sh playtest-menu
tools/unity_mac.sh playtest-combat
tools/unity_mac.sh playtest-enemies
tools/unity_mac.sh playtest-level
tools/unity_mac.sh playtest-boss
tools/unity_mac.sh playtest-history
tools/unity_mac.sh check-encounters
tools/unity_mac.sh playtest-difficulty
tools/unity_mac.sh playtest-boss-real
tools/unity_mac.sh playtest-route-real
tools/unity_mac.sh check-history
python3 tools/verifica_base.py
```

Verificació actual en Unity 6000.5.0f1 a Mac: 23 comprovacions de trobades/persistència, 42 d’enemics, 43 de combat, 51 d’art, 18 d’actors/guió/persistència, 74 de nivell/vehicles/checkpoints, 34 de boss, 46 d’història i vuit de fitxers superades. Inclou recollides, visibilitat i intercepció dels trets, dues fases del boss, morts/reentrada, rescat únic i cancel·lació narrativa. Les edicions de material, prefab, escena, actor i càmera sobreviuen a la preparació. Els 366 fitxers d’art, història, recursos i models que existien en començar 6C conserven el mateix contingut.

La verificació 6C usa WASD/Input System a ×1, sense assignar posicions, curar o alterar salut. El boss bàsic sense bombes cau en 70,73 s des de l’entrada; la ruta completa des de l’accés 0 acaba sense morts en 315,21 s actius, amb millora recollida. Idealitza l’apuntat i coneix les amenaces: no és una partida humana. Les sondes sense disparar a esquerra alta/centre/dreta baixa perden una vida en 37,15/37,15/36,50 s. El fixture antic del boss amb posició assignada i rellotge ×4 es conserva separat com a regressió d’integració.

El combat alterna presentació, avís fix i atac: torretes amb línia de visió, patrulles amb entrada/creuament/sortida i ariets que comprometen la càrrega. Els trets fixen X/Y al pla de control i anticipen només l’avanç forçat del raïl; no segueixen els moviments WASD després del compromís. La mort retira el dany immediatament i anima restes sense col·lisions. Els drops trien una posició accessible i eviten volums de perill; els obstacles marquen el seu contorn i reaccionen al contacte. L’escombrat del boss dibuixa els límits dels colliders i un pas segur, mantenint visible nau, nucli i projectils.

Les builds 6C Mac universal i Windows x64 s’han generat correctament. A la build Mac 1280×800 s’han observat menú, accés 3, HUD, moviment, nucli del boss, contorns vermells de l’escombrat i guia del passadís, pausa i reentrada a CP2 després de morir. La victòria i el rescat complets estan comprovats en Play Mode. Queden la prova Windows, la revisió contínua dels quatre moments amb Canvas i so, una partida humana completa i la valoració final de rendiment/dificultat. La mostra curta del perfilador en Editor batch no acredita FPS del joc.

## Compilar

Per a Windows cal Windows Build Support de la mateixa versió. Aturar Play Mode i usar `Rescue > Build > Windows x64`; en Mac també es pot executar `tools/unity_mac.sh build-windows`. Copiar **tota** la carpeta `output/windows` i obrir `Rescue.exe` en Windows. Per a Mac: `tools/unity_mac.sh build-mac`.

Els menús `Rescue > Validacio` permeten executar les comprovacions des de l'Editor. `tools/unity_mac.sh check-art` comprova recursos, ancoratges i conservació d'edicions; `review-art` captura les càmeres dels quatre entorns (sense HUD).

## Editar trobades

Les aparicions viuen a `SequenciaRiu` de cada escena: progrés, prefab, altura/lateral i avís; repetir progrés forma un grup. Les durades s’editen a `CreaRiu`. Els actors de combat i premis viuen a `Assets/Enemics`, els obstacles a `Assets/Enemics` i `Assets/Nivell`, i el boss a `Assets/Boss/OVNI.prefab`. `VisualEnemic` controla peces/color/mort; `VisualEscombrat` deriva el dibuix dels mateixos volums que fan mal. Els colliders dels obstacles romanen separats de la vibració visual.

`prepare-encounters` integra el contingut absent una vegada i conserva després dades, materials i peces editades. `check-encounters` comprova referències i persistència incloent edicions manuals. `playtest-difficulty` executa boss bàsic, sondes fixes i ruta completa a ×1; `playtest-boss-real` i `playtest-route-real` permeten repetir-ne les parts. `review-combat` genera poses dels prefabs en un fixture amb raíl aturat, sense Canvas; no és una partida normal. No cal preparar res per jugar ni compilar.

## Editar l'art

`Assets/ArtRescue` conté els materials, escenaris, fites i els tres prefabs visuals compartits amb la història. Els vehicles conserven les malles de classe, treballen en metres amb +Z endavant i exposen cabina, dos canons i motors a `VisualVehicle`. La hitbox i el moviment viuen separats al jugador.

Els prefabs, materials i escenes guardats són els recursos editables. `Rescue > Preparar > Integrar direccio artistica` (`tools/unity_mac.sh prepare-art`) crea recursos absents i conserva les edicions existents. No cal executar-lo per jugar o compilar. Les fites es col·loquen amb `FitesRecorregut`, sense colliders, i les variants ambientals no modifiquen el raíl. La superfície del riu anima les ones al shader; la seva malla es pot recalcular explícitament amb `Rescue > Art > Recalcular malla procedural de superficie`, conservant el GUID.

Els preparadors històrics de combat, enemics, nivell i boss estan protegits: rebutgen la reconstrucció quan l'art actual està instal·lat, perquè substituirien contingut editat. El preparador d’història ja té un abast limitat i conserva les edicions. Per continuar, editar els recursos actuals o adaptar el preparador de l'àmbit corresponent; guardar les escenes abans de qualsevol operació de preparació.

## Recursos i referències

Es conserven els models i recursos del projecte original. El MP3 existent s'ha recuperat del commit inicial amb el mateix GUID; la pista s’acredita com [«Mesmerizing Galaxy» de Kevin MacLeod](https://incompetech.com/music/royalty-free/index.html?Search=Search&isrc=USUAN2300011), amb llicència [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Les llicències i els avisos dels paquets es conserven als seus fitxers.

Referències tècniques: [Splines 2.8](https://docs.unity3d.com/Packages/com.unity.splines@2.8/api/UnityEngine.Splines.SplineAnimate.html), [Input System 1.19](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.19/manual/Actions.html) i [Physics.SphereCastAll](https://docs.unity.com/en-us/engine/6000.5/script-reference/unityengine/physics/spherecastall).
