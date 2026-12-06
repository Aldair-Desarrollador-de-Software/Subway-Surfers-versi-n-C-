using System;
using System.Drawing;

namespace CarrilRapido
{
    public enum EstadoJuego { Edad, Menu, Jugando, Pausa, Perdido }

    public enum TipoObjeto { BarreraBaja, BarreraAlta, Muro, Tren, Moneda }

    // Cualquier cosa que viene hacia el jugador por la pista
    public class Objeto
    {
        public TipoObjeto Tipo;
        public int Carril;      // 0 = izquierda, 1 = centro, 2 = derecha
        public float Z;         // distancia (hacia el fondo) al frente del objeto
        public float Largo;     // profundidad del objeto
        public float Altura;    // altura sobre el suelo (solo para monedas)
        public bool Recogido;

        public Objeto(TipoObjeto tipo, int carril, float z, float largo)
        {
            Tipo = tipo;
            Carril = carril;
            Z = z;
            Largo = largo;
            Altura = 0f;
            Recogido = false;
        }
    }

    // Cuadritos de efecto (chispas, estela, explosion). Se dibujan en pantalla.
    public class Particula
    {
        public float X, Y, VX, VY, Vida, VidaMax, Tamano;
        public Color Color;
        public bool Cae;
    }
}
