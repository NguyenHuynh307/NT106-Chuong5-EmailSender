namespace NT106_EmailSender;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.ToString(), "Lỗi khởi chạy NT106 Mail", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
