using System;
using System.Windows.Forms;

namespace GeoApp
{
    public partial class Form1 : Form
    {
        Button btnRectangulo = new Button();

        public Form1()
        {
            InitializeComponent();

            btnRectangulo.Text = "Rectángulo";
            btnRectangulo.Top = 50;
            btnRectangulo.Left = 50;
            Button btnRect = new Button { Text="Rectángulo", Top=20, Left=20 };
Button btnCirc = new Button { Text="Círculo", Top=60, Left=20 };
Button btnTri = new Button { Text="Triángulo", Top=100, Left=20 };

btnRect.Click += (s,e) => { new FormRectangulo().ShowDialog(); };
btnCirc.Click += (s,e) => { new FormCirculo().ShowDialog(); };
btnTri.Click += (s,e) => { new FormTriangulo().ShowDialog(); };

Controls.Add(btnRect);
Controls.Add(btnCirc);
Controls.Add(btnTri);

            btnRectangulo.Click += (s,e) =>
            {
                new FormRectangulo().ShowDialog();
            };

            Controls.Add(btnRectangulo);
        }
    }
}