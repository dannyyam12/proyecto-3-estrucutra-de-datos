namespace proyecto_3_estrucutra_de_datos
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.origen = new System.Windows.Forms.ComboBox();
            this.llegeda = new System.Windows.Forms.ComboBox();
            this.salida = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.marshall = new System.Windows.Forms.Button();
            this.Floyd = new System.Windows.Forms.Button();
            this.dijkstra = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Showcard Gothic", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(24, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(507, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "Sistema de rutas eficientes";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(287, 126);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "Destino";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(27, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 24);
            this.label3.TabIndex = 2;
            this.label3.Text = "Origen";
            // 
            // origen
            // 
            this.origen.FormattingEnabled = true;
            this.origen.Location = new System.Drawing.Point(107, 129);
            this.origen.Name = "origen";
            this.origen.Size = new System.Drawing.Size(121, 21);
            this.origen.TabIndex = 10;
            // 
            // llegeda
            // 
            this.llegeda.FormattingEnabled = true;
            this.llegeda.Location = new System.Drawing.Point(373, 129);
            this.llegeda.Name = "llegeda";
            this.llegeda.Size = new System.Drawing.Size(121, 21);
            this.llegeda.TabIndex = 11;
            // 
            // salida
            // 
            this.salida.Location = new System.Drawing.Point(12, 216);
            this.salida.Multiline = true;
            this.salida.Name = "salida";
            this.salida.ReadOnly = true;
            this.salida.Size = new System.Drawing.Size(780, 543);
            this.salida.TabIndex = 12;
            this.salida.WordWrap = false;
            this.salida.TextChanged += new System.EventHandler(this.salida_TextChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::proyecto_3_estrucutra_de_datos.Properties.Resources.Mapa_Ciudad_20_Ubicaciones;
            this.pictureBox1.Location = new System.Drawing.Point(845, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(661, 620);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // marshall
            // 
            this.marshall.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.marshall.Image = global::proyecto_3_estrucutra_de_datos.Properties.Resources.blanco;
            this.marshall.Location = new System.Drawing.Point(520, 173);
            this.marshall.Name = "marshall";
            this.marshall.Size = new System.Drawing.Size(272, 37);
            this.marshall.TabIndex = 9;
            this.marshall.Text = "Rutas exitentes (Marshall)";
            this.marshall.UseVisualStyleBackColor = true;
            this.marshall.Click += new System.EventHandler(this.marshall_Click_1);
            // 
            // Floyd
            // 
            this.Floyd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Floyd.ForeColor = System.Drawing.Color.Black;
            this.Floyd.Image = global::proyecto_3_estrucutra_de_datos.Properties.Resources.verde;
            this.Floyd.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Floyd.Location = new System.Drawing.Point(252, 173);
            this.Floyd.Name = "Floyd";
            this.Floyd.Size = new System.Drawing.Size(262, 37);
            this.Floyd.TabIndex = 8;
            this.Floyd.Text = "Todas las rutas (Floyd)";
            this.Floyd.UseVisualStyleBackColor = true;
            this.Floyd.Click += new System.EventHandler(this.Floyd_Click_1);
            // 
            // dijkstra
            // 
            this.dijkstra.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.dijkstra.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dijkstra.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.dijkstra.Image = global::proyecto_3_estrucutra_de_datos.Properties.Resources.rojo;
            this.dijkstra.Location = new System.Drawing.Point(12, 173);
            this.dijkstra.Name = "dijkstra";
            this.dijkstra.Size = new System.Drawing.Size(234, 37);
            this.dijkstra.TabIndex = 7;
            this.dijkstra.Text = "Ruta mas corta Dijkstra";
            this.dijkstra.UseVisualStyleBackColor = false;
            this.dijkstra.Click += new System.EventHandler(this.dijkstra_Click_1);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::proyecto_3_estrucutra_de_datos.Properties.Resources.dorado;
            this.pictureBox2.Location = new System.Drawing.Point(1, 2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(854, 772);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 14;
            this.pictureBox2.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1518, 771);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.salida);
            this.Controls.Add(this.llegeda);
            this.Controls.Add(this.origen);
            this.Controls.Add(this.marshall);
            this.Controls.Add(this.Floyd);
            this.Controls.Add(this.dijkstra);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button dijkstra;
        private System.Windows.Forms.Button Floyd;
        private System.Windows.Forms.Button marshall;
        private System.Windows.Forms.ComboBox origen;
        private System.Windows.Forms.ComboBox llegeda;
        private System.Windows.Forms.TextBox salida;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}