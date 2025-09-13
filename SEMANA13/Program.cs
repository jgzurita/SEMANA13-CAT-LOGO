//// UEA 
/// JUAN GABRIEL ZURITA
/// SEMANA 13
/// Catalogo de Revistas 
///  algoritmos  utilizado = iterativos

class Program
{
    static void Main()
    {
        // CCREAMOS UN CATASLOGO MEDIANTE UNA LISTA 
        List<string> revistas = new List<string>() {
            "REVISTA DE ECONOMÍA INSTITUCIONAL",
            "UNIVERSITAS PSYCHOLOGICA",
            "REVISTA LATINOAMERICANA DE PSICOLOGÍA",
            "REVISTA COLOMBIANA DE PSICOLOGÍA",
            "CUADERNOS DE DESARROLLO RURAL",
            "DESARROLLO Y SOCIEDAD",
            "ENSAYOS SOBRE POLÍTICA ECONÓMICA",
            "REVISTA DE ESTUDIOS SOCIALES",
            "LECTURAS DE ECONOMÍA",
            "TABULA RASA",
            "AVANCES EN PSICOLOGÍA LATINOAMERICANA"
        };

        int opcion;
        do
        {
            Console.WriteLine("1. Buscar revista ");//// REALIZAMOS UN MENU PARA INTERACTUAR
            Console.WriteLine("2. Salir");
            Console.Write("Opción: ");
            opcion = int.Parse(Console.ReadLine());

            if (opcion == 1)
            {
                Console.Write("Ingrese el título que quiera buscar: ");
                string titulo = Console.ReadLine();

                bool encontrado = false;

                // USAMOS EL METODO ITERATIVO PARA BUSCAR EL TITULO
                for (int i = 0; i < revistas.Count; i++)
                {
                    if (titulo.Equals(revistas[i], StringComparison.OrdinalIgnoreCase))
                    {
                        encontrado = true;
                        break;
                    }
                }

                if (encontrado) Console.WriteLine("Encontrada");
                else Console.WriteLine("No encontrada");
            }

        } while (opcion != 2);
    }
}
