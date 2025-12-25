namespace PROYECTO_INTEGRADOR
{
    partial class JUEGO_1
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
            btnProbar = new Button();
            btnNuevo = new Button();
            lblPalabra = new Label();
            lblIntentos = new Label();
            txtLetra = new TextBox();
            btnPista = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(73, 27);
            button1.TabIndex = 0;
            button1.Text = "regresar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnProbar
            // 
            btnProbar.Location = new Point(515, 273);
            btnProbar.Name = "btnProbar";
            btnProbar.Size = new Size(81, 52);
            btnProbar.TabIndex = 1;
            btnProbar.Text = "Probar letra";
            btnProbar.UseVisualStyleBackColor = true;
            btnProbar.Click += btnProbar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(689, 340);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(81, 52);
            btnNuevo.TabIndex = 2;
            btnNuevo.Text = "Nuevo juego";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // lblPalabra
            // 
            lblPalabra.AutoSize = true;
            lblPalabra.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPalabra.Location = new Point(366, 185);
            lblPalabra.Name = "lblPalabra";
            lblPalabra.Size = new Size(126, 46);
            lblPalabra.TabIndex = 3;
            lblPalabra.Text = "_ _ _ _ _";
            // 
            // lblIntentos
            // 
            lblIntentos.AutoSize = true;
            lblIntentos.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIntentos.Location = new Point(396, 389);
            lblIntentos.Name = "lblIntentos";
            lblIntentos.Size = new Size(113, 28);
            lblIntentos.TabIndex = 4;
            lblIntentos.Text = "Intentos: 6";
            lblIntentos.Click += lblIntentos_Click;
            // 
            // txtLetra
            // 
            txtLetra.Location = new Point(405, 275);
            txtLetra.Name = "txtLetra";
            txtLetra.Size = new Size(62, 27);
            txtLetra.TabIndex = 5;
            txtLetra.TextChanged += txtLetra_TextChanged;
            // 
            // btnPista
            // 
            btnPista.Location = new Point(663, 398);
            btnPista.Name = "btnPista";
            btnPista.Size = new Size(125, 40);
            btnPista.TabIndex = 6;
            btnPista.Text = "OBTENER PISTA";
            btnPista.UseVisualStyleBackColor = true;
            btnPista.Click += btnPista_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(94, 56);
            label1.Name = "label1";
            label1.Size = new Size(676, 28);
            label1.TabIndex = 7;
            label1.Text = "🎮 Juego del Ahorcado Temático: Productos Derivados de la Pitahaya";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(379, 305);
            label2.Name = "label2";
            label2.Size = new Size(113, 20);
            label2.TabIndex = 8;
            label2.Text = "INGRESE LETRA";
            // 
            // JUEGO_1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fondo_1;
            ClientSize = new Size(859, 489);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnPista);
            Controls.Add(txtLetra);
            Controls.Add(lblIntentos);
            Controls.Add(lblPalabra);
            Controls.Add(btnNuevo);
            Controls.Add(btnProbar);
            Controls.Add(button1);
            Name = "JUEGO_1";
            Text = "JUEGO_1";
            Load += JUEGO_1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button btnProbar;
        private Button btnNuevo;
        private Label lblPalabra;
        private Label lblIntentos;
        private TextBox txtLetra;
        private Button btnPista;
        private Label label1;
        private Label label2;
    }
}