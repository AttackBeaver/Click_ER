using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Кликер
{
    public partial class Main_Form : Form
    {
        // Импорт функций WinAPI для работы с мышью и горячими клавишами
        [DllImport("user32.dll")]
        static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);
        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;

        [DllImport("user32.dll")]
        static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, Keys vk);
        [DllImport("user32.dll")]
        static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        private const int HOTKEY_ID = 1;

        // Визуальный индикатор клика (ромбик)
        private readonly Form _clickIndicator = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.Manual,
            BackColor = Color.Red,
            Opacity = 0.5,
            Size = new Size(30, 30),
            TopMost = true
        };

        private Timer _indicatorTimer = new Timer { Interval = 200 };

        // Класс описания координаты и интервала клика
        private class ClickPoint
        {
            public Point Location { get; set; }
            public int IntervalMs { get; set; }
        }

        // Индекс текущей активной точки (используется при многоточечной маршрутизации)
        private int _currentPointIndex = 0;

        public static uint MOUSEEVENTF_LEFTDOWN1 => MOUSEEVENTF_LEFTDOWN;

        public static uint MOUSEEVENTF_LEFTUP1 => MOUSEEVENTF_LEFTUP;

        public static int HOTKEY_ID1 => HOTKEY_ID;

        public Form ClickIndicator => _clickIndicator;

        public Timer IndicatorTimer { get => _indicatorTimer; set => _indicatorTimer = value; }
        public int CurrentPointIndex { get => _currentPointIndex; set => _currentPointIndex = value; }

        public Main_Form()
        {
            InitializeComponent();

            // Заполнение ComboBox единиц измерения
            cbx_Unit.Items.AddRange(new[] { "Минуты", "Секунды", "Миллисекунды", "Микросекунды" });
            cbx_Unit.SelectedIndex = 2;

            // Назначение горячей клавиши по умолчанию
            tbx_HotKey.Text = "F1";
            TryRegisterHotkey("F1");

            // Таймер для автоклика
            nud_Interval.Value = 1;
            timerClick.Interval = 1;
            timerClick.Tick += timerClick_Tick;

            // Создание области ромбика для визуального эффекта
            _clickIndicator.Region = new Region(new System.Drawing.Drawing2D.GraphicsPath(
                new PointF[] { new PointF(15, 0), new PointF(30, 15), new PointF(15, 30), new PointF(0, 15) },
                new byte[] { 0, 1, 1, 1 }));
            IndicatorTimer.Tick += (_, __) => _clickIndicator.Hide();

            // Подключаем обработчики
            rb_Cursor.CheckedChanged += rb_Cursor_CheckedChanged;
            rb_Coords.CheckedChanged += rb_Coords_CheckedChanged;
            chk_Point_1.CheckedChanged += (s, e) => HandlePointCheck(chk_Point_1, nud_X_1, nud_Y_1);
            chk_Point_2.CheckedChanged += (s, e) => HandlePointCheck(chk_Point_2, nud_X_2, nud_Y_2);
            chk_Point_3.CheckedChanged += (s, e) => HandlePointCheck(chk_Point_3, nud_X_3, nud_Y_3);

            // Добавить в конструкторе Main_Form():
            nud_X_1.ValueChanged += (s, e) => ShowCoordIndicator(chk_Point_1, nud_X_1, nud_Y_1);
            nud_Y_1.ValueChanged += (s, e) => ShowCoordIndicator(chk_Point_1, nud_X_1, nud_Y_1);

            nud_X_2.ValueChanged += (s, e) => ShowCoordIndicator(chk_Point_2, nud_X_2, nud_Y_2);
            nud_Y_2.ValueChanged += (s, e) => ShowCoordIndicator(chk_Point_2, nud_X_2, nud_Y_2);

            nud_X_3.ValueChanged += (s, e) => ShowCoordIndicator(chk_Point_3, nud_X_3, nud_Y_3);
            nud_Y_3.ValueChanged += (s, e) => ShowCoordIndicator(chk_Point_3, nud_X_3, nud_Y_3);

        }

        private void Main_Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            TryUnregisterHotkey();
        }

        private void TryRegisterHotkey(string hotkeyText)
        {
            if (!Enum.TryParse(hotkeyText.Trim(), true, out Keys key))
            {
                MessageBox.Show("Неверное имя горячей клавиши.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!RegisterHotKey(this.Handle, HOTKEY_ID1, 0, key))
                    throw new Win32Exception();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации горячей клавиши: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TryUnregisterHotkey()
        {
            try { UnregisterHotKey(this.Handle, HOTKEY_ID1); }
            catch { /* Игнорируем */ }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            TryUnregisterHotkey();
            TryRegisterHotkey(tbx_HotKey.Text);
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_HOTKEY = 0x0312;
            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID1)
                ToggleStartStop();
            base.WndProc(ref m);
        }

        private void btn_StartStop_Click(object sender, EventArgs e) => ToggleStartStop();

        private void ToggleStartStop()
        {
            if (timerClick.Enabled)
            {
                timerClick.Stop();
                btn_StartStop.Text = "Старт";
            }
            else
            {
                // Вычисляем интервал клика на основе выбранной единицы времени
                double val = (double)nud_Interval.Value;
                switch (cbx_Unit.SelectedItem.ToString())
                {
                    case "Минуты": val *= 60000; break;
                    case "Секунды": val *= 1000; break;
                    case "Микросекунды": val /= 1000; break;
                }

                timerClick.Interval = Math.Max(1, (int)val);
                CurrentPointIndex = 0;
                timerClick.Start();
                btn_StartStop.Text = "Стоп";
            }
        }

        private void timerClick_Tick(object sender, EventArgs e)
        {
            try
            {
                List<ClickPoint> points = new List<ClickPoint>();

                if (rb_Cursor.Checked)
                {
                    // Используем позицию курсора
                    points.Add(new ClickPoint
                    {
                        Location = Cursor.Position,
                        IntervalMs = timerClick.Interval
                    });
                }
                else
                {
                    // По координатам — добавляем выбранные точки
                    if (chk_Point_1.Checked)
                        points.Add(new ClickPoint
                        {
                            Location = new Point((int)nud_X_1.Value, (int)nud_Y_1.Value),
                            IntervalMs = chk_Interval.Checked && chk_Interval_1.Checked
                                ? (int)nud_Interval_1.Value
                                : timerClick.Interval
                        });

                    if (chk_Point_2.Checked)
                        points.Add(new ClickPoint
                        {
                            Location = new Point((int)nud_X_2.Value, (int)nud_Y_2.Value),
                            IntervalMs = chk_Interval.Checked && chk_Interval_2.Checked
                                ? (int)nud_Interval_2.Value
                                : timerClick.Interval
                        });

                    if (chk_Point_3.Checked)
                        points.Add(new ClickPoint
                        {
                            Location = new Point((int)nud_X_3.Value, (int)nud_Y_3.Value),
                            IntervalMs = chk_Interval.Checked && chk_Interval_3.Checked
                                ? (int)nud_Interval_3.Value
                                : timerClick.Interval
                        });
                }

                if (points.Count == 0) return;

                // Получаем текущую точку из списка
                ClickPoint cp = points[CurrentPointIndex % points.Count];

                // Выполняем клик мыши
                mouse_event(MOUSEEVENTF_LEFTDOWN1 | MOUSEEVENTF_LEFTUP1,
                            (uint)cp.Location.X, (uint)cp.Location.Y, 0, UIntPtr.Zero);

                // Визуальный индикатор
                if (chk_Paint.Checked)
                    ShowClickIndicator(cp.Location);

                // Эмуляция клавиатуры, если включено
                if (chk_KeyEnable.Checked)
                    SendKeys.Send(tbx_KeySequence.Text);

                // Устанавливаем следующий интервал и индекс точки
                timerClick.Interval = cp.IntervalMs;
                CurrentPointIndex++;
            }
            catch (Exception ex)
            {
                timerClick.Stop();
                btn_StartStop.Text = "Старт";
                MessageBox.Show($"Ошибка автоклика: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowClickIndicator(Point location)
        {
            ClickIndicator.Location = new Point(location.X - ClickIndicator.Width / 2, location.Y - ClickIndicator.Height / 2);
            ClickIndicator.Show();
            IndicatorTimer.Stop();
            IndicatorTimer.Start();
        }

        private void HandlePointCheck(CheckBox chk, NumericUpDown nudX, NumericUpDown nudY)
        {
            if (chk.Checked)
            {
                var pos = Cursor.Position;
                nudX.Value = pos.X;
                nudY.Value = pos.Y;

                // Отображаем маркер даже если чекбокс chk_Paint выключен
                ShowClickIndicator(pos);
            }
        }

        private void rb_Cursor_CheckedChanged(object sender, EventArgs e)
        {
            // Блокируем режим координат, активируем только чек по курсору
            bool enable = false;
            chk_Point_1.Enabled = enable;
            chk_Point_2.Enabled = enable;
            chk_Point_3.Enabled = enable;
            nud_X_1.Enabled = enable;
            nud_X_2.Enabled = enable;
            nud_X_3.Enabled = enable;
            nud_Y_1.Enabled = enable;
            nud_Y_2.Enabled = enable;
            nud_Y_3.Enabled = enable;
            chk_Interval.Enabled = enable;
        }

        private void rb_Coords_CheckedChanged(object sender, EventArgs e)
        {
            // Разблокируем режим координат
            bool enable = true;
            chk_Point_1.Enabled = enable;
            chk_Point_2.Enabled = enable;
            chk_Point_3.Enabled = enable;
            nud_X_1.Enabled = enable;
            nud_X_2.Enabled = enable;
            nud_X_3.Enabled = enable;
            nud_Y_1.Enabled = enable;
            nud_Y_2.Enabled = enable;
            nud_Y_3.Enabled = enable;
            chk_Interval.Enabled = enable;
        }

        private void chk_Interval_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_Interval.Checked == true)
            {
                chk_Interval_1.Enabled = true;
                chk_Interval_2.Enabled = true;
                chk_Interval_3.Enabled = true;
                nud_Interval_1.Enabled = true;
                nud_Interval_2.Enabled = true;
                nud_Interval_3.Enabled = true;
            }
            else
            {
                chk_Interval_1.Enabled = false;
                chk_Interval_2.Enabled = false;
                chk_Interval_3.Enabled = false;
                nud_Interval_1.Enabled = false;
                nud_Interval_2.Enabled = false;
                nud_Interval_3.Enabled = false;
            }
        }

        private void ShowCoordIndicator(CheckBox chk, NumericUpDown nudX, NumericUpDown nudY)
        {
            if (!rb_Coords.Checked || !chk.Checked)
                return;

            Point pt = new Point((int)nudX.Value, (int)nudY.Value);
            ShowClickIndicator(pt); // Отрисовываем маркер всегда
        }

    }
}
