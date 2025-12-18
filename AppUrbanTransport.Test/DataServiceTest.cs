using System; 
using System.IO; 
using System.Linq; 
using AppUrbanTransport.Lib; 

namespace AppUrbanTransport.Test
{
    [TestClass] // атрибут MSTest: класс содержит тесты
    public sealed class DataServiceTest
    {
        [TestMethod] // атрибут MSTest: это один тест
        public void ReadWriteCsvAndStats_Work()
        {
            var ds = new DataService(); // создаём сервис

            // Готовим 2 маршрута для проверки
            var routes = new[]
            {
                new TransportRoute{ TransportType="Автобус", RouteNumber="12", IntroducedDate=new DateTime(2020,1,1), StartStop="А", EndStop="Б", TravelTimeMinutes=30, Notes="" },
                new TransportRoute{ TransportType="Трамвай", RouteNumber="5", IntroducedDate=new DateTime(2019,5,2), StartStop="В", EndStop="Г", TravelTimeMinutes=40, Notes="Льготный" },
            };

            var tmp = Path.GetTempFileName(); // создаём временный файл
            ds.WriteCsv(tmp, routes, includeHeader:true); // пишем CSV
            var read = ds.ReadCsv(tmp); // читаем назад из файла

            Assert.AreEqual(2, read.Count); // проверяем что прочитали 2 строки

            var s = ds.Stats(read); // считаем статистику
            Assert.AreEqual(2, s.Count); // количество
            Assert.AreEqual(70, s.SumMinutes); // сумма
            Assert.AreEqual(30, s.MinMinutes); // минимум
            Assert.AreEqual(40, s.MaxMinutes); // максимум
            Assert.IsTrue(s.AverageMinutes >= 34.9 && s.AverageMinutes <= 35.1); // среднее примерно 35
        }

        [TestMethod] // ещё один тест: фильтры/поиск/сортировка
        public void SearchFilterSort_Work()
        {
            var ds = new DataService(); // сервис

            // Три маршрута для проверки
            var list = new[]
            {
                new TransportRoute{ TransportType="Автобус", RouteNumber="1", IntroducedDate=new DateTime(2020,1,1), StartStop="А", EndStop="Б", TravelTimeMinutes=10 },
                new TransportRoute{ TransportType="Автобус", RouteNumber="2", IntroducedDate=new DateTime(2021,1,1), StartStop="Б", EndStop="В", TravelTimeMinutes=20 },
                new TransportRoute{ TransportType="Трамвай", RouteNumber="5", IntroducedDate=new DateTime(2019,1,1), StartStop="Г", EndStop="Д", TravelTimeMinutes=30 },
            };

            var filteredType = ds.FilterByType(list, "Автобус").ToList(); // фильтр по типу
            Assert.AreEqual(2, filteredType.Count); // должно быть 2

            var ranged = ds.FilterByDateRange(list, new DateTime(2020,1,1), new DateTime(2020,12,31)).ToList(); // по дате
            Assert.AreEqual(1, ranged.Count); // только одна запись из 2020 года

            var time = ds.FilterByTravelTime(list, 15, 25).ToList(); // по времени 15..25
            Assert.AreEqual(1, time.Count); // одна запись с 20 мин

            var search = ds.Search(list, "5").ToList(); // поиск по строке "5" (номер маршрута 5)
            Assert.AreEqual(1, search.Count); // одна запись

            var sortedDesc = ds.Sort(list, "traveltime", ascending:false).ToList(); // сортировка по времени по убыванию
            Assert.AreEqual(30, sortedDesc[0].TravelTimeMinutes); // первая — 30
            Assert.AreEqual(10, sortedDesc[^1].TravelTimeMinutes); // последняя — 10
        }
    }
}
