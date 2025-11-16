namespace _3ra_Desafio_2_Calculo_inf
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
            this.gbTipoCalculo = new System.Windows.Forms.GroupBox();
            this.rbAreaBajoCurva = new System.Windows.Forms.RadioButton();
            this.rbAreaEntreCurvas = new System.Windows.Forms.RadioButton();
            this.lblEjemplos = new System.Windows.Forms.Label();
            this.cmbEjemplos = new System.Windows.Forms.ComboBox();
            this.gbFunciones = new System.Windows.Forms.GroupBox();
            this.lblFuncion1 = new System.Windows.Forms.Label();
            this.txtFuncion1 = new System.Windows.Forms.TextBox();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.lblFuncion2 = new System.Windows.Forms.Label();
            this.txtFuncion2 = new System.Windows.Forms.TextBox();
            this.gbLimites = new System.Windows.Forms.GroupBox();
            this.txtLimiteInferior = new System.Windows.Forms.TextBox();
            this.lblLimiteInf = new System.Windows.Forms.Label();
            this.lblLimiteSup = new System.Windows.Forms.Label();
            this.txtLimiteSuperior = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.rtbResultado = new System.Windows.Forms.RichTextBox();
            this.lblGrafica = new System.Windows.Forms.Label();
            this.plotView = new OxyPlot.WindowsForms.PlotView();
            this.gbTipoCalculo.SuspendLayout();
            this.gbFunciones.SuspendLayout();
            this.gbLimites.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(964, 128);
            this.label1.TabIndex = 0;
            this.label1.Text = "Calculadora de Áreas con Integrales";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label2.Location = new System.Drawing.Point(26, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(562, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Calcula el área bajo una curva o entre dos curvas usando integración simbólica";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // gbTipoCalculo
            // 
            this.gbTipoCalculo.Controls.Add(this.rbAreaEntreCurvas);
            this.gbTipoCalculo.Controls.Add(this.rbAreaBajoCurva);
            this.gbTipoCalculo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbTipoCalculo.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.gbTipoCalculo.Location = new System.Drawing.Point(30, 126);
            this.gbTipoCalculo.Name = "gbTipoCalculo";
            this.gbTipoCalculo.Size = new System.Drawing.Size(1399, 118);
            this.gbTipoCalculo.TabIndex = 2;
            this.gbTipoCalculo.TabStop = false;
            this.gbTipoCalculo.Text = "Tipo de Cálculo";
            // 
            // rbAreaBajoCurva
            // 
            this.rbAreaBajoCurva.AutoSize = true;
            this.rbAreaBajoCurva.Checked = true;
            this.rbAreaBajoCurva.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbAreaBajoCurva.Location = new System.Drawing.Point(206, 50);
            this.rbAreaBajoCurva.Name = "rbAreaBajoCurva";
            this.rbAreaBajoCurva.Size = new System.Drawing.Size(212, 29);
            this.rbAreaBajoCurva.TabIndex = 0;
            this.rbAreaBajoCurva.TabStop = true;
            this.rbAreaBajoCurva.Text = "Área bajo una curva";
            this.rbAreaBajoCurva.UseVisualStyleBackColor = true;
            this.rbAreaBajoCurva.CheckedChanged += new System.EventHandler(this.RbTipoCalculo_CheckedChanged);
            // 
            // rbAreaEntreCurvas
            // 
            this.rbAreaEntreCurvas.AutoSize = true;
            this.rbAreaEntreCurvas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbAreaEntreCurvas.Location = new System.Drawing.Point(742, 50);
            this.rbAreaEntreCurvas.Name = "rbAreaEntreCurvas";
            this.rbAreaEntreCurvas.Size = new System.Drawing.Size(218, 29);
            this.rbAreaEntreCurvas.TabIndex = 1;
            this.rbAreaEntreCurvas.Text = "Área entre dos curva";
            this.rbAreaEntreCurvas.UseVisualStyleBackColor = true;
            this.rbAreaEntreCurvas.CheckedChanged += new System.EventHandler(this.RbTipoCalculo_CheckedChanged);
            // 
            // lblEjemplos
            // 
            this.lblEjemplos.AutoSize = true;
            this.lblEjemplos.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEjemplos.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblEjemplos.Location = new System.Drawing.Point(26, 274);
            this.lblEjemplos.Name = "lblEjemplos";
            this.lblEjemplos.Size = new System.Drawing.Size(195, 20);
            this.lblEjemplos.TabIndex = 4;
            this.lblEjemplos.Text = "Ejemplos de funciones:";
            // 
            // cmbEjemplos
            // 
            this.cmbEjemplos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEjemplos.FormattingEnabled = true;
            this.cmbEjemplos.Location = new System.Drawing.Point(236, 266);
            this.cmbEjemplos.Name = "cmbEjemplos";
            this.cmbEjemplos.Size = new System.Drawing.Size(336, 28);
            this.cmbEjemplos.TabIndex = 5;
            this.cmbEjemplos.SelectedIndexChanged += new System.EventHandler(this.CmbEjemplos_SelectedIndexChanged);
            // 
            // gbFunciones
            // 
            this.gbFunciones.Controls.Add(this.txtFuncion2);
            this.gbFunciones.Controls.Add(this.lblFuncion2);
            this.gbFunciones.Controls.Add(this.lblAyuda);
            this.gbFunciones.Controls.Add(this.txtFuncion1);
            this.gbFunciones.Controls.Add(this.lblFuncion1);
            this.gbFunciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbFunciones.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.gbFunciones.Location = new System.Drawing.Point(30, 327);
            this.gbFunciones.Name = "gbFunciones";
            this.gbFunciones.Size = new System.Drawing.Size(1399, 184);
            this.gbFunciones.TabIndex = 6;
            this.gbFunciones.TabStop = false;
            this.gbFunciones.Text = "Definición de Funciones";
            // 
            // lblFuncion1
            // 
            this.lblFuncion1.AutoSize = true;
            this.lblFuncion1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFuncion1.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblFuncion1.Location = new System.Drawing.Point(38, 59);
            this.lblFuncion1.Name = "lblFuncion1";
            this.lblFuncion1.Size = new System.Drawing.Size(109, 20);
            this.lblFuncion1.TabIndex = 7;
            this.lblFuncion1.Text = "Función f(x):";
            // 
            // txtFuncion1
            // 
            this.txtFuncion1.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.txtFuncion1.Location = new System.Drawing.Point(171, 52);
            this.txtFuncion1.Name = "txtFuncion1";
            this.txtFuncion1.Size = new System.Drawing.Size(462, 30);
            this.txtFuncion1.TabIndex = 8;
            this.txtFuncion1.Text = "x^2";
            // 
            // lblAyuda
            // 
            this.lblAyuda.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAyuda.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblAyuda.Location = new System.Drawing.Point(713, 52);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(635, 51);
            this.lblAyuda.TabIndex = 9;
            this.lblAyuda.Text = "Sintaxis: Use ^ para potencias (x^2), * para multiplicar (2*x) Funciones: sin(x)," +
    " cos(x), tan(x), ln(x), sqrt(x), e^x, abs(x) Decimales: Puede usar punto (3.14) " +
    "o coma (3,14)";
            this.lblAyuda.Click += new System.EventHandler(this.lblAyuda_Click);
            // 
            // lblFuncion2
            // 
            this.lblFuncion2.AutoSize = true;
            this.lblFuncion2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFuncion2.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblFuncion2.Location = new System.Drawing.Point(38, 142);
            this.lblFuncion2.Name = "lblFuncion2";
            this.lblFuncion2.Size = new System.Drawing.Size(113, 20);
            this.lblFuncion2.TabIndex = 10;
            this.lblFuncion2.Text = "Función g(x):";
            this.lblFuncion2.Visible = false;
            // 
            // txtFuncion2
            // 
            this.txtFuncion2.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.txtFuncion2.Location = new System.Drawing.Point(171, 135);
            this.txtFuncion2.Name = "txtFuncion2";
            this.txtFuncion2.Size = new System.Drawing.Size(462, 30);
            this.txtFuncion2.TabIndex = 11;
            this.txtFuncion2.Text = "2*x";
            this.txtFuncion2.Visible = false;
            // 
            // gbLimites
            // 
            this.gbLimites.Controls.Add(this.txtLimiteSuperior);
            this.gbLimites.Controls.Add(this.lblLimiteSup);
            this.gbLimites.Controls.Add(this.txtLimiteInferior);
            this.gbLimites.Controls.Add(this.lblLimiteInf);
            this.gbLimites.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbLimites.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.gbLimites.Location = new System.Drawing.Point(30, 527);
            this.gbLimites.Name = "gbLimites";
            this.gbLimites.Size = new System.Drawing.Size(1399, 110);
            this.gbLimites.TabIndex = 12;
            this.gbLimites.TabStop = false;
            this.gbLimites.Text = "Límites de Integración";
            // 
            // txtLimiteInferior
            // 
            this.txtLimiteInferior.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.txtLimiteInferior.Location = new System.Drawing.Point(196, 52);
            this.txtLimiteInferior.Name = "txtLimiteInferior";
            this.txtLimiteInferior.Size = new System.Drawing.Size(169, 30);
            this.txtLimiteInferior.TabIndex = 8;
            this.txtLimiteInferior.Text = "0";
            // 
            // lblLimiteInf
            // 
            this.lblLimiteInf.AutoSize = true;
            this.lblLimiteInf.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLimiteInf.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblLimiteInf.Location = new System.Drawing.Point(38, 59);
            this.lblLimiteInf.Name = "lblLimiteInf";
            this.lblLimiteInf.Size = new System.Drawing.Size(152, 20);
            this.lblLimiteInf.TabIndex = 7;
            this.lblLimiteInf.Text = "Límite Inferior (a):";
            // 
            // lblLimiteSup
            // 
            this.lblLimiteSup.AutoSize = true;
            this.lblLimiteSup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLimiteSup.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblLimiteSup.Location = new System.Drawing.Point(510, 56);
            this.lblLimiteSup.Name = "lblLimiteSup";
            this.lblLimiteSup.Size = new System.Drawing.Size(162, 20);
            this.lblLimiteSup.TabIndex = 12;
            this.lblLimiteSup.Text = "Límite Superior (b):";
            // 
            // txtLimiteSuperior
            // 
            this.txtLimiteSuperior.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.txtLimiteSuperior.Location = new System.Drawing.Point(678, 49);
            this.txtLimiteSuperior.Name = "txtLimiteSuperior";
            this.txtLimiteSuperior.Size = new System.Drawing.Size(169, 30);
            this.txtLimiteSuperior.TabIndex = 12;
            this.txtLimiteSuperior.Text = "2";
            // 
            // btnCalcular
            // 
            this.btnCalcular.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnCalcular.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcular.Location = new System.Drawing.Point(30, 654);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(1398, 66);
            this.btnCalcular.TabIndex = 13;
            this.btnCalcular.Text = "CALCULAR ÁREA";
            this.btnCalcular.UseVisualStyleBackColor = false;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultado.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblResultado.Location = new System.Drawing.Point(40, 739);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(115, 25);
            this.lblResultado.TabIndex = 13;
            this.lblResultado.Text = "Resultado:";
            // 
            // rtbResultado
            // 
            this.rtbResultado.Location = new System.Drawing.Point(30, 767);
            this.rtbResultado.Name = "rtbResultado";
            this.rtbResultado.ReadOnly = true;
            this.rtbResultado.Size = new System.Drawing.Size(1399, 230);
            this.rtbResultado.TabIndex = 14;
            this.rtbResultado.Text = "";
            // 
            // lblGrafica
            // 
            this.lblGrafica.AutoSize = true;
            this.lblGrafica.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrafica.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblGrafica.Location = new System.Drawing.Point(25, 1011);
            this.lblGrafica.Name = "lblGrafica";
            this.lblGrafica.Size = new System.Drawing.Size(147, 25);
            this.lblGrafica.TabIndex = 15;
            this.lblGrafica.Text = "Visualización:";
            // 
            // plotView
            // 
            this.plotView.Location = new System.Drawing.Point(38, 1052);
            this.plotView.Name = "plotView";
            this.plotView.PanCursor = System.Windows.Forms.Cursors.Hand;
            this.plotView.Size = new System.Drawing.Size(940, 400);
            this.plotView.TabIndex = 16;
            this.plotView.Text = "plotView1";
            this.plotView.ZoomHorizontalCursor = System.Windows.Forms.Cursors.SizeWE;
            this.plotView.ZoomRectangleCursor = System.Windows.Forms.Cursors.SizeNWSE;
            this.plotView.ZoomVerticalCursor = System.Windows.Forms.Cursors.SizeNS;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1469, 1497);
            this.Controls.Add(this.plotView);
            this.Controls.Add(this.lblGrafica);
            this.Controls.Add(this.rtbResultado);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.gbLimites);
            this.Controls.Add(this.gbFunciones);
            this.Controls.Add(this.cmbEjemplos);
            this.Controls.Add(this.lblEjemplos);
            this.Controls.Add(this.gbTipoCalculo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Name = "Form1";
            this.Text = "Calculadora de Áreas con Integrales";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbTipoCalculo.ResumeLayout(false);
            this.gbTipoCalculo.PerformLayout();
            this.gbFunciones.ResumeLayout(false);
            this.gbFunciones.PerformLayout();
            this.gbLimites.ResumeLayout(false);
            this.gbLimites.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox gbTipoCalculo;
        private System.Windows.Forms.RadioButton rbAreaEntreCurvas;
        private System.Windows.Forms.RadioButton rbAreaBajoCurva;
        private System.Windows.Forms.Label lblEjemplos;
        private System.Windows.Forms.ComboBox cmbEjemplos;
        private System.Windows.Forms.GroupBox gbFunciones;
        private System.Windows.Forms.Label lblFuncion1;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.TextBox txtFuncion1;
        private System.Windows.Forms.TextBox txtFuncion2;
        private System.Windows.Forms.Label lblFuncion2;
        private System.Windows.Forms.GroupBox gbLimites;
        private System.Windows.Forms.TextBox txtLimiteSuperior;
        private System.Windows.Forms.Label lblLimiteSup;
        private System.Windows.Forms.TextBox txtLimiteInferior;
        private System.Windows.Forms.Label lblLimiteInf;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.RichTextBox rtbResultado;
        private System.Windows.Forms.Label lblGrafica;
        private OxyPlot.WindowsForms.PlotView plotView;
    }
}

