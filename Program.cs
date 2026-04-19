namespace TsxtLinuxProject
{
    internal class Program
    {
        private const string MessageTemlate = "Сформирована строка:\n{0}";

        private const string NotHaveParameters = "Не переданы параметры";

        private const string AnyErrorMessage = "Что-то пошло не так";

        static void Main(string[] args)
        {
            if (args is null || args.Length == 0)
            {
				Console.WriteLine(NotHaveParameters);
                return;
            }

            if (args.Length == 1)
            {
				Console.WriteLine(string.Format(MessageTemlate, args[0]));
                return;
            }

            if (args.Length > 1)
            {
                var message = string.Format(args[0], args.Skip(1).ToArray());
				Console.WriteLine(string.Format(MessageTemlate, message));
                return;
            }

			Console.WriteLine(AnyErrorMessage);
        }
    }
}
