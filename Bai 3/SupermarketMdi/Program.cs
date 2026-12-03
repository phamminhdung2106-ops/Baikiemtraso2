namespace SupermarketMdi;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        string userName;
        using (var login = new frmLogin())
        {
            if (login.ShowDialog() != DialogResult.OK) return;
            userName = login.UserName;
        }
        Application.Run(new frmMain(userName));
    }
}
