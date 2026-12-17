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

La campanya té 19/25/22 enemics a riu/cel/espai. Destruir torreta, patruller i embestidor deixa respectivament escut (+35 fins100), làser doble i bomba (+1 fins5). El premi neix al punt mundial de mort, segueix la spline i deriva cap a una zona accessible; cal tocar-lo físicament. Si el pas està bloquejat espera i es retira si no es resol, sense travessar parets. Els ponts es trenquen i tenen pas lateral; els marcs resistents tenen un forat real per creuar amb WASD.

Les cinemàtiques duren 29,5 s en conjunt i no es repeteix la introducció en morir. Els accessos entren directament al joc, sense introducció.

Els accessos 0–3 funcionen al menú i durant joc, pausa, mort o càrrega, també a la build. Cadascun crea tres vides, escut complet, dues bombes i làser bàsic; l'accés 3 fixa CP2 per a la mort posterior. Si es prem una altra tecla mentre carrega, s'aplica l'últim destí abans de retornar el control.

## Persecució i obstacles

El rastre segueix la spline i entra/surt de manera contínua; al riu apareix dues vegades, lluny del submarí. Campanya amb 19/25/22 enemics a riu/cel/espai, fins a dos per grup. La geometria opaca impedeix avisos/trets ocults; no hi ha seguiment després de fixar el tret. Els punts de vida originals es conserven.

La resclosa del riu deixa 2,65 × 2,16 m de pas, el pòrtic amb turbines del cel 3,02 × 2,36 m i el marc orbital 2,94 × 2,32 m. Centra el vehicle amb WASD entre les guies cian. Les barres fan 0,45 m d'amplada i 0,65 de profunditat. Tocar-les amb el cos o una ala resta 15 d'escut una sola vegada per passada. Els atacs s'ajornen quan el marc és pròxim. Davant les fletxes cap enfora, esquiva pels costats. El pilar del pont es pot trencar.

L'escut és un mòdul amb carcassa, bobina i nucli verd; el làser doble té dos emissors, acumulador i dissipadors; la bomba té carcassa de torpede, anells, aletes i nucli ambre. Els colors i les etiquetes n'indiquen el recurs; el radi i les regles de recollida es conserven.

Les torretes apareixen a140–210 m segons la velocitat i les oclusions del tram i queden ancorades al món. Patrullers i ariets entren des de65/70 m seguint posició i orientació futures de la spline; s'acosten progressivament a la zona de combat. `SequenciaRiu` exposa les tres distàncies. Cel i espai fan servir plataformes defensives amb propulsors i collider compacte; el riu conserva el suport terrestre. No es canvien càmeres ni punts de vida per donar anticipació.

## Combat final

L'OVNI té un nucli frontal cian vulnerable i una cuirassa que atura els trets. Alterna ràfegues dirigides a una posició fixada i un feix fi que fixa l'altura durant l'avís i escombra horitzontalment: canvia d'altura amb W/S. Durant el feix tanca el nucli. A mitja vida fa dos passes consecutius, cadascun amb avís propi. Cada passe causa com a màxim un impacte de 18 i no empeny la nau. Reprendre després de pausa torna a donar l'avís del feix. La barra superior indica la vida i l'estat del nucli.

Només es guanya reduint la vida del boss a zero. Els atacs i el camp de captura s'aturen; el drac queda lliure, deixa l'amic sobre un suport i els protagonistes es retroben abans de mostrar la victòria. Morir al boss torna a CP2. Nova partida torna a l'inici amb recursos bàsics i tres vides. Si coincideixen impactes letals, el primer resultat vàlid bloqueja l'altre.

## Història i personatges

Els actors articulats d’`Assets/Historia` es reutilitzen a les cinemàtiques, les aparicions de persecució i el boss. L’amic porta jaqueta blava i bufanda groga; el pilot, jaqueta coral, gorra i ulleres. El tentacle té una pell contínua i agarre; el drac, mandíbula, ales amb articulació i cua. Els ancoratges de boca, cintura, mans, cabines i presó estan assignats als prefabs.

`GuioHistoria.asset` defineix durades, enquadraments, textos i senyals de so: moll 7,5 s, drac 7,5 s, abducció 6,5 s i retrobament 8 s (29,5 s totals). La derrota del boss afegeix 0,65 s d’avaria abans del rescat. Els punts i intervals d’acció s’editen al prefab `Assets/Resources/HistoriaRescue.prefab`. `PlaHistoria` dirigeix les seqüències; `SessioPartida` decideix càrregues, cancel·lació i victòria.

`tools/unity_mac.sh prepare-history` integra només recursos narratius absents i les connexions necessàries. Conserva els actors, el guió, l’art dels nivells i les edicions existents. No cal preparar res per jugar o compilar. `check-history` valida referències i persistència; `review-history` exporta fotogrames dels quatre moments a `output/captures/6b-frames`, amb poses en 16:9/16:10. Aquesta revisió de càmera no inclou Canvas ni àudio i no substitueix jugar.

## Revisió 6I

La cabina distingeix l'objectiu, els avisos de perill i els punts de control. Les recollides apareixen sota l'inventari, sense substituir una ordre d'esquiva. El patruller abandona l'enquadrament abans de retirar-se.

Els claudàtors de la mira indiquen adquisició i la creu confirma dany efectiu.

Els prefabs estan preparats. Per repetir les proves amb l'Editor tancat, fes servir `tools/unity_mac.sh check-encounters`, `check-presentation-layout`, `measure-6h`, `check-6h` i `playtest-6h`. Les tres últimes ordres reutilitzen els pilots de campanya. Fes-les en una còpia de treball per conservar les captures prèvies de la carpeta de sortida. El mètode d'Editor `Validacio6H.Mostres` aïlla passos, girs, visibilitat i abast. `PrepararPassos.Executar` només és necessari per migrar prefabs antics.

El manifest local de la revisió és `output/candidato-6i/manifest.json`. Es pot verificar amb `python3 tools/verifica_candidato.py comprobar --manifest output/candidato-6i/manifest.json`. Els resultats de revisions anteriors són històrics.

## Desenvolupament i proves

`CreaRiu` construeix el recorregut a partir dels prefabs i les entrades `[tipus, repeticions, obstacle]`; obstacle negatiu indica absència. Els mòduls necessiten un marcador `Fi`. `SequenciaRiu` programa les onades segons el progrés del raïl. Els recursos estan guardats a `Assets/Combat`, `Assets/Enemics`, `Assets/Nivell`, `Assets/Boss` i `Assets/Historia`; el prefab narratiu és a `Assets/Resources`. `TramNivell` defineix el següent entorn i el checkpoint; `SessioPartida` serialitza les càrregues i conserva l’estat. Durades configurades i comprovades a ×1: 100 s riu, 100 s cel i 80 s espai, més el combat final. El recorregut amb millora recollida ha registrat uns 316 s de joc actiu (5 min 16 s), separat de cinemàtiques i càrregues.

Amb l'Editor tancat, en aquest Mac:

```sh
tools/unity_mac.sh playtest-menu
tools/unity_mac.sh playtest-combat
tools/unity_mac.sh playtest-enemies
tools/unity_mac.sh playtest-level
tools/unity_mac.sh playtest-boss
tools/unity_mac.sh playtest-history
tools/unity_mac.sh check-encounters
tools/unity_mac.sh check-presentation-assets
tools/unity_mac.sh check-presentation-layout
tools/unity_mac.sh check-presentation
tools/unity_mac.sh playtest-difficulty
tools/unity_mac.sh playtest-boss-real
tools/unity_mac.sh playtest-route-real
tools/unity_mac.sh check-history
python3 tools/verifica_base.py
```

Resultats històrics anteriors a 6H en Unity 6000.5.0f1 a Mac: 32 comprovacions integrades de presentació, 18 de retocs i quatre de persistència; 23 de trobades, 67 d’enemics/recorregut (6F), 43 de combat, 51 d’art, 18 d’actors/guió, 74 de nivell/checkpoints, 46 de boss (6E), 46 d’història i vuit estàtiques superades. El recorregut 6D amb WASD a ×1 acaba sense morts en 316,02 s actius, amb apuntat ideal; derrota per perills i reinici també comprovats. Els 390 recursos previs d’art/narrativa/models conserven el mateix contingut. Captures amb Canvas a 720p, 1080p i 16:10 a `output/captures/6d`, fetes amb càmera/RenderTexture, no finestra nativa.

6E substitueix les parets del boss pel feix avisat: 46 casos físics/cicle superats. Bàsic sense bombes amb WASD a ×1: 71,57 s fins a mort del boss, tres vides i 100 d'escut; marge vertical conservador mínim 0,41 m en ambdues fases. Ruta completa amb millora recollida: 316,11 s actius. Clip amb Canvas a `output/clips/6e-boss-basico-hud-sin-audio.mp4`, mostrejat aproximadament a 6/s i sense àudio; apuntat ideal, no partida humana. `tools/unity_mac.sh prepare-beam` migra només l'atac/ajuda si falta; no cal executar-lo per jugar.

Registre històric 6F: ruta amb WASD a ×1, 316,05 s actius, tres vides i 100 d'escut; apuntat ideal. Comparació abans/després i casos de premis bloquejats superats. Captures amb Canvas a `output/captures/6f`, clips de rastre sense àudio a `output/clips/6f-rastre-*-sin-audio.mp4`. `tools/unity_mac.sh prepare-chase` migra només contingut pendent i conserva el boss 6E; no cal executar-lo per jugar. Models del riu: només lectura de malla activada per oclusió, amb geometria/GUID conservats. Revisions humana, escolta i Windows continuen pendents.

La verificació 6C usa WASD/Input System a ×1, sense assignar posicions, curar o alterar salut. El boss bàsic sense bombes cau en 70,73 s des de l’entrada; la ruta completa des de l’accés 0 acaba sense morts en 315,21 s actius, amb millora recollida. Idealitza l’apuntat i coneix les amenaces: no és una partida humana. Les sondes sense disparar a esquerra alta/centre/dreta baixa perden una vida en 37,15/37,15/36,50 s. El fixture antic del boss amb posició assignada i rellotge ×4 es conserva separat com a regressió d’integració.

La bomba vola en la direcció del ratolí i explota al primer contacte vàlid o als 120 m de recorregut lliure: 80 de dany en radi 4,5 m, útil contra grups; clic dret i una unitat per pulsació. Una paret pròxima també la detona. Una explosió que causa dany real confirma la retícula. La pràctica permet comprovar-ho contra tres dianes.

La guia enemiga surt del canó ja orientat, segueix la direcció d’intercepció i continua fins darrere el pla del jugador, amb extrem desvanit i anell emissor petit. És un avís; el dany el causa el projectil o la càrrega. Material transparent compartit, sense instàncies per fotograma.

El combat alterna presentació, avís fix i atac: torretes amb línia de visió, patrulles amb entrada/creuament/sortida i ariets que comprometen la càrrega. Els trets fixen X/Y al pla de control i calculen el temps de vol sobre la spline futura real; no segueixen els moviments WASD després del compromís. Presentació de 0,65 s, avís de 0,8 s (0,9 en càrrega), recàrrega de 1,25/1,35 s i projectils de 48/44 m/s. La mort retira el dany immediatament i anima restes sense col·lisions. Els drops trien una posició accessible i eviten volums de perill; els obstacles marquen el seu contorn i reaccionen al contacte. El feix del boss comparteix extrems i radi entre la càpsula física i la línia lluminosa; la guia ambre anticipa l'altura fixada. Nau, nucli i projectils queden visibles.

Registre històric **6G, 13 de desembre**: recorregut complet des del botó de menú amb tota la història, **315,93 s actius** i 29,66 s narratius, tres vides i 85 d'escut; WASD ×1 i apuntat ideal. 70 comprovacions d'enemics/persecució/precisió, 74 de nivell/CP, 43 de combat, 46 de boss, 46 d'història, 23 de trobades/persistència, 18 d'UI, 51 d'art, 18 d'actors i 8 estàtiques superades. Captures amb HUD i inventari canònic etiquetat a `output/captures/6g`. Registre i límits a `docs/VERIFICACION_6G_MAC.json`.

Builds Mac universal i Windows x64 generades correctament (Windows: 0 errors/0 avisos); arrencada Mac CLI de 20,06 s sense excepcions ni JobTempAlloc, tancament deliberat. Adam informa de bon funcionament general en Mac i Windows del candidat anterior; els tres ajustos d'aquesta versió necessiten revisió breu. En els retocs s'ha recuperat l'accés natiu Mac i s'ha fet la revisió parcial indicada més avall; escolta, focus/formats exhaustius, perfil de Player i execució Windows del candidat actual continuen pendents. El perfil RT continu d'Editor a 720p identifica el seu cost CPU, no FPS natius.

El manifest històric `output/candidato-retocs/manifest.json` identifica fonts, recursos, configuració i tots els fitxers dels binaris amb SHA256. `python3 tools/verifica_candidato.py comprobar --manifest output/candidato-retocs/manifest.json` confirma que es conserven; `crear` només s'utilitza per identificar deliberadament un candidat nou després de reconstruir-lo i revisar-lo. El catàleg `output/candidato-6g/evidencias.json` conserva les evidències 6G amb data/modalitat original; les imatges de guia, bomba i ajuda actuals són a `output/captures/retocs`. Següents: 7 memòria/demo i 8 Windows/paquet.

## Compilar

Per a Windows cal Windows Build Support de la mateixa versió. Aturar Play Mode i usar `Rescue > Build > Windows x64`; en Mac també es pot executar `tools/unity_mac.sh build-windows`. Copiar **tota** la carpeta `output/windows` i obrir `Rescue.exe` en Windows. Per a Mac: `tools/unity_mac.sh build-mac`.

Els menús `Rescue > Validacio` permeten executar les comprovacions des de l'Editor. `tools/unity_mac.sh check-art` comprova recursos, ancoratges i conservació d'edicions; `review-art` captura les càmeres dels quatre entorns (sense HUD).

## Interfície i àudio

El HUD separa escut, vides/bombes, làser/roll, progrés i boss; la retícula confirma dany real amb una creu i bloqueig amb dues plaques. Els controls complets viuen a ajuda i pausa; la pràctica conserva les seves indicacions pròpies. Menús, estats i HUD comparteixen `EstilInterficie`, amb marges i escala 1280×720. El menú utilitza el submarí i els recursos del riu de la partida.

`MusicaRescue` és fill de la sessió i utilitza el prefab de Resources: les pistes continuen entre escenes, la percussió de reforç es retira durant la història i totes dues segueixen la pausa d’àudio. Combat limita sis veus, amb canal d’avís propi i làser més discret; UI pot sonar en pausa. Els efectes utilitzen contorns oberts i espurnes, amb un flash curt del jugador separat de la immunitat.

`tools/unity_mac.sh prepare-presentation` integra una vegada menú, música i materials/etiquetes; conserva després les edicions. `check-presentation-assets` comprova persistència; `check-presentation-layout` repeteix només els retocs de menú/HUD i confirmació. `check-presentation` revisa Canvas en 720p/1080p/16:10, derrota/reinici i ruta WASD ×1; `review-presentation` demana el mateix amb Editor de finestra. Captures amb Canvas a càmera/RenderTexture en `output/captures/6d`: inclouen UI, però no són captures natives. Les comprovacions no substitueixen escoltar i jugar.

## Editar trobades

Les aparicions viuen a `SequenciaRiu` de cada escena: progrés, prefab, altura/lateral i avís; repetir progrés forma un grup. Les durades s’editen a `CreaRiu`. Els actors de combat i premis viuen a `Assets/Enemics`, els obstacles a `Assets/Enemics` i `Assets/Nivell`, i el boss a `Assets/Boss/OVNI.prefab`. `VisualEnemic` controla peces/color/mort; `FeixBoss` comparteix geometria visible i col·lisió del feix. Els colliders dels obstacles romanen separats de la vibració visual.

`prepare-encounters` integra el contingut absent una vegada i conserva després dades, materials i peces editades. `check-encounters` comprova referències i persistència incloent edicions manuals. `playtest-difficulty` executa boss bàsic, sondes fixes i ruta completa a ×1; `playtest-boss-real` i `playtest-route-real` permeten repetir-ne les parts. `review-combat` genera poses dels prefabs en un fixture amb raíl aturat, sense Canvas; no és una partida normal. No cal preparar res per jugar ni compilar.

`prepare-final` integra els ajustos 6G de marc, avisos i mòduls una vegada i conserva edicions posteriors. `playtest-final` revisa des del botó de menú amb tota la història i perfila dues mostres de render a textura en Editor. `review-final-entities` captura els prefabs canònics amb HUD i raíl aturat; posa els premis davant de càmera per veure'n el model. No cal executar preparadors per jugar.

## Editar l'art

`Assets/ArtRescue` conté els materials, escenaris, fites i els tres prefabs visuals compartits amb la història. Els vehicles conserven les malles de classe, treballen en metres amb +Z endavant i exposen cabina, dos canons i motors a `VisualVehicle`. La hitbox i el moviment viuen separats al jugador.

Els prefabs, materials i escenes guardats són els recursos editables. `Rescue > Preparar > Integrar direccio artistica` (`tools/unity_mac.sh prepare-art`) crea recursos absents i conserva les edicions existents. No cal executar-lo per jugar o compilar. Les fites es col·loquen amb `FitesRecorregut`, sense colliders, i les variants ambientals no modifiquen el raíl. La superfície del riu anima les ones al shader; la seva malla es pot recalcular explícitament amb `Rescue > Art > Recalcular malla procedural de superficie`, conservant el GUID.

Els preparadors històrics de combat, enemics, nivell i boss estan protegits: rebutgen la reconstrucció quan l'art actual està instal·lat, perquè substituirien contingut editat. El preparador d’història ja té un abast limitat i conserva les edicions. Per continuar, editar els recursos actuals o adaptar el preparador de l'àmbit corresponent; guardar les escenes abans de qualsevol operació de preparació.

## Recursos i referències

Es mantenen els models del projecte de classe. «Estela» i «Impuls» són una composició i una capa rítmica originals per a Rescue, sintetitzades sense mostres de tercers. Formen un bucle de 48 compassos a 144 BPM (80 s). La base manté la tonalitat i el tempo des del menú. El reforç rítmic entra per trams i guanya pes en les dues fases del boss. Les llicències i els avisos dels paquets es conserven als seus fitxers.

Els 39 efectes WAV d'`Assets/Audio/RescueSFX` són síntesi pròpia del projecte, sense mostres externes; `tools/genera_sons.py` permet reproduir-los. Combinen cos tonal/FM, parcials de metall, soroll filtrat i envolupants, amb motors diferents per vehicle. `Assets/Resources/BancSoRescue.asset` centralitza clips i nivells de música, efectes, UI i motors; les fonts continuen pertanyent als sistemes existents (sis veus de combat). Mostres de la mescla i comparatives a `output/6i`.

Referències tècniques: [Splines 2.8](https://docs.unity3d.com/Packages/com.unity.splines@2.8/api/UnityEngine.Splines.SplineAnimate.html), [Input System 1.19](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.19/manual/Actions.html) i [Physics.SphereCastAll](https://docs.unity.com/en-us/engine/6000.5/script-reference/unityengine/physics/spherecastall).

Retocs posteriors a 6G: `prepare-refinements` integra només guia, bomba i ajuda amb marcadors de conservació; no cal executar-lo per jugar. `review-refinements` captura els prefabs canònics i comprova origen/direcció/continuïtat de guia. Informe històric anterior a main7ccc47a/6H: `docs/VERIFICACION_RETOCS_MAC.json`. 44 proves de combat, 70 d’enemics, 6 de guia i regressions de nivell/boss/UI superades; revisió humana/Windows d’aquest candidat pendent.

Revisió nativa històrica del candidat de retocs per CUA: menú, Riu, dany/reaparició, pausa, navegació amb teclat, pràctica i consum de bomba observats. L’eina d’àudio rebutja la gravació per manca de suport del model; escolta i Windows actual pendents. No es declara victòria completa nativa ni perfil de FPS.
