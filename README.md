# 🚆 Carril Rápido

Juego de **corredor infinito de tres carriles**, inspirado en los clásicos de correr, esquivar y recoger monedas como *Subway Surfers*. Tu corredor avanza solo por una pista en **perspectiva 3D**: tú decides en qué carril ir, cuándo saltar y cuándo agacharte para esquivar barreras, muros y trenes.

Está desarrollado en **C# con Windows Forms (.NET Framework 4.5)**. Este juego fue creado **100 % a base de código**: no usa imágenes ni archivos de audio, y **hasta la música se genera por código**.

> 🔞 El juego muestra una pantalla de verificación de edad al iniciar (contenido para mayores de 18 años).
>
> ℹ️ Proyecto educativo, **no afiliado** a Subway Surfers ni a sus creadores.

---

## 📸 Capturas de pantalla

<p align="center">
  <img src="https://github.com/user-attachments/assets/06f8effd-cc97-4745-a00e-c3b7a9c51b6c" width="850" alt="Carril Rápido: pantalla del juego">
</p>

<p align="center">
  <img src="https://github.com/user-attachments/assets/39c29e48-97c7-4396-ba91-79c8fbb8a161" width="850" alt="Carril Rápido: partida en curso">
</p>

El juego se dibuja en una ventana de **800 × 450 px** con un estilo minimalista y oscuro. La pista se ve en **perspectiva**: los obstáculos nacen en el horizonte y crecen al acercarse a ti. Esto es lo que verás en pantalla:

| Elemento | Descripción |
|----------|-------------|
| **Pista de 3 carriles** | Carril izquierdo, central y derecho. El corredor se desliza suavemente entre ellos. |
| **Corredor** | Se mantiene en la parte baja de la pantalla. Puede saltar, agacharse y deja una **estela de partículas** al correr. |
| **Barreras bajas** | Se esquivan **saltando**. Sobre cada una flota una moneda como recompensa por saltar. |
| **Barreras altas** | Se esquivan **agachándose**; vienen sostenidas por patas. |
| **Muros y trenes** | No se pueden pasar: hay que **cambiar de carril**. Los trenes son largos (500 de profundidad). |
| **Monedas** | Doradas. Cada una suma puntos. Suelen aparecer en línea de 5 sobre el carril libre. |
| **Puntos y monedas** | Arriba a la izquierda: `Puntos: N` y `Monedas: N`. |
| **Mejor puntuación** | Arriba a la derecha, con el porcentaje de `Velocidad`. |
| **Música ON/OFF** | Indicador en la esquina inferior derecha (tecla `M`). |

Durante los **primeros 5 segundos** aparece una ayuda en la parte inferior con los controles básicos, que se desvanece sola.

### 🎨 Los colores cambian mientras avanzas

Cada **250 metros** el fondo y el color de acento pasan suavemente a otra de las **4 paletas**: azul/cian, violeta/rosa, verde oscuro/menta y marrón/naranja.

---

## 🎮 Cómo se juega

1. Al abrir el juego, responde a la pregunta de edad: **S** = tengo 18 años o más, **N** = salir.
2. En el menú, presiona **ESPACIO**, **↑** o **Enter** para empezar.
3. Cambia de carril, salta o agáchate para esquivar los obstáculos.
4. **Recoge monedas** para sumar puntos extra.
5. Si chocas con un obstáculo, la partida termina y verás tus **puntos y monedas**. Si superaste tu marca, aparece **"¡Nuevo récord!"**.
6. Presiona **ESPACIO** o **Enter** para volver a jugar.

### Controles

| Acción | Teclado | Ratón |
|--------|---------|-------|
| Cambiar de carril | `←` `→` o `A` `D` | Deslizar a los lados |
| Saltar | `↑`, `W` o `Espacio` | Deslizar hacia arriba o **clic** |
| Agacharse | `↓` o `S` | Deslizar hacia abajo |
| Pausa | `P` | — |
| Música ON/OFF | `M` | — |
| Menú / salir | `Esc` | — |

> 💡 Si presionas **abajo en el aire**, caes rápido y te agachas al aterrizar. Si cambias de ventana, el juego se **pausa automáticamente**.

---

## 🧱 Obstáculos y cómo esquivarlos

| Obstáculo | Cómo se esquiva | ¿Qué pasa si chocas? |
|-----------|-----------------|----------------------|
| **Barrera baja** | Saltando (hay que elevarse lo suficiente) | Pierdes si vas por el suelo |
| **Barrera alta** | Agachándote | Pierdes si vas de pie |
| **Muro** | Cambiando de carril | Pierdes |
| **Tren** | Cambiando de carril | Pierdes |

El generador de pistas **siempre deja al menos un carril libre** en cada fila, y ese carril libre cambia como máximo un carril respecto a la fila anterior, de modo que el juego siempre se puede superar.

### 📈 Dificultad progresiva

- La velocidad empieza en **100 %** y sube poco a poco hasta un máximo de **200 %**, que se alcanza tras unos 80 segundos de juego.
- Las filas de obstáculos se generan a intervalos de entre 1.35 y 1.95 segundos, y la distancia entre filas crece con la velocidad. La dificultad viene de que todo se mueve más rápido por la pantalla.

### 🏆 Puntuación

```
Puntos = metros recorridos + (monedas × 10)
```

Tu mejor puntaje se guarda automáticamente en `%APPDATA%\CarrilRapido\mejor.txt`.

---

## ✨ Características

- 🛤️ **Perspectiva pseudo-3D** con horizonte, líneas de carril y objetos que se escalan según la distancia.
- 🎵 **Música ambiental generada por código**: un bucle de 8 compases a 100 BPM con progresión *Cmaj7 – Am7 – Fmaj7 – G6* y melodía en escala pentatónica.
- 🔊 **Sonido de choque** también sintetizado.
- 🖱️ **Control con teclado o ratón** (gestos de deslizamiento).
- ✨ **Partículas**: estela del corredor, chispas al recoger monedas y explosión al chocar.
- 💾 **Mejor puntaje guardado** entre sesiones.
- ⏱️ **Física con paso fijo de 60 FPS** para que el salto y la velocidad se sientan igual en cualquier equipo.
- ⏸️ **Pausa manual y automática** al cambiar de ventana.

---

## 🧰 Tecnologías

| Tecnología | Uso |
|------------|-----|
| C# | Lenguaje principal (todo el código está en español) |
| Windows Forms | Ventana, teclado y ratón |
| System.Drawing (GDI+) | Dibujo de la pista, los objetos y las partículas |
| System.Media (`SoundPlayer`) | Reproducción de la música y el choque sintetizados |
| .NET Framework 4.5 | Plataforma de ejecución |

---

## 📁 Estructura del proyecto

```
Subway-Surfers-version-C-/
├── README.md
├── CarrilRapido.zip             # Copia comprimida del proyecto
└── CarrilRapido/
    ├── CarrilRapido.sln         # Solución de Visual Studio
    ├── CarrilRapido.csproj      # Archivo de proyecto
    ├── LEEME.txt                # Guía rápida en español
    ├── Programa.cs              # Punto de entrada
    ├── FormularioJuego.cs       # Pantallas, perspectiva, física, colisiones y controles
    ├── Entidades.cs             # Clases Objeto y Particula, y los tipos de estado
    └── Sintetizador.cs          # Música y sonido de choque generados por código
```

### Estados del juego

`Edad` → `Menu` → `Jugando` ⇄ `Pausa` → `Perdido` → (vuelve a `Jugando`)

---

## ▶️ Cómo ejecutarlo

### Requisitos

- Windows.
- [Visual Studio](https://visualstudio.microsoft.com/) (2012 o superior, incluida la edición Community) con soporte para **.NET Framework 4.5**.

### Pasos

1. Clona el repositorio:
   ```bash
   git clone https://github.com/Aldair-Desarrollador-de-Software/Subway-Surfers-versi-n-C-.git
   ```
2. Abre `CarrilRapido/CarrilRapido.sln` con Visual Studio.
3. Pulsa **F5** para compilar y ejecutar.

También puedes compilar con *Compilar → Compilar solución* y abrir `bin\Debug\CarrilRapido.exe`. No necesita instalar paquetes ni archivos de audio.

---

## 🛠️ Personalización

Todo en `FormularioJuego.cs`, salvo la música:

| Qué quieres cambiar | Dónde |
|---------------------|-------|
| Velocidad inicial y máxima | `PasoJugando` → `650f` y `1300f` en la línea de velocidad |
| Altura del salto | `const float ImpulsoSalto` |
| Gravedad | `const float Gravedad` |
| Separación entre filas de obstáculos | `distanciaParaFila +=` |
| Altura del cuerpo / al agacharse | `AlturaCuerpo` y `AlturaAgachado` |
| Colores | Arreglos `fondos` y `acentos` |
| Música (acordes y melodía) | `Sintetizador.cs` → arreglos `acordes` y `notas` |

---

## 🚀 Ideas para mejorar

- Potenciadores (imán de monedas, doble puntaje, salto alto).
- Vidas o escudo en lugar de perder al primer choque.
- Más tipos de obstáculos y diferentes escenarios.
- Selector de personajes o *skins*.
- Tabla de mejores puntuaciones.
- Soporte para mando.

---

## 📄 Licencia

Proyecto con fines educativos y de entretenimiento. Es un homenaje a los juegos de corredor infinito y **no está afiliado a Subway Surfers**. Agrega aquí la licencia de tu preferencia (por ejemplo, MIT).
