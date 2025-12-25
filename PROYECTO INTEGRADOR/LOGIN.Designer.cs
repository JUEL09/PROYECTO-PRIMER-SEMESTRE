namespace PROYECTO_INTEGRADOR
{
    partial class LOGIN
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblreg = new Label();
            label6 = new Label();
            label7 = new Label();
            lblsesion = new Label();
            button1 = new Button();
            button2 = new Button();
            textname = new TextBox();
            textPass = new TextBox();
            texpass = new TextBox();
            textUser = new TextBox();
            textuserR = new TextBox();
            textlastname = new TextBox();
            label8 = new Label();
            label5 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Location = new Point(281, 178);
            label1.Name = "label1";
            label1.Size = new Size(75, 22);
            label1.TabIndex = 0;
            label1.Text = "NOMBRE:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(278, 247);
            label2.Name = "label2";
            label2.Size = new Size(78, 20);
            label2.TabIndex = 1;
            label2.Text = "APELLIDO:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(233, 310);
            label3.Name = "label3";
            label3.Size = new Size(123, 20);
            label3.TabIndex = 2;
            label3.Text = "CREAR USUARIO:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(208, 366);
            label4.Name = "label4";
            label4.Size = new Size(148, 20);
            label4.TabIndex = 3;
            label4.Text = "CREAR CONTRAEÑA:";
            // 
            // lblreg
            // 
            lblreg.AutoSize = true;
            lblreg.ForeColor = Color.MediumBlue;
            lblreg.Location = new Point(314, 433);
            lblreg.Name = "lblreg";
            lblreg.Size = new Size(163, 20);
            lblreg.TabIndex = 4;
            lblreg.Text = "USUARIO REGISTRADO";
            lblreg.Click += lblreg_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(19, 361);
            label6.Name = "label6";
            label6.Size = new Size(107, 20);
            label6.TabIndex = 5;
            label6.Text = "CONTRASEÑA:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(40, 273);
            label7.Name = "label7";
            label7.Size = new Size(74, 20);
            label7.TabIndex = 6;
            label7.Text = "USUARIO:";
            // 
            // lblsesion
            // 
            lblsesion.AutoSize = true;
            lblsesion.ForeColor = Color.Red;
            lblsesion.Location = new Point(119, 450);
            lblsesion.Name = "lblsesion";
            lblsesion.Size = new Size(163, 20);
            lblsesion.TabIndex = 7;
            lblsesion.Text = "USUARIO INCORRECTO";
            // 
            // button1
            // 
            button1.Location = new Point(324, 490);
            button1.Name = "button1";
            button1.Size = new Size(119, 33);
            button1.TabIndex = 8;
            button1.Text = "CREAR";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(785, 465);
            button2.Name = "button2";
            button2.Size = new Size(119, 33);
            button2.TabIndex = 9;
            button2.Text = "INGRESAR";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textname
            // 
            textname.Location = new Point(412, 173);
            textname.Name = "textname";
            textname.Size = new Size(175, 27);
            textname.TabIndex = 10;
            // 
            // textPass
            // 
            textPass.Location = new Point(412, 366);
            textPass.Name = "textPass";
            textPass.Size = new Size(175, 27);
            textPass.TabIndex = 13;
            // 
            // texpass
            // 
            texpass.Location = new Point(785, 307);
            texpass.Multiline = true;
            texpass.Name = "texpass";
            texpass.Size = new Size(193, 39);
            texpass.TabIndex = 14;
            // 
            // textUser
            // 
            textUser.Location = new Point(146, 266);
            textUser.Multiline = true;
            textUser.Name = "textUser";
            textUser.Size = new Size(193, 36);
            textUser.TabIndex = 15;
            // 
            // textuserR
            // 
            textuserR.Location = new Point(412, 307);
            textuserR.Name = "textuserR";
            textuserR.Size = new Size(175, 27);
            textuserR.TabIndex = 16;
            // 
            // textlastname
            // 
            textlastname.Location = new Point(412, 240);
            textlastname.Name = "textlastname";
            textlastname.Size = new Size(175, 27);
            textlastname.TabIndex = 17;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.Location = new Point(669, 115);
            label8.Name = "label8";
            label8.Size = new Size(326, 60);
            label8.TabIndex = 19;
            label8.Text = "INICIA SESION";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BorderStyle = BorderStyle.FixedSingle;
            label5.FlatStyle = FlatStyle.Flat;
            label5.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(190, 9);
            label5.Name = "label5";
            label5.Size = new Size(394, 62);
            label5.TabIndex = 18;
            label5.Text = "CREA TU CUENTA";
            // 
            // panel1
            // 
            panel1.Controls.Add(textUser);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(lblsesion);
            panel1.Controls.Add(label6);
            panel1.Location = new Point(639, -35);
            panel1.Name = "panel1";
            panel1.Size = new Size(394, 629);
            panel1.TabIndex = 20;
            // 
            // LOGIN
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fondo_1;
            ClientSize = new Size(1026, 586);
            Controls.Add(texpass);
            Controls.Add(button2);
            Controls.Add(label8);
            Controls.Add(panel1);
            Controls.Add(label5);
            Controls.Add(textlastname);
            Controls.Add(textuserR);
            Controls.Add(textPass);
            Controls.Add(textname);
            Controls.Add(button1);
            Controls.Add(lblreg);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "LOGIN";
            Text = "LOGIN";
            Load += LOGIN_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblreg;
        private Label label6;
        private Label label7;
        private Label lblsesion;
        private Button button1;
        private Button button2;
        private TextBox textname;
        private TextBox textPass;
        private TextBox texpass;
        private TextBox textUser;
        private TextBox textuserR;
        private TextBox textlastname;
        private Label label8;
        private Label label5;
        private Panel panel1;
    }
}