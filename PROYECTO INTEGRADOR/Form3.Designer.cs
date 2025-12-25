namespace PROYECTO_INTEGRADOR
{
    partial class Fort3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Fort3));
            button1 = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Chartreuse;
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(12, 2);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 2;
            button1.Text = "regresar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.tanl;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(32, 153);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(192, 121);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = Properties.Resources.diner;
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(304, 153);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(188, 121);
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = Properties.Resources.opi;
            pictureBox3.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox3.Location = new Point(586, 153);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(181, 121);
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            // 
            // label1
            // 
            label1.Location = new Point(12, 277);
            label1.Name = "label1";
            label1.Size = new Size(229, 164);
            label1.TabIndex = 6;
            label1.Text = resources.GetString("label1.Text");
            // 
            // label2
            // 
            label2.Location = new Point(295, 277);
            label2.Name = "label2";
            label2.Size = new Size(229, 164);
            label2.TabIndex = 7;
            label2.Text = "Ganancias por comercio: Valor global por kilo $2-$5. Productores y exportadores obtienen millones anuales, dependiendo de calidad, demanda y eficiencia del transporte";
            // 
            // label3
            // 
            label3.Location = new Point(583, 277);
            label3.Name = "label3";
            label3.Size = new Size(205, 158);
            label3.TabIndex = 8;
            label3.Text = "País más consumidor: China, con más del 50% del consumo mundial. Demanda crece por propiedades saludables, y sigue importando a pesar de ser gran productor.";
            // 
            // button2
            // 
            button2.Location = new Point(264, 44);
            button2.Name = "button2";
            button2.Size = new Size(295, 76);
            button2.TabIndex = 9;
            button2.Text = "COMENZAR JUEGO";
            button2.UseVisualStyleBackColor = true;
            // 
            // Fort3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fondo_1;
            ClientSize = new Size(860, 537);
            Controls.Add(button2);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Name = "Fort3";
            Text = "Form3";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button2;
    }
}