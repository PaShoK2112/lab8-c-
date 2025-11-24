using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Reflection.Emit;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public interface IDisplayable
        {
            string DisplayInfo();
        }

        public interface ISavable
        {
            void Save();
            void Load();
        }

        public class Car : IDisplayable, ISavable
        {
            public int Id { get; set; }
            public string Model { get; set; }
            public string Type { get; set; }
            public string Manufacturer { get; set; }
            public short Year { get; set; }

            public Car(int id, string model, string type, string manufacturer, short year)
            {
                Id = id;
                Model = model;
                Type = type;
                Manufacturer = manufacturer;
                Year = year;
            }

            // Реалізація IDisplayable
            public string DisplayInfo()
            {
                return $"Машина №{Id}: {Model} | Тип: {Type} | Виробник: {Manufacturer} | Рік: {Year}";
            }

            // Реалізація ISavable
            public void Save()
            {
                MessageBox.Show($"Машину '{Model}' збережено!");
            }

            public void Load()
            {
                Console.WriteLine($"Завантажено: {Model}");
            }

            public override string ToString() => DisplayInfo();
        }
        public class CarCollection : IEnumerable<Car>
        {
            private Car[] items;
            private int count = 0;

            public int Capacity => items.Length;
            public int Count => count;

            public CarCollection(int capacity)
            {
                if (capacity <= 0) throw new ArgumentException("Місткість має бути > 0");
                items = new Car[capacity];
            }

            // Додати нову машину
            public void Add(Car car)
            {
                if (count >= items.Length) throw new InvalidOperationException("Колекція переповнена");
                items[count++] = car;
            }

            // Індексатор
            public Car this[int index]
            {
                get
                {
                    if (index < 0 || index >= count) throw new IndexOutOfRangeException();
                    return items[index];
                }
                set
                {
                    if (index < 0 || index >= count) throw new IndexOutOfRangeException();
                    items[index] = value;
                }
            }

            // Повертає власний енумератор
            public IEnumerator<Car> GetEnumerator()
            {
                return new CarEnumerator(this);
            }

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

            // Для доступу з енумератора
            internal Car GetAt(int index) => items[index];
            internal int GetCount() => count;
        }
        public class CarEnumerator : IEnumerator<Car>
        {
            private CarCollection collection;
            private int position = -1;

            public CarEnumerator(CarCollection collection)
            {
                this.collection = collection;
            }

            public Car Current
            {
                get
                {
                    if (position < 0 || position >= collection.GetCount())
                        throw new InvalidOperationException();
                    return collection.GetAt(position);
                }
            }

            object IEnumerator.Current => Current;

            public bool MoveNext()
            {
                position++;
                return position < collection.GetCount();
            }

            public void Reset()
            {
                position = -1;
            }

            public void Dispose() { }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string result = "";

            CarCollection cars = new CarCollection(5);
            cars.Add(new Car(1, "BMW M5", "Седан", "BMW", 2021));
            cars.Add(new Car(2, "Audi A4", "Седан", "Audi", 2019));
            cars.Add(new Car(3, "Toyota Supra", "Купе", "Toyota", 2020));
            cars.Add(new Car(4, "Mercedes G63", "Позашляховик", "Mercedes-Benz", 2022));

            result += "Перелік машин:\n\n";
            foreach (Car c in cars)
            {
                result += c.DisplayInfo() + "\n";
            }

            label1.Text = result;
        }
    }
}
