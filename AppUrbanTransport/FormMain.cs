using System; // базовые типы
using System.Collections.Generic; // списки
using System.Drawing; // цвета
using System.Linq; // LINQ
using System.Windows.Forms; // WinForms
using AppUrbanTransport.Lib; // наши модели и сервис

namespace AppUrbanTransport
{
    // Главная форма приложения. Наследуемся от Form, чтобы работали все стандартные методы.
    public partial class FormMain_LVA : Form
    {
        // Создаём сервис для работы с данными (CSV и операции)
        private readonly DataService _dataService = new();

        // Источник данных для таблицы (чтобы удобно обновлять)
        private readonly BindingSource _bindingRoutes_LVA = new();

        // Источник данных для списка видов транспорта
        private readonly BindingSource _bindingTypes_LVA = new();

        // Здесь храним все маршруты, которые прочитали из файла
        private List<TransportRoute> _routes_LVA = new();

        // Путь к текущему открытому файлу
        private string? _currentFile_LVA;

        // Флаги для сортировки
        private bool _sortAscending_LVA = true; // true — по возрастанию
        private string _lastSortKey_LVA = string.Empty; // по какому полю сортируем

        // Данные для простого графика (кол-во на каждый вид транспорта)
        private Dictionary<string, int> _lastChartData_LVA = new();

        // Новые настройки диаграммы
        private Color _chartColor_LVA = Color.SteelBlue; // цвет столбиков/линии диаграммы
        private string _chartType_LVA = "Столбики"; // текущий тип диаграммы

        // Конструктор формы. Здесь вызывается генерация интерфейса.
        public FormMain_LVA()
        {
            InitializeComponent(); // создаёт все кнопки, поля и т.п.
        }

        // Событие загрузки формы — делаем начальную настройку
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            InitDataGrid_LVA(); // настраиваем колонки таблицы
            InitFilters_LVA(); // подписываемся на события фильтров
            InitToolTips_LVA(); // добавляем подсказки
            RefreshTypes_LVA(); // готовим список видов транспорта
            ApplyFiltersAndRefresh_LVA(); // показываем данные
            // Подписываем обработчик клавиш (горячие клавиши)
            this.KeyDown += FormMain_LVA_KeyDown;
        }

        // Настройка колонок таблицы
        private void InitDataGrid_LVA()
        {
            dataGridViewRoutes_LVA.AutoGenerateColumns = false; // сами создаём колонки
            dataGridViewRoutes_LVA.Columns.Clear(); // очищаем, если вдруг уже были

            // Колонка: вид транспорта
            var colType = new DataGridViewTextBoxColumn();
            colType.DataPropertyName = nameof(TransportRoute.TransportType); // поле из модели
            colType.HeaderText = "Вид транспорта"; // заголовок
            colType.SortMode = DataGridViewColumnSortMode.Programmatic; // сортируем сами
            colType.Width = 120; // ширина
            dataGridViewRoutes_LVA.Columns.Add(colType); // добавляем в таблицу

            // Колонка: номер маршрута
            var colNum = new DataGridViewTextBoxColumn();
            colNum.DataPropertyName = nameof(TransportRoute.RouteNumber);
            colNum.HeaderText = "№ маршрута";
            colNum.SortMode = DataGridViewColumnSortMode.Programmatic;
            colNum.Width = 90;
            dataGridViewRoutes_LVA.Columns.Add(colNum);

            // Колонка: дата введения
            var colDate = new DataGridViewTextBoxColumn();
            colDate.DataPropertyName = nameof(TransportRoute.IntroducedDate);
            colDate.HeaderText = "Дата введения";
            colDate.SortMode = DataGridViewColumnSortMode.Programmatic;
            colDate.DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" }; // формат даты
            colDate.Width = 110;
            dataGridViewRoutes_LVA.Columns.Add(colDate);

            // Колонка: начальная остановка
            var colStart = new DataGridViewTextBoxColumn();
            colStart.DataPropertyName = nameof(TransportRoute.StartStop);
            colStart.HeaderText = "Начальная остановка";
            colStart.SortMode = DataGridViewColumnSortMode.Programmatic;
            colStart.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // занимает свободное место
            dataGridViewRoutes_LVA.Columns.Add(colStart);

            // Колонка: конечная остановка
            var colEnd = new DataGridViewTextBoxColumn();
            colEnd.DataPropertyName = nameof(TransportRoute.EndStop);
            colEnd.HeaderText = "Конечная остановка";
            colEnd.SortMode = DataGridViewColumnSortMode.Programmatic;
            colEnd.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewRoutes_LVA.Columns.Add(colEnd);

            // Колонка: время в пути (минуты)
            var colTime = new DataGridViewTextBoxColumn();
            colTime.DataPropertyName = nameof(TransportRoute.TravelTimeMinutes);
            colTime.HeaderText = "Время (мин)";
            colTime.SortMode = DataGridViewColumnSortMode.Programmatic;
            colTime.Width = 90;
            dataGridViewRoutes_LVA.Columns.Add(colTime);

            // Колонка: примечание
            var colNotes = new DataGridViewTextBoxColumn();
            colNotes.DataPropertyName = nameof(TransportRoute.Notes);
            colNotes.HeaderText = "Примечание";
            colNotes.SortMode = DataGridViewColumnSortMode.NotSortable; // примечание не сортируем
            colNotes.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewRoutes_LVA.Columns.Add(colNotes);

            // Подключаем источник данных
            _bindingRoutes_LVA.DataSource = _routes_LVA; // сначала пусто
            dataGridViewRoutes_LVA.DataSource = _bindingRoutes_LVA; // присваиваем в таблицу

            // Подписка на клик по заголовкам — наша сортировка
            dataGridViewRoutes_LVA.ColumnHeaderMouseClick += DataGridViewRoutes_LVA_ColumnHeaderMouseClick;
        }

        // Подписываемся на события фильтров, чтобы сразу обновлять таблицу
        private void InitFilters_LVA()
        {
            comboBoxTypeFilter_LVA.DataSource = _bindingTypes_LVA; // список типов

            // При любом изменении — обновить
            comboBoxTypeFilter_LVA.SelectedIndexChanged += (_, __) => ApplyFiltersAndRefresh_LVA();
            textBoxSearch_LVA.TextChanged += (_, __) => ApplyFiltersAndRefresh_LVA();
            checkBoxFrom_LVA.CheckedChanged += (_, __) => ApplyFiltersAndRefresh_LVA();
            checkBoxTo_LVA.CheckedChanged += (_, __) => ApplyFiltersAndRefresh_LVA();
            dateTimePickerFrom_LVA.ValueChanged += (_, __) => ApplyFiltersAndRefresh_LVA();
            dateTimePickerTo_LVA.ValueChanged += (_, __) => ApplyFiltersAndRefresh_LVA();
            checkBoxMin_LVA.CheckedChanged += (_, __) => ApplyFiltersAndRefresh_LVA();
            checkBoxMax_LVA.CheckedChanged += (_, __) => ApplyFiltersAndRefresh_LVA();
            numericUpDownMin_LVA.ValueChanged += (_, __) => ApplyFiltersAndRefresh_LVA();
            numericUpDownMax_LVA.ValueChanged += (_, __) => ApplyFiltersAndRefresh_LVA();
        }

        // Простые подсказки к элементам
        private void InitToolTips_LVA()
        {
            toolTipMain_LVA.SetToolTip(textBoxSearch_LVA, "Поиск по всем полям");
            toolTipMain_LVA.SetToolTip(comboBoxTypeFilter_LVA, "Фильтр по виду транспорта");
            toolTipMain_LVA.SetToolTip(checkBoxFrom_LVA, "Включить фильтр даты ОТ");
            toolTipMain_LVA.SetToolTip(checkBoxTo_LVA, "Включить фильтр даты ДО");
            toolTipMain_LVA.SetToolTip(checkBoxMin_LVA, "Фильтр минимального времени");
            toolTipMain_LVA.SetToolTip(checkBoxMax_LVA, "Фильтр максимального времени");
            toolTipMain_LVA.SetToolTip(buttonAdd_LVA, "Добавить запись");
            toolTipMain_LVA.SetToolTip(buttonDelete_LVA, "Удалить выбранную запись");
        }

        // Главный метод обновления — применяем фильтры и показываем результат
        private void ApplyFiltersAndRefresh_LVA()
        {
            // Берём исходные данные
            IEnumerable<TransportRoute> data = _routes_LVA;

            // Фильтр по виду транспорта
            var type = comboBoxTypeFilter_LVA.SelectedItem as string; // выбранный вид
            if (!string.IsNullOrWhiteSpace(type) && type != "Все")
            {
                data = _dataService.FilterByType(data, type);
            }

            // Фильтр по диапазону дат
            DateTime? from = checkBoxFrom_LVA.Checked ? dateTimePickerFrom_LVA.Value.Date : null; // дата от
            DateTime? to = checkBoxTo_LVA.Checked ? dateTimePickerTo_LVA.Value.Date : null; // дата до
            data = _dataService.FilterByDateRange(data, from, to);

            // Фильтр по времени в пути
            int? min = checkBoxMin_LVA.Checked ? (int?)numericUpDownMin_LVA.Value : null; // минимум
            int? max = checkBoxMax_LVA.Checked ? (int?)numericUpDownMax_LVA.Value : null; // максимум
            data = _dataService.FilterByTravelTime(data, min, max);

            // Поиск по строке
            var query = textBoxSearch_LVA.Text?.Trim() ?? string.Empty; // текст
            data = _dataService.Search(data, query);

            // Сортировка, если уже выбирали поле
            if (!string.IsNullOrEmpty(_lastSortKey_LVA))
            {
                data = _dataService.Sort(data, _lastSortKey_LVA, _sortAscending_LVA);
            }

            // Превращаем результат в список и показываем
            var list = data.ToList();
            _bindingRoutes_LVA.DataSource = list; // обновить таблицу
            UpdateStatsAndChart_LVA(list); // пересчитать статистику и график
        }

        // Обновление статистики и простого графика
        private void UpdateStatsAndChart_LVA(List<TransportRoute> current)
        {
            // Получаем числа (кол-во, сумма, среднее, минимум, максимум)
            var s = _dataService.Stats(current);

            // Показываем числа внизу в статус-баре
            toolStripStatusCount_LVA.Text = $"Количество: {s.Count}";
            toolStripStatusSum_LVA.Text = $"  |  Сумма (мин): {s.SumMinutes}";
            toolStripStatusAvg_LVA.Text = $"  |  Среднее (мин): {s.AverageMinutes:F1}";
            toolStripStatusMin_LVA.Text = $"  |  Мин (мин): {s.MinMinutes}";
            toolStripStatusMax_LVA.Text = $"  |  Макс (мин): {s.MaxMinutes}";

            // Для графика считаем сколько маршрутов каждого вида
            _lastChartData_LVA = _dataService.CountByType(current);
            labelCountAfterFilters_LVA.Text = $"Записей: {current.Count}"; // живой счётчик
            panelChart_LVA.Invalidate(); // перерисовать панель графика
        }

        // Рисуем очень простой столбиковый/круговой/линейный график на панели
        private void panelChart_LVA_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics; // получаем "холст" для рисования
            g.Clear(Color.White); // очищаем фон до белого

            var rect = panelChart_LVA.ClientRectangle; // прямоугольник панели

            // Если данных нет — пишем текст
            if (_lastChartData_LVA.Count == 0)
            {
                TextRenderer.DrawText(
                    g, // где рисуем
                    "Нет данных для диаграммы", // текст
                    panelChart_LVA.Font, // шрифт
                    rect, // область
                    Color.Gray, // цвет
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter // выравнивание
                );
                return; // выходим
            }

            // В зависимости от выбранного типа диаграммы рисуем разными методами
            if (_chartType_LVA == "Столбики") DrawBarChart(g, rect);
            else if (_chartType_LVA == "Круг") DrawPieChart(g, rect);
            else DrawLineChart(g, rect);
        }

        // Столбиковая диаграмма
        private void DrawBarChart(Graphics g, Rectangle rect)
        {
            int margin = 30; // отступы вокруг графика
            var plot = Rectangle.Inflate(rect, -margin, -margin); // область графика

            int n = _lastChartData_LVA.Count; // сколько столбиков
            int max = _lastChartData_LVA.Values.Max(); // самый большой столбик
            if (max == 0) max = 1; // чтобы не делить на ноль

            int barWidth = Math.Max(10, plot.Width / (n * 2)); // ширина столбика
            int index = 0; // текущий индекс столбика

            using var brush = new SolidBrush(_chartColor_LVA); // кисть для заливки столбиков выбранным цветом
            using var axisPen = new Pen(Color.Black); // ручка для рамки

            g.DrawRectangle(axisPen, plot); // рисуем рамку вокруг графика

            // Перебираем пары (вид транспорта -> количество)
            foreach (var kv in _lastChartData_LVA)
            {
                int x = plot.Left + index * (barWidth * 2) + barWidth / 2; // X-координата столбика
                int barHeight = (int)(kv.Value / (double)max * (plot.Height - 20)); // высота столбика по пропорции
                int y = plot.Bottom - barHeight; // Y-координата столбика

                g.FillRectangle(brush, x, y, barWidth, barHeight); // рисуем столбик

                // Подписываем вид транспорта под столбиком
                var labelRect = new Rectangle(x - 10, plot.Bottom + 2, barWidth + 20, 18);
                TextRenderer.DrawText(g, kv.Key, panelChart_LVA.Font, labelRect, Color.Black, TextFormatFlags.HorizontalCenter);

                // Показываем значение над столбиком
                var valRect = new Rectangle(x - 10, y - 18, barWidth + 20, 18);
                TextRenderer.DrawText(g, kv.Value.ToString(), panelChart_LVA.Font, valRect, Color.Black, TextFormatFlags.HorizontalCenter);

                index++; // переходим к следующему столбику
            }
        }

        // Круговая диаграмма
        private void DrawPieChart(Graphics g, Rectangle rect)
        {
            int margin = 20; // отступ
            var plot = Rectangle.Inflate(rect, -margin, -margin); // область круга
            int total = _lastChartData_LVA.Values.Sum(); if (total == 0) total = 1; // сумма значений
            using var pen = new Pen(Color.Black, 1); // контур

            float startAngle = 0f; // начальный угол
            int i = 0; // индекс сектора
            foreach (var kv in _lastChartData_LVA)
            {
                float sweep = 360f * (kv.Value / (float)total); // угол сектора
                var color = ChangeBrightness(_chartColor_LVA, 1f - (i * 0.1f)); // чуть меняем яркость для разных секторов
                using var sectorBrush = new SolidBrush(color);
                g.FillPie(sectorBrush, plot, startAngle, sweep); // рисуем сектор
                g.DrawPie(pen, plot, startAngle, sweep); // рисуем контур

                // Подпись категории рядом
                var cx = plot.Left + plot.Width / 2; var cy = plot.Top + plot.Height / 2; // центр
                double mid = (startAngle + sweep / 2) * Math.PI / 180.0; // средний угол
                int lx = cx + (int)(Math.Cos(mid) * (plot.Width / 2 + 10)); // X подписи
                int ly = cy + (int)(Math.Sin(mid) * (plot.Height / 2 + 10)); // Y подписи
                TextRenderer.DrawText(g, $"{kv.Key} ({kv.Value})", panelChart_LVA.Font, new Point(lx, ly), Color.Black);

                startAngle += sweep; // следующий сектор
                i++;
            }
        }

        // Линейный график (ломаная по количеству типов)
        private void DrawLineChart(Graphics g, Rectangle rect)
        {
            int margin = 30; var plot = Rectangle.Inflate(rect, -margin, -margin); // область графика
            var ordered = _lastChartData_LVA.OrderBy(kv => kv.Key).ToList(); // сортируем категории по алфавиту
            int n = ordered.Count; int max = ordered.Max(k => k.Value); if (max == 0) max = 1; // максимум
            using var pen = new Pen(_chartColor_LVA, 2); // перо линии
            using var axisPen = new Pen(Color.Black); g.DrawRectangle(axisPen, plot); // рамка

            // Рисуем отрезки между точками
            for (int i = 0; i < n - 1; i++)
            {
                int x1 = plot.Left + (int)((i / (double)(n - 1)) * plot.Width);
                int y1 = plot.Bottom - (int)(ordered[i].Value / (double)max * (plot.Height - 20));
                int x2 = plot.Left + (int)(((i + 1) / (double)(n - 1)) * plot.Width);
                int y2 = plot.Bottom - (int)(ordered[i + 1].Value / (double)max * (plot.Height - 20));
                g.DrawLine(pen, x1, y1, x2, y2);
            }

            // Подписи категорий снизу
            for (int i = 0; i < n; i++)
            {
                int x = plot.Left + (int)((i / (double)(n - 1)) * plot.Width);
                var labelRect = new Rectangle(x - 30, plot.Bottom + 2, 60, 18);
                TextRenderer.DrawText(g, ordered[i].Key, panelChart_LVA.Font, labelRect, Color.Black, TextFormatFlags.HorizontalCenter);
            }
        }

        // Помощник: изменить яркость цвета (множитель 0..1)
        private static Color ChangeBrightness(Color c, float factor)
        {
            int r = Math.Min(255, Math.Max(0, (int)(c.R * factor)));
            int g = Math.Min(255, Math.Max(0, (int)(c.G * factor)));
            int b = Math.Min(255, Math.Max(0, (int)(c.B * factor)));
            return Color.FromArgb(r, g, b);
        }

        // Обработка клика по панели диаграммы — если включена связка, фильтруем таблицу по категории
        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e); // стандартное поведение
            if (!checkBoxLinkFilter_LVA.Checked) return; // если связка выключена — выходим
            if (_chartType_LVA == "Столбики" && _lastChartData_LVA.Count > 0)
            {
                var rect = panelChart_LVA.ClientRectangle; // область панели
                int margin = 30; var plot = Rectangle.Inflate(rect, -margin, -margin); // область графика
                int n = _lastChartData_LVA.Count; int barWidth = Math.Max(10, plot.Width / (n * 2)); // ширина
                int index = (e.X - plot.Left) / (barWidth * 2); // индекс столбика по X
                index = Math.Min(Math.Max(0, index), n - 1); // ограничиваем
                var key = _lastChartData_LVA.Keys.ElementAt(index); // название категории
                comboBoxTypeFilter_LVA.SelectedItem = key; // устанавливаем фильтр по виду
            }
        }

        // Обновить список видов транспорта (для комбобокса)
        private void RefreshTypes_LVA()
        {
            // Берём все типы из маршрутов, убираем пустые, удаляем повторы и сортируем
            var types = _routes_LVA
                .Select(r => r.TransportType)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(s => s)
                .ToList();

            types.Insert(0, "Все"); // добавляем пункт "Все" в начало
            _bindingTypes_LVA.DataSource = types; // привязываем к комбобоксу
        }

        // Помощник: по колонке получаем ключ сортировки
        private string ColumnToSortKey(DataGridViewColumn col)
        {
            if (col.DataPropertyName == nameof(TransportRoute.TransportType)) return "transporttype"; // вид
            if (col.DataPropertyName == nameof(TransportRoute.RouteNumber)) return "routenumber"; // номер
            if (col.DataPropertyName == nameof(TransportRoute.IntroducedDate)) return "introduceddate"; // дата
            if (col.DataPropertyName == nameof(TransportRoute.StartStop)) return "startstop"; // начальная
            if (col.DataPropertyName == nameof(TransportRoute.EndStop)) return "endstop"; // конечная
            if (col.DataPropertyName == nameof(TransportRoute.TravelTimeMinutes)) return "traveltime"; // время
            return "transporttype"; // по умолчанию — вид
        }

        // Клик по заголовку колонки — меняем направление/поле сортировки
        private void DataGridViewRoutes_LVA_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            var col = dataGridViewRoutes_LVA.Columns[e.ColumnIndex]; // колонка по которой кликнули
            var key = ColumnToSortKey(col); // переводим в ключ

            // Если сортируем по той же колонке — меняем направление
            if (_lastSortKey_LVA == key) _sortAscending_LVA = !_sortAscending_LVA;
            else { _sortAscending_LVA = true; _lastSortKey_LVA = key; }

            ApplyFiltersAndRefresh_LVA(); // применяем сортировку
        }

        // Открыть файл CSV
        private void buttonOpen_LVA_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog(); // диалог открытия файла
            ofd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*"; // фильтр
            ofd.Title = "Открыть CSV файл"; // заголовок

            if (ofd.ShowDialog() == DialogResult.OK) // если пользователь выбрал файл
            {
                try
                {
                    _routes_LVA = _dataService.ReadCsv(ofd.FileName); // читаем CSV
                    _currentFile_LVA = ofd.FileName; // запоминаем путь
                    RefreshTypes_LVA(); // обновляем список видов
                    _lastSortKey_LVA = string.Empty; // сбрасываем сортировку
                    ApplyFiltersAndRefresh_LVA(); // показываем данные
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка чтения файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Сохранить в CSV
        private void buttonSave_LVA_Click(object? sender, EventArgs e)
        {
            // Если файл ещё не выбран — спрашиваем куда сохранить
            if (string.IsNullOrEmpty(_currentFile_LVA))
            {
                using var sfd = new SaveFileDialog(); // диалог сохранения
                sfd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                sfd.Title = "Сохранить CSV файл";
                if (sfd.ShowDialog() != DialogResult.OK) return; // если отмена — выходим
                _currentFile_LVA = sfd.FileName; // путь для сохранения
            }

            try
            {
                // Берём видимые данные в таблице или все, если таблица пустая
                var list = _bindingRoutes_LVA.DataSource as List<TransportRoute> ?? _routes_LVA;
                _dataService.WriteCsv(_currentFile_LVA!, list); // пишем CSV
                MessageBox.Show("Файл сохранен", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Добавить новую запись из полей ввода
        private void buttonAdd_LVA_Click(object? sender, EventArgs e)
        {
            // Простая валидация ввода
            if (string.IsNullOrWhiteSpace(textBoxType_LVA.Text) || string.IsNullOrWhiteSpace(textBoxNumber_LVA.Text))
            {
                MessageBox.Show("Введите вид транспорта и номер маршрута", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Формируем запись из полей
            var r = new TransportRoute();
            r.TransportType = textBoxType_LVA.Text.Trim(); // вид транспорта
            r.RouteNumber = textBoxNumber_LVA.Text.Trim(); // номер
            r.IntroducedDate = dateTimePickerEditDate_LVA.Value.Date; // дата
            r.StartStop = textBoxStart_LVA.Text.Trim(); // начальная остановка
            r.EndStop = textBoxEnd_LVA.Text.Trim(); // конечная остановка
            r.TravelTimeMinutes = (int)numericUpDownTime_LVA.Value; // время в пути
            r.Notes = textBoxNotes_LVA.Text.Trim(); // примечание

            _routes_LVA.Add(r); // добавляем в общий список
            RefreshTypes_LVA(); // обновляем виды (если новый вид)
            ApplyFiltersAndRefresh_LVA(); // показываем в таблице
        }

        // Удалить выбранную строку из таблицы
        private void buttonDelete_LVA_Click(object? sender, EventArgs e)
        {
            if (dataGridViewRoutes_LVA.CurrentRow == null) return; // если ничего не выбрано
            var item = dataGridViewRoutes_LVA.CurrentRow.DataBoundItem as TransportRoute; // берём объект из строки
            if (item == null) return;
            _routes_LVA.Remove(item); // удаляем из списка
            ApplyFiltersAndRefresh_LVA(); // обновляем таблицу
        }

        // Пункт меню — выход из программы
        private void menuExit_LVA_Click(object? sender, EventArgs e)
        {
            Close(); // закрываем форму
        }

        // О программе
        private void buttonAbout_LVA_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Городской транспорт. Вариант 14. Автор: Лаврентьев В.А.", "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Краткая инструкция
        private void buttonUserGuide_LVA_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("1) Откройте CSV. 2) Используйте фильтры и поиск. 3) Добавляйте/редактируйте записи. 4) Сохраните CSV.", "Руководство пользователя", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Горячие клавиши: Ctrl+O, Ctrl+S, Delete, F1
        private void FormMain_LVA_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.O) { buttonOpen_LVA_Click(sender, EventArgs.Empty); e.Handled = true; }
            else if (e.Control && e.KeyCode == Keys.S) { buttonSave_LVA_Click(sender, EventArgs.Empty); e.Handled = true; }
            else if (e.KeyCode == Keys.Delete) { buttonDelete_LVA_Click(sender, EventArgs.Empty); e.Handled = true; }
            else if (e.KeyCode == Keys.F1) { buttonUserGuide_LVA_Click(sender, EventArgs.Empty); e.Handled = true; }
        }

        // Сброс фильтров (кнопка на панели)
        private void buttonResetFilters_LVA_Click(object? sender, EventArgs e)
        {
            textBoxSearch_LVA.Text = string.Empty; // очистить поиск
            comboBoxTypeFilter_LVA.SelectedIndex = -1; // снять выбор типа
            checkBoxFrom_LVA.Checked = false; // снять дату ОТ
            checkBoxTo_LVA.Checked = false; // снять дату ДО
            checkBoxMin_LVA.Checked = false; // снять минимум
            checkBoxMax_LVA.Checked = false; // снять максимум
            numericUpDownMin_LVA.Value = 0; // ноль
            numericUpDownMax_LVA.Value = 0; // ноль
            _lastSortKey_LVA = string.Empty; // сброс сортировки
            _sortAscending_LVA = true; // по умолчанию
            ApplyFiltersAndRefresh_LVA(); // обновить
        }

        // Этот метод нужен дизайнеру: он указан в FormMain.Designer.cs
        // Он вызывается, когда меняется значение в поле даты "От даты"
        private void dateTimePickerFrom_LVA_ValueChanged(object? sender, EventArgs e)
        {
            ApplyFiltersAndRefresh_LVA(); // пересчитываем фильтры и обновляем таблицу
        }

        // Смена типа диаграммы из комбобокса
        private void comboBoxChartType_LVA_SelectedIndexChanged(object? sender, EventArgs e)
        {
            _chartType_LVA = (comboBoxChartType_LVA.SelectedItem as string) ?? "Столбики"; // запоминаем тип
            panelChart_LVA.Invalidate(); // перерисовать
        }

        // Выбор цвета диаграммы через ColorDialog
        private void buttonChartColor_LVA_Click(object? sender, EventArgs e)
        {
            using var cd = new ColorDialog(); // диалог выбора цвета
            cd.Color = _chartColor_LVA; // текущий цвет
            if (cd.ShowDialog() == DialogResult.OK) // если пользователь выбрал
            {
                _chartColor_LVA = cd.Color; // запоминаем
                panelChart_LVA.Invalidate(); // перерисовать диаграмму
            }
        }

        // Экспорт диаграммы в PNG
        private void buttonChartExport_LVA_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog(); // диалог сохранения
            sfd.Filter = "PNG Image (*.png)|*.png"; // фильтр
            sfd.Title = "Сохранить диаграмму"; // заголовок
            if (sfd.ShowDialog() != DialogResult.OK) return; // отмена

            using var bmp = new Bitmap(panelChart_LVA.Width, panelChart_LVA.Height); // создаём картинку размера панели
            panelChart_LVA.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height)); // рисуем панель в картинку
            bmp.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png); // сохраняем PNG
            MessageBox.Show("Диаграмма сохранена", "PNG", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Генерация простых демо-данных (50 записей)
        private void buttonDemoData_LVA_Click(object? sender, EventArgs e)
        {
            var rnd = new Random(); // генератор
            string[] types = { "Автобус", "Трамвай", "Троллейбус" }; // виды
            string[] stops = { "Центр", "Вокзал", "Парк", "Школа", "Площадь" }; // остановки

            var list = new List<TransportRoute>(); // будущий список
            for (int i = 0; i < 50; i++)
            {
                var t = types[rnd.Next(types.Length)];
                var num = rnd.Next(1, 50).ToString();
                var date = DateTime.Today.AddDays(-rnd.Next(0, 365));
                var start = stops[rnd.Next(stops.Length)];
                var end = stops[rnd.Next(stops.Length)];
                var minutes = rnd.Next(5, 90);
                var notes = rnd.NextDouble() < 0.2 ? "Часы пик" : string.Empty;

                list.Add(new TransportRoute
                {
                    TransportType = t,
                    RouteNumber = num,
                    IntroducedDate = date,
                    StartStop = start,
                    EndStop = end,
                    TravelTimeMinutes = minutes,
                    Notes = notes
                });
            }

            _routes_LVA = list; // заменяем текущие маршруты
            RefreshTypes_LVA(); // обновляем список типов
            _lastSortKey_LVA = string.Empty; // сбрасываем сортировку
            ApplyFiltersAndRefresh_LVA(); // показываем данные
        }

        // Включение/выключение тепловой окраски строк в таблице
        private void checkBoxHeatmapRows_LVA_CheckedChanged(object? sender, EventArgs e)
        {
            if (checkBoxHeatmapRows_LVA.Checked)
                dataGridViewRoutes_LVA.CellFormatting += DataGridViewRoutes_LVA_CellFormatting; // включаем
            else
                dataGridViewRoutes_LVA.CellFormatting -= DataGridViewRoutes_LVA_CellFormatting; // выключаем
            dataGridViewRoutes_LVA.Invalidate(); // перерисовать
        }

        // Раскраска строк: чем больше время в пути — тем "краснее" фон
        private void DataGridViewRoutes_LVA_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridViewRoutes_LVA.Rows[e.RowIndex].DataBoundItem is TransportRoute r)
            {
                double v = Math.Min(1.0, Math.Max(0.0, r.TravelTimeMinutes / 90.0)); // нормируем 0..1
                int red = (int)(255 * v);
                int green = (int)(255 * (1 - v));
                var color = Color.FromArgb(255, red, green, 0); // фон строки (градиент от зелёного к красному)
                dataGridViewRoutes_LVA.Rows[e.RowIndex].DefaultCellStyle.BackColor = color;
            }
        }
    }
}
