namespace Pilas
{
    internal class Pila
    {
        int _tope;
        string[] _arreglo;

        public Pila(int elementos)
        {
            _tope = 0;
            _arreglo = new string[elementos];
        }

        public void Agregar(string dato)
        {
            _arreglo[_tope] = dato;
            _tope = _tope + 1;
        }

        public void Eliminar()
        {
            _tope = _tope - 1;
            _arreglo[_tope] = string.Empty;
        } 

        public string ObtenerDatos()
        {
            string datos = string.Empty;

            for (int i=0; i<_tope; i++) 
            {
                datos = datos + _arreglo[i] + "\n";
            }
            return datos;
        }

    }
}
