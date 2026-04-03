using System;
using System.Windows;
using PhoneCallCalculator.Core;

namespace PhoneCallCalculator.WPF
{
    /// <summary>
    /// Логика взаимодействия для главного окна приложения.
    /// Обеспечивает ввод данных, валидацию и отображение результата.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Вычислить".
        /// Выполняет валидацию входных данных и запускает расчёт стоимости.
        /// </summary>
        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            // Сбрасываем предыдущие ошибки и результат
            TxtError.Visibility = Visibility.Collapsed;
            TxtError.Text = string.Empty;
            TxtResult.Text = string.Empty;

            // --- Валидация поля «Длительность» ---
            if (!double.TryParse(TxtDuration.Text.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double duration))
            {
                ShowError("Ошибка: введите числовое значение для длительности.");
                return;
            }

            if (duration < 0)
            {
                ShowError("Ошибка: длительность не может быть отрицательной.");
                return;
            }

            // --- Валидация поля «Цена за минуту» ---
            if (!double.TryParse(TxtPrice.Text.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double price))
            {
                ShowError("Ошибка: введите числовое значение для цены за минуту.");
                return;
            }

            if (price < 0)
            {
                ShowError("Ошибка: цена за минуту не может быть отрицательной.");
                return;
            }

            // --- Определяем выбранный день недели ---
            DayOfWeekRu day = GetSelectedDay();

            // --- Расчёт и вывод результата ---
            try
            {
                double result = CallCostCalculator.Calculate(duration, price, day);
                TxtResult.Text = string.Format("{0:F2} руб.", result);
            }
            catch (Exception ex)
            {
                ShowError("Ошибка расчёта: " + ex.Message);
            }
        }

        /// <summary>
        /// Возвращает выбранный пользователем день недели на основе состояния радиокнопок.
        /// </summary>
        private DayOfWeekRu GetSelectedDay()
        {
            if (RbMonday.IsChecked == true) return DayOfWeekRu.Понедельник;
            if (RbTuesday.IsChecked == true) return DayOfWeekRu.Вторник;
            if (RbWednesday.IsChecked == true) return DayOfWeekRu.Среда;
            if (RbThursday.IsChecked == true) return DayOfWeekRu.Четверг;
            if (RbFriday.IsChecked == true) return DayOfWeekRu.Пятница;
            if (RbSaturday.IsChecked == true) return DayOfWeekRu.Суббота;
            return DayOfWeekRu.Воскресенье; // По умолчанию
        }

        /// <summary>
        /// Отображает сообщение об ошибке в строке статуса.
        /// </summary>
        private void ShowError(string message)
        {
            TxtError.Text = message;
            TxtError.Visibility = Visibility.Visible;
        }
    }
}