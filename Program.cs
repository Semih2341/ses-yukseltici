namespace SesYukseltici;

public static class Program
{
    private const string MutexName = "SesYukseltici_TekKopya";
    private const string ShowEventName = "SesYukseltici_Goster";

    [STAThread]
    public static void Main()
    {
        // Program tepsideyken tekrar açılırsa ikinci kopya açma, var olan pencereyi öne getir.
        using var mutex = new Mutex(true, MutexName, out bool isFirst);
        if (!isFirst)
        {
            try
            {
                using var existing = EventWaitHandle.OpenExisting(ShowEventName);
                existing.Set();
            }
            catch { /* ilk kopya henüz hazır değil */ }
            return;
        }

        using var showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ShowEventName);
        var app = new System.Windows.Application();
        var window = new MainWindow();

        var listener = new Thread(() =>
        {
            try
            {
                while (showEvent.WaitOne())
                    app.Dispatcher.BeginInvoke(new Action(window.ShowFromTray));
            }
            catch { /* program kapanıyor */ }
        }) { IsBackground = true };
        listener.Start();

        app.Run(window);
    }
}
