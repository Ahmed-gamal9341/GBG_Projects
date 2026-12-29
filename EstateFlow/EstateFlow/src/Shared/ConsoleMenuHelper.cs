namespace EstateFlow.src.Shared
{
    public static class ConsoleMenuHelper
    {
        private const int DefaultWidth = 40;

        public static void ClearScreen()
        {
            try
            {
                if (!Console.IsOutputRedirected)
                    Console.Clear();
            }
            catch (IOException)
            {
                Console.WriteLine();
            }
        }

        public static void Pause(string message = "Press Enter to continue...")
        {
            Console.WriteLine();
            Console.Write(message);
            Console.ReadLine();
        }

        public static void PrintHeader(string title)
        {
            string border = new('=', DefaultWidth);
            int padding = Math.Max(0, (DefaultWidth - title.Length) / 2);

            Console.WriteLine(border);
            Console.WriteLine($"{new string(' ', padding)}{title}");
            Console.WriteLine(border);
        }

        public static void PrintDivider(int width = DefaultWidth)
        {
            Console.WriteLine(new string('-', width));
        }

        public static void PrintNumberedOptions(IReadOnlyList<string> options)
        {
            for (int i = 0; i < options.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {options[i]}");
            }
        }

        public static void PrintTable(string[] headers, IEnumerable<string[]> rows, int[]? maxWidths = null)
        {
            List<string[]> rowList = rows.ToList();
            int colCount = headers.Length;
            int[] widths = new int[colCount];

            for (int c = 0; c < colCount; c++)
            {
                widths[c] = headers[c].Length;
            }

            foreach (string[] row in rowList)
            {
                for (int c = 0; c < colCount && c < row.Length; c++)
                {
                    int cellLength = (row[c] ?? string.Empty).Length;
                    if (cellLength > widths[c])
                        widths[c] = cellLength;
                }
            }

            if (maxWidths != null)
            {
                for (int c = 0; c < colCount && c < maxWidths.Length; c++)
                {
                    if (maxWidths[c] > 0 && widths[c] > maxWidths[c])
                        widths[c] = maxWidths[c];
                }
            }

            string separator = "+" + string.Join("+", widths.Select(w => new string('-', w + 2))) + "+";

            Console.WriteLine(separator);
            Console.WriteLine(FormatRow(headers, widths));
            Console.WriteLine(separator);

            foreach (string[] row in rowList)
            {
                Console.WriteLine(FormatRow(row, widths));
            }

            Console.WriteLine(separator);
        }

        private static string FormatRow(string[] cells, int[] widths)
        {
            string[] formatted = new string[widths.Length];
            for (int c = 0; c < widths.Length; c++)
            {
                string value = c < cells.Length ? (cells[c] ?? string.Empty) : string.Empty;
                if (value.Length > widths[c])
                {
                    value = widths[c] > 3
                        ? value[..(widths[c] - 3)] + "..."
                        : value[..widths[c]];
                }

                formatted[c] = value.PadRight(widths[c]);
            }

            return "| " + string.Join(" | ", formatted) + " |";
        }
    }
}