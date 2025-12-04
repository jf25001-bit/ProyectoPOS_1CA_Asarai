namespace ProyectoPOS_1CA_A.CapaPresentacion
{
    partial class FrmPrueba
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
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnStock = new System.Windows.Forms.Button();
            this.btnActivos = new System.Windows.Forms.Button();
            this.btnProbar = new System.Windows.Forms.Button();
            this.btnValidarVenta = new System.Windows.Forms.Button();
            this.btnPruebaDeVenta = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(28, 203);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(97, 44);
            this.btnCerrar.TabIndex = 0;
            this.btnCerrar.Text = "cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnStock
            // 
            this.btnStock.Location = new System.Drawing.Point(131, 203);
            this.btnStock.Name = "btnStock";
            this.btnStock.Size = new System.Drawing.Size(99, 44);
            this.btnStock.TabIndex = 1;
            this.btnStock.Text = "stock";
            this.btnStock.UseVisualStyleBackColor = true;
            this.btnStock.Click += new System.EventHandler(this.btnStock_Click);
            // 
            // btnActivos
            // 
            this.btnActivos.Location = new System.Drawing.Point(236, 203);
            this.btnActivos.Name = "btnActivos";
            this.btnActivos.Size = new System.Drawing.Size(99, 44);
            this.btnActivos.TabIndex = 2;
            this.btnActivos.Text = "clientes activos";
            this.btnActivos.UseVisualStyleBackColor = true;
            this.btnActivos.Click += new System.EventHandler(this.btnActivos_Click);
            // 
            // btnProbar
            // 
            this.btnProbar.Location = new System.Drawing.Point(341, 203);
            this.btnProbar.Name = "btnProbar";
            this.btnProbar.Size = new System.Drawing.Size(90, 44);
            this.btnProbar.TabIndex = 3;
            this.btnProbar.Text = "probar pagos";
            this.btnProbar.UseVisualStyleBackColor = true;
            this.btnProbar.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnValidarVenta
            // 
            this.btnValidarVenta.Location = new System.Drawing.Point(45, 273);
            this.btnValidarVenta.Name = "btnValidarVenta";
            this.btnValidarVenta.Size = new System.Drawing.Size(80, 44);
            this.btnValidarVenta.TabIndex = 4;
            this.btnValidarVenta.Text = "validar venta";
            this.btnValidarVenta.UseVisualStyleBackColor = true;
            this.btnValidarVenta.Click += new System.EventHandler(this.btnValidarVenta_Click);
            // 
            // btnPruebaDeVenta
            // 
            this.btnPruebaDeVenta.Location = new System.Drawing.Point(236, 293);
            this.btnPruebaDeVenta.Name = "btnPruebaDeVenta";
            this.btnPruebaDeVenta.Size = new System.Drawing.Size(130, 48);
            this.btnPruebaDeVenta.TabIndex = 5;
            this.btnPruebaDeVenta.Text = "prueba de venta rapida";
            this.btnPruebaDeVenta.UseVisualStyleBackColor = true;
            this.btnPruebaDeVenta.Click += new System.EventHandler(this.btnPruebaDeVenta_Click);
            // 
            // FrmPrueba
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnPruebaDeVenta);
            this.Controls.Add(this.btnValidarVenta);
            this.Controls.Add(this.btnProbar);
            this.Controls.Add(this.btnActivos);
            this.Controls.Add(this.btnStock);
            this.Controls.Add(this.btnCerrar);
            this.Name = "FrmPrueba";
            this.Text = "FrmPruebas";
            this.Load += new System.EventHandler(this.FrmPrueba_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnStock;
        private System.Windows.Forms.Button btnActivos;
        private System.Windows.Forms.Button btnProbar;
        private System.Windows.Forms.Button btnValidarVenta;
        private System.Windows.Forms.Button btnPruebaDeVenta;
    }
}