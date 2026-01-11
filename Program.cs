using System.Runtime.InteropServices;

namespace AutoAlphaChannel;

static class Program
{
    [DllImport("kernel32.dll")]
    static extern bool AttachConsole(int dwProcessId);
    private const int ATTACH_PARENT_PROCESS = -1;

    [DllImport("kernel32.dll")]
    static extern bool AllocConsole();

    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
        // 인자가 있으면 CLI 모드로 동작
        if (args.Length > 0)
        {
            // 기존 콘솔에 붙이거나, 없으면 새 콘솔 할당
            if (!AttachConsole(ATTACH_PARENT_PROCESS))
            {
                AllocConsole();
            }
            
            BatchProcessor.Run(args);
            return; // GUI 실행 안 함
        }

        // GUI 모드
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}