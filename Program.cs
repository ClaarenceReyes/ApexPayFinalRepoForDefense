namespace ApexPay
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            PdfSharp.PdfSharpLicense.SetAgplLicense();
            Application.Run(new LoginForm());
        }
    }
}