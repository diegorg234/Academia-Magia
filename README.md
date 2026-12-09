# 🧙‍♂️ Academia Magia

Aplicación móvil para **Android** desarrollada en **Unity** con **C#** que reúne cuatro minijuegos distintos conectados desde un menú principal. El proyecto está planteado en formato horizontal y pensado para jugarse directamente en el teléfono, sacando el máximo partido al hardware del dispositivo mediante controles táctiles, sensores de movimiento, reconocimiento de voz y detección de gestos por cámara.

* **Autores:** Diego y Mathias

---

## 🏰 Temática

El juego está ambientado en una prestigiosa **academia de magia** donde el jugador asume el rol de un aprendiz que debe superar distintas pruebas prácticas para completar su formación. Cada asignatura o prueba corresponde a un minijuego independiente con su propia mecánica única, siendo accesibles en cualquier orden desde el menú inicial.

---

## ✨ Los cuatro minijuegos

### 1. 🧪 Preparación de pociones
Prueba de alquimia y memoria en la que el aprendiz debe elaborar brebajes mágicos siguiendo las indicaciones de un libro de recetas. El objetivo es completar la fórmula correctamente sin cometer errores antes de que la mezcla se estropee.
* **Mecánica:** Arrastra los ingredientes en el orden exacto de la receta y suéltalos dentro del caldero sin equivocarte.

### 2. 🔮 La esfera encantada
Desafío de destreza, pulso y equilibrio en el que hay que guiar una esfera mágica a través de un tablero lleno de obstáculos y peligros. El objetivo es alcanzar el portal de meta evitando caer o chocar con las trampas.
* **Mecánica:** Inclina el teléfono móvil para controlar la física y el movimiento de la esfera por el escenario.

### 3. 🧭 Hechizos (Laberinto de Voz)
Prueba de orientación espacial y lógica en un laberinto 3D donde hay que guiar al mago hasta el cofre de la meta. En lugar de mover al personaje en tiempo real con un *joystick* tradicional, el jugador debe planificar y encadenar una lista de instrucciones (por voz o escritas) para luego ejecutar el recorrido completo de una sola vez.
* **Mecánica:** Pulsa el botón de escuchar y dicta órdenes de voz (`avanza`, `retrocede`, `gira`) para programar la ruta del mago hasta la salida.

### 4. ⚡ Duelo mágico
Minijuego de combate mágico en primera persona que utiliza la cámara frontal del dispositivo para detectar gestos con la mano en tiempo real mediante inteligencia artificial (MediaPipe), permitiendo lanzar ataques y conjuros defensivos contra un rival.
* **Mecánica:** Haz gestos claros con tu mano frente a la cámara (**mano abierta**, **puño cerrado** y **puño cerrado con pulgar arriba**) para lanzar hechizos y defenderte a tiempo.

---

## 🎮 Instrucciones y controles

### Navegación general
* **Menú Principal:** Permite elegir cualquiera de las cuatro pruebas mágicas mediante botones táctiles en pantalla.
* **Volver al menú:** Todos los niveles cuentan con un botón de pausa/retorno para regresar a la pantalla principal en cualquier momento.
* **Permisos en Android:** Al abrir la aplicación por primera vez es necesario aceptar los permisos de **micrófono** (indispensable para *Hechizos*) y **cámara** (indispensable para *Duelo mágico*).

### Resumen de controles por prueba

| Minijuego | Tipo de control | Acción principal |
| :--- | :--- | :--- |
| **1. Preparación de pociones** | Táctil (*Drag & Drop*) | Tocar, arrastrar los ingredientes por la pantalla y soltarlos sobre el caldero. |
| **2. La esfera encantada** | Acelerómetro / Giroscopio | Inclinar el dispositivo móvil hacia los lados, adelante o atrás para rodar la esfera. |
| **3. Hechizos** | Micrófono / Teclado | Dictar o escribir comandos (`AVANZA [n]`, `RETROCEDE [n]`, `GIRA DERECHA`, `GIRA IZQUIERDA`) y pulsar **EJECUTAR**. |
| **4. Duelo mágico** | Cámara (Visión Artificial) | Colocar la mano frente a la cámara y realizar los gestos asignados para activar cada hechizo. |

---

## 🛠️ Herramientas y tecnologías utilizadas

* **Motor de desarrollo:** Unity (compilación a APK nativo para Android).
* **Lenguaje de programación:** C#.
* **Entorno de desarrollo (IDE):** Visual Studio Code / JetBrains Rider.
* **Control de versiones:** Git y GitHub (flujo de trabajo colaborativo mediante ramas).
* **Plugins y librerías:**
  * **MediaPipe para Unity:** Reconocimiento y seguimiento de gestos de la mano mediante la cámara.
  * **Plugin de reconocimiento de voz para Android:** Procesamiento de lenguaje natural para los comandos del nivel *Hechizos*.
  * **Unity Input System:** Gestión unificada de entradas táctiles y sensores del dispositivo.

---

## 📦 Procedencia de los recursos

* **Modelos 3D y escenarios:** Recursos gráficos y *assets* obtenidos a través de [itch.io](https://itch.io/).
* **Interfaz de usuario:** Elementos visuales diseñandos y adaptados mediante el sistema *Canvas* de Unity.
* **Scripts y lógica del juego:** Desarrollo propio del equipo.
