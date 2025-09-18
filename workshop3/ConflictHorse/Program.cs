
using shared;
var response = String.Empty;

class ConflictHorse
{
    static void main()
    {
        do
        {
            var name = ConsoleExtensions.Getstring("Ingrese las ubicaciones de los caballos (por ejemplo: B7,C5,E2,H7);");
            var positions = name.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries); // array para dividor en cadenas los datos 

            foreach (var horse in positions)  // este foreas nos analisa los datos
            {
                var conflicts = new List<string>();

                // Verificar con qué caballos está en conflicto
                foreach (var otherHorse in positions.Where(h => h != horse))
                {
                    if (IsConflict(horse, otherHorse))
                    {
                        conflicts.Add(otherHorse.ToString());
                    }

                    Console.WriteLine($"el Caballo en {horse} => Conflicto con {string.Join(", ", conflicts.Any() ? conflicts : new List<string> { "ninguno" })}");

                }

            }


        }
        while (true);
    }

    public ConflictHorse(string horse1, string horse2)
    {

        var pos1 = new Position(horse1);
        var pos2 = new Position(horse2);

        var rowDiff = Math.Abs(pos1.Row - pos2.Row);
        var colDiff = Math.Abs(pos1.Column - pos2.Column);


        return (rowDiff == 2 && colDiff == 1) || (rowDiff == 1 && colDiff == 2);
    }
    public class Position
    {
        public int Row
        {
            get;
            set;
        }
        public int Column
        {
            get;
            set;
        }
        public Position(string pos)
        {
            Column = pos[0] - 'A'; // 'A' es 0, 'B' es 1,
            Row = 8 - int.Parse(pos[1].ToString()); // '1' es fila 7, '2' es fila 6, ...
        }

        // Convertir la posición de vuelta a notación algebraica (por ejemplo, "B7")
        public override string ToString()
        {
            return $"{(char)(Column + 'A')}{8 - Row}";
        }
        Console.WriteLine("Desea Continuar [S/N]?: ");
    response = Console.ReadLine()!.ToUpper();
    while (response != "S" && response != "N")
    {
        Console.WriteLine("Por favor ingrese 'S' para continuar o 'N' para salir.");
        response = Console.ReadLine()!.ToUpper();
    }

} while (response == "S") ;

Console.WriteLine("Game Over");
    

        