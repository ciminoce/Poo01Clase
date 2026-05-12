using System.Text;

namespace Poo01.Entidades
{
    public class Cuadrado
    {
        private double _lado;
        public double Lado {
            get { return _lado; } 
        }
        public Cuadrado()
        {
            
        }
        public Cuadrado(double lado)
        {
            if (lado < 0)
            {
                throw new ArgumentException("El lado debe ser positivo");
            }

            _lado = lado;
        }
        public double CalcularArea() => Math.Pow(Lado, 2);
        public double CalcularPerimetro() => Lado * 4;
        public double CalcularDiagonal() => Math.Sqrt(2) * Lado;
        public bool EsCuadradoPerfecto()
        {
            return Math.Sqrt(Lado) == Math.Floor(Math.Sqrt(Lado));
        }
        public override string ToString()
        {
            return $"Cuadrado [Lado={Lado}]";
        }
        public string MostrarReporte()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"{this}");
            sb.AppendLine($"Superficie: {CalcularArea()}");
            sb.AppendLine($"Perímetro.: {CalcularPerimetro()}");
            sb.AppendLine($"Diagonal..: {CalcularDiagonal():F2}");
            sb.AppendLine($"Es Cuadrado Perfecto {(EsCuadradoPerfecto() ? "SI":"No")}");
            sb.AppendLine($"HashCode:{GetHashCode()} ");
            return sb.ToString();
        }
        public override bool Equals(object? obj)
        {
            if (obj is null || obj is not Cuadrado) return false;
            return this.Lado == ((Cuadrado)obj).Lado;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Lado);
        }
    }
}
