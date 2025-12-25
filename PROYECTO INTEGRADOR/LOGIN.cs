using PROYECTO_INTEGRADOR.JUE;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PROYECTO_INTEGRADOR
{
    public partial class LOGIN : Form
    {
        public LOGIN()
        {
            InitializeComponent();
        }

        private void LOGIN_Load(object sender, EventArgs e)
        {
            lblreg.Visible = false;
            lblsesion.Visible = false;
        }
        User user = new User();

        private void button1_Click(object sender, EventArgs e)
        {
            user.Register(textname.Text, textlastname.Text, textuserR.Text, textPass.Text);
            lblreg.Visible = true;
            textlastname.Clear();
            textuserR.Clear();
            textPass.Clear();
            textname.Clear();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            var validate = user.login(textUser.Text, texpass.Text);
            if (textUser.Text != "" && texpass.Text != "")
            {
                if (validate)
                {
                    this.Hide();
                    FUNCIONALIDADES application = new FUNCIONALIDADES();
                    application.Show();
                    application.FormClosed += Closeform;
                }
                else lblsesion.Visible = true;
            }
            else lblsesion.Visible = true;

        }
        private void Closeform(object sender, FormClosedEventArgs e)
        {
            this.Show();
            lblreg.Visible = false;
            lblsesion.Visible = false;
            texpass.Text = "";
            textUser.Text = "";
            textUser.Focus();

        }

        private void lblreg_Click(object sender, EventArgs e)
        {

        }
    }
}
