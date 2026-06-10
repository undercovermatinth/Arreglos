namespace Colas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cola objeto = new Cola(10);

            objeto.Agregar("A");
            objeto.Agregar("B");

            MostrarDatos(objeto);

            Console.WriteLine();
            Console.WriteLine("Agregando C");
            Console.WriteLine();

            objeto.Agregar("C");
            MostrarDatos(objeto);

            Console.WriteLine("Eliminando A");
            objeto.Eliminar();
            MostrarDatos(objeto);

            Console.WriteLine("Eliminando B");
            objeto.Eliminar();
            MostrarDatos(objeto);
        }

        static void MostrarDatos(Cola cola)
        {
            string datos = cola.ObtenerDatos();
            Console.WriteLine(datos);
        }
    }
}