using EstructuraDatosGenerica;


var listaPalabras = new Lista<string>();
listaPalabras.Agregar("Hola");
listaPalabras.Agregar("Me llamo Dalbert Sanchez matricula 2023-0213");
listaPalabras.Mostrar();
Console.WriteLine($"Se encuentra 'Hola' en la lista? {listaPalabras.Buscar("Hola")}");
listaPalabras.Eliminar("Hola");
listaPalabras.Mostrar();

Console.WriteLine("\n-----------------------------\n");

var listaNumeros = new Lista<int>();
listaNumeros.Agregar(10);
listaNumeros.Agregar(20);
listaNumeros.Mostrar();
Console.WriteLine($"Se encuentra el 10 en la lista? {listaNumeros.Buscar(10)}");
listaNumeros.Eliminar(20);
listaNumeros.Mostrar();

Console.ReadKey();
