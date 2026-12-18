# Maletín de Estado

Endless runner 3D de tres carriles para Unity, con tema original y humorístico:
**El Expresidente** huye de la policía por una ciudad costera con un maletín
lleno de joyas, perseguido por **el Agente Bigote** en su patinete.

## Descargar y jugar

[Descargar la última versión para Windows](https://github.com/Guigarmon3/Maletin-de-Estado/releases/latest):
descomprime el ZIP y ejecuta `MaletinDeEstado.exe`.

## Vista previa

![Título de Maletín de Estado](qa/01_titulo.png)

![Partida en la calle](qa/03_calle.png)

## Qué es

- Tres carriles, cambio lateral, salto y derrapada (fórmula *Subway Surfers*).
- Joyas en vez de monedas: anillo (120 €), collar (650 €) y corona (2 600 €,
  flota alto y exige saltar).
- Diez obstáculos graciosos: patrulla, contenedor, obras, moto aparcada,
  churrería, terraza, turista con selfi, pancarta, tendedero y palomas.
- Barra de **persecución**: cada golpe acerca al Agente Bigote; al llenarse,
  arresto y titular de prensa generado según la partida.
- Power-ups: **imán de joyas** (9 s) e **indulto** (escudo de un golpe).
- **Tutorial de 5 páginas** al arrancar: controles, joyas y power-ups, qué
  obstáculo se esquiva con cada acción y cómo funciona la persecución. Además,
  la primera vez que aparece cada obstáculo durante la partida se muestra un
  aviso con lo que hay que hacer para evitarlo.
- Récord persistente en `PlayerPrefs`.

## Stack

- Unity **6000.0.85f2** con pipeline URP.
- C# puro. Todo el juego se monta en runtime con primitivas (`Bootstrap` usa
  `RuntimeInitializeOnLoadMethod`): no hay prefabs, modelos ni assets externos.
- HUD con uGUI creado por código.

## Cómo abrir y ejecutar

1. Abrir el proyecto con Unity Hub (versión 6000.0.85f2 o compatible).
2. Abrir `Assets/Scenes/SampleScene.unity`.
3. Pulsar **Play**. El juego se construye solo al arrancar.

La escena de la plantilla solo aporta cámara, luz y volumen: si algo no
aparece, es que no se está ejecutando `Bootstrap`.

## Controles

| Tecla | Acción |
|---|---|
| `A` / `←` | Carril izquierdo |
| `D` / `→` | Carril derecho |
| `Espacio` / `W` / `↑` | Saltar |
| `S` / `↓` | Deslizarse |
| `Espacio` / `Enter` / clic | Avanzar página del tutorial; empezar la partida |
| `←` / `Retroceso` | Página anterior del tutorial |
| `Esc` | Saltar el tutorial (deja la pantalla de título) |
| `T` | Volver a abrir el tutorial desde el título |
| `R` / `Enter` | Reintentar tras el arresto |

## Build de Windows

Desde el menú **Maletin → Build Windows**, o por línea de comandos:

```powershell
Unity.exe -batchmode -quit -projectPath "<ruta>" `
  -executeMethod Maletin.EditorTools.BuildGame.BuildWindows `
  -logFile "<ruta>\unity-build.log"
```

Salida: `Build/MaletinDeEstado.exe` (1280×720, ventana redimensionable).

## QA automático

El ejecutable acepta el argumento `-qa` y la variable de entorno `MALETIN_QA`
(carpeta de salida). El modo QA juega solo, fuerza golpes, recorre las páginas
del tutorial y guarda capturas `00_tutorial_1` … `00_tutorial_5`, los retratos,
`01_titulo` … `08_final`, y escribe el estado en el log del jugador.

## Estructura

```
Assets/Scripts/
  Bootstrap.cs         Monta la escena completa al arrancar
  Palette.cs           Paleta y materiales (Lit y emisivos con caché)
  Prim.cs              Atajos para crear primitivas
  CharacterBuilder.cs  Modelos del Expresidente y del Agente Bigote
  PlayerController.cs  Carriles, salto, derrapada, golpes y power-ups
  GameManager.cs       Estados, velocidad, botín, persecución y récord
  TrackSpawner.cs      Generación y reciclaje de tramos de ciudad
  Props.cs             Ciudad, obstáculos, joyas y power-ups
  Chaser.cs            Patinete del Agente Bigote según el calor
  CameraRig.cs         Cámara, FOV dinámico, shake y cámara de arresto
  Hud.cs               Título, HUD, avisos y pantalla final
  QaDirector.cs        Modo de verificación automática (-qa)
Assets/Editor/
  BuildGame.cs         Build reproducible de Windows
```

## Estado

Jugable y verificado con build real. Las capturas de QA viven en `qa/`.
