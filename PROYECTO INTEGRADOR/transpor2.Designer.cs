namespace PROYECTO_INTEGRADOR
{
    partial class transpor2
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
            button1 = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Chartreuse;
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(33, 12);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 2;
            button1.Text = "regresar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.carro;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(399, 30);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(167, 89);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = Properties.Resources.varco;
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(728, 141);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(164, 93);
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = Properties.Resources.envio_12a;
            pictureBox3.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox3.Location = new Point(399, 252);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(167, 99);
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackgroundImage = Properties.Resources.opl;
            pictureBox4.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox4.Location = new Point(719, 376);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(173, 91);
            pictureBox4.TabIndex = 6;
            pictureBox4.TabStop = false;
            pictureBox4.Click += pictureBox4_Click;
            // 
            // label1
            // 
            label1.Location = new Point(579, 30);
            label1.Name = "label1";
            label1.Size = new Size(313, 90);
            label1.TabIndex = 7;
            label1.Text = "Terrestre: Modo principal para distancias cortas/medias, con refrigeración ajustada (10-12°C, 85-90% HR) que retarda senescencia.";
            // 
            // label2
            // 
            label2.Location = new Point(399, 141);
            label2.Name = "label2";
            label2.Size = new Size(323, 93);
            label2.TabIndex = 8;
            label2.Text = "Marítimo: Para exportación; reefers y embalaje resistente garantizan condiciones homogéneas, aunque con tránsito largo.";
            // 
            // label3
            // 
            label3.Location = new Point(590, 252);
            label3.Name = "label3";
            label3.Size = new Size(302, 99);
            label3.TabIndex = 9;
            label3.Text = "Aéreo: Ideal para rutas intercontinentales; baja exposición al estrés abiótico y alta frescura, pero costoso y con poca carga.";
            // 
            // label4
            // 
            label4.Location = new Point(399, 376);
            label4.Name = "label4";
            label4.Size = new Size(314, 91);
            label4.TabIndex = 10;
            label4.Text = "Ferroviario: Menos frecuente; combina gran volumen y refrigeración, equilibrando costo y propiedades fisicoquímicas.";
            // 
            // transpor2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fondo_1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(918, 478);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Name = "transpor2";
            Text = "transpor2";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}