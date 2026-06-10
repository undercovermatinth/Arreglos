namespace Pilas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pila objeto = new Pila(10);

            objeto.Agregar("A");
            objeto.Agregar("B");

            MostrarDatos(objeto);

            Console.WriteLine();
            Console.WriteLine("Agregando C");
            Console.WriteLine();

            objeto.Agregar("C");
            MostrarDatos(objeto);


            Console.WriteLine("Eliminando C");
            objeto.Eliminar();
            MostrarDatos(objeto);

            Console.WriteLine("Eliminando B");
            objeto.Eliminar();
            MostrarDatos(objeto);

        }

        static void MostrarDatos(Pila pila)
        {
            string datos = pila.ObtenerDatos();
            Console.WriteLine(datos);
        }

    }
}
