namespace EvaluacionOzelot;

class Program 
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== EVALUACIÓN DIAGNÓSTICA ===");

        // Autenticación rápida
        Console.Write("Usuario: "); string u = Console.ReadLine() ?? "";
        Console.Write("Password: "); string p = Console.ReadLine() ?? "";

        if (u != "admin" || p != "admin123") {
            Console.WriteLine("Acceso denegado.");
            return;
        }

        var db = new DatabaseManager();
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n1. Palíndromo | 2. Fibonacci | 3. CRUD Productos | 0. Salir");
            Console.Write("Selección: ");
            string? op = Console.ReadLine();

            switch (op)
            {
                case "1":
                    Console.Write("Palabra: ");
                    string pal = Console.ReadLine() ?? "";
                    Console.WriteLine(Algoritmos.EsPalindromo(pal) ? "Válido" : "Inválido");
                    break;
                case "2":
                    Console.Write("Posición: ");
                    if(int.TryParse(Console.ReadLine(), out int n)) Algoritmos.Fibonacci(n);
                    break;
                case "3":
                    GestionarProductos(db);
                    break;
                case "0": salir = true; break;
            }
        }
    }

    static void GestionarProductos(DatabaseManager db)
    {
        Console.WriteLine("\n[1] Ver | [2] Agregar | [3] Regresar");
        string? sub = Console.ReadLine();
        if (sub == "1") db.Listar();
        else if (sub == "2")
        {
            Console.Write("Nombre: "); string nom = Console.ReadLine() ?? "";
            db.Guardar(nom, 0, 0); 
            db.Listar();
        }
    }
}