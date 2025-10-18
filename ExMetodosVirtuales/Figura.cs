using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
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
        private readonly float area;

        public virtual float GetArea()
        {
            return area;
        }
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

        public override float GetArea()
        {
            return ancho * alto;
        }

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

        public override float GetArea()
        {
            return (float)(Math.PI * Math.Pow(radio, 2.0));
        }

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

    public class Triangulo : Figura
    {
        private readonly float s1;
        private readonly float s2;
        private readonly float s3;

        public Triangulo(float s1, float s2, float s3)
        {
            this.s1 = s1;
            this.s2 = s2;
            this.s3 = s3;
            (int r, int g, int b) = RandomRgb();
            this.Color = Color.FromArgb(r, g, b);
        }

        public override float GetArea()
        {
            float P = (this.s1 + this.s2 + this.s3) / 2f;
            return (float)Math.Sqrt(P * (P - s1) * (P - s2) * (P - s3));
        }

        public override void Dibujar(Pen pen, Graphics graphics, int x, int y)
        {
            pen.Color = Color;

            // cx = ( s2^2 + s1^2 + s3^2 ) / ( 2 * s1 ) Fórmula matemática
            float cx = (float)((Math.Pow(s2, 2) + Math.Pow(s1, 2) - Math.Pow(s3, 2)) / (2 * s1));
            float cy = (float)Math.Sqrt(Math.Pow(s2, 2) - Math.Pow(cx, 2));


            PointF A = new PointF(x - s1 / 2, y + cy / 2);
            PointF B = new PointF(x + s1 / 2, y + cy / 2);
            PointF C = new PointF(x + (cx - s1 / 2), y - cy / 2);

            PointF[] puntos = { A, B, C };
            graphics.DrawPolygon(pen, puntos);
        }
    }

    public class TrianguloIsosceles : Triangulo
    {
        public TrianguloIsosceles(float baseLado, float ladoIgual)
            : base(baseLado, ladoIgual, ladoIgual) { }
    }

    public class TrianguloEquilatero : Triangulo
    {
        public TrianguloEquilatero(float ladoIgual)
            : base(ladoIgual, ladoIgual, ladoIgual) { }
    }
}
