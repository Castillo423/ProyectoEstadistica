using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Proyecto_Estadistica
{
    public partial class Form1 : Form
    {
        List<double> datos = new List<double>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAgregarDato_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDato.Text, out double numero))
            {
                datos.Add(numero);              
                lstDatos.Items.Add(numero);     
                txtDato.Clear();                
                txtDato.Focus();                
            }
            else
            {
                MessageBox.Show("Por favor, ingrese solo números válidos.", "Error de entrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDato.SelectAll(); 
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            datos.Clear();
            lstDatos.Items.Clear();
            txtLogResultados.Clear();

            dgvTabla.Rows.Clear();
            dgvTabla.Columns.Clear();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (datos.Count == 0)
            {
                MessageBox.Show("No hay datos para calcular. Por favor, agregue números.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            txtLogResultados.Clear();
            dgvTabla.Rows.Clear();
            dgvTabla.Columns.Clear();

            datos.Sort();

            txtLogResultados.AppendText("--- PROCESO DE CÁLCULO INICIADO ---\r\n");

            int n = datos.Count;
            double min = datos[0];
            double max = datos[datos.Count - 1];
            double rango = max - min;

            int k = (int)Math.Round(1 + 3.322 * Math.Log10(n));

            double amplitud = Math.Ceiling(rango / k);

            txtLogResultados.AppendText($"Datos ordenados: {string.Join(" | ", datos)}\r\n");
            txtLogResultados.AppendText("----------------------------------\r\n");
            txtLogResultados.AppendText("--- Cálculos Preliminares ---\r\n");
            txtLogResultados.AppendText($"Total de datos (n): {n}\r\n");
            txtLogResultados.AppendText($"Dato Mínimo (Min): {min}\r\n");
            txtLogResultados.AppendText($"Dato Máximo (Max): {max}\r\n");
            txtLogResultados.AppendText($"Rango (R = Max - Min): {rango}\r\n");
            txtLogResultados.AppendText($"Nº Intervalos (k = Sturges): {k}\r\n");
            txtLogResultados.AppendText($"Amplitud (A = R / k): {amplitud}\r\n");
            txtLogResultados.AppendText("----------------------------------\r\n");

            PoblarTablaFrecuencias(datos, k, amplitud, min, n);

            CalcularMedidasFinales(datos, k, amplitud, min, n);
        }


        private void PoblarTablaFrecuencias(List<double> datosOrdenados, int k, double amplitud, double min, int n)
        {
            dgvTabla.Columns.Add("Intervalo", "Intervalo [Li, Ls)");
            dgvTabla.Columns.Add("Xi", "Marca de Clase (Xi)");
            dgvTabla.Columns.Add("fi", "Frec. Absoluta (fi)");
            dgvTabla.Columns.Add("Fi", "Frec. Acumulada (Fi)");
            dgvTabla.Columns.Add("hi", "Frec. Relativa (hi)");
            dgvTabla.Columns.Add("hi%", "Frec. Relativa % (hi%)");

            double limiteInferior = min;
            double limiteSuperior = min + amplitud;
            int frecuenciaAcumulada = 0;
            double sumaRelativa = 0;
            double sumaRelativaPorc = 0;

            for (int i = 0; i < k; i++)
            {

                double marcaClase = (limiteInferior + limiteSuperior) / 2;

                
                int frecuenciaAbsoluta = 0;
                foreach (double dato in datosOrdenados)
                {
               
                    if (dato >= limiteInferior && dato < limiteSuperior)
                    {
                        frecuenciaAbsoluta++;
                    }
           
                    if (i == (k - 1) && dato == limiteSuperior)
                    {
                        frecuenciaAbsoluta++;
                    }
                }

                frecuenciaAcumulada += frecuenciaAbsoluta;

                double frecuenciaRelativa = (double)frecuenciaAbsoluta / n;
                sumaRelativa += frecuenciaRelativa;

                double frecuenciaRelativaPorc = frecuenciaRelativa * 100;
                sumaRelativaPorc += frecuenciaRelativaPorc;

                dgvTabla.Rows.Add(
                    $"[{limiteInferior} - {limiteSuperior})", 
                    marcaClase.ToString("F2"),  
                    frecuenciaAbsoluta,
                    frecuenciaAcumulada,
                    frecuenciaRelativa.ToString("F4"), 
                    frecuenciaRelativaPorc.ToString("F2") + "%"
                );

                limiteInferior = limiteSuperior;
                limiteSuperior += amplitud;
            }

            dgvTabla.Rows.Add(
                "TOTALES",
                "---",
                n, 
                "---",
                sumaRelativa.ToString("F4"), 
                sumaRelativaPorc.ToString("F2") + "%" 
            );
        }

        private void CalcularMedidasFinales(List<double> datosOrdenados, int k, double amplitud, double min, int n)
        {
            dgvResultados.Rows.Clear();
            dgvResultados.Columns.Clear();
            dgvResultados.Columns.Add("Medida", "Medida");
            dgvResultados.Columns.Add("Valor", "Valor");

            double sumaFiXi = 0;
            double sumaAbsXiMenosMedia = 0; 
            double sumaFiPorXiMenosMediaAlCuadrado = 0; 

            double limiteInferior = min;
            double limiteSuperior = min + amplitud;

            List<double> marcasClase_Xi = new List<double>();
            List<int> frecAbsolutas_fi = new List<int>();
            List<int> frecAcumuladas_Fi = new List<int>();
            List<double> limitesInferiores = new List<double>();
            int frecAcumulada = 0;

            for (int i = 0; i < k; i++)
            {
                double marcaClase = (limiteInferior + limiteSuperior) / 2;
                int frecuenciaAbsoluta = 0;

                foreach (double dato in datosOrdenados)
                {
                    if (dato >= limiteInferior && dato < limiteSuperior)
                    {
                        frecuenciaAbsoluta++;
                    }
                    if (i == (k - 1) && dato == limiteSuperior) 
                    {
                        frecuenciaAbsoluta++;
                    }
                }

                frecAcumulada += frecuenciaAbsoluta;

                marcasClase_Xi.Add(marcaClase);
                frecAbsolutas_fi.Add(frecuenciaAbsoluta);
                frecAcumuladas_Fi.Add(frecAcumulada);
                limitesInferiores.Add(limiteInferior);

                sumaFiXi += (frecuenciaAbsoluta * marcaClase);

                limiteInferior = limiteSuperior;
                limiteSuperior += amplitud;
            }


            double media = sumaFiXi / n;
            dgvResultados.Rows.Add("Media (x̄)", media.ToString("F4"));

            double posMediana = n / 2.0;
            int claseMedianaIdx = -1;
            for (int i = 0; i < k; i++)
            {
                if (frecAcumuladas_Fi[i] >= posMediana)
                {
                    claseMedianaIdx = i;
                    break;
                }
            }

            double Li_Me = limitesInferiores[claseMedianaIdx];
            int Fi_anterior = (claseMedianaIdx == 0) ? 0 : frecAcumuladas_Fi[claseMedianaIdx - 1];
            int fi_Me = frecAbsolutas_fi[claseMedianaIdx];
            double mediana = Li_Me + amplitud * ((posMediana - Fi_anterior) / fi_Me);
            dgvResultados.Rows.Add("Mediana (Me)", mediana.ToString("F4"));


            int fi_Modal = frecAbsolutas_fi.Max();
            int claseModalIdx = frecAbsolutas_fi.IndexOf(fi_Modal);

            double Li_Mo = limitesInferiores[claseModalIdx];
            int fi_anterior = (claseModalIdx == 0) ? 0 : frecAbsolutas_fi[claseModalIdx - 1];
            int d1 = fi_Modal - fi_anterior;
            int fi_siguiente = (claseModalIdx == k - 1) ? 0 : frecAbsolutas_fi[claseModalIdx + 1];
            int d2 = fi_Modal - fi_siguiente;
            double moda = Li_Mo + amplitud * ((double)d1 / (d1 + d2));
            dgvResultados.Rows.Add("Moda (Mo)", moda.ToString("F4"));



            for (int i = 0; i < k; i++)
            {
                double xi = marcasClase_Xi[i];
                int fi = frecAbsolutas_fi[i];

                sumaAbsXiMenosMedia += Math.Abs(xi - media) * fi;

                sumaFiPorXiMenosMediaAlCuadrado += Math.Pow(xi - media, 2) * fi;
            }

            double desvMedia = sumaAbsXiMenosMedia / n;
            dgvResultados.Rows.Add("Desviación Media (DM)", desvMedia.ToString("F4"));

            double varianza = sumaFiPorXiMenosMediaAlCuadrado / n;
            double desvEstandar = Math.Sqrt(varianza);
            dgvResultados.Rows.Add("Varianza (σ²)", varianza.ToString("F4"));
            dgvResultados.Rows.Add("Desv. Estándar (σ)", desvEstandar.ToString("F4"));

            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnGraficarHistograma_Click(object sender, EventArgs e)
        {
            if (dgvTabla.Rows.Count <= 1) 
            {
                MessageBox.Show("Primero debe calcular la tabla de frecuencias.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            chart1.Series.Clear();
            chart1.Titles.Clear();
            chart1.Titles.Add("Histograma de Frecuencias"); 

            Series serieHistograma = chart1.Series.Add("Frecuencia Absoluta (fi)");
            serieHistograma.ChartType = SeriesChartType.Column; 
            serieHistograma.BorderWidth = 1;
            serieHistograma.BorderColor = Color.Black;

            for (int i = 0; i < dgvTabla.Rows.Count - 1; i++)
            {
                string intervalo = dgvTabla.Rows[i].Cells["Intervalo"].Value.ToString();

                int fi = Convert.ToInt32(dgvTabla.Rows[i].Cells["fi"].Value);

                serieHistograma.Points.AddXY(intervalo, fi);
            }
        }

        private void btnGraficarPastel_Click(object sender, EventArgs e)
        {
            if (dgvTabla.Rows.Count <= 1)
            {
                MessageBox.Show("Primero debe calcular la tabla de frecuencias.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            chart1.Series.Clear();
            chart1.Titles.Clear();
            chart1.Titles.Add("Distribución Porcentual (hi%)");

            Series seriePastel = chart1.Series.Add("Porcentajes");
            seriePastel.ChartType = SeriesChartType.Pie; 
            seriePastel.IsValueShownAsLabel = true; 

            for (int i = 0; i < dgvTabla.Rows.Count - 1; i++)
            {
                string intervalo = dgvTabla.Rows[i].Cells["Intervalo"].Value.ToString();

                string strPorcentaje = dgvTabla.Rows[i].Cells["hi%"].Value.ToString();

                double hi_porc = Convert.ToDouble(strPorcentaje.Replace("%", ""));

                DataPoint punto = new DataPoint(0, hi_porc);
                punto.LegendText = intervalo; 
                punto.Label = strPorcentaje;  

                seriePastel.Points.Add(punto);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
