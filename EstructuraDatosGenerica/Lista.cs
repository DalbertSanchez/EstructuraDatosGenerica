namespace EstructuraDatosGenerica
{
    public class Lista <T>
    {
        private List<T> elementos;

        public Lista()
        {
            elementos = new List<T>();
        }

        public void Agregar(T item)
        {
            elementos.Add(item);
            Console.WriteLine($"Elemento '{item}' agregado");
        }

        public void Eliminar(T item)
        {
            if (elementos.Remove(item))
                Console.WriteLine($"El elemento '{item}' se ha eliminado");
            else
                Console.WriteLine($"El elemento '{item}' no se ha encontrado");
        }

        public bool Buscar(T item)
        {
            return elementos.Contains(item);
        }

        public void Mostrar()
        {
            Console.WriteLine("Contenido de la lista:");
            foreach (var item in elementos)
            {
                Console.WriteLine($"- {item}");
            }
        }
    }
}
