using Poo01.Entidades;

namespace Poo01.Consola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Trabajo con Cuadrados");
                Cuadrado c = new Cuadrado(4);
                Console.WriteLine(c);
                
                Console.WriteLine(c.MostrarReporte());
                Cuadrado c2=new Cuadrado(4);
                
                Console.WriteLine(c2.MostrarReporte());

                Console.WriteLine(c.Equals(c2));
                //Cuadrado mismoCuadrado = c;
                //Console.WriteLine(c.Equals(mismoCuadrado));
                Console.WriteLine(c==c2);
            }
            catch (ArgumentException ex)
            {

                Console.WriteLine(ex.Message); 
            } 
        }
    }
}
