using System;
using System.Collections.Generic;
using System.Linq;

namespace proyecto_3_estrucutra_de_datos
{

    /// <summary>
    /// Representa la ciudad mediante una matriz de adyacencia.
    /// Cero significa que no existe una calle directa entre dos lugares.
    /// Los pesos representan kilómetros y el grafo es no dirigido.
    /// </summary>
    public class Ciudad
    {
        public string[] Lugares { get; } =
        {
        "Casa Rodríguez", "Casa Pérez", "Casa Morales", "Casa Herrera",
        "Casa López 1", "Casa López 2", "Casa López 3", "Casa Jiménez",
        "Parque Norte", "Parque Sur", "Parque Central", "Parque Este",
        "Universidad UPI", "Universidad UNA", "Clínica 1", "Clínica 2",
        "Iglesia", "Centro Comercial Este", "Centro Comercial Sur",
        "Centro Comercial Oeste"
    };

        public Dictionary<string, int> NombreAIndice { get; }
        public Dictionary<int, string> IndiceANombre { get; }
        public int[,] Matriz { get; }

        public Ciudad()
        {
            NombreAIndice = Lugares.Select((nombre, indice) => (nombre, indice))
                .ToDictionary(x => x.nombre, x => x.indice);
            IndiceANombre = Lugares.Select((nombre, indice) => (nombre, indice))
                .ToDictionary(x => x.indice, x => x.nombre);

            Matriz = new int[Lugares.Length, Lugares.Length];

            // Conexiones: origen, destino, distancia en kilómetros.
            // Cada calle se registra en ambos sentidos: grafo no dirigido.
            (int A, int B, int Peso)[] calles =
            {
            (0,8,3), (0,1,2), (0,12,4), (0,10,5),
            (1,8,3), (1,2,4), (1,10,2), (1,14,5),
            (2,12,5), (2,10,1), (2,4,2),
            (3,12,2), (3,15,2), (3,17,4),
            (4,10,2), (4,16,5), (4,5,4),
            (5,9,1), (5,18,2), (5,16,3),
            (6,18,3), (6,19,2), (6,11,4),
            (7,11,3), (7,13,2), (7,19,3),
            (8,11,4), (12,14,3), (14,10,1), (14,15,2),
            (10,16,4), (15,16,2), (16,17,1),
            (9,18,2), (13,19,2)
        };

            foreach (var calle in calles)
            {
                Matriz[calle.A, calle.B] = calle.Peso;
                Matriz[calle.B, calle.A] = calle.Peso;
            }
        }

        public string Dijkstra(string origen, string destino)
        {
            int inicio = ObtenerIndice(origen);
            int fin = ObtenerIndice(destino);
            int n = Lugares.Length;
            int[] dist = Enumerable.Repeat(int.MaxValue, n).ToArray();
            int[] previo = Enumerable.Repeat(-1, n).ToArray();
            bool[] visitado = new bool[n];
            dist[inicio] = 0;

            for (int paso = 0; paso < n; paso++)
            {
                int u = -1;
                for (int i = 0; i < n; i++)
                    if (!visitado[i] && (u == -1 || dist[i] < dist[u]))
                        u = i;

                if (u == -1 || dist[u] == int.MaxValue) break;
                visitado[u] = true;
                if (u == fin) break;

                for (int v = 0; v < n; v++)
                {
                    if (Matriz[u, v] > 0 && !visitado[v] &&
                        dist[u] + Matriz[u, v] < dist[v])
                    {
                        dist[v] = dist[u] + Matriz[u, v];
                        previo[v] = u;
                    }
                }
            }

            if (dist[fin] == int.MaxValue)
                return $"No existe camino entre {origen} y {destino}.";

            var ruta = new List<int>();
            for (int actual = fin; actual != -1; actual = previo[actual])
                ruta.Add(actual);
            ruta.Reverse();

            return $"Dijkstra – ruta más corta\n\n{string.Join(" → ", ruta.Select(i => IndiceANombre[i]))}\n\nDistancia total: {dist[fin]} km";
        }

        public (int[,] Distancias, int[,] Siguiente) Floyd()
        {
            int n = Lugares.Length;
            int[,] dist = new int[n, n];
            int[,] siguiente = new int[n, n];

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    dist[i, j] = i == j ? 0 :
                        (Matriz[i, j] > 0 ? Matriz[i, j] : int.MaxValue);
                    siguiente[i, j] = Matriz[i, j] > 0 ? j : -1;
                }

            for (int k = 0; k < n; k++)
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                    {
                        if (dist[i, k] == int.MaxValue || dist[k, j] == int.MaxValue)
                            continue;

                        long alternativa = (long)dist[i, k] + dist[k, j];
                        if (alternativa < dist[i, j])
                        {
                            dist[i, j] = (int)alternativa;
                            siguiente[i, j] = siguiente[i, k];
                        }
                    }
            return (dist, siguiente);
        }

        public string MostrarTodasLasRutasFloyd()
        {
            var (dist, siguiente) = Floyd();
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Floyd – rutas más cortas entre todos los pares");
            sb.AppendLine("Se muestran los pares una sola vez (A ↔ B):\n");

            for (int i = 0; i < Lugares.Length; i++)
                for (int j = i + 1; j < Lugares.Length; j++)
                {
                    if (dist[i, j] == int.MaxValue)
                    {
                        sb.AppendLine($" {Lugares[i]}   ↔    {Lugares[j]}  : sin camino");
                        continue;
                    }

                    var ruta = new List<int> { i };
                    int actual = i;
                    int limite = 0;
                    while (actual != j && limite++ < Lugares.Length)
                    {
                        actual = siguiente[actual, j];
                        if (actual == -1) break;
                        ruta.Add(actual);
                    }
                    sb.AppendLine($"{Lugares[i]} ↔ {Lugares[j]} ({dist[i, j]} km): " +
                        string.Join(" → ", ruta.Select(x => Lugares[x])));
                }
            return sb.ToString();
        }

        public bool[,] Warshall()
        {
            int n = Lugares.Length;
            bool[,] alcance = new bool[n, n];

            for (int i = 0; i < n; i++)
            {
                alcance[i, i] = true;
                for (int j = 0; j < n; j++)
                    alcance[i, j] |= Matriz[i, j] > 0;
            }

            for (int k = 0; k < n; k++)
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                        alcance[i, j] = alcance[i, j] ||
                                        (alcance[i, k] && alcance[k, j]);

            return alcance;
        }

        public string ConsultarWarshall(string origen, string destino)
        {
            int i = ObtenerIndice(origen);
            int j = ObtenerIndice(destino);
            bool[,] alcance = Warshall();
            return alcance[i, j]
                ? $"Sí existe al menos un camino entre {origen} y {destino}."
                : $"No existe ningún camino entre {origen} y {destino}.";
        }

        public string MatrizComoTexto()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("Lugar".PadRight(25));
            for (int j = 0; j < Lugares.Length; j++)
                sb.Append(j.ToString().PadLeft(3));
            sb.AppendLine();

            for (int i = 0; i < Lugares.Length; i++)
            {
                sb.Append(Lugares[i].PadRight(25));
                for (int j = 0; j < Lugares.Length; j++)
                    sb.Append(Matriz[i, j].ToString().PadLeft(3));
                sb.AppendLine();
            }
            return sb.ToString();
        }

        private int ObtenerIndice(string nombre)
        {
            if (!NombreAIndice.TryGetValue(nombre, out int indice))
                throw new ArgumentException("El lugar seleccionado no existe.");
            return indice;
        }
    }
}

