namespace EstateFlow.src.Shared
{
    public static class ConsoleMenuHelper
    {
        private const int DefaultWidth = 36;

        public static void PrintHeader(string title)
        {
            string border = new('=', DefaultWidth);
            int padding = Math.Max(0, (DefaultWidth - title.Length) / 2);

            Console.WriteLine();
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
    }
}