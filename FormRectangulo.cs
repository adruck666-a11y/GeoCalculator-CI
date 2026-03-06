using System;
using System.Drawing;
using System.Windows.Forms;
using GeoApp.Models;

namespace GeoApp
{
    public class FormRectangulo : Form
    {
        TextBox txtBase = new TextBox { Location = new Point(100,20) };
        TextBox txtAltura = new TextBox { Location = new Point(100,50) };
        Button btnCalcular = new Button { Text="Calcular", Location=new Point(100,80) };

        public FormRectangulo()
        {
            this.Text = "Área del Rectángulo";

            this.Controls.Add(new Label { Text="Base:", Location=new Point(20,20) });
            this.Controls.Add(txtBase);

            this.Controls.Add(new Label { Text="Altura:", Location=new Point(20,50) });
            this.Controls.Add(txtAltura);

            this.Controls.Add(btnCalcular);

            btnCalcular.Click += (s,e) =>
            {
                double resultado = Calculadora.AreaRectangulo(
                    double.Parse(txtBase.Text),
                    double.Parse(txtAltura.Text));

                MessageBox.Show("Área: " + resultado);
            };
        }
    }
}