using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LS_WMPAINT
{
    public partial class FormMain : Form
    {
        bool running = true;

        public FormMain()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var ids = WindowFinder.FindProcessIdsByName(textBox1.Text);
            if (ids.Count == 0)
            {
                MessageBox.Show("not found");
                return;
            }
            var infos = WindowFinder.GetWindowParamsByPid(ids[0]);
            foreach (var info in infos)
            {
                Console.WriteLine(info);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox3.Text, out int ms))
            {
                MessageBox.Show("frame rate error");
                return;
            }

            IntPtr hWnd = WindowFinder.FindWindow(textBox2.Text, null);
            if (hWnd == IntPtr.Zero)
            {
                MessageBox.Show("can not find window");
                return;
            }
            File.WriteAllText("WindowFinder.txt", textBox2.Text + "?" + textBox3.Text);
            button2.Enabled = false;
            button2.Text = "Running";
            Console.WriteLine(hWnd);
            Task.Run(() =>
            {
                while (running)
                {
                    WindowFinder.PostMessage(hWnd, WindowFinder.WM_PAINT, IntPtr.Zero, IntPtr.Zero);
                    Thread.Sleep(ms);
                }
            });
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            running = false;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            if (File.Exists("WindowFinder.txt"))
            {
                string str = File.ReadAllText("WindowFinder.txt");
                try
                {
                    textBox2.Text = str.Split('?')[0];
                    textBox3.Text = str.Split('?')[1];
                }
                catch { }
            }
        }
    }
}
