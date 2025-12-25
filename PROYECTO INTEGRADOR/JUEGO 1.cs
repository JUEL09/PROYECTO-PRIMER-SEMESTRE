using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR
{
    public partial class JUEGO_1 : Form
    {
        string[] palabras =
       {
            "PITAHAYA",
            "MERMELADA",
            "DESHIDRATADA",
            "COLORANTE",
            "PULPA",
            "EXPORTACION"
        };
        string palabraSecreta;
        char[] progreso;
        int intentos;

        void IniciarJuego()
        {
            Random rnd = new Random();
            palabraSecreta = palabras[rnd.Next(palabras.Length)];
            progreso = new char[palabraSecreta.Length];
            intentos = 6;

            for (int i = 0; i < progreso.Length; i++)
                progreso[i] = '_';

            ActualizarPantalla();
        }

        void ActualizarPantalla()
        {
            lblPalabra.Text = string.Join(" ", progreso);
            lblIntentos.Text = "Intentos: " + intentos;
        }

        private void btnProbar_Click(object sender, EventArgs e)
        {
            if (txtLetra.Text == "")
                return;

            char letra = char.ToUpper(txtLetra.Text[0]);
            txtLetra.Clear();

            bool acierto = false;

            for (int i = 0; i < palabraSecreta.Length; i++)
            {
                if (palabraSecreta[i] == letra)
                {
                    progreso[i] = letra;
                    acierto = true;
                }
            }

            if (!acierto)
                intentos--;

            ActualizarPantalla();

            if (!progreso.Contains('_'))
            {
                MessageBox.Show("🎉 ¡Ganaste! Palabra: " + palabraSecreta);
                IniciarJuego();
            }
            else if (intentos == 0)
            {
                MessageBox.Show("💀 Perdiste. La palabra era: " + palabraSecreta);
                IniciarJuego();
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            IniciarJuego();
        }


        public JUEGO_1()
        {
            InitializeComponent();
            IniciarJuego();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            product p4 = new product();
            this.Hide();
            p4.ShowDialog();
        }

        private void JUEGO_1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void lblIntentos_Click(object sender, EventArgs e)
        {

        }

        private void txtLetra_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnPista_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < palabraSecreta.Length; i++)
            {
                if (progreso[i] == '_')
                {
                    progreso[i] = palabraSecreta[i];
                    intentos--; // usar pista cuesta un intento
                    ActualizarPantalla();
                    return;
                }
            }
        }
    }
}
