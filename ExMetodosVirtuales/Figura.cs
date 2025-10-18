using System;
using System.Collections.Generic;
using System.Drawing;
using System.Security.Cryptography;

namespace Figuras
{
    public class Figura
    {
        public (int, int, int) RandomRgb()
        {
            return (rng.Next(0, 255), rng.Next(0, 255), rng.Next(0, 255));
        } 
        protected Random rng = new Random();
        protected Color Color { get; set; }
        public virtual void Dibujar(Pen pen, Graphics graphics, int x, int y)
        { 
            
        }

        public virtual float Area { get; }
    }


    public class Rectangulo : Figura
    {
        protected int alto;
        protected int ancho;
        
        // Constructor
        public Rectangulo(int ancho, int alto) 
        {
            (int r, int g, int b) = RandomRgb();
            this.Color = Color.FromArgb(r, g, b);
            this.ancho = ancho;
            this.alto = alto;
        }

        public override float Area => ancho * alto;

        public override void Dibujar(Pen pen, Graphics graphics, int x, int y)
        {
            pen.Color = Color;
            Point[] points = new Point[4]
            { 
                new Point(x,y), 
                new Point(x+ancho,y), 
                new Point(x+ancho,y+alto), 
                new Point(x,y+alto) 
            };
            // DrawPolygon dibuja un poligono dado un conjunto de puntos y un lapiz
            graphics.DrawPolygon(pen, points);
        }
    }

    public class Cuadrado : Rectangulo
    {
        // Constructor. Un cuadrado es un rectangulo con ancho = alto
        public Cuadrado(int lado) : base(lado,lado)
        {
            (int r, int g, int b) = RandomRgb();
            this.Color = Color.FromArgb(r, g, b);
        }
    }


    public class Circulo : Figura
    {
        private float radio;

        public override float Area => (float)(Math.PI * Math.Pow(radio, 2.0));

        // Constructor
        public Circulo(int radio)
        {
            this.radio = radio;
            (int r, int g, int b) = RandomRgb();
            this.Color = Color.FromArgb(r, g, b);
        }

        public override void Dibujar(Pen pen, Graphics graphics, int x, int y)
        {
            pen.Color = Color;
            graphics.DrawEllipse(pen,x,y, radio, radio);
        }
    }
}
