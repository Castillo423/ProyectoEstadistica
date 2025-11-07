namespace Proyecto_Estadistica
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label1 = new System.Windows.Forms.Label();
            this.txtDato = new System.Windows.Forms.TextBox();
            this.btnAgregarDato = new System.Windows.Forms.Button();
            this.lstDatos = new System.Windows.Forms.ListBox();
            this.dgvTabla = new System.Windows.Forms.DataGridView();
            this.txtLogResultados = new System.Windows.Forms.TextBox();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.dgvResultados = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnGraficarHistograma = new System.Windows.Forms.Button();
            this.btnGraficarPastel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTabla)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(71, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ingresar Dato";
            // 
            // txtDato
            // 
            this.txtDato.Location = new System.Drawing.Point(175, 47);
            this.txtDato.Name = "txtDato";
            this.txtDato.Size = new System.Drawing.Size(189, 22);
            this.txtDato.TabIndex = 1;
            // 
            // btnAgregarDato
            // 
            this.btnAgregarDato.Location = new System.Drawing.Point(412, 50);
            this.btnAgregarDato.Name = "btnAgregarDato";
            this.btnAgregarDato.Size = new System.Drawing.Size(122, 32);
            this.btnAgregarDato.TabIndex = 2;
            this.btnAgregarDato.Text = "Agregar Dato";
            this.btnAgregarDato.UseVisualStyleBackColor = true;
            this.btnAgregarDato.Click += new System.EventHandler(this.btnAgregarDato_Click);
            // 
            // lstDatos
            // 
            this.lstDatos.FormattingEnabled = true;
            this.lstDatos.ItemHeight = 16;
            this.lstDatos.Location = new System.Drawing.Point(43, 155);
            this.lstDatos.Name = "lstDatos";
            this.lstDatos.Size = new System.Drawing.Size(321, 84);
            this.lstDatos.TabIndex = 3;
            // 
            // dgvTabla
            // 
            this.dgvTabla.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTabla.Location = new System.Drawing.Point(43, 265);
            this.dgvTabla.Name = "dgvTabla";
            this.dgvTabla.RowHeadersWidth = 51;
            this.dgvTabla.RowTemplate.Height = 24;
            this.dgvTabla.Size = new System.Drawing.Size(824, 194);
            this.dgvTabla.TabIndex = 6;
            // 
            // txtLogResultados
            // 
            this.txtLogResultados.Location = new System.Drawing.Point(175, 102);
            this.txtLogResultados.Name = "txtLogResultados";
            this.txtLogResultados.Size = new System.Drawing.Size(189, 22);
            this.txtLogResultados.TabIndex = 7;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(412, 146);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(122, 32);
            this.btnLimpiar.TabIndex = 8;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(412, 97);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(122, 32);
            this.btnCalcular.TabIndex = 9;
            this.btnCalcular.Text = "Calcular todo";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // dgvResultados
            // 
            this.dgvResultados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResultados.Location = new System.Drawing.Point(627, 12);
            this.dgvResultados.Name = "dgvResultados";
            this.dgvResultados.RowHeadersWidth = 51;
            this.dgvResultados.RowTemplate.Height = 24;
            this.dgvResultados.Size = new System.Drawing.Size(240, 227);
            this.dgvResultados.TabIndex = 11;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(465, 212);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(147, 16);
            this.label2.TabIndex = 12;
            this.label2.Text = "Medidas de Tendencia";
            // 
            // chart1
            // 
            chartArea4.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chart1.Legends.Add(legend4);
            this.chart1.Location = new System.Drawing.Point(902, 12);
            this.chart1.Name = "chart1";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.chart1.Series.Add(series4);
            this.chart1.Size = new System.Drawing.Size(300, 300);
            this.chart1.TabIndex = 13;
            this.chart1.Text = "chart1";
            // 
            // btnGraficarHistograma
            // 
            this.btnGraficarHistograma.Location = new System.Drawing.Point(902, 329);
            this.btnGraficarHistograma.Name = "btnGraficarHistograma";
            this.btnGraficarHistograma.Size = new System.Drawing.Size(113, 29);
            this.btnGraficarHistograma.TabIndex = 14;
            this.btnGraficarHistograma.Text = "Histograma";
            this.btnGraficarHistograma.UseVisualStyleBackColor = true;
            this.btnGraficarHistograma.Click += new System.EventHandler(this.btnGraficarHistograma_Click);
            // 
            // btnGraficarPastel
            // 
            this.btnGraficarPastel.Location = new System.Drawing.Point(902, 377);
            this.btnGraficarPastel.Name = "btnGraficarPastel";
            this.btnGraficarPastel.Size = new System.Drawing.Size(141, 29);
            this.btnGraficarPastel.TabIndex = 15;
            this.btnGraficarPastel.Text = "Grafica de Pastel";
            this.btnGraficarPastel.UseVisualStyleBackColor = true;
            this.btnGraficarPastel.Click += new System.EventHandler(this.btnGraficarPastel_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1325, 488);
            this.Controls.Add(this.btnGraficarPastel);
            this.Controls.Add(this.btnGraficarHistograma);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvResultados);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.txtLogResultados);
            this.Controls.Add(this.dgvTabla);
            this.Controls.Add(this.lstDatos);
            this.Controls.Add(this.btnAgregarDato);
            this.Controls.Add(this.txtDato);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTabla)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDato;
        private System.Windows.Forms.Button btnAgregarDato;
        private System.Windows.Forms.ListBox lstDatos;
        private System.Windows.Forms.DataGridView dgvTabla;
        private System.Windows.Forms.TextBox txtLogResultados;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.DataGridView dgvResultados;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Button btnGraficarHistograma;
        private System.Windows.Forms.Button btnGraficarPastel;
    }
}

