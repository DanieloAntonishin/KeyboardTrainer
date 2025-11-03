using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
namespace KeyboardTrainer
{
    internal sealed partial class MainWindow : Window
    {
        static List<Border> border=new List<Border>();
        static List<TextBlock> texts = new List<TextBlock>();
        static DispatcherTimer timer;
        static string user_text="";
        static string text;
        static int fail_count = 0;
        static int sum = 0;
        static DateTime dateTime;
        public MainWindow()
        {
            timer = new DispatcherTimer();
            timer.Tick += new EventHandler(timer_Tick);
            timer.Interval = new TimeSpan(0, 0, 1);
          
            InitializeComponent();
            Get_Element_Border();
        }
        private void Get_Element_Border()
        {
            List<Grid> grid = new List<Grid>();
            var panel = KeyPanel.Children.OfType<StackPanel>().ToList();
            foreach (Panel p in panel)
            {
                grid.AddRange(p.Children.OfType<Grid>().ToList());
            }
            foreach (Grid g in grid)
            {
                border.Add(g.Children.OfType<Border>().First());
            }
            foreach (Border b in border)
            {
                texts.Add(b.Child as TextBlock);
            }
        }
        private void Window_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.IsRepeat == true && e.Key == System.Windows.Input.Key.RightShift)
            {
                To_Upper();
                border[52].BorderBrush = Brushes.Red;
            }
            if (e.IsRepeat == true && e.Key == System.Windows.Input.Key.LeftShift)
            {
                To_Upper();
                border[41].BorderBrush = Brushes.Red;
            }
            if (e.IsToggled == true &&e.Key==System.Windows.Input.Key.CapsLock)
            {
                border[28].BorderBrush = Brushes.Red;
                To_Upper();
            }
            switch (e.Key)
            {
                #region
                case System.Windows.Input.Key.Oem3:
                    border[0].BorderBrush = Brushes.Red;
                    user_text+=texts[0].Text;break;
                case System.Windows.Input.Key.D1:
                    border[1].BorderBrush = Brushes.Red;
                    user_text += texts[1].Text; break;
                case System.Windows.Input.Key.D2:
                    border[2].BorderBrush = Brushes.Red;
                    user_text += texts[2].Text; break;
                case System.Windows.Input.Key.D3:
                    border[3].BorderBrush = Brushes.Red;
                    user_text += texts[3].Text; break;
                case System.Windows.Input.Key.D4:
                    border[4].BorderBrush = Brushes.Red;
                    user_text += texts[4].Text; break;
                case System.Windows.Input.Key.D5:
                    border[5].BorderBrush = Brushes.Red;
                    user_text += texts[5].Text; break;
                case System.Windows.Input.Key.D6:
                    border[6].BorderBrush = Brushes.Red;
                    user_text += texts[6].Text; break;
                case System.Windows.Input.Key.D7:
                    border[7].BorderBrush = Brushes.Red;
                    user_text += texts[7].Text; break;
                case System.Windows.Input.Key.D8:
                    border[8].BorderBrush = Brushes.Red;
                    user_text += texts[8].Text; break;
                case System.Windows.Input.Key.D9:
                    border[9].BorderBrush = Brushes.Red;
                    user_text += texts[9].Text; break;
                case System.Windows.Input.Key.D0:
                    border[10].BorderBrush = Brushes.Red;
                    user_text += texts[0].Text; break;
                case System.Windows.Input.Key.OemMinus:
                    border[11].BorderBrush = Brushes.Red;
                    user_text += texts[11].Text; break;
                case System.Windows.Input.Key.OemPlus:
                    border[12].BorderBrush = Brushes.Red;
                    user_text += texts[12].Text; break;
                case System.Windows.Input.Key.Back:
                    border[13].BorderBrush = Brushes.Red;
                    if (user_text.Length > 0)
                    {
                        user_text = user_text.Remove(user_text.Length - 1, 1);
                    }
                    break;
                #endregion
                #region
                case System.Windows.Input.Key.Q:
                    border[15].BorderBrush = Brushes.Red;
                    user_text += texts[15].Text; break;
                case System.Windows.Input.Key.W:
                    border[16].BorderBrush = Brushes.Red;
                    user_text += texts[16].Text; break;
                case System.Windows.Input.Key.E:
                    border[17].BorderBrush = Brushes.Red;
                    user_text += texts[17].Text; break;
                case System.Windows.Input.Key.R:
                    border[18].BorderBrush = Brushes.Red;
                    user_text += texts[18].Text; break;
                case System.Windows.Input.Key.T:
                    border[19].BorderBrush = Brushes.Red;
                    user_text += texts[19].Text; break;
                case System.Windows.Input.Key.Y:
                    border[20].BorderBrush = Brushes.Red;
                    user_text += texts[20].Text; break;
                case System.Windows.Input.Key.U:
                    border[21].BorderBrush = Brushes.Red;
                    user_text += texts[21].Text; break;
                case System.Windows.Input.Key.I:
                    border[22].BorderBrush = Brushes.Red;
                    user_text += texts[22].Text; break;
                case System.Windows.Input.Key.O:
                    border[23].BorderBrush = Brushes.Red;
                    user_text += texts[23].Text; break;
                case System.Windows.Input.Key.P:
                    border[24].BorderBrush = Brushes.Red;
                    user_text += texts[24].Text; break;
                case System.Windows.Input.Key.OemOpenBrackets:
                    border[25].BorderBrush = Brushes.Red;
                    user_text += texts[25].Text; break;
                case System.Windows.Input.Key.OemCloseBrackets:
                    border[26].BorderBrush = Brushes.Red;
                    user_text += texts[26].Text; break;
                case System.Windows.Input.Key.Oem5:
                    border[27].BorderBrush = Brushes.Red;
                    user_text += texts[27].Text; break;
                #endregion
                #region
                case System.Windows.Input.Key.A:
                    border[29].BorderBrush = Brushes.Red;
                    user_text += texts[29].Text; break;
                case System.Windows.Input.Key.S:
                    border[30].BorderBrush = Brushes.Red;
                    user_text += texts[30].Text; break;
                case System.Windows.Input.Key.D:
                    border[31].BorderBrush = Brushes.Red;
                    user_text += texts[31].Text; break;
                case System.Windows.Input.Key.F:
                    border[32].BorderBrush = Brushes.Red;
                    user_text += texts[32].Text; break;
                case System.Windows.Input.Key.G:
                    border[33].BorderBrush = Brushes.Red;
                    user_text += texts[33].Text; break;
                case System.Windows.Input.Key.H:
                    border[34].BorderBrush = Brushes.Red;
                    user_text += texts[34].Text; break;
                case System.Windows.Input.Key.J:
                    border[35].BorderBrush = Brushes.Red;
                    user_text += texts[35].Text; break;
                case System.Windows.Input.Key.K:
                    border[36].BorderBrush = Brushes.Red;
                    user_text += texts[36].Text; break;
                case System.Windows.Input.Key.L:
                    border[37].BorderBrush = Brushes.Red;
                    user_text += texts[37].Text; break;
                case System.Windows.Input.Key.Oem1:
                    border[38].BorderBrush = Brushes.Red;
                    user_text += texts[38].Text; break;
                case System.Windows.Input.Key.OemQuotes:
                    border[39].BorderBrush = Brushes.Red;
                    user_text += texts[39].Text; break;
                case System.Windows.Input.Key.Enter:
                    border[40].BorderBrush = Brushes.Red;
                    user_text += texts[40].Text; break;
                #endregion
                #region
                case System.Windows.Input.Key.Z:
                    border[42].BorderBrush = Brushes.Red;
                    user_text += texts[42].Text; break;
                case System.Windows.Input.Key.X:
                    border[43].BorderBrush = Brushes.Red;
                    user_text += texts[43].Text; break;
                case System.Windows.Input.Key.C:
                    border[44].BorderBrush = Brushes.Red;
                    user_text += texts[44].Text; break;
                case System.Windows.Input.Key.V:
                    border[45].BorderBrush = Brushes.Red;
                    user_text += texts[45].Text; break;
                case System.Windows.Input.Key.B:
                    border[46].BorderBrush = Brushes.Red;
                    user_text += texts[46].Text; break;
                case System.Windows.Input.Key.N:
                    border[47].BorderBrush = Brushes.Red;
                    user_text += texts[47].Text; break;
                case System.Windows.Input.Key.M:
                    border[48].BorderBrush = Brushes.Red;
                    user_text += texts[48].Text; break;
                case System.Windows.Input.Key.OemComma:
                    border[49].BorderBrush = Brushes.Red;
                    user_text += texts[49].Text; break;
                case System.Windows.Input.Key.OemPeriod:
                    border[50].BorderBrush = Brushes.Red;
                    user_text += texts[50].Text; break;
                case System.Windows.Input.Key.OemQuestion:
                    border[51].BorderBrush = Brushes.Red;
                    user_text += texts[51].Text; break;
                #endregion
                #region
                case System.Windows.Input.Key.LeftCtrl:
                    border[53].BorderBrush = Brushes.Red;
                    break;
                case System.Windows.Input.Key.LWin:
                    border[54].BorderBrush = Brushes.Red;
                    user_text += texts[54].Text; break;
                case System.Windows.Input.Key.LeftAlt:
                    border[55].BorderBrush = Brushes.Red;
                    break;
                case System.Windows.Input.Key.Space:
                    border[56].BorderBrush = Brushes.Red;
                    user_text += " ";
                    break;
                case System.Windows.Input.Key.RightAlt:
                    border[57].BorderBrush = Brushes.Red;
                    break;
                case System.Windows.Input.Key.RWin:
                    border[58].BorderBrush = Brushes.Red;
                    user_text += texts[58].Text; break;
                case System.Windows.Input.Key.RightCtrl:
                    border[59].BorderBrush = Brushes.Red;
                    break;
                    #endregion
            }
                if ((user_text.Length <= text.Length)&&(start.IsEnabled || user_text.Substring(0, user_text.Length) == text.Substring(0, user_text.Length)))
            {
                T2.Background = Brushes.LightGreen;
                sum = (Math.Abs((dateTime - DateTime.Now).Seconds) + 1) * 60;
            }
                    
                else
                {
                T2.Background = Brushes.Red;
                    if (e.Key != System.Windows.Input.Key.Back)
                        fail_count++;
                }
            Speed.Text = (sum).ToString();

            T2.Text = user_text;
            if (user_text == text)
            {
                MessageBox.Show($"Fail count = {fail_count}\nSpeed = {sum*60}", "Info");
                user_text = "";
                Speed.Text = "0";
                T1.Text = "";
                T2.Text = "";
                start.IsEnabled = true;
                stop.IsEnabled = false;
            }
            fail_counter.Text = fail_count.ToString();
            timer.Start();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < border.Count; i++)
            {
                border[i].BorderBrush = Brushes.Black;
            }
            timer.Stop();
        } 

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            dateTime = DateTime.Now;
            sum = 0;
            T2.Text = "";
            user_text = "";
            T1.Text = text;
            stop.IsEnabled = true;
            start.IsEnabled = false;
        }

        private void stop_Click(object sender, RoutedEventArgs e)
        {
          
            Speed.Text = "0";
            stop.IsEnabled = false;
            start.IsEnabled = true;
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (e.NewValue == 1)
            {
                text = "hello world 22";
                Dif_Text.Text = "1";
            }
            if (e.NewValue == 2)
            {
                text = "cvc228 will be powerfull gun in the world 51";
                Dif_Text.Text = "2";
            }
            if (e.NewValue == 3)
            {
                text = "'1wWDuje3'>vRf73-2dhc<bv{f=10*c}\t112xGf-=rsd.w3f";
                Dif_Text.Text = "3";
            }
        }
        private void To_Upper()
        {
             foreach (TextBlock t in texts)
            {
               t.Text= t.Text.ToUpper();
            }
            texts[0].Text = "~";
            texts[1].Text = "!";
            texts[2].Text = "@";
            texts[3].Text = "#";
            texts[4].Text = "$";
            texts[5].Text = "%";
            texts[6].Text = "^";
            texts[7].Text = "&";
            texts[8].Text = "*";
            texts[9].Text = "(";
            texts[10].Text = ")";
            texts[11].Text = "_";
            texts[12].Text = "=";
            texts[25].Text = "{";
            texts[26].Text = "}";
            texts[27].Text = "|";
            texts[38].Text = ":";
            texts[39].Text = "\"";
            texts[49].Text = "<";
            texts[50].Text = ">";
            texts[51].Text = "?";
        }
        private void To_Lower()
        {
            foreach (TextBlock t in texts)
            {
                t.Text = t.Text.ToLower();
            }
            texts[0].Text = "`";
            texts[1].Text = "1";
            texts[2].Text = "2";
            texts[3].Text = "3";
            texts[4].Text = "4";
            texts[5].Text = "5";
            texts[6].Text = "6";
            texts[7].Text = "7";
            texts[8].Text = "8";
            texts[9].Text = "9";
            texts[10].Text = "0";
            texts[11].Text = "-";
            texts[12].Text = "=";
            texts[25].Text = "[";
            texts[26].Text = "]";
            texts[27].Text = "\\";
            texts[38].Text = ";";
            texts[39].Text = "\'";
            texts[49].Text = ",";
            texts[50].Text = ".";
            texts[51].Text = "/";
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
           if ((e.IsToggled != true && e.Key == System.Windows.Input.Key.CapsLock)||(e.IsRepeat != true && e.Key == System.Windows.Input.Key.LeftShift) || (e.IsRepeat != true && e.Key == System.Windows.Input.Key.RightShift))
                To_Lower();
        }
    }
}