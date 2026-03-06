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

            btnRectangulo.Click += (s,e) =>
            {
                new FormRectangulo().ShowDialog();
            };

            Controls.Add(btnRectangulo);
        }
    }
}