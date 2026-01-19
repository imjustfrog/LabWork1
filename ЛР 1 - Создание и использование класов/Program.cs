using System;

namespace ЛР_1___Создание_и_использование_класов
{
    internal class Program
    {
        static void Main()
        {
            // Создание объекта Computer
            Computer myComputer = new Computer
            {
                // Задание значений полям объекта
                inventoryNumber = 123345,
                cpuFrequency = 1.5,
                hddVolume = 400
            };

            // Вызов метода для отображения данных о компьютере
            myComputer.Show();

            // Вызов метода расчета стоимости внешней памяти
            // и вывод результата на экран
            double costPerGB = 100; // стоимость за гигабайт в условных единицах
            double totalCost = myComputer.CalculateStorageCost(costPerGB);
            Console.WriteLine($"Стоимость внешней памяти при цене {costPerGB} рублей за ГБ: {totalCost} рублей");

            Console.ReadKey();
        }
    }

    class Computer
    {
        // Открытые поля для хранения данных
        public int inventoryNumber;     // инвентарный номер
        public double cpuFrequency;     // частота процессора (в ГГц)
        public int hddVolume;           // объем жесткого диска (в ГБ)

        // Метод для отображения данных о компьютере
        public void Show()
        {
            Console.WriteLine("Данные о компьютере");
            Console.WriteLine($"Инвентарный номер: {inventoryNumber}");
            Console.WriteLine($"Частота процессора: {cpuFrequency} ГГц");
            Console.WriteLine($"Объем жесткого диска: {hddVolume} ГБ\n");
        }

        // Метод расчета стоимости внешней памяти
        public double CalculateStorageCost(double pricePerGB)
        {
            // Стоимость = объем диска * цена за гигабайт
            return hddVolume * pricePerGB;
        }
    }
}
