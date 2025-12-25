namespace PROYECTO_INTEGRADOR
{
    partial class Sanidad_y_Cultivo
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
            pictureBox1 = new PictureBox();
            bntbutton2 = new Button();
            bntbutton3 = new Button();
            bntbutton5 = new Button();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Image = Properties.Resources.fondo_1;
            pictureBox1.Location = new Point(-163, -60);
            pictureBox1.Margin = new Padding(2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1175, 682);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // bntbutton2
            // 
            bntbutton2.BackColor = Color.FromArgb(128, 255, 128);
            bntbutton2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            bntbutton2.Location = new Point(-1, 10);
            bntbutton2.Margin = new Padding(2);
            bntbutton2.Name = "bntbutton2";
            bntbutton2.Size = new Size(92, 24);
            bntbutton2.TabIndex = 1;
            bntbutton2.Text = "VOLVER";
            bntbutton2.UseVisualStyleBackColor = false;
            bntbutton2.Click += button1_Click;
            // 
            // bntbutton3
            // 
            bntbutton3.BackColor = Color.FromArgb(255, 192, 192);
            bntbutton3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            bntbutton3.Location = new Point(325, 139);
            bntbutton3.Margin = new Padding(2);
            bntbutton3.Name = "bntbutton3";
            bntbutton3.Size = new Size(106, 54);
            bntbutton3.TabIndex = 2;
            bntbutton3.Text = "PLAGAS";
            bntbutton3.UseVisualStyleBackColor = false;
            bntbutton3.Click += bntbutton3_Click;
            // 
            // bntbutton5
            // 
            bntbutton5.BackColor = Color.FromArgb(255, 192, 192);
            bntbutton5.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            bntbutton5.Location = new Point(299, 350);
            bntbutton5.Margin = new Padding(2);
            bntbutton5.Name = "bntbutton5";
            bntbutton5.Size = new Size(167, 54);
            bntbutton5.TabIndex = 3;
            bntbutton5.Text = "ENFERMEDADES";
            bntbutton5.UseVisualStyleBackColor = false;
            bntbutton5.Click += bntbutton5_Click_1;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.PLAGAS;
            pictureBox2.Location = new Point(274, 10);
            pictureBox2.Margin = new Padding(2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(217, 115);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.ENFERMEDADES;
            pictureBox3.Location = new Point(274, 214);
            pictureBox3.Margin = new Padding(2);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(216, 115);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 192, 192);
            button1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(64, 233);
            button1.Margin = new Padding(2);
            button1.Name = "button1";
            button1.Size = new Size(106, 54);
            button1.TabIndex = 6;
            button1.Text = "JUGAR QUIZ GAME";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // Sanidad_y_Cultivo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(815, 547);
            Controls.Add(button1);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(bntbutton5);
            Controls.Add(bntbutton3);
            Controls.Add(bntbutton2);
            Controls.Add(pictureBox1);
            Margin = new Padding(2);
            Name = "Sanidad_y_Cultivo";
            Text = "Sanidad_y_Cultivo";
            Load += Sanidad_y_Cultivo_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Button bntbutton2;
        private Button bntbutton3;
        private Button bntbutton5;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Button button1;
    }
}