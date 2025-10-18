using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace task_widget
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            EnableBlur();
            this.Left = SystemParameters.WorkArea.Width - this.Width;
            this.Top = 0;
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        [DllImport("dwmapi.dll")]
        private static extern int DwmExtendFrameIntoClientArea(IntPtr hwnd, ref Margins margins);
        private struct Margins
        {
            public int left;
            public int right;
            public int top;
            public int bottom;
        }
        private void EnableBlur()
        {
            var windowHelper = new WindowInteropHelper(this);   // I need to learn about handles, GPT helped
            var accentPolicy = 3; // blur is behind number 3 (or so I hope)

            DwmSetWindowAttribute(windowHelper.Handle, 19, ref accentPolicy, sizeof(int));

            var margins = new Margins { left = -1 };   // extend to everything, left -1 makes everything blurry
            DwmExtendFrameIntoClientArea(windowHelper.Handle, ref margins);
        }
    }
}