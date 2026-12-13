Console.WriteLine("Hello, World!");
Console.WriteLine("Rama feature/tareas activa");
Console.WriteLine("=== Gestor de Tareas ===");
Console.WriteLine("1. Agregar tarea");
Console.WriteLine("2. Listar tareas");
Console.WriteLine("3. Salir");
Console.Write("Elige una opcion: ");
var opcion = Console.ReadLine();
int.TryParse(opcion, out int eleccion); switch (eleccion) { case 1: Console.WriteLine("Has elegido Agregar tarea"); break; case 2: Console.WriteLine("Has elegido Listar tareas"); break; case 3: Console.WriteLine("Saliendo..."); break; default: Console.WriteLine("Opcion no valida"); break; }
while (eleccion != 3) { Console.Write("Elige una opcion: "); opcion = Console.ReadLine(); int.TryParse(opcion, out eleccion); switch (eleccion) { case 1: Console.WriteLine("Has elegido Agregar tarea"); break; case 2: Console.WriteLine("Has elegido Listar tareas"); break; case 3: Console.WriteLine("Saliendo..."); break; default: Console.WriteLine("Opcion no valida"); break; } }
var tareas = new List<string>();
tareas.Add("Nueva tarea desde menu"); Console.WriteLine("Tarea agregada");
foreach (var tarea in tareas) { Console.WriteLine("- " + tarea); }
if (tareas.Count == 0) { Console.WriteLine("No hay tareas registradas."); }
Console.WriteLine("Total de tareas: " + tareas.Count);
var prioridades = new Dictionary<string, int>(); var completadas = new HashSet<string>();
Console.Write("Numero de tarea a marcar como hecha: "); var idxStr = Console.ReadLine(); if (int.TryParse(idxStr, out int idx) && idx >= 1 && idx <= tareas.Count) { completadas.Add(tareas[idx - 1]); Console.WriteLine("Tarea marcada como hecha."); }
Console.Write("Numero de tarea a eliminar: "); var delStr = Console.ReadLine(); if (int.TryParse(delStr, out int delIdx) && delIdx >= 1 && delIdx <= tareas.Count) { var eliminada = tareas[delIdx - 1]; tareas.RemoveAt(delIdx - 1); completadas.Remove(eliminada); Console.WriteLine("Tarea eliminada."); }
Console.WriteLine("Saliendo del gestor de tareas...");
