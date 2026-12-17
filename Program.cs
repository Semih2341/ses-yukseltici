namespace SesYukseltici;

public static class Program
{
    [STAThread]
    public static void Main()
    {
        var app = new System.Windows.Application();
        app.Run(new MainWindow());
    }
}
