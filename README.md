Com afegir el projecte al Unity Hub:
  - Obrir Unity Hub.
  - A la pestanya "Instalaciones" clicar "Instalar Editor".
  - A la pestanya "Archivo" buscar i instal·lar Unity 6000.5.0f1 (versió exacta).
  - A la pestanya "Proyecyos" clicar "Añadir" > "Añadir desde repositorio".
  - Emplenar les dades necessàries (és possible que necessitis una clau de Git).
  - Clicar "Añadir proyecto".

Coses a tenir en compte:
  - Al obrir el projecte és possible que hagis de anar a "File" > "Open Scene", navegar a Assets/Scenes i obrir qualsevol de les escenes, després pots canviar d'escena directament fent doble-clic a l'escena a la pestanya inferior "Project" (en Assets/Scenes).
  - El riu no es veu a l'editor, es genera dinàmicament al executar el joc.
  - L'escena "MainMenu" està a mitges, falta part del terreny, que es reprodueixi l'escena inicial al prèmer "COMENÇAR", canviar el logotip i afegir els crèdits.
  - A la pestanya superior "Lighting" (o "Window" > "Panels" > "7 Lighting"), subpestanya "Environment", apartat "Other Settings" està la boira blava que es fa servir per simular l'aigua. L'atribut "End" de "Fog" es com de lluny veus.

Funcionament del riu:
  - En qualsevol de les dues escenes, al clicar el Riu al menú de l'esquerra "Hierarchy", veuràs al menú de la dreta "Inspector" que té una "Transform" i un "Crea Riu (Script)"
  - La "Transform" és la ubicació, rotació i escala del riu. No s'haurien de tocar.
  - El "Crea Riu (Script)" té els segënts camps:
    - Riu Prefabs: Son el conjunt de prefabs que s'usen per formar el riu (estàn emmagatzemats a Assets/Prefabs), el seu índex a la llista s'usarà més endevant.
    - Obstacle Prefabs: Son el conjunt de prefabs que s'usen per formar els obstacles (i enemics) al riu (també a Assets/Prefabs), el seu índex a la llista també s'usarà posteriorment.
    - Aigua Prefab: És el prefab de un bloc d'aigua individual (un altre cop a Assets/Prefabs). Es col·loquen 5 x 12 blocs per segment de riu.
    - Submari: És el submarí del nivell, serveix per anar desactivant el riu un cop aquest el passa. En l'escena "MainMenu" està posada la càmara, perquè null donaria error.
    - Segments Inicials: Nombre de segments del riu que contenen blocs d'aigua simultàniament. Hauria de ser la distància que veus dividida per 12.
    - Riu: És la llista que generarà el riu. Consta de n tuples de 3 elements (X, Y i Z):
      - X: Índex del prefab de Riu Prefabs que es vol afegir al riu.
      - Y: Nombre de vegades que es vol afegir aquest prefab consecutivament.
      - Z: Índex del prefab de Obstacle Prefabs que es vol afegir al primer segment dels Y segments que s'afegiràn. Un nombre negatiu indica que no s'ha d'afegir cap.
      - Per exemple: [1, 5, 0] vol dir que s'afegirà el Riu Prefab amb índex 1 (Esq en aquest cas) 5 vegades, i que en el primer d'aquests 5 hi haurà el prefab amb índex 0 de Obstacle Prefabs (Pont en aquest cas).
      - Si volguèssis tenir més d'un obstacle/enemic en una mateixa consecució de segments iguals, es pot dividir en dos. Per exemple per afegir un altre pont al tercer segment en el cas anterior, s'hauria de canviar [1, 5, 0] per [1, 2, 0] i [1, 3, 0].
      - S'haurà d'afegir algun prefab especial per a acabar el riu i passar a l'animació de riu->cel.
    - Cami: És l'spline que es genera per a que el submarí el segueixi. Ha d'existir prèviament.
    - Offset Sub: Posició relativa del submarí respecte a l'origen de cada segment de Riu Prefab. És el punt per on passarà l'spline.

Creació de prefabs per al riu:
  - Els prefabs del riu (per a Riu Prefabs i Obstacle prefabs) han de complir una sèrie de característiques. Mirar altres prefabs del mateix tipus
  - Per editar un prefab pots fer doble-clic al prefab a la pestanya inferior "Project" en Assets/Prefabs.
  - Prefab per a Riu Prefabs (segment de riu):
    - El primer fill del prefab ha de ser un "Empty" anomenat "Fi", col·locat al centre del final del segment.
    - El model 3D del segment ha d'estar ubicat per a que el centre del principi del segment estigui al centre del prefab.
    - Això es fa per a que al crear el riu, es posiciona cada segment al "Fi" de l'anterior.
  - Prefab per a Obstacle Prefabs (obstacles i enemics):
    - S'ha de tenir en compte que el centre del prefab estarà ubicat al centre del prefab del segment del riu en el qual s'ubicarà.
    - Pot ser útil duplicar un prefab de riu (com per exemple "Rec") i afegir els obstacles o enemics. Després eliminar el model del riu i "Fi".

Funcionament del submarí:
  - El submarí té la següent estructura:
    - Submarí: Existeix per a mantenir units el submarí i la càmera. També mou el conjunt a través del riu.*
      - CollisionSub: Capsa de col·lisió del submarí. Objecte principal del submarí amb la majoria de les seves funcionalitats.**
        - sub: Model complet del submarí. Manté units el model amb les llums i l'hèlix.
          - default: Model real 3D del submarí.
          - Area Light: Llum dreta del submarí.
          - Area Light (1): Llum esquerra del submarí.
          - subhel: Hèlix del submarí, conté una animació que itera entre tres estats.
            - subhel1: Primer estat de l'animació.
              - default: Model real 3D de l'estat.
            - subhel2: Segon estat de l'animació.
              - default: Model real 3D de l'estat.
            - subhel3: Tercer estat de l'animació.
              - default: Model real 3D de l'estat.
      - Main Camera: Càmera del jugador.***
        - Quad: No es fa servir, es manté per si es necessita en algun moment.
        - Canvas: Serveix per pintar la interfície gràfica.
          - Escut: Contador d'escut restant (vida).
  - *Submarí conté un script "Spline Animate". Té assignat "Cami" com a spline a seguir i va a velocitat "Movement" > "Method" > "Speed" (30). Pot ser útil baixar la velocitat per a veure millor què passa en alguns moments, però cal tenir en compte que en el joc final anirà a 30 i algunes coses no es veuen bé a menor velocitat (per exemple quan xoques amb la columna del pont, a menor velocitat veuràs els fragments atravessar la paret).
  - **CollisionSub conté tota la lògica del jugador, però té altres elements:
    - Box Collider: Necessari per detectar col·lisions amb altres objectes. Per a detectar-la veure l'script "Jugador (Script)" més endavant.
    - RigidBody: Això converteix el submarí en un objecte capaç de ser afectat per les físiques del joc (moure'l, infligir-li rotacions i forces, etc). Té desactivat l'ús de gravetat (no volem que caigui) i la rotació lliure (la gestionem per script).
    - "Jugador (Script)": És l'script important del jugador, té els següents camps:
      - Vides: Nombre de vides inicials (no implementat de moment).
      - Escut: Escut inicial i màxim del jugador. Durant la parida vas perdent escut quan et xoques o t'ataquen. A l'arribar a 0 perdries una vida i tornaries a l'últim checkpoint (inici del riu, cel, espai o boss).
      - Text Escut: L'element de text que mostra l'escut. En aquest cas és Escut (veure a la jerarquia de Submarí). Possiblement desapareixerà per a mostrar l'escut de forma més visual, les funcions internes ja hi estàn preparades.
      - Danyat Time: Temps d'invulnerabilitat al rebre mal (en segons). Si tornes a rebre mal dins d'aquest període de temps, s'ignora (per al objecte que produeix mal és com si haguès rebut mal igualment).
      - Material Danyat: Material que s'aplica al submarí quan és danyat. En aques cas es "Au", un material totalment vermell.
      - Move Action: La entrada del teclat, hauria de tenir un 2D vector amb Up, Down, Left i Right assignats a W, S, A i D respectivament.
      - Acceleracio: Acceleració lateral i vertical del submarí.
      - Max Horitzontal Vel: Velocitat màxima horitzontal.
      - Max Vertical Vel: Velocitat màxima vertical.
      - Max Horitzontal Pos: Posició màxima horitzontal.
      - Max Vertical Pos: Posició màxima vertical.
  - ***Main Camera té diversos elemets a tenir en compte:
    - Camera: Té el ZNear, ZFar, etc...
    - Audio Listener: Servei per a escoltar l'àudio tenint en compte la distància a la que es troben les fonts d'àudio (quan més lluny més fluix).
    - Skybox: Té un material que es pinta en el fons de l'escena (és blau òbviament).
    - Audio Source: Està desactivat, però si s'activa reprodueix la música de l'escena (de moment la que venia d'exemple).

Explicació dels scripts:
  - (Per fer).
