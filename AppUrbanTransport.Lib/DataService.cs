using System; 
using System.Collections.Generic; 
using System.IO; 
using System.Linq; 

namespace AppUrbanTransport.Lib
{
    // Модель данных: один маршрут транспорта
    public class TransportRoute
    {
        public string TransportType { get; set; } = string.Empty; // вид транспорта (Автобус, Трамвай)
        public string RouteNumber { get; set; } = string.Empty; // номер маршрута
        public DateTime IntroducedDate { get; set; } // дата введения
        public string StartStop { get; set; } = string.Empty; // начальная остановка
        public string EndStop { get; set; } = string.Empty; // конечная остановка
        public int TravelTimeMinutes { get; set; } // время в пути (мин)
        public string Notes { get; set; } = string.Empty; // примечание
    }

    // Сервис работы с данными: чтение/запись CSV, фильтры, поиск, сортировка, статистика
    public class DataService
    {
        private const string DateFormat = "yyyy-MM-dd"; // формат даты для CSV

        // Читаем CSV из файла и получаем список маршрутов
        public List<TransportRoute> ReadCsv(string path)
        {
            var result = new List<TransportRoute>(); // итоговый список
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Path is empty", nameof(path)); // проверка пути
            if (!File.Exists(path)) throw new FileNotFoundException("CSV file not found", path); // файл не найден

            using var reader = new StreamReader(path); // открываем файл на чтение
            string? header = reader.ReadLine(); // читаем первую строку (возможно заголовок)

            // Проверяем, есть ли заголовок. Если нет — возвращаемся к началу
            if (!string.IsNullOrEmpty(header))
            {
                var h = header.Split(';'); // разбиваем по ;
                bool looksLikeHeader = h.Length >= 7 && h[0].Contains("вид", StringComparison.OrdinalIgnoreCase); // простая проверка
                if (!looksLikeHeader)
                {
                    reader.BaseStream.Seek(0, SeekOrigin.Begin); // перемещаемся в начало
                    reader.DiscardBufferedData(); // сбрасываем буфер
                }
            }

            // Читаем построчно до конца файла
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine(); // строка
                if (string.IsNullOrWhiteSpace(line)) continue; // пропускаем пустые
                var parts = line.Split(';'); // разбиваем по ;
                if (parts.Length < 7) continue; // если мало столбцов — пропускаем

                // Формируем объект маршрута из столбцов
                var route = new TransportRoute
                {
                    TransportType = parts[0].Trim(),
                    RouteNumber = parts[1].Trim(),
                    IntroducedDate = ParseDate(parts[2].Trim()),
                    StartStop = parts[3].Trim(),
                    EndStop = parts[4].Trim(),
                    TravelTimeMinutes = ParseInt(parts[5].Trim()),
                    Notes = parts[6].Trim(),
                };
                result.Add(route); // добавляем в итоговый список
            }

            return result; // возвращаем список
        }

        // Записываем список маршрутов в CSV файл
        public void WriteCsv(string path, IEnumerable<TransportRoute> routes, bool includeHeader = true)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Path is empty", nameof(path)); // проверка пути
            if (routes is null) throw new ArgumentNullException(nameof(routes)); // проверка аргумента

            using var writer = new StreamWriter(path, false, new System.Text.UTF8Encoding(true)); // открываем файл на запись (UTF-8 + BOM)
            if (includeHeader)
            {
                // пишем заголовок колонок
                writer.WriteLine("вид транспорта;номер маршрута;дата введения;начальная остановка;конечная остановка;время в пути;примечание");
            }
            foreach (var r in routes) // идём по всем маршрутам
            {
                var date = r.IntroducedDate == default ? string.Empty : r.IntroducedDate.ToString(DateFormat); // дата в формате
                // собираем строку CSV и пишем
                writer.WriteLine(string.Join(';', new[]
                {
                    Escape(r.TransportType),
                    Escape(r.RouteNumber),
                    date,
                    Escape(r.StartStop),
                    Escape(r.EndStop),
                    r.TravelTimeMinutes.ToString(),
                    Escape(r.Notes)
                }));
            }
        }

        // Поиск по всем полям (если query пустой — возвращаем исходный список)
        public IEnumerable<TransportRoute> Search(IEnumerable<TransportRoute> routes, string query)
        {
            if (routes is null) throw new ArgumentNullException(nameof(routes)); // проверка
            if (string.IsNullOrWhiteSpace(query)) return routes; // пустой запрос — ничего не фильтруем
            query = query.Trim(); // убираем пробелы

            // проверяем в каждом поле, содержит ли оно подстроку
            return routes.Where(r =>
                Contains(r.TransportType, query) ||
                Contains(r.RouteNumber, query) ||
                Contains(r.StartStop, query) ||
                Contains(r.EndStop, query) ||
                Contains(r.Notes, query) ||
                r.TravelTimeMinutes.ToString().Contains(query, StringComparison.OrdinalIgnoreCase) ||
                r.IntroducedDate.ToString(DateFormat).Contains(query, StringComparison.OrdinalIgnoreCase)
            );
        }

        // Фильтр по виду транспорта
        public IEnumerable<TransportRoute> FilterByType(IEnumerable<TransportRoute> routes, string? type)
        {
            if (routes is null) throw new ArgumentNullException(nameof(routes));
            if (string.IsNullOrWhiteSpace(type)) return routes; // если тип не указан — ничего не фильтруем
            return routes.Where(r => string.Equals(r.TransportType, type, StringComparison.OrdinalIgnoreCase)); // сравниваем без учёта регистра
        }

        // Фильтр по диапазону дат (from/to могут быть null)
        public IEnumerable<TransportRoute> FilterByDateRange(IEnumerable<TransportRoute> routes, DateTime? from, DateTime? to)
        {
            if (routes is null) throw new ArgumentNullException(nameof(routes));
            return routes.Where(r =>
            {
                var d = r.IntroducedDate.Date; // дата из записи
                if (from.HasValue && d < from.Value.Date) return false; // если меньше "от"
                if (to.HasValue && d > to.Value.Date) return false; // если больше "до"
                return true; // подходит
            });
        }

        // Фильтр по времени в пути (мин/макс могут быть null)
        public IEnumerable<TransportRoute> FilterByTravelTime(IEnumerable<TransportRoute> routes, int? minMinutes, int? maxMinutes)
        {
            if (routes is null) throw new ArgumentNullException(nameof(routes));
            return routes.Where(r =>
            {
                var t = r.TravelTimeMinutes; // берём время
                if (minMinutes.HasValue && t < minMinutes.Value) return false; // меньше минимума
                if (maxMinutes.HasValue && t > maxMinutes.Value) return false; // больше максимума
                return true; // подходит
            });
        }

        // Сортировка по ключу (имя поля) и направлению (ascending)
        public IEnumerable<TransportRoute> Sort(IEnumerable<TransportRoute> routes, string key, bool ascending = true)
        {
            if (routes is null) throw new ArgumentNullException(nameof(routes));
            key = key?.ToLower() ?? string.Empty; // приводим ключ к нижнему регистру

            // Выбираем поле для сортировки
            IOrderedEnumerable<TransportRoute> ordered = key switch
            {
                "type" or "transporttype" => ascending ? routes.OrderBy(r => r.TransportType) : routes.OrderByDescending(r => r.TransportType),
                "number" or "routenumber" => ascending ? routes.OrderBy(r => r.RouteNumber) : routes.OrderByDescending(r => r.RouteNumber),
                "date" or "introduceddate" => ascending ? routes.OrderBy(r => r.IntroducedDate) : routes.OrderByDescending(r => r.IntroducedDate),
                "start" or "startstop" => ascending ? routes.OrderBy(r => r.StartStop) : routes.OrderByDescending(r => r.StartStop),
                "end" or "endstop" => ascending ? routes.OrderBy(r => r.EndStop) : routes.OrderByDescending(r => r.EndStop),
                "time" or "traveltime" => ascending ? routes.OrderBy(r => r.TravelTimeMinutes) : routes.OrderByDescending(r => r.TravelTimeMinutes),
                _ => ascending ? routes.OrderBy(r => r.TransportType).ThenBy(r => r.RouteNumber)
                               : routes.OrderByDescending(r => r.TransportType).ThenByDescending(r => r.RouteNumber)
            };

            return ordered; // возвращаем отсортированный перечислимый набор
        }

        // Простой подсчёт статистики: количество, сумма, среднее, минимум, максимум
        public (int Count, int SumMinutes, double AverageMinutes, int MinMinutes, int MaxMinutes) Stats(IEnumerable<TransportRoute> routes)
        {
            if (routes is null) throw new ArgumentNullException(nameof(routes));
            var list = routes.ToList(); // материализуем в список
            if (list.Count == 0) return (0, 0, 0, 0, 0); // если пусто — возвращаем нули

            int count = list.Count; // сколько записей
            int sum = list.Sum(r => r.TravelTimeMinutes); // сумма времени
            int min = list.Min(r => r.TravelTimeMinutes); // минимум
            int max = list.Max(r => r.TravelTimeMinutes); // максимум
            double avg = count > 0 ? sum / (double)count : 0; // среднее
            return (count, sum, avg, min, max); // кортеж с результатами
        }

        // Группировка: сколько маршрутов каждого вида
        public Dictionary<string, int> CountByType(IEnumerable<TransportRoute> routes)
        {
            if (routes is null) throw new ArgumentNullException(nameof(routes));
            return routes
                .GroupBy(r => string.IsNullOrWhiteSpace(r.TransportType) ? "(не указан)" : r.TransportType) // если тип пуст — пишем (не указан)
                .ToDictionary(g => g.Key, g => g.Count()); // превращаем в словарь: тип -> количество
        }

        // Вспомогательные методы ниже
        private static bool Contains(string? src, string query) => !string.IsNullOrEmpty(src) && src.Contains(query, StringComparison.OrdinalIgnoreCase); // проверка подстроки
        private static int ParseInt(string s) => int.TryParse(s, out var v) ? v : 0; // парсим число или 0
        private static DateTime ParseDate(string s)
        {
            // пробуем обычный формат или точный формат yyyy-MM-dd
            if (DateTime.TryParse(s, out var d)) return d.Date;
            if (DateTime.TryParseExact(s, DateFormat, null, System.Globalization.DateTimeStyles.None, out d)) return d.Date;
            return default; // если не получилось — дата по умолчанию
        }
        private static string Escape(string? s)
        {
            // простая экранизация: заменяем ; и переносы строк
            if (string.IsNullOrEmpty(s)) return string.Empty;
            return s.Replace(";", ",").Replace("\r", " ").Replace("\n", " ").Trim();
        }
    }
}
