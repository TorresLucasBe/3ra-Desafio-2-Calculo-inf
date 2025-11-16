using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using AngouriMath;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace _3ra_Desafio_2_Calculo_inf
{
    public partial class Form1 : Form
    {
        private readonly CalculadoraDeAreas calculadora = new CalculadoraDeAreas();
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblAyuda_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Cargar ejemplos en el combo
            cmbEjemplos.Items.AddRange(new object[]
            {
            "x^2 - Polinomio cuadrático",
            "sin(x) - Función seno",
            "e^x - Función exponencial",
            "ln(x) - Logaritmo natural",
            "1/x - Función racional",
            "sqrt(x) - Raíz cuadrada",
            "x^3 - 2*x - Polinomio cúbico",
            "cos(x) - Función coseno"
            });

            // Valores por defecto
            txtFuncion1.Text = "x^2";
            txtFuncion2.Text = "2*x";
            txtLimiteInferior.Text = "0";
            txtLimiteSuperior.Text = "2";
            rbAreaBajoCurva.Checked = true;

            // Que al iniciar solo se vea f(x)
            lblFuncion2.Visible = false;
            txtFuncion2.Visible = false;
        }
        private void CmbEjemplos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEjemplos.SelectedItem == null)
                return;

            string seleccion = cmbEjemplos.SelectedItem.ToString();
            string funcion = seleccion.Split('-')[0].Trim();
            txtFuncion1.Text = funcion;
        }
        private void RbTipoCalculo_CheckedChanged(object sender, EventArgs e)
        {
            bool entreCurvas = rbAreaEntreCurvas.Checked;
            lblFuncion2.Visible = entreCurvas;
            txtFuncion2.Visible = entreCurvas;
        }
        private bool TryObtenerLimites(out double a, out double b)
        {
            a = b = 0;

            string limiteInfTexto = txtLimiteInferior.Text.Replace(',', '.');
            string limiteSupTexto = txtLimiteSuperior.Text.Replace(',', '.');

            if (!double.TryParse(limiteInfTexto, NumberStyles.Any, CultureInfo.InvariantCulture, out a))
            {
                MessageBox.Show("El límite inferior debe ser un número válido.\n" +
                                "Puede usar punto (.) o coma (,) como separador decimal.",
                    "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!double.TryParse(limiteSupTexto, NumberStyles.Any, CultureInfo.InvariantCulture, out b))
            {
                MessageBox.Show("El límite superior debe ser un número válido.\n" +
                                "Puede usar punto (.) o coma (,) como separador decimal.",
                    "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (a >= b)
            {
                MessageBox.Show("El límite inferior debe ser menor que el límite superior.",
                    "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private bool TryValidarFuncionesTexto()
        {
            if (string.IsNullOrWhiteSpace(txtFuncion1.Text))
            {
                MessageBox.Show("Debe ingresar al menos la función f(x).",
                    "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (rbAreaEntreCurvas.Checked && string.IsNullOrWhiteSpace(txtFuncion2.Text))
            {
                MessageBox.Show("Debe ingresar la función g(x) para calcular el área entre dos curvas.",
                    "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private bool TryParseFunciones(out Entity f1, out Entity f2)
        {
            f1 = null;
            f2 = null;

            try
            {
                f1 = txtFuncion1.Text;
            }
            catch
            {
                MessageBox.Show("Error de sintaxis en f(x). Verifique la función ingresada.",
                    "Error de sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (rbAreaEntreCurvas.Checked)
            {
                try
                {
                    f2 = txtFuncion2.Text;
                }
                catch
                {
                    MessageBox.Show("Error de sintaxis en g(x). Verifique la función ingresada.",
                        "Error de sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            return true;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                rtbResultado.Clear();

                // 1) Validar y obtener límites
                if (!TryObtenerLimites(out double a, out double b))
                    return;

                // 2) Validar texto de funciones
                if (!TryValidarFuncionesTexto())
                    return;

                // 3) Parsear funciones
                if (!TryParseFunciones(out Entity f1, out Entity f2))
                    return;

                // 4) Crear el problema según el tipo de cálculo
                ProblemaIntegral problema;
                string tipoDescripcion;

                if (rbAreaBajoCurva.Checked)
                {
                    problema = new ProblemaIntegral(f1, a, b);
                    tipoDescripcion = "Área bajo una curva";
                }
                else
                {
                    problema = new ProblemaIntegral(f1, f2, a, b);
                    tipoDescripcion = "Área entre dos curvas";
                }

                // 5) Calcular con la CalculadoraDeAreas
                double area = calculadora.CalcularArea(problema);

                // 6) Mostrar resultado y graficar
                MostrarResultado(tipoDescripcion, f1.ToString(), f2?.ToString(), a, b, area);
                GraficarFunciones(f1, f2, a, b, problema.Tipo == TipoCalculo.AreaBajoCurva);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en el cálculo: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void MostrarResultado(string tipo, string f1, string f2,
    double a, double b, double area)
        {
            rtbResultado.SelectionFont = new Font("Consolas", 10, FontStyle.Bold);
            rtbResultado.SelectionColor = Color.DarkGreen;
            rtbResultado.AppendText("═══════════════════════════════════════════\n");
            rtbResultado.AppendText("  RESULTADO DEL CÁLCULO\n");
            rtbResultado.AppendText("═══════════════════════════════════════════\n\n");

            rtbResultado.SelectionFont = new Font("Consolas", 9);
            rtbResultado.SelectionColor = Color.Black;
            rtbResultado.AppendText($"Tipo: {tipo}\n\n");

            if (f2 == null)
            {
                rtbResultado.AppendText($"Función: f(x) = {f1}\n");
            }
            else
            {
                rtbResultado.AppendText($"Función 1: f(x) = {f1}\n");
                rtbResultado.AppendText($"Función 2: g(x) = {f2}\n");
            }

            rtbResultado.AppendText($"\nLímites de integración: [{a:F2}, {b:F2}]\n\n");

            rtbResultado.SelectionFont = new Font("Consolas", 11, FontStyle.Bold);
            rtbResultado.SelectionColor = Color.DarkGreen;
            rtbResultado.AppendText($"ÁREA = {area:F6} unidades cuadradas\n");

            if (area < 0 && f2 == null)
            {
                rtbResultado.SelectionFont = new Font("Consolas", 8);
                rtbResultado.SelectionColor = Color.DarkOrange;
                rtbResultado.AppendText("\nNota: El área calculada fue negativa porque la función\n");
                rtbResultado.AppendText("está por debajo del eje x en parte del intervalo.");
            }
        }
        private void GraficarFunciones(Entity f1, Entity f2, double a, double b, bool soloUnaCurva)
        {
            var model = new PlotModel { Title = "Visualización de la integral" };

            // Ejes
            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "x",
                MajorGridlineStyle = LineStyle.Solid,
                MinorGridlineStyle = LineStyle.Dot
            });

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "y",
                MajorGridlineStyle = LineStyle.Solid,
                MinorGridlineStyle = LineStyle.Dot
            });

            int numPuntos = 200;
            double paso = (b - a) / numPuntos;

            var puntos1 = new LineSeries
            {
                Title = "f(x)",
                StrokeThickness = 2
            };

            var area1 = new AreaSeries
            {
                Title = "Área",
                StrokeThickness = 0
            };

            for (int i = 0; i <= numPuntos; i++)
            {
                double x = a + i * paso;
                try
                {
                    double y = (double)f1.Substitute("x", x).EvalNumerical().RealPart;
                    puntos1.Points.Add(new DataPoint(x, y));

                    if (soloUnaCurva)
                    {
                        area1.Points.Add(new DataPoint(x, y));
                        area1.Points2.Add(new DataPoint(x, 0));
                    }
                }
                catch
                {
                    // ignorar puntos donde la función no esté definida
                }
            }

            model.Series.Add(puntos1);
            if (soloUnaCurva)
                model.Series.Add(area1);

            if (!soloUnaCurva && f2 != null)
            {
                var puntos2 = new LineSeries
                {
                    Title = "g(x)",
                    StrokeThickness = 2
                };

                for (int i = 0; i <= numPuntos; i++)
                {
                    double x = a + i * paso;
                    try
                    {
                        double y = (double)f2.Substitute("x", x).EvalNumerical().RealPart;
                        puntos2.Points.Add(new DataPoint(x, y));
                    }
                    catch { }
                }

                model.Series.Add(puntos2);
            }

            plotView.Model = model;
        }


    }
}
