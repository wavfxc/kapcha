using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace qwe
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private bool isHolding = false;

        public MainWindow()
        {
            InitializeComponent();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(35); // средняя скорость
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (isHolding && captchaProgress.Value < 100)
            {
                captchaProgress.Value += 2.2;   // скорость заполнения

                if (captchaProgress.Value >= 100)
                {
                    captchaProgress.Value = 100;
                    timer.Stop();
                    statusText.Text = "Капча пройдена!";
                    statusText.Foreground = System.Windows.Media.Brushes.Green;
                    MessageBox.Show("Капча успешно пройдена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void HoldButton_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            isHolding = true;
            timer.Start();
            statusText.Text = "Удерживайте...";
            statusText.Foreground = System.Windows.Media.Brushes.Orange;
            holdButton.Background = System.Windows.Media.Brushes.DarkBlue;
            e.Handled = true;
        }

        private void HoldButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ReleaseHold();
        }

        private void HoldButton_MouseLeave(object sender, MouseEventArgs e)
        {
            ReleaseHold();
        }

        private void ReleaseHold()
        {
            if (!isHolding) return;

            isHolding = false;
            timer.Stop();
            holdButton.Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#0078D4");

            if (captchaProgress.Value < 100)
            {
                captchaProgress.Value = 0;
                statusText.Text = "Отпустили слишком рано. Попробуйте снова.";
                statusText.Foreground = System.Windows.Media.Brushes.Red;
            }
        }
    }
}