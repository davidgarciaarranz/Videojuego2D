# Videojuego de Plataformas 2D - Unity

## Descripción

Este proyecto consiste en un videojuego de plataformas 2D desarrollado en Unity. El jugador controla un personaje que debe desplazarse por el escenario, esquivar meteoritos que caen del cielo y recoger las cinco pociones disponibles para ganar la partida.

El personaje puede moverse a izquierda y derecha, saltar y perder vidas al ser golpeado por los meteoritos. Cada poción recogida otorga una vida extra. La partida finaliza con victoria al recoger todas las pociones o con derrota si el jugador pierde todas sus vidas.

## Funcionamiento

* Movimiento horizontal mediante teclado.
* Salto con control de contacto con el suelo.
* Generación automática de meteoritos en posiciones aleatorias.
* Sistema de colisiones para detectar daños y recogida de objetos.
* Plataformas atravesables desde abajo.
* Sistema de vidas y contador de pociones.
* Almacenamiento del récord máximo de pociones recogidas.
* Cambio de escena al finalizar la partida.
* Reproducción de sonidos de victoria y derrota.

## Estructura del proyecto

```text
Assets/
├── Scenes/
├── Scripts/
├── Sprites/
├── Animations/
├── Audio/
├── Prefabs/
└── UI/

Packages/
ProjectSettings/
```

## Tecnologías utilizadas

* Unity
* C#
* Rigidbody2D y Collider2D
* Animator
* Canvas UI
* Scene Management
* PlayerPrefs

## Autor

Desarrollado por David García.