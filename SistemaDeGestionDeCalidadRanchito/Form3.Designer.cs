namespace SistemaDeGestionDeCalidadRanchito
{
    partial class Form3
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.chartResultados = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnVerComentarios = new DevExpress.XtraEditors.SimpleButton();
            this.btnExportarPdf = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.chartResultados)).BeginInit();
            this.SuspendLayout();
            // 
            // simpleButton1
            // 
            this.simpleButton1.Location = new System.Drawing.Point(71, 95);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(165, 50);
            this.simpleButton1.TabIndex = 0;
            this.simpleButton1.Text = "Crear Gráfico ";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // simpleButton2
            // 
            this.simpleButton2.Location = new System.Drawing.Point(71, 177);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(165, 52);
            this.simpleButton2.TabIndex = 1;
            this.simpleButton2.Text = "Actualizar";
            this.simpleButton2.Click += new System.EventHandler(this.simpleButton2_Click);
            // 
            // chartResultados
            // 
            chartArea1.Name = "ChartArea1";
            this.chartResultados.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartResultados.Legends.Add(legend1);
            this.chartResultados.Location = new System.Drawing.Point(256, 153);
            this.chartResultados.Name = "chartResultados";
            this.chartResultados.Size = new System.Drawing.Size(667, 452);
            this.chartResultados.TabIndex = 2;
            this.chartResultados.Text = "chart1";
            this.chartResultados.Click += new System.EventHandler(this.chartResultados_Click);
            // 
            // btnVerComentarios
            // 
            this.btnVerComentarios.Location = new System.Drawing.Point(71, 252);
            this.btnVerComentarios.Name = "btnVerComentarios";
            this.btnVerComentarios.Size = new System.Drawing.Size(165, 55);
            this.btnVerComentarios.TabIndex = 3;
            this.btnVerComentarios.Text = "Ver comentarios";
            this.btnVerComentarios.Click += new System.EventHandler(this.btnVerComentarios_Click);
            // 
            // btnExportarPdf
            // 
            this.btnExportarPdf.Location = new System.Drawing.Point(71, 340);
            this.btnExportarPdf.Name = "btnExportarPdf";
            this.btnExportarPdf.Size = new System.Drawing.Size(165, 52);
            this.btnExportarPdf.TabIndex = 4;
            this.btnExportarPdf.Text = "Crear PDF";
            this.btnExportarPdf.Click += new System.EventHandler(this.btnExportarPdf_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(959, 768);
            this.Controls.Add(this.btnExportarPdf);
            this.Controls.Add(this.btnVerComentarios);
            this.Controls.Add(this.chartResultados);
            this.Controls.Add(this.simpleButton2);
            this.Controls.Add(this.simpleButton1);
            this.IconOptions.Image = ((System.Drawing.Image)(resources.GetObject("Form3.IconOptions.Image")));
            this.Name = "Form3";
            this.Text = "Reporte";
            this.Load += new System.EventHandler(this.Form3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartResultados)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResultados;
        private DevExpress.XtraEditors.SimpleButton btnVerComentarios;
        private DevExpress.XtraEditors.SimpleButton btnExportarPdf;
    }
}