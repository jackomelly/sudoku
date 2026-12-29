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
      // size: the larger between half screen width and half screen height is kept as is,
      //  the other one is derived from it via the golden ratio
      Rectangle screen = Screen.PrimaryScreen.WorkingArea;
      double goldenRatio = (1 + Math.Sqrt(5)) / 2;
      double halfWidth = screen.Width / 2.0;
      double halfHeight = screen.Height / 2.0;
      int width, height;
      if (halfWidth >= halfHeight)
      {
        width = (int)halfWidth;
        height = (int)(width / goldenRatio);
      }
      else
      {
        height = (int)halfHeight;
        width = (int)(height / goldenRatio);
      }
      f.Size = new Size(width, height);
      //
      Application.Run(f);
    }
  }
}
