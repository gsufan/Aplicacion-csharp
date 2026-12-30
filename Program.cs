namespace AplicacionLoca
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hola, Bienvenido a nuestro programa!");
            Console.WriteLine("Inserte una opcion: ");

            string opcion = "";
            opcion = Console.ReadLine();

            Console.WriteLine("tu opcion es: " + opcion);
        }
    }
}
