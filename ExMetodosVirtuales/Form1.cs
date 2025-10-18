using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Figuras
{
    public partial class Form1 : Form
    {
        List<Figura> figuras = new List<Figura>();

        public Form1()
        {
            InitializeComponent();
            figuras.Add(new Circulo(60));
            figuras.Add(new Rectangulo(30, 50));
            figuras.Add(new Cuadrado(45));

        }

        /// <summary>
        ///  Las tres figuras deberán mostrarse en tamaños proporcionalmente crecientes, vistas de izquierda a derecha
        /// </summary>
        /// <returns></returns>
        private List<Figura> SortBySize()
        {
            return figuras.OrderBy(f => f.Area).Reverse().ToList();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics gr = pictureBox1.CreateGraphics();
            Pen pen = new Pen(Color.Black);
            var figurasOrdenadas = SortBySize();
            for (int i = 0;  i < figuras.Count; i++)
            {
                figurasOrdenadas[i].Dibujar(pen, gr, i * 100, 50);
            }

        }
    }
}
