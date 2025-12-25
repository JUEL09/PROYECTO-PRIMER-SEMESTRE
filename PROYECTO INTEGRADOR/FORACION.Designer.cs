namespace PROYECTO_INTEGRADOR
{
    partial class FORACION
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label7 = new Label();
            label8 = new Label();
            label5 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 255, 128);
            button1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(25, 12);
            button1.Name = "button1";
            button1.Size = new Size(89, 30);
            button1.TabIndex = 1;
            button1.Text = "REGRESAR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(333, 50);
            label1.Name = "label1";
            label1.Size = new Size(89, 29);
            label1.TabIndex = 2;
            label1.Text = "RIEGO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaption;
            label2.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(232, 100);
            label2.Name = "label2";
            label2.Size = new Size(300, 72);
            label2.TabIndex = 3;
            label2.Text = "La pitahaya necesita un clima cálido\r\n con temperaturas entre 18 °C y 30 °C.\r\n No resiste bien el frío ni las heladas.\r\n";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(128, 128, 255);
            label3.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(49, 155);
            label3.Name = "label3";
            label3.Size = new Size(132, 29);
            label3.TabIndex = 4;
            label3.Text = "SOPORTE";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(128, 128, 255);
            label4.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(38, 215);
            label4.Name = "label4";
            label4.Size = new Size(269, 72);
            label4.TabIndex = 5;
            label4.Text = "La planta necesita postes o tutores \r\npara sostenerse y crecer\r\n correctamente.\r\n";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = SystemColors.ActiveCaption;
            label7.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(604, 155);
            label7.Name = "label7";
            label7.Size = new Size(152, 29);
            label7.TabIndex = 8;
            label7.Text = "FLORACIÓN";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = SystemColors.ActiveCaption;
            label8.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(409, 215);
            label8.Name = "label8";
            label8.Size = new Size(389, 72);
            label8.TabIndex = 9;
            label8.Text = "La pitahaya comienza a florecer entre 8 y 12 meses\r\n después de la siembra.\r\n Sus flores se abren durante la noche.\r\n";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.FromArgb(128, 128, 255);
            label5.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(258, 314);
            label5.Name = "label5";
            label5.Size = new Size(197, 29);
            label5.TabIndex = 10;
            label5.Text = "FERTILIZACIÓN ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.FromArgb(128, 128, 255);
            label6.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(197, 360);
            label6.Name = "label6";
            label6.Size = new Size(335, 72);
            label6.TabIndex = 11;
            label6.Text = "Se recomienda aplicar abono orgánico\r\no fertilizante cada 2 o 3 meses para mejorar \r\nsu desarrollo.\r\n";
            // 
            // FORACION
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.PRO3;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "FORACION";
            Text = "FORACION";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label7;
        private Label label8;
        private Label label5;
        private Label label6;
    }
}