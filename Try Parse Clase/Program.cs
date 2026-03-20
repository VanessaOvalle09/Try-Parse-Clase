int edad;
bool correcto;
do
{
    Console.Clear();
    Console.WriteLine("Ingrese una edad: ");
    correcto = int.TryParse(Console.ReadLine(), out edad);
    if (correcto)
    {
        if (edad < 0 || edad > 110)
        {
            correcto = false;
            Console.WriteLine("Edad fuera del rango estimado, intente de nuevo.");
        }
    }
    Console.ReadKey();

} while (!correcto);
Console.Clear();
Console.WriteLine("Edad valida");
Console.ReadKey();


