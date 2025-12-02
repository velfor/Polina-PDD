// Form1.cs
using System;
using System.Windows.Forms;

namespace Polina_PDD
{
    // Класс для представления нарушения ПДД
    public class Violation
    {
        public string Date;
        public string Time;
        public string Type;
        public double Fine;
        public bool IsPaid;

        public Violation(string date, string time, string type, double fine)
        {
            Date = date;
            Time = time;
            Type = type;
            Fine = fine;
            IsPaid = false;
        }

        public void Pay()
        {
            IsPaid = true;
        }
    }

    // Класс для представления автомашины (изменён метод GetInfo: используем Environment.NewLine для корректных переходов на новую строку в WinForms).
    public class Car
    {
        public string LicensePlate;
        public string Owner;
        private Violation[] violations;  // Остаётся приватным для инкапсуляции
        public int ViolationCount;
        private const int MaxViolations = 10;

        // Константа для отступа (4 пробела).
        private const string Indent = "    ";

        public Car(string licensePlate, string owner)
        {
            LicensePlate = licensePlate;
            Owner = owner;
            violations = new Violation[MaxViolations];
            ViolationCount = 0;
        }

        public bool AddViolation(Violation violation)
        {
            if (ViolationCount >= MaxViolations)
            {
                return false;
            }
            violations[ViolationCount] = violation;
            ViolationCount++;
            return true;
        }

        public bool AllFinesPaid()
        {
            for (int i = 0; i < ViolationCount; i++)
            {
                if (!violations[i].IsPaid)
                {
                    return false;
                }
            }
            return true;
        }

        // Метод: оплачивает все штрафы для этой машины.
        public void PayAll()
        {
            for (int i = 0; i < ViolationCount; i++)
            {
                violations[i].Pay();
            }
        }

        public string GetInfo()
        {
            string info = $"{LicensePlate}{Environment.NewLine}";  // Номер машины без отступа + новая строка
            info += $"{Indent}Владелец: {Owner}{Environment.NewLine}";  // Отступ + владелец + новая строка
            info += $"{Indent}Нарушения:{Environment.NewLine}";  // Отступ + "Нарушения" + новая строка
            for (int i = 0; i < ViolationCount; i++)
            {
                var v = violations[i];
                string paidStatus = v.IsPaid ? "Оплачен" : "Не оплачен";
                info += $"{Indent}{Indent}- Дата: {v.Date}, Время: {v.Time}, Вид: {v.Type}, Штраф: {v.Fine}, Статус: {paidStatus}{Environment.NewLine}";  // Двойной отступ + нарушение + новая строка
            }
            return info;
        }
    }

    // Класс для базы данных
    public class TrafficDatabase
    {
        private Car[] cars;
        public int CarCount;
        private const int MaxCars = 20;

        public TrafficDatabase()
        {
            cars = new Car[MaxCars];
            CarCount = 0;

            // Инициализация начальных данных: добавляем несколько машин с нарушениями.
            // Машина 1: A123BC, Иванов И.И., 2 нарушения
            Car car1 = new Car("A123BC", "Иванов И.И.");
            Violation v1_1 = new Violation("01.11.2025", "14:30", "Превышение скорости", 5000.0);
            Violation v1_2 = new Violation("15.11.2025", "09:45", "Неправильная парковка", 2000.0);
            car1.AddViolation(v1_1);
            car1.AddViolation(v1_2);
            AddCar(car1);

            // Машина 2: B456DE, Петрова А.А., 1 нарушение
            Car car2 = new Car("B456DE", "Петрова А.А.");
            Violation v2_1 = new Violation("20.11.2025", "16:20", "Проезд на красный свет", 3000.0);
            car2.AddViolation(v2_1);
            AddCar(car2);

            // Машина 3: C789FG, Сидоров К.К., 3 нарушения
            Car car3 = new Car("C789FG", "Сидоров К.К.");
            Violation v3_1 = new Violation("05.11.2025", "11:00", "Превышение скорости", 5000.0);
            Violation v3_2 = new Violation("10.11.2025", "13:15", "Неправильная парковка", 2000.0);
            Violation v3_3 = new Violation("25.11.2025", "18:50", "Не пристегнутый ремень", 1000.0);
            car3.AddViolation(v3_1);
            car3.AddViolation(v3_2);
            car3.AddViolation(v3_3);
            AddCar(car3);
        }

        public bool AddCar(Car car)
        {
            if (CarCount >= MaxCars)
            {
                return false;
            }
            cars[CarCount] = car;
            CarCount++;
            return true;
        }

        private int FindCarIndex(string licensePlate)
        {
            for (int i = 0; i < CarCount; i++)
            {
                if (cars[i].LicensePlate == licensePlate)
                {
                    return i;
                }
            }
            return -1;
        }

        public bool AddViolationToCar(string licensePlate, Violation violation, string owner)
        {
            int index = FindCarIndex(licensePlate);
            if (index == -1)
            {
                // Если машины нет, создаём новую
                Car newCar = new Car(licensePlate, owner);
                if (!AddCar(newCar))
                {
                    return false;
                }
                return newCar.AddViolation(violation);
            }
            return cars[index].AddViolation(violation);
        }

        public void PayAllFines(string licensePlate)
        {
            int index = FindCarIndex(licensePlate);
            if (index == -1) return;
            Car car = cars[index];
            car.PayAll();  // Вызываем метод PayAll из класса Car
            RemoveCar(index);
        }

        private void RemoveCar(int index)
        {
            for (int i = index; i < CarCount - 1; i++)
            {
                cars[i] = cars[i + 1];
            }
            cars[CarCount - 1] = null;
            CarCount--;
        }

        // Метод для получения информации о конкретной машине
        public string GetCarInfo(string licensePlate)
        {
            int index = FindCarIndex(licensePlate);
            if (index == -1) return null;
            return cars[index].GetInfo();
        }

        // Метод для получения всей базы, отсортированной по номерам машин
        public string GetAllInfoSorted()
        {
            // Копируем массив для сортировки
            Car[] sortedCars = new Car[CarCount];
            for (int i = 0; i < CarCount; i++)
            {
                sortedCars[i] = cars[i];
            }

            // Сортировка пузырьком по LicensePlate (строковая сортировка)
            for (int i = 0; i < CarCount - 1; i++)
            {
                for (int j = 0; j < CarCount - i - 1; j++)
                {
                    if (string.Compare(sortedCars[j].LicensePlate, sortedCars[j + 1].LicensePlate) > 0)
                    {
                        Car temp = sortedCars[j];
                        sortedCars[j] = sortedCars[j + 1];
                        sortedCars[j + 1] = temp;
                    }
                }
            }

            // Формируем строку
            string info = "";
            for (int i = 0; i < CarCount; i++)
            {
                info += sortedCars[i].GetInfo() + Environment.NewLine;  // Добавляем новую строку между машинами
            }
            return info;
        }
    }

    public partial class Form1 : Form
    {
        private TrafficDatabase db = new TrafficDatabase();

        public Form1()
        {
            InitializeComponent();
            UpdateDisplay();
        }

        // Обработчик кнопки "Найти"
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string license = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(license))
            {
                MessageBox.Show("Введите номер машины для поиска.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string info = db.GetCarInfo(license);
            if (info == null)
            {
                MessageBox.Show("Машина не найдена.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDisplay.Text = "";
                btnPayAll.Enabled = false;
            }
            else
            {
                txtDisplay.Text = info;
                btnPayAll.Enabled = true;
            }
        }

        // Обработчик кнопки "Ввести информацию"
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string license = txtLicense.Text.Trim();
            string owner = txtOwner.Text.Trim();
            string date = txtDate.Text.Trim();
            string time = txtTime.Text.Trim();
            string type = txtType.Text.Trim();
            string fineStr = txtFine.Text.Trim();

            if (string.IsNullOrEmpty(license) || string.IsNullOrEmpty(owner) || string.IsNullOrEmpty(date) ||
                string.IsNullOrEmpty(time) || string.IsNullOrEmpty(type) || string.IsNullOrEmpty(fineStr))
            {
                MessageBox.Show("Заполните все поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double fine;
            if (!double.TryParse(fineStr, out fine))
            {
                MessageBox.Show("Штраф должен быть числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Violation violation = new Violation(date, time, type, fine);
            bool added = db.AddViolationToCar(license, violation, owner);
            if (!added)
            {
                MessageBox.Show("Не удалось добавить (лимит превышен).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Очищаем поля ввода
            ClearInputFields();

            // Обновляем отображение (все записи)
            UpdateDisplay();

            MessageBox.Show("Информация добавлена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Обработчик кнопки "Пометить что все штрафы оплачены"
        private void BtnPayAll_Click(object sender, EventArgs e)
        {
            string license = txtSearch.Text.Trim();
            db.PayAllFines(license);

            // Очищаем поля и отображение
            txtSearch.Text = "";
            ClearInputFields();
            txtDisplay.Text = "";
            btnPayAll.Enabled = false;

            // Обновляем отображение (все записи)
            UpdateDisplay();
        }

        // Метод для обновления отображения всех записей
        private void UpdateDisplay()
        {
            txtDisplay.Text = db.GetAllInfoSorted();
        }

        // Метод для очистки полей ввода
        private void ClearInputFields()
        {
            txtLicense.Text = "";
            txtOwner.Text = "";
            txtDate.Text = "";
            txtTime.Text = "";
            txtType.Text = "";
            txtFine.Text = "";
        }
    }
}