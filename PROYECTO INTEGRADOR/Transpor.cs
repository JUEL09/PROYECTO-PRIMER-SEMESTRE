using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR
{
    public partial class Transpor : Form
    {
        public Transpor()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FUNCIONALIDADES t1 = new FUNCIONALIDADES();
            this.Hide();
            t1.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Fort3 t2 = new Fort3();
            this.Hide();
            t2.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            transpor2 t1 = new transpor2();
            this.Hide();
            t1.ShowDialog();
        }

        private void Transpor_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
    }
}

