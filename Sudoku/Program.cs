namespace Sudoku
{
  internal static class Program
  {
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
      ApplicationConfiguration.Initialize();
      //
      Form1 f = new Form1();
      f.StartPosition = FormStartPosition.Manual;
      f.Location = new Point(78, 74);
      //
      Application.Run(f);
    }
  }
}
