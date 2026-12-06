using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace CarrilRapido
{
    public class FormularioJuego : Form
    {
        // ---------- Constantes ----------
        const int Ancho = 800;
        const int Alto = 450;
        const float Horizonte = 140f;      // linea del horizonte (y)
        const float SueloY = 390f;         // donde pisa el jugador (y)
        const float Foco = 600f;           // intensidad de la perspectiva
        const float AnchoCarril = 170f;
        const float CentroX = 400f;
        const float ZAparicion = 2600f;    // distancia donde aparecen los objetos
        const float Gravedad = 3000f;
        const float ImpulsoSalto = 1000f;
        const float PasoFijo = 1f / 60f;
        const float AlturaCuerpo = 90f;
        const float AlturaAgachado = 44f;

        // ---------- Estado general ----------
        EstadoJuego estado = EstadoJuego.Edad;
        Timer temporizador;
        Stopwatch reloj;
        double ultimoTiempo;
        double acumulado;
        Random azar = new Random();
        HashSet<Keys> teclasPresionadas = new HashSet<Keys>();
        Point puntoInicioRaton;

        // ---------- Mundo ----------
        List<Objeto> objetos = new List<Objeto>();
        List<Particula> particulas = new List<Particula>();
        float velocidad;
        float tiempoJuego;
        float tiempoMenu;
        float tiempoMuerto;
        float distanciaMetros;
        float desplazamientoPista;
        float distanciaParaFila;
        float temporizadorEstela;
        int monedas;
        int mejorPuntaje;
        int filaNumero;
        int carrilLibreAnterior;

        // ---------- Jugador ----------
        int carrilObjetivo;
        float posCarril;
        float alturaSalto;
        float velVert;
        bool enSuelo;
        bool agachado;
        bool agachePendiente;
        float tiempoAgache;
        float bufferSalto;

        // ---------- Audio ----------
        SoundPlayer musica;
        SoundPlayer sonidoChoque;
        bool musicaActiva = true;

        // ---------- Colores (paletas minimalistas) ----------
        readonly Color[] fondos = new Color[]
        {
            Color.FromArgb(12, 16, 32),
            Color.FromArgb(26, 12, 36),
            Color.FromArgb(9, 30, 28),
            Color.FromArgb(34, 22, 12)
        };
        readonly Color[] acentos = new Color[]
        {
            Color.FromArgb(0, 229, 255),
            Color.FromArgb(255, 77, 157),
            Color.FromArgb(124, 255, 178),
            Color.FromArgb(255, 179, 71)
        };
        Color colorFondo = Color.FromArgb(12, 16, 32);
        Color colorAcento = Color.FromArgb(0, 229, 255);
        readonly Color colorMoneda = Color.FromArgb(255, 214, 90);

        Font fuenteTitulo = new Font("Segoe UI", 44f, FontStyle.Bold);
        Font fuenteGrande = new Font("Segoe UI", 24f, FontStyle.Bold);
        Font fuenteMedia = new Font("Segoe UI", 15f, FontStyle.Regular);
        Font fuentePequena = new Font("Segoe UI", 11f, FontStyle.Regular);

        // ---------- Botones de la pantalla de edad ----------
        Rectangle botonSi = new Rectangle(140, 260, 250, 54);
        Rectangle botonNo = new Rectangle(410, 260, 250, 54);
        bool sobreSi, sobreNo;

        public FormularioJuego()
        {
            Text = "CARRIL RÁPIDO";
            ClientSize = new Size(Ancho, Alto);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.Black;
            KeyPreview = true;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

            CargarMejor();

            try
            {
                musica = new SoundPlayer(Sintetizador.CrearMusica());
                musica.Load();
                sonidoChoque = new SoundPlayer(Sintetizador.CrearSonidoChoque());
                sonidoChoque.Load();
            }
            catch (Exception)
            {
                musica = null;
                sonidoChoque = null;
            }

            velocidad = 650f;
            ReiniciarCorredor();

            reloj = Stopwatch.StartNew();
            temporizador = new Timer();
            temporizador.Interval = 10;
            temporizador.Tick += AlTic;
            temporizador.Start();
        }

        // =====================================================
        //  Bucle principal (paso fijo a 60 Hz)
        // =====================================================
        void AlTic(object remitente, EventArgs evento)
        {
            double ahora = reloj.Elapsed.TotalSeconds;
            double cuadro = ahora - ultimoTiempo;
            ultimoTiempo = ahora;
            if (cuadro > 0.1)
            {
                cuadro = 0.1;
            }
            acumulado += cuadro;
            while (acumulado >= PasoFijo)
            {
                ActualizarJuego(PasoFijo);
                acumulado -= PasoFijo;
            }
            Invalidate();
        }

        void ActualizarJuego(float dt)
        {
            if (estado == EstadoJuego.Pausa)
            {
                return;
            }

            tiempoMenu += dt;

            if (estado == EstadoJuego.Menu || estado == EstadoJuego.Edad)
            {
                // Demostracion: el corredor cambia de carril y salta solo
                desplazamientoPista += 420f * dt;
                posCarril = 1f + (float)Math.Sin(tiempoMenu * 1.6) * 0.9f;
                alturaSalto = (float)Math.Max(0.0, Math.Sin(tiempoMenu * 4.0)) * 80f;
            }

            ActualizarTema();
            ActualizarParticulas(dt);

            if (estado == EstadoJuego.Jugando)
            {
                PasoJugando(dt);
            }
            else if (estado == EstadoJuego.Perdido)
            {
                tiempoMuerto += dt;
            }
        }

        void ActualizarTema()
        {
            int indice;
            if (estado == EstadoJuego.Menu || estado == EstadoJuego.Edad)
            {
                indice = (int)(tiempoMenu / 5f) % 4;
            }
            else
            {
                indice = (int)(distanciaMetros / 250f) % 4;
            }
            colorFondo = Mezclar(colorFondo, fondos[indice], 0.08f);
            colorAcento = Mezclar(colorAcento, acentos[indice], 0.08f);
        }

        int Puntaje()
        {
            return (int)distanciaMetros + monedas * 10;
        }

        // =====================================================
        //  Logica del juego
        // =====================================================
        void ReiniciarCorredor()
        {
            carrilObjetivo = 1;
            posCarril = 1f;
            alturaSalto = 0f;
            velVert = 0f;
            enSuelo = true;
            agachado = false;
            agachePendiente = false;
            tiempoAgache = 0f;
            bufferSalto = 0f;
        }

        void IniciarPartida()
        {
            objetos.Clear();
            particulas.Clear();
            ReiniciarCorredor();
            velocidad = 650f;
            tiempoJuego = 0f;
            distanciaMetros = 0f;
            desplazamientoPista = 0f;
            distanciaParaFila = 0f;
            temporizadorEstela = 0f;
            monedas = 0;
            filaNumero = 0;
            carrilLibreAnterior = 1;
            estado = EstadoJuego.Jugando;
            ReproducirMusica();
        }

        void MostrarMenu()
        {
            estado = EstadoJuego.Menu;
            tiempoMenu = 0f;
            objetos.Clear();
            particulas.Clear();
            ReiniciarCorredor();
            ReproducirMusica();
        }

        void CambiarCarril(int cambio)
        {
            carrilObjetivo = Math.Max(0, Math.Min(2, carrilObjetivo + cambio));
        }

        void Saltar()
        {
            bufferSalto = 0.15f;
        }

        void IniciarAgache()
        {
            agachado = true;
            tiempoAgache = 0.7f;
            agachePendiente = false;
        }

        void Agacharse()
        {
            if (enSuelo)
            {
                IniciarAgache();
            }
            else
            {
                // En el aire: cae rapido y se agacha al aterrizar
                velVert = Math.Min(velVert, -1500f);
                agachePendiente = true;
            }
        }

        void PasoJugando(float dt)
        {
            tiempoJuego += dt;
            velocidad = Math.Min(1300f, 650f + tiempoJuego * 8f);
            float avance = velocidad * dt;
            distanciaMetros += avance / 100f;
            desplazamientoPista += avance;

            // Movimiento suave entre carriles
            posCarril += (carrilObjetivo - posCarril) * Math.Min(1f, 16f * dt);
            if (Math.Abs(carrilObjetivo - posCarril) < 0.01f)
            {
                posCarril = carrilObjetivo;
            }

            // Salto (con un pequeno margen si se presiona un poco antes de aterrizar)
            if (bufferSalto > 0f)
            {
                bufferSalto -= dt;
                if (enSuelo)
                {
                    velVert = ImpulsoSalto;
                    enSuelo = false;
                    agachado = false;
                    bufferSalto = 0f;
                }
            }
            if (!enSuelo)
            {
                velVert -= Gravedad * dt;
                alturaSalto += velVert * dt;
                if (alturaSalto <= 0f)
                {
                    alturaSalto = 0f;
                    velVert = 0f;
                    enSuelo = true;
                    if (agachePendiente)
                    {
                        IniciarAgache();
                    }
                }
            }

            // Agache
            if (agachado)
            {
                tiempoAgache -= dt;
                if (tiempoAgache <= 0f)
                {
                    agachado = false;
                }
            }

            // Mover objetos hacia el jugador y quitar los que ya pasaron
            for (int i = objetos.Count - 1; i >= 0; i--)
            {
                Objeto objeto = objetos[i];
                objeto.Z -= avance;
                if (objeto.Z + objeto.Largo < -300f)
                {
                    objetos.RemoveAt(i);
                }
            }

            // Generar nuevas filas de obstaculos
            distanciaParaFila -= avance;
            while (distanciaParaFila <= 0f)
            {
                GenerarFila(ZAparicion + distanciaParaFila);
                distanciaParaFila += velocidad * (1.35f + (float)azar.NextDouble() * 0.6f);
            }

            // Colisiones
            for (int i = 0; i < objetos.Count; i++)
            {
                Objeto objeto = objetos[i];
                if (objeto.Recogido) continue;
                if (objeto.Z > 30f) continue;
                if (objeto.Z + objeto.Largo < -30f) continue;
                if (Math.Abs(posCarril - objeto.Carril) >= 0.6f) continue;

                switch (objeto.Tipo)
                {
                    case TipoObjeto.Moneda:
                        objeto.Recogido = true;
                        monedas++;
                        CrearChispas(CentroX + (posCarril - 1f) * AnchoCarril, SueloY - alturaSalto - 40f, colorMoneda, 6);
                        break;
                    case TipoObjeto.BarreraBaja:
                        if (alturaSalto < 55f)
                        {
                            Perder();
                            return;
                        }
                        break;
                    case TipoObjeto.BarreraAlta:
                        if (!agachado)
                        {
                            Perder();
                            return;
                        }
                        break;
                    default:
                        Perder();
                        return;
                }
            }

            // Estela detras del corredor
            temporizadorEstela += dt;
            if (temporizadorEstela >= 0.04f && enSuelo)
            {
                temporizadorEstela = 0f;
                Particula estela = new Particula();
                estela.X = CentroX + (posCarril - 1f) * AnchoCarril + ((float)azar.NextDouble() - 0.5f) * 24f;
                estela.Y = SueloY - 2f;
                estela.VX = ((float)azar.NextDouble() - 0.5f) * 60f;
                estela.VY = 200f;
                estela.Tamano = 5f;
                estela.VidaMax = 0.35f;
                estela.Vida = 0.35f;
                estela.Color = colorAcento;
                estela.Cae = false;
                particulas.Add(estela);
            }
        }

        // Crea una fila de obstaculos con siempre al menos un carril libre
        void GenerarFila(float z)
        {
            filaNumero++;

            // El carril libre cambia como maximo un carril respecto a la fila anterior
            int libre;
            do
            {
                libre = carrilLibreAnterior + azar.Next(-1, 2);
            }
            while (libre < 0 || libre > 2);
            carrilLibreAnterior = libre;

            for (int carril = 0; carril < 3; carril++)
            {
                if (carril == libre) continue;
                if (filaNumero > 2 && azar.Next(100) < 25) continue; // carril vacio

                int dado = azar.Next(100);
                TipoObjeto tipo;
                float largo;
                if (filaNumero <= 2 || dado < 30)
                {
                    tipo = TipoObjeto.BarreraBaja;
                    largo = 50f;
                }
                else if (dado < 55)
                {
                    tipo = TipoObjeto.BarreraAlta;
                    largo = 40f;
                }
                else if (dado < 80)
                {
                    tipo = TipoObjeto.Muro;
                    largo = 60f;
                }
                else
                {
                    tipo = TipoObjeto.Tren;
                    largo = 500f;
                }

                objetos.Add(new Objeto(tipo, carril, z, largo));

                // Una moneda en el aire sobre cada barrera baja (recompensa por saltar)
                if (tipo == TipoObjeto.BarreraBaja)
                {
                    Objeto monedaAerea = new Objeto(TipoObjeto.Moneda, carril, z + 5f, 40f);
                    monedaAerea.Altura = 120f;
                    objetos.Add(monedaAerea);
                }
            }

            // Linea de monedas en el carril libre
            if (azar.Next(100) < 65)
            {
                for (int i = 0; i < 5; i++)
                {
                    Objeto moneda = new Objeto(TipoObjeto.Moneda, libre, z + 250f + i * 110f, 40f);
                    moneda.Altura = 25f;
                    objetos.Add(moneda);
                }
            }
        }

        void Perder()
        {
            estado = EstadoJuego.Perdido;
            tiempoMuerto = 0f;

            int puntos = Puntaje();
            if (puntos > mejorPuntaje)
            {
                mejorPuntaje = puntos;
                GuardarMejor();
            }

            float cx = CentroX + (posCarril - 1f) * AnchoCarril;
            float cy = SueloY - alturaSalto - AlturaCuerpo / 2f;
            for (int i = 0; i < 28; i++)
            {
                double angulo = azar.NextDouble() * Math.PI * 2.0;
                float fuerza = 120f + (float)azar.NextDouble() * 420f;
                Particula p = new Particula();
                p.X = cx;
                p.Y = cy;
                p.VX = (float)Math.Cos(angulo) * fuerza;
                p.VY = (float)Math.Sin(angulo) * fuerza - 120f;
                p.VidaMax = 0.6f + (float)azar.NextDouble() * 0.5f;
                p.Vida = p.VidaMax;
                p.Tamano = 5f + (float)azar.NextDouble() * 8f;
                p.Color = (i % 2 == 0) ? Color.White : colorAcento;
                p.Cae = true;
                particulas.Add(p);
            }

            if (musicaActiva && sonidoChoque != null)
            {
                try { sonidoChoque.Play(); }
                catch (Exception) { }
            }
        }

        void CrearChispas(float x, float y, Color color, int cantidad)
        {
            for (int i = 0; i < cantidad; i++)
            {
                double angulo = azar.NextDouble() * Math.PI * 2.0;
                float fuerza = 80f + (float)azar.NextDouble() * 160f;
                Particula p = new Particula();
                p.X = x;
                p.Y = y;
                p.VX = (float)Math.Cos(angulo) * fuerza;
                p.VY = (float)Math.Sin(angulo) * fuerza;
                p.VidaMax = 0.4f;
                p.Vida = 0.4f;
                p.Tamano = 5f;
                p.Color = color;
                p.Cae = false;
                particulas.Add(p);
            }
        }

        void ActualizarParticulas(float dt)
        {
            for (int i = particulas.Count - 1; i >= 0; i--)
            {
                Particula p = particulas[i];
                p.Vida -= dt;
                if (p.Vida <= 0f)
                {
                    particulas.RemoveAt(i);
                    continue;
                }
                if (p.Cae)
                {
                    p.VY += 1400f * dt;
                }
                p.X += p.VX * dt;
                p.Y += p.VY * dt;
            }
        }

        // =====================================================
        //  Entrada (teclado y raton)
        // =====================================================
        protected override void OnKeyDown(KeyEventArgs evento)
        {
            base.OnKeyDown(evento);
            Keys tecla = evento.KeyCode;

            // Ignora la repeticion automatica al mantener presionada una tecla
            if (!teclasPresionadas.Add(tecla))
            {
                return;
            }

            if (tecla == Keys.M)
            {
                AlternarMusica();
                return;
            }

            bool izquierda = (tecla == Keys.Left || tecla == Keys.A);
            bool derecha = (tecla == Keys.Right || tecla == Keys.D);
            bool arriba = (tecla == Keys.Up || tecla == Keys.W || tecla == Keys.Space);
            bool abajo = (tecla == Keys.Down || tecla == Keys.S);

            switch (estado)
            {
                case EstadoJuego.Edad:
                    if (tecla == Keys.S)
                    {
                        MostrarMenu();
                    }
                    else if (tecla == Keys.N || tecla == Keys.Escape)
                    {
                        Close();
                    }
                    break;

                case EstadoJuego.Menu:
                    if (arriba || tecla == Keys.Enter)
                    {
                        IniciarPartida();
                    }
                    else if (tecla == Keys.Escape)
                    {
                        Close();
                    }
                    break;

                case EstadoJuego.Jugando:
                    if (izquierda)
                    {
                        CambiarCarril(-1);
                    }
                    else if (derecha)
                    {
                        CambiarCarril(1);
                    }
                    else if (arriba)
                    {
                        Saltar();
                    }
                    else if (abajo)
                    {
                        Agacharse();
                    }
                    else if (tecla == Keys.P)
                    {
                        estado = EstadoJuego.Pausa;
                    }
                    else if (tecla == Keys.Escape)
                    {
                        MostrarMenu();
                    }
                    break;

                case EstadoJuego.Pausa:
                    if (tecla == Keys.P || tecla == Keys.Enter || arriba)
                    {
                        estado = EstadoJuego.Jugando;
                    }
                    else if (tecla == Keys.Escape)
                    {
                        MostrarMenu();
                    }
                    break;

                case EstadoJuego.Perdido:
                    if ((arriba || tecla == Keys.Enter) && tiempoMuerto > 0.4f)
                    {
                        IniciarPartida();
                    }
                    else if (tecla == Keys.Escape)
                    {
                        MostrarMenu();
                    }
                    break;
            }
        }

        protected override void OnKeyUp(KeyEventArgs evento)
        {
            base.OnKeyUp(evento);
            teclasPresionadas.Remove(evento.KeyCode);
        }

        protected override void OnMouseDown(MouseEventArgs evento)
        {
            base.OnMouseDown(evento);
            if (evento.Button != MouseButtons.Left)
            {
                return;
            }
            puntoInicioRaton = evento.Location;

            switch (estado)
            {
                case EstadoJuego.Edad:
                    if (botonSi.Contains(evento.Location))
                    {
                        MostrarMenu();
                    }
                    else if (botonNo.Contains(evento.Location))
                    {
                        Close();
                    }
                    break;

                case EstadoJuego.Menu:
                    IniciarPartida();
                    break;

                case EstadoJuego.Pausa:
                    estado = EstadoJuego.Jugando;
                    break;

                case EstadoJuego.Perdido:
                    if (tiempoMuerto > 0.4f)
                    {
                        IniciarPartida();
                    }
                    break;
            }
        }

        // Deslizar el raton = cambiar de carril / saltar / agacharse. Un clic = saltar.
        protected override void OnMouseUp(MouseEventArgs evento)
        {
            base.OnMouseUp(evento);
            if (evento.Button != MouseButtons.Left || estado != EstadoJuego.Jugando || tiempoJuego < 0.3f)
            {
                return;
            }

            int dx = evento.X - puntoInicioRaton.X;
            int dy = evento.Y - puntoInicioRaton.Y;

            if (Math.Abs(dx) < 35 && Math.Abs(dy) < 35)
            {
                Saltar();
            }
            else if (Math.Abs(dx) > Math.Abs(dy))
            {
                CambiarCarril(dx > 0 ? 1 : -1);
            }
            else if (dy < 0)
            {
                Saltar();
            }
            else
            {
                Agacharse();
            }
        }

        protected override void OnMouseMove(MouseEventArgs evento)
        {
            base.OnMouseMove(evento);
            sobreSi = botonSi.Contains(evento.Location);
            sobreNo = botonNo.Contains(evento.Location);
            if (estado == EstadoJuego.Edad && (sobreSi || sobreNo))
            {
                Cursor = Cursors.Hand;
            }
            else
            {
                Cursor = Cursors.Default;
            }
        }

        // Si la ventana pierde el foco durante la partida, se pausa sola
        protected override void OnDeactivate(EventArgs evento)
        {
            base.OnDeactivate(evento);
            teclasPresionadas.Clear();
            if (estado == EstadoJuego.Jugando)
            {
                estado = EstadoJuego.Pausa;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs evento)
        {
            base.OnFormClosed(evento);
            temporizador.Stop();
            if (musica != null)
            {
                try { musica.Stop(); }
                catch (Exception) { }
            }
        }

        // =====================================================
        //  Audio y datos guardados
        // =====================================================
        void ReproducirMusica()
        {
            if (musica == null || !musicaActiva)
            {
                return;
            }
            try
            {
                musica.Stop();
                musica.PlayLooping();
            }
            catch (Exception) { }
        }

        void AlternarMusica()
        {
            musicaActiva = !musicaActiva;
            if (musica == null)
            {
                return;
            }
            try
            {
                musica.Stop();
                if (musicaActiva && estado != EstadoJuego.Perdido)
                {
                    musica.PlayLooping();
                }
            }
            catch (Exception) { }
        }

        string RutaMejor()
        {
            string carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CarrilRapido");
            return Path.Combine(carpeta, "mejor.txt");
        }

        void CargarMejor()
        {
            try
            {
                string ruta = RutaMejor();
                if (File.Exists(ruta))
                {
                    int.TryParse(File.ReadAllText(ruta).Trim(), out mejorPuntaje);
                }
            }
            catch (Exception)
            {
                mejorPuntaje = 0;
            }
        }

        void GuardarMejor()
        {
            try
            {
                string ruta = RutaMejor();
                Directory.CreateDirectory(Path.GetDirectoryName(ruta));
                File.WriteAllText(ruta, mejorPuntaje.ToString());
            }
            catch (Exception) { }
        }

        // =====================================================
        //  Perspectiva (de mundo a pantalla)
        // =====================================================
        static float Escala(float z)
        {
            return Foco / (Foco + z);
        }

        static float YSuelo(float z)
        {
            return Horizonte + (SueloY - Horizonte) * Escala(z);
        }

        static float XCarril(float carril, float z)
        {
            return CentroX + (carril - 1f) * AnchoCarril * Escala(z);
        }

        // =====================================================
        //  Dibujo
        // =====================================================
        static Color Mezclar(Color a, Color b, float t)
        {
            return Color.FromArgb(
                (int)Math.Round(a.R + (b.R - a.R) * t),
                (int)Math.Round(a.G + (b.G - a.G) * t),
                (int)Math.Round(a.B + (b.B - a.B) * t));
        }

        static Color ConAlfa(Color c, int alfa)
        {
            if (alfa < 0) alfa = 0;
            if (alfa > 255) alfa = 255;
            return Color.FromArgb(alfa, c.R, c.G, c.B);
        }

        static int CompararPorZ(Objeto a, Objeto b)
        {
            return b.Z.CompareTo(a.Z); // los mas lejanos primero
        }

        void DibujarTexto(Graphics g, string texto, Font fuente, Color color, float x, float y)
        {
            using (SolidBrush pincel = new SolidBrush(color))
            {
                g.DrawString(texto, fuente, pincel, x, y);
            }
        }

        void DibujarTextoDerecha(Graphics g, string texto, Font fuente, Color color, float xDerecha, float y)
        {
            using (SolidBrush pincel = new SolidBrush(color))
            using (StringFormat formato = new StringFormat())
            {
                formato.Alignment = StringAlignment.Far;
                g.DrawString(texto, fuente, pincel, new RectangleF(xDerecha - 400f, y, 400f, 40f), formato);
            }
        }

        void DibujarCentrado(Graphics g, string texto, Font fuente, Color color, float y)
        {
            using (SolidBrush pincel = new SolidBrush(color))
            using (StringFormat formato = new StringFormat())
            {
                formato.Alignment = StringAlignment.Center;
                g.DrawString(texto, fuente, pincel, new RectangleF(0f, y, Ancho, 100f), formato);
            }
        }

        void DibujarBoton(Graphics g, Rectangle rectangulo, string texto, bool encima)
        {
            using (SolidBrush relleno = new SolidBrush(ConAlfa(colorAcento, encima ? 110 : 45)))
            {
                g.FillRectangle(relleno, rectangulo);
            }
            using (Pen borde = new Pen(colorAcento, 2f))
            {
                g.DrawRectangle(borde, rectangulo);
            }
            using (SolidBrush pincelTexto = new SolidBrush(Color.White))
            using (StringFormat formato = new StringFormat())
            {
                formato.Alignment = StringAlignment.Center;
                formato.LineAlignment = StringAlignment.Center;
                g.DrawString(texto, fuenteMedia, pincelTexto, rectangulo, formato);
            }
        }

        void DibujarVelo(Graphics g, int alfa)
        {
            using (SolidBrush pincel = new SolidBrush(Color.FromArgb(alfa, 0, 0, 0)))
            {
                g.FillRectangle(pincel, 0, 0, Ancho, Alto);
            }
        }

        protected override void OnPaint(PaintEventArgs evento)
        {
            Graphics g = evento.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.Clear(colorFondo);

            DibujarCielo(g);
            DibujarPista(g);

            bool enPartida = (estado == EstadoJuego.Jugando || estado == EstadoJuego.Pausa || estado == EstadoJuego.Perdido);
            DibujarEscena(g, enPartida);
            DibujarNeblina(g);
            DibujarParticulas(g);

            if (enPartida)
            {
                DibujarInterfaz(g);
            }

            switch (estado)
            {
                case EstadoJuego.Edad:
                    DibujarPantallaEdad(g);
                    break;
                case EstadoJuego.Menu:
                    DibujarMenu(g);
                    break;
                case EstadoJuego.Pausa:
                    DibujarVelo(g, 150);
                    DibujarCentrado(g, "PAUSA", fuenteTitulo, Color.White, 140f);
                    DibujarCentrado(g, "Presiona P para continuar", fuenteMedia, ConAlfa(Color.White, 210), 225f);
                    DibujarCentrado(g, "ESC: volver al menú", fuentePequena, ConAlfa(Color.White, 150), 265f);
                    break;
                case EstadoJuego.Perdido:
                    DibujarVelo(g, 130);
                    DibujarCentrado(g, "¡CHOCASTE!", fuenteTitulo, Color.White, 90f);
                    DibujarCentrado(g, "Puntos: " + Puntaje() + "     Monedas: " + monedas, fuenteMedia, colorAcento, 168f);
                    if (Puntaje() >= mejorPuntaje && Puntaje() > 0)
                    {
                        DibujarCentrado(g, "¡Nuevo récord!", fuenteMedia, colorMoneda, 205f);
                    }
                    else
                    {
                        DibujarCentrado(g, "Mejor puntaje: " + mejorPuntaje, fuenteMedia, ConAlfa(Color.White, 200), 205f);
                    }
                    DibujarCentrado(g, "ESPACIO o clic: reintentar", fuenteMedia, ConAlfa(Color.White, 230), 255f);
                    DibujarCentrado(g, "ESC: menú", fuentePequena, ConAlfa(Color.White, 150), 295f);
                    break;
            }
        }

        void DibujarCielo(Graphics g)
        {
            // Pulso suave al ritmo de la musica (100 BPM = un golpe cada 0.6 s)
            float t = (estado == EstadoJuego.Menu || estado == EstadoJuego.Edad) ? tiempoMenu : tiempoJuego;
            float fase = (t % 0.6f) / 0.6f;
            int alfa = (int)(24f * (1f - fase) * (1f - fase));
            using (SolidBrush pulso = new SolidBrush(ConAlfa(colorAcento, alfa)))
            {
                g.FillRectangle(pulso, 0, 0, Ancho, Alto);
            }

            // Sol minimalista en el horizonte
            float radio = 95f + 6f * (1f - fase);
            using (SolidBrush sol = new SolidBrush(ConAlfa(colorAcento, 38)))
            {
                g.FillEllipse(sol, CentroX - radio, Horizonte - radio, radio * 2f, radio * 2f);
            }
            using (Pen anillo = new Pen(ConAlfa(colorAcento, 70), 2f))
            {
                g.DrawEllipse(anillo, CentroX - radio, Horizonte - radio, radio * 2f, radio * 2f);
            }
        }

        void DibujarPista(Graphics g)
        {
            Color colorSuelo = Mezclar(colorFondo, Color.Black, 0.35f);
            using (SolidBrush suelo = new SolidBrush(colorSuelo))
            {
                g.FillRectangle(suelo, 0f, Horizonte, Ancho, Alto - Horizonte);
            }

            float zLejos = 3500f;
            float zCerca = -130f;
            float sLejos = Escala(zLejos);
            float sCerca = Escala(zCerca);
            float yLejos = YSuelo(zLejos);
            float yCerca = YSuelo(zCerca);
            float mitad = 1.5f * AnchoCarril;

            PointF[] pista = new PointF[]
            {
                new PointF(CentroX - mitad * sLejos, yLejos),
                new PointF(CentroX + mitad * sLejos, yLejos),
                new PointF(CentroX + mitad * sCerca, yCerca),
                new PointF(CentroX - mitad * sCerca, yCerca)
            };
            using (SolidBrush relleno = new SolidBrush(Mezclar(colorSuelo, colorAcento, 0.14f)))
            {
                g.FillPolygon(relleno, pista);
            }

            using (Pen borde = new Pen(colorAcento, 3f))
            {
                g.DrawLine(borde, CentroX - mitad * sLejos, yLejos, CentroX - mitad * sCerca, yCerca);
                g.DrawLine(borde, CentroX + mitad * sLejos, yLejos, CentroX + mitad * sCerca, yCerca);
            }
            using (Pen horizonte = new Pen(ConAlfa(colorAcento, 90), 1f))
            {
                g.DrawLine(horizonte, 0f, Horizonte, Ancho, Horizonte);
            }

            // Rayas de los divisores que se mueven (sensacion de velocidad)
            float separacion = 400f;
            float desfase = desplazamientoPista % separacion;
            float[] divisores = new float[] { 0.5f, 1.5f };
            using (SolidBrush raya = new SolidBrush(ConAlfa(colorAcento, 140)))
            {
                for (int k = 0; k < 10; k++)
                {
                    float z0 = k * separacion - desfase;
                    float z1 = z0 + 160f;
                    if (z1 < -100f) continue;
                    if (z0 < -100f) z0 = -100f;

                    for (int d = 0; d < divisores.Length; d++)
                    {
                        float xa = XCarril(divisores[d] + 0.0f, z0);
                        float xb = XCarril(divisores[d] + 0.0f, z1);
                        float ancho0 = 3f * Escala(z0);
                        float ancho1 = 3f * Escala(z1);
                        PointF[] cuadro = new PointF[]
                        {
                            new PointF(xa - ancho0, YSuelo(z0)),
                            new PointF(xa + ancho0, YSuelo(z0)),
                            new PointF(xb + ancho1, YSuelo(z1)),
                            new PointF(xb - ancho1, YSuelo(z1))
                        };
                        g.FillPolygon(raya, cuadro);
                    }
                }
            }

            // Postes a los lados
            float separacionPostes = 500f;
            float desfasePostes = desplazamientoPista % separacionPostes;
            using (Pen poste = new Pen(ConAlfa(colorAcento, 150), 2f))
            using (SolidBrush remate = new SolidBrush(ConAlfa(colorAcento, 190)))
            {
                for (int k = 0; k < 8; k++)
                {
                    float z = k * separacionPostes - desfasePostes;
                    if (z < -100f) continue;
                    float escala = Escala(z);
                    float ySuelo = YSuelo(z);
                    for (int lado = -1; lado <= 1; lado += 2)
                    {
                        float x = CentroX + lado * (mitad + 70f) * escala;
                        poste.Width = Math.Max(1f, 5f * escala);
                        g.DrawLine(poste, x, ySuelo, x, ySuelo - 150f * escala);
                        g.FillRectangle(remate, x - 6f * escala, ySuelo - 156f * escala, 12f * escala, 12f * escala);
                    }
                }
            }
        }

        // Dibuja objetos de lejos a cerca, con el corredor en su sitio de profundidad
        void DibujarEscena(Graphics g, bool enPartida)
        {
            if (!enPartida)
            {
                DibujarCorredor(g);
                return;
            }

            objetos.Sort(CompararPorZ);

            bool corredorDibujado = false;
            for (int i = 0; i < objetos.Count; i++)
            {
                Objeto objeto = objetos[i];
                if (!corredorDibujado && objeto.Z <= 0f)
                {
                    if (estado != EstadoJuego.Perdido)
                    {
                        DibujarCorredor(g);
                    }
                    corredorDibujado = true;
                }
                DibujarObjeto(g, objeto);
            }
            if (!corredorDibujado && estado != EstadoJuego.Perdido)
            {
                DibujarCorredor(g);
            }
        }

        // Difumina la zona lejana para que los objetos no "aparezcan" de golpe
        void DibujarNeblina(Graphics g)
        {
            Color colorSuelo = Mezclar(colorFondo, Color.Black, 0.35f);
            Rectangle zona = new Rectangle(0, (int)Horizonte, Ancho, 65);
            using (LinearGradientBrush degradado = new LinearGradientBrush(zona, Color.FromArgb(255, colorSuelo), Color.FromArgb(0, colorSuelo), LinearGradientMode.Vertical))
            {
                g.FillRectangle(degradado, zona);
            }
        }

        void DibujarObjeto(Graphics g, Objeto objeto)
        {
            if (objeto.Recogido) return;
            float zFrente = objeto.Z;
            float zFondo = objeto.Z + objeto.Largo;
            if (zFondo < -Foco * 0.6f) return;
            if (zFrente > 3600f) return;

            switch (objeto.Tipo)
            {
                case TipoObjeto.Moneda:
                    DibujarMoneda(g, objeto);
                    break;
                case TipoObjeto.BarreraBaja:
                    DibujarCaja(g, objeto.Carril, zFrente, zFondo, 0f, 50f, 0.78f, colorAcento, Color.White);
                    break;
                case TipoObjeto.BarreraAlta:
                    DibujarPatasBarreraAlta(g, objeto.Carril, zFrente);
                    DibujarCaja(g, objeto.Carril, zFrente, zFondo, 70f, 170f, 0.9f, Color.FromArgb(235, 235, 245), colorAcento);
                    break;
                case TipoObjeto.Muro:
                    DibujarCaja(g, objeto.Carril, zFrente, zFondo, 0f, 220f, 0.8f, Mezclar(colorFondo, Color.White, 0.30f), Color.White);
                    break;
                case TipoObjeto.Tren:
                    DibujarCaja(g, objeto.Carril, zFrente, zFondo, 0f, 190f, 0.86f, Mezclar(colorFondo, colorAcento, 0.45f), colorAcento);
                    break;
            }
        }

        void DibujarCaja(Graphics g, int carril, float zFrente, float zFondo, float yBase, float yTope, float anchoRel, Color relleno, Color borde)
        {
            float limite = -Foco * 0.6f;
            if (zFrente < limite) zFrente = limite;
            if (zFondo <= zFrente + 1f) zFondo = zFrente + 1f;

            float s0 = Escala(zFrente);
            float s1 = Escala(zFondo);
            float cx0 = XCarril(carril, zFrente);
            float cx1 = XCarril(carril, zFondo);
            float semi0 = anchoRel * AnchoCarril * 0.5f * s0;
            float semi1 = anchoRel * AnchoCarril * 0.5f * s1;
            float suelo0 = YSuelo(zFrente);
            float suelo1 = YSuelo(zFondo);
            float baseY0 = suelo0 - yBase * s0;
            float topeY0 = suelo0 - yTope * s0;
            float topeY1 = suelo1 - yTope * s1;

            PointF[] superior = new PointF[]
            {
                new PointF(cx0 - semi0, topeY0),
                new PointF(cx0 + semi0, topeY0),
                new PointF(cx1 + semi1, topeY1),
                new PointF(cx1 - semi1, topeY1)
            };

            using (SolidBrush pincelSuperior = new SolidBrush(Mezclar(relleno, Color.White, 0.30f)))
            {
                g.FillPolygon(pincelSuperior, superior);
            }
            using (SolidBrush pincelFrente = new SolidBrush(relleno))
            {
                g.FillRectangle(pincelFrente, cx0 - semi0, topeY0, semi0 * 2f, baseY0 - topeY0);
            }
            using (Pen lapiz = new Pen(borde, Math.Max(1f, 2f * s0)))
            {
                g.DrawRectangle(lapiz, cx0 - semi0, topeY0, semi0 * 2f, baseY0 - topeY0);
                g.DrawPolygon(lapiz, superior);
            }
        }

        void DibujarPatasBarreraAlta(Graphics g, int carril, float zFrente)
        {
            if (zFrente < -Foco * 0.6f) return;
            float escala = Escala(zFrente);
            float cx = XCarril(carril, zFrente);
            float semi = 0.9f * AnchoCarril * 0.5f * escala * 0.85f;
            float ySuelo = YSuelo(zFrente);
            using (Pen pata = new Pen(ConAlfa(Color.White, 200), Math.Max(1f, 5f * escala)))
            {
                g.DrawLine(pata, cx - semi, ySuelo, cx - semi, ySuelo - 70f * escala);
                g.DrawLine(pata, cx + semi, ySuelo, cx + semi, ySuelo - 70f * escala);
            }
        }

        void DibujarMoneda(Graphics g, Objeto objeto)
        {
            float z = objeto.Z + objeto.Largo / 2f;
            if (z < -Foco * 0.6f) return;
            float escala = Escala(z);
            float cx = XCarril(objeto.Carril, z);
            float cy = YSuelo(z) - objeto.Altura * escala;
            float radio = 15f * escala;
            float giro = (float)Math.Abs(Math.Cos(tiempoJuego * 5.0 + objeto.Carril));
            float ancho = Math.Max(2f, radio * 2f * giro);

            using (SolidBrush pincel = new SolidBrush(colorMoneda))
            {
                g.FillEllipse(pincel, cx - ancho / 2f, cy - radio, ancho, radio * 2f);
            }
            using (Pen anillo = new Pen(Color.White, Math.Max(1f, 2f * escala)))
            {
                g.DrawEllipse(anillo, cx - ancho / 2f, cy - radio, ancho, radio * 2f);
            }
        }

        void DibujarCorredor(Graphics g)
        {
            float cx = CentroX + (posCarril - 1f) * AnchoCarril;
            float altura = agachado ? AlturaAgachado : AlturaCuerpo;
            float ancho = agachado ? 60f : 46f;
            float pies = SueloY - alturaSalto;

            // Sombra en el suelo (se hace pequena al saltar)
            float factor = 1f - Math.Min(0.6f, alturaSalto / 300f);
            using (SolidBrush sombra = new SolidBrush(Color.FromArgb(80, 0, 0, 0)))
            {
                g.FillEllipse(sombra, cx - 28f * factor, SueloY - 5f, 56f * factor, 10f);
            }

            // Cuerpo con una ligera inclinacion al cambiar de carril
            GraphicsState guardado = g.Save();
            g.TranslateTransform(cx, pies - altura / 2f);
            g.RotateTransform((carrilObjetivo - posCarril) * 10f);

            using (SolidBrush resplandor = new SolidBrush(ConAlfa(colorAcento, 55)))
            {
                g.FillRectangle(resplandor, -ancho / 2f - 5f, -altura / 2f - 5f, ancho + 10f, altura + 10f);
            }
            g.FillRectangle(Brushes.White, -ancho / 2f, -altura / 2f, ancho, altura);
            using (SolidBrush visor = new SolidBrush(colorAcento))
            {
                if (agachado)
                {
                    g.FillRectangle(visor, -ancho / 2f + 8f, -altura / 2f + 8f, ancho - 16f, 10f);
                }
                else
                {
                    g.FillRectangle(visor, -ancho / 2f + 8f, -altura / 2f + 12f, ancho - 16f, 14f);
                }
            }
            g.Restore(guardado);
        }

        void DibujarParticulas(Graphics g)
        {
            for (int i = 0; i < particulas.Count; i++)
            {
                Particula p = particulas[i];
                int alfa = (int)(255f * p.Vida / p.VidaMax);
                using (SolidBrush pincel = new SolidBrush(ConAlfa(p.Color, alfa)))
                {
                    g.FillRectangle(pincel, p.X - p.Tamano / 2f, p.Y - p.Tamano / 2f, p.Tamano, p.Tamano);
                }
            }
        }

        void DibujarInterfaz(Graphics g)
        {
            DibujarTexto(g, "Puntos: " + Puntaje(), fuenteMedia, Color.White, 14f, 10f);
            DibujarTexto(g, "Monedas: " + monedas, fuenteMedia, colorMoneda, 14f, 36f);
            DibujarTextoDerecha(g, "Mejor: " + mejorPuntaje, fuenteMedia, ConAlfa(Color.White, 200), Ancho - 14f, 10f);
            DibujarTextoDerecha(g, "Velocidad: " + (int)(velocidad / 6.5f) + "%", fuentePequena, ConAlfa(Color.White, 150), Ancho - 14f, 40f);
            DibujarTextoDerecha(g, "Música: " + (musicaActiva ? "ON" : "OFF") + "   (M)", fuentePequena, ConAlfa(Color.White, 150), Ancho - 14f, Alto - 28f);

            // Ayuda durante los primeros segundos
            if (estado == EstadoJuego.Jugando && tiempoJuego < 5f)
            {
                int alfa = (int)(255f * Math.Min(1f, (5f - tiempoJuego)));
                DibujarCentrado(g, "Izquierda / Derecha: carril     Arriba: saltar     Abajo: agacharse", fuentePequena, ConAlfa(Color.White, alfa), Alto - 28f);
            }
        }

        void DibujarPantallaEdad(Graphics g)
        {
            DibujarVelo(g, 110);
            DibujarCentrado(g, "CARRIL RÁPIDO", fuenteTitulo, Color.White, 50f);
            DibujarCentrado(g, "Contenido para mayores de 18 años", fuenteMedia, colorAcento, 140f);
            DibujarCentrado(g, "¿Confirmas que tienes 18 años o más?", fuenteMedia, Color.White, 190f);
            DibujarBoton(g, botonSi, "[S]   Sí, tengo 18+", sobreSi);
            DibujarBoton(g, botonNo, "[N]   No, salir", sobreNo);
            DibujarCentrado(g, "Al continuar aceptas jugar de forma responsable.", fuentePequena, ConAlfa(Color.White, 140), 340f);
        }

        void DibujarMenu(Graphics g)
        {
            DibujarCentrado(g, "CARRIL RÁPIDO", fuenteTitulo, Color.White, 30f);
            DibujarCentrado(g, "Cambia de carril, salta y agáchate", fuenteMedia, ConAlfa(Color.White, 200), 100f);

            int alfa = (int)(170 + 85 * Math.Sin(tiempoMenu * 4.0));
            DibujarCentrado(g, "Presiona ESPACIO para correr", fuenteMedia, ConAlfa(colorAcento, alfa), 140f);

            // Franja oscura para que se lean las instrucciones
            using (SolidBrush franja = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
            {
                g.FillRectangle(franja, 0, 352, Ancho, Alto - 352);
            }
            Color suave = ConAlfa(Color.White, 200);
            DibujarCentrado(g, "FLECHAS o A/D: carril   |   ARRIBA o ESPACIO: saltar   |   ABAJO: agacharse", fuentePequena, suave, 360f);
            DibujarCentrado(g, "Con el ratón: desliza para moverte, o haz clic para saltar", fuentePequena, suave, 381f);
            DibujarCentrado(g, "P: pausa      M: música      ESC: salir", fuentePequena, suave, 402f);
            DibujarCentrado(g, "Mejor puntaje: " + mejorPuntaje, fuentePequena, colorAcento, 423f);
        }
    }
}
