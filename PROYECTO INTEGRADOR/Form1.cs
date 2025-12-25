using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR
{
    public partial class Form1 : Form
    {
        // variables list for this quiz game
        int correctAnswer;
        int questionNumber = 1;
        int score;
        int percentage;
        int totalQuestions;

        public Form1()
        {
            InitializeComponent();

            totalQuestions = 8;
            askQuestion(questionNumber);
        }

        private void ClickAnswerEvent(object sender, EventArgs e)
        {
            var senderObject = (Button)sender;
            int buttonTag = Convert.ToInt32(senderObject.Tag);

            if (buttonTag == correctAnswer)
            {
                score++;
            }

            if (questionNumber == totalQuestions)
            {
                percentage = (int)Math.Round((double)(100 * score) / totalQuestions);

                MessageBox.Show(
                    "Quiz Finalizado" + Environment.NewLine +
                    "Respuestas correctas: " + score + Environment.NewLine +
                    "Porcentaje obtenido: " + percentage + " %" + Environment.NewLine +
                    "gracias por participar"
                );

                score = 0;
                questionNumber = 0;
            }

            questionNumber++;
            askQuestion(questionNumber);
        }

        private void askQuestion(int qnum)
        {
            switch (qnum)
            {
                case 1:
                    //pictureBox1.Image = Properties.Resources.questions;
                    lblQuestion.Text = "¿Qué plaga puede causar pérdidas del 40% al 80% en la floración de la pitahaya?";

                    button1.Text = "Dasiops saltans";
                    button2.Text = "Pulgones";
                    button3.Text = "Ratones";
                    button4.Text = "Pythium spp.";

                    correctAnswer = 1;
                    break;

                case 2:
                    //pictureBox1.Image = Properties.Resources.questions;
                    lblQuestion.Text = "¿Dónde depositan los huevos las moscas Dasiops saltans?";

                    button1.Text = "En el suelo";
                    button2.Text = "En el botón floral";
                    button3.Text = "En las raíces";
                    button4.Text = "En el fruto maduro";

                    correctAnswer = 2;
                    break;

                case 3:
                    // pictureBox1.Image = Properties.Resources.questions;
                    lblQuestion.Text = "¿Qué plaga se alimenta de la savia y se encuentra en flores y brotes?";

                    button1.Text = "Ratones";
                    button2.Text = "Pájaros";
                    button3.Text = "Pulgones";
                    button4.Text = "Mosca del botón floral";

                    correctAnswer = 3;
                    break;

                case 4:
                    //  pictureBox1.Image = Properties.Resources.questions;
                    lblQuestion.Text = "¿Qué animales vacían el fruto internamente al madurar?";

                    button1.Text = "Pulgones";
                    button2.Text = "Ratones y pájaros";
                    button3.Text = "Hongos";
                    button4.Text = "Bacterias";

                    correctAnswer = 2;
                    break;

                case 5:
                    // pictureBox1.Image = Properties.Resources.questions;
                    lblQuestion.Text = "¿Qué enfermedad causa la pudrición acuosa del tallo?";

                    button1.Text = "Botryosphaeria dothiorella";
                    button2.Text = "Pseudomonas spp.";
                    button3.Text = "Pythium spp.";
                    button4.Text = "Fusarium spp.";

                    correctAnswer = 2;
                    break;

                case 6:
                    // pictureBox1.Image = Properties.Resources.questions;
                    lblQuestion.Text = "¿Qué enfermedad es conocida como 'Ojo de pescado'?";

                    button1.Text = "Pythium spp.";
                    button2.Text = "Pseudomonas spp.";
                    button3.Text = "Botryosphaeria dothiorella";
                    button4.Text = "Antracnosis";

                    correctAnswer = 3;
                    break;

                case 7:
                    // pictureBox1.Image = Properties.Resources.questions;
                    lblQuestion.Text = "¿Qué hongo suele ingresar por heridas en contacto con el suelo y el agua?";

                    button1.Text = "Pythium spp.";
                    button2.Text = "Botryosphaeria";
                    button3.Text = "Pseudomonas";
                    button4.Text = "Royas";

                    correctAnswer = 1;
                    break;

                case 8:
                    // pictureBox1.Image = Properties.Resources.questions;
                    lblQuestion.Text = "¿Cuál es una medida de control para ratones en la plantación?";

                    button1.Text = "Riego constante";
                    button2.Text = "Aplicar fertilizantes";
                    button3.Text = "Colocación de cebos sólidos o raticidas";
                    button4.Text = "Poda del tallo";

                    correctAnswer = 3;
                    break;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblQuestion_Click(object sender, EventArgs e)
        {

        }

        private void lblQuestion_Click_1(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Sanidad_y_Cultivo ll = new Sanidad_y_Cultivo();
            ll.Hide();
            ll.ShowDialog();

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            Sanidad_y_Cultivo bb = new();
            this.Hide();
            bb.ShowDialog();
        }
    }
}