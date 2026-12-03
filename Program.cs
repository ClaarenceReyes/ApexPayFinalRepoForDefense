namespace ApexPay
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            ApplicationButtonTheme.Install();
            PdfSharp.PdfSharpLicense.SetAgplLicense();
            Application.Run(new LoginForm());
        }
    }
}