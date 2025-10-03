namespace QLChungCu
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // chạy form login trước
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // nếu login thành công thì mở main form
                    Application.Run(new MainForm());
                }
                else
                {
                    // nếu bấm cancel hoặc sai login thì thoát
                    Application.Exit();
                }
            }
        }
    }
}