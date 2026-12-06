using System;
using System.IO;

namespace CarrilRapido
{
    // Genera la musica (ambiental y minimalista) y el sonido de choque por codigo.
    // No se necesitan archivos de audio: todo se crea en memoria como un WAV.
    public static class Sintetizador
    {
        const int FrecuenciaMuestreo = 22050;

        // Bucle de 8 compases a 100 BPM. Acordes: Cmaj7 - Am7 - Fmaj7 - G6
        public static MemoryStream CrearMusica()
        {
            const int muestrasPorTiempo = 13230; // 0.6 s = 100 BPM
            const int tiempos = 32;              // 8 compases de 4 tiempos
            float[] buffer = new float[muestrasPorTiempo * tiempos];
            Random azar = new Random(11);

            double[][] acordes = new double[][]
            {
                new double[] { 130.81, 164.81, 196.00, 246.94 }, // Cmaj7
                new double[] { 110.00, 130.81, 164.81, 196.00 }, // Am7
                new double[] { 87.31, 110.00, 130.81, 164.81 },  // Fmaj7
                new double[] { 98.00, 123.47, 146.83, 164.81 }   // G6
            };

            // Escala pentatonica (Do, Re, Mi, Sol, La) en la octava 5
            double[] notas = { 523.25, 587.33, 659.25, 783.99, 880.00 };

            // 16 corcheas por acorde; -1 = silencio
            int[][] melodia = new int[][]
            {
                new int[] { 2, -1, -1, 3, -1, -1, 2, -1, 1, -1, -1, -1, 0, -1, -1, -1 },
                new int[] { 4, -1, -1, 2, -1, -1, 0, -1, 2, -1, -1, -1, 1, -1, -1, -1 },
                new int[] { 0, -1, -1, 2, -1, -1, 4, -1, 3, -1, -1, -1, 2, -1, -1, -1 },
                new int[] { 1, -1, -1, 3, -1, -1, 2, -1, 1, -1, -1, -1, 3, -1, -1, -1 }
            };

            int retardoEco = (int)(0.45 * FrecuenciaMuestreo);

            for (int a = 0; a < 4; a++)
            {
                int inicioAcorde = a * 8 * muestrasPorTiempo;

                // Colchon suave de sonido
                for (int n = 0; n < 4; n++)
                {
                    AgregarColchon(buffer, inicioAcorde, acordes[a][n], 5.4, 0.10);
                }

                // Melodia escasa con eco
                for (int p = 0; p < 16; p++)
                {
                    int indiceNota = melodia[a][p];
                    if (indiceNota < 0)
                    {
                        continue;
                    }
                    int inicio = inicioAcorde + p * (muestrasPorTiempo / 2);
                    AgregarPulso(buffer, inicio, notas[indiceNota], 0.7, 0.20);
                    AgregarPulso(buffer, inicio + retardoEco, notas[indiceNota], 0.7, 0.07);
                }
            }

            // Bombo muy suave y un toque de hi-hat
            for (int t = 0; t < tiempos; t++)
            {
                int inicioTiempo = t * muestrasPorTiempo;
                if (t % 2 == 0)
                {
                    AgregarBombo(buffer, inicioTiempo, 0.45);
                }
                AgregarRuido(buffer, azar, inicioTiempo + muestrasPorTiempo / 2, 0.03, 0.035);
            }

            Normalizar(buffer, 0.7f);
            return ConvertirAWav(buffer);
        }

        // Sonido corto al chocar
        public static MemoryStream CrearSonidoChoque()
        {
            int total = (int)(0.5 * FrecuenciaMuestreo);
            float[] buffer = new float[total];
            Random azar = new Random(3);
            double fase = 0.0;

            for (int i = 0; i < total; i++)
            {
                double t = (double)i / FrecuenciaMuestreo;
                double frecuencia = 300.0 * Math.Exp(-t * 6.0) + 50.0;
                fase += frecuencia / FrecuenciaMuestreo;
                double tono = Math.Sin(2.0 * Math.PI * fase);
                double ruido = azar.NextDouble() * 2.0 - 1.0;
                double envolvente = Math.Exp(-t * 7.0);
                double final = Math.Min(1.0, (total - i) / 200.0);
                buffer[i] = (float)((tono * 0.7 + ruido * 0.3) * envolvente * final);
            }

            Normalizar(buffer, 0.7f);
            return ConvertirAWav(buffer);
        }

        static void AgregarColchon(float[] buffer, int inicio, double frecuencia, double duracion, double volumen)
        {
            int total = (int)(duracion * FrecuenciaMuestreo);
            double fase = 0.0;
            double incremento = frecuencia / FrecuenciaMuestreo;

            for (int i = 0; i < total; i++)
            {
                double t = (double)i / FrecuenciaMuestreo;
                double subida = Math.Min(1.0, t / 0.6);
                double bajada = Math.Max(0.0, Math.Min(1.0, (duracion - t) / 1.0));
                double onda = Math.Sin(2.0 * Math.PI * fase) + 0.3 * Math.Sin(4.0 * Math.PI * fase);
                buffer[(inicio + i) % buffer.Length] += (float)(onda * subida * bajada * volumen);
                fase += incremento;
            }
        }

        static void AgregarPulso(float[] buffer, int inicio, double frecuencia, double duracion, double volumen)
        {
            int total = (int)(duracion * FrecuenciaMuestreo);
            double fase = 0.0;
            double incremento = frecuencia / FrecuenciaMuestreo;

            for (int i = 0; i < total; i++)
            {
                double t = (double)i / FrecuenciaMuestreo;
                double ataque = Math.Min(1.0, i / 110.0);
                double envolvente = Math.Exp(-t * 5.0) * ataque;
                double onda = Math.Sin(2.0 * Math.PI * fase) + 0.25 * Math.Sin(4.0 * Math.PI * fase);
                buffer[(inicio + i) % buffer.Length] += (float)(onda * envolvente * volumen);
                fase += incremento;
            }
        }

        static void AgregarBombo(float[] buffer, int inicio, double volumen)
        {
            int total = (int)(0.18 * FrecuenciaMuestreo);
            double fase = 0.0;

            for (int i = 0; i < total; i++)
            {
                double t = (double)i / FrecuenciaMuestreo;
                double frecuencia = 45.0 + 110.0 * Math.Exp(-t * 28.0);
                fase += 2.0 * Math.PI * frecuencia / FrecuenciaMuestreo;
                double envolvente = Math.Exp(-t * 18.0);
                buffer[(inicio + i) % buffer.Length] += (float)(Math.Sin(fase) * envolvente * volumen);
            }
        }

        static void AgregarRuido(float[] buffer, Random azar, int inicio, double duracion, double volumen)
        {
            int total = (int)(duracion * FrecuenciaMuestreo);

            for (int i = 0; i < total; i++)
            {
                double t = (double)i / FrecuenciaMuestreo;
                double envolvente = Math.Exp(-t * (6.0 / duracion));
                double ruido = azar.NextDouble() * 2.0 - 1.0;
                buffer[(inicio + i) % buffer.Length] += (float)(ruido * envolvente * volumen);
            }
        }

        static void Normalizar(float[] buffer, float objetivo)
        {
            float pico = 0f;
            for (int i = 0; i < buffer.Length; i++)
            {
                float valor = Math.Abs(buffer[i]);
                if (valor > pico)
                {
                    pico = valor;
                }
            }
            if (pico <= 0f)
            {
                return;
            }
            float ganancia = objetivo / pico;
            for (int i = 0; i < buffer.Length; i++)
            {
                buffer[i] *= ganancia;
            }
        }

        static MemoryStream ConvertirAWav(float[] buffer)
        {
            MemoryStream flujo = new MemoryStream();
            BinaryWriter escritor = new BinaryWriter(flujo);
            int bytesDatos = buffer.Length * 2;

            escritor.Write(new char[] { 'R', 'I', 'F', 'F' });
            escritor.Write(36 + bytesDatos);
            escritor.Write(new char[] { 'W', 'A', 'V', 'E' });
            escritor.Write(new char[] { 'f', 'm', 't', ' ' });
            escritor.Write(16);
            escritor.Write((short)1);          // PCM
            escritor.Write((short)1);          // mono
            escritor.Write(FrecuenciaMuestreo);
            escritor.Write(FrecuenciaMuestreo * 2);
            escritor.Write((short)2);
            escritor.Write((short)16);
            escritor.Write(new char[] { 'd', 'a', 't', 'a' });
            escritor.Write(bytesDatos);

            for (int i = 0; i < buffer.Length; i++)
            {
                float valor = buffer[i];
                if (valor > 1f) valor = 1f;
                if (valor < -1f) valor = -1f;
                escritor.Write((short)(valor * 32767f));
            }

            escritor.Flush();
            flujo.Position = 0;
            return flujo;
        }
    }
}
