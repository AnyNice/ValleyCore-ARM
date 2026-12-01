[assembly: System.Reflection.AssemblyVersion("1.0.0.0")]

namespace TextCopy
{
    public static class ClipboardService
    {
        private static string _text = "";
        public static string GetText() => _text ?? "";
        public static void SetText(string text) => _text = text ?? "";
        public static System.Threading.Tasks.Task<string> GetTextAsync() =>
            System.Threading.Tasks.Task.FromResult(GetText());
        public static System.Threading.Tasks.Task SetTextAsync(string text)
        {
            SetText(text);
            return System.Threading.Tasks.Task.CompletedTask;
        }
    }
}
