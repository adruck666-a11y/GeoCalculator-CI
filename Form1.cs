using System;
using System.Drawing;
using System.Windows.Forms;

namespace GeoApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Calculadora Geométrica GeoCI";
            this.Size = new Size(300, 250);

            // Botón Rectángulo
            Button btnRect = new Button { Text = "Rectángulo", Top = 20, Left = 20, Width = 120 };
            btnRect.Click += (s, e) => { new FormRectangulo().ShowDialog(); };

            // Botón Círculo
            Button btnCirc = new Button { Text = "Círculo", Top = 60, Left = 20, Width = 120 };
            btnCirc.Click += (s, e) => { new FormCirculo().ShowDialog(); };

            // Botón Triángulo
            Button btnTri = new Button { Text = "Triángulo", Top = 100, Left = 20, Width = 120 };
            btnTri.Click += (s, e) => { new FormTriangulo().ShowDialog(); };

            // Agregar botones al formulario
            Controls.Add(btnRect);
            Controls.Add(btnCirc);
            Controls.Add(btnTri);
        }
    }
}