using System;

namespace GeoApp.Models
{
    public static class Calculadora
    {
        public static double AreaRectangulo(double baseR, double altura)
        {
            return baseR * altura;
        }

        public static double AreaCirculo(double radio)
        {
            return Math.PI * Math.Pow(radio, 2);
        }

        public static double AreaTriangulo(double baseT, double altura)
        {
            return (baseT * altura) / 2;
        }
    }
}