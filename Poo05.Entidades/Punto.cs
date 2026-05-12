namespace Poo05.Entidades
{
    public class Punto  
    {
        private double x;
        private double y;
        public double X { get { return x; } }
        public double Y { get { return y; } }
        public Punto(double ejeX, double ejeY)
        {
            x= ejeX;
            y= ejeY;
        }
        public double ObtenerDistanciaOrigen()
        {
            return Math.Sqrt(Math.Pow(x,2)+Math.Pow(y,2));
        }
        public double ObtenerDistanciaOtroPunto(Punto otroPunto)
        {
            return Math.Sqrt(Math.Pow(x-otroPunto.x, 2) + Math.Pow(y-otroPunto.y, 2));
        }
        public Cuadrante ObtenerCuadrante()
        {
            if (x == 0 && y == 0) return Cuadrante.Origen;
            if (y == 0 && x != 0) return Cuadrante.EjeX;
            if (x == 0 && y != 0) return Cuadrante.EjeY;
            if (x > 0 && y > 0) return Cuadrante.Primero;
            if (x < 0 && y > 0) return Cuadrante.Segundo;
            if (x < 0 && y < 0) return Cuadrante.Tercero;
            return Cuadrante.Cuarto;
        }
        public override string ToString()
        {
            return $"({x},{y})";
        }
        public override bool Equals(object? obj)
        {
            if (obj is null || obj is not Punto) return false;
            Punto otroPunto = (Punto)obj;
            return this.x == otroPunto.x && this.y == otroPunto.y;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(x, y);
        }
        public string GetCoordPolares()
        {
            double radio = ObtenerDistanciaOrigen();
            double theta = Math.Atan(y / x) * (180 / Math.PI);
            return $"Radio: {radio:F2} Theta: {theta:F2}";
        }
        public Punto MoverPunto(int deltaX, int deltaY)
        {
            return new Punto(x+deltaX,y+deltaY);
        }
    }
}
