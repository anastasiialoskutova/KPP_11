using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1 
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class Car
        {
            public int CurrentSpeed { get; set; }
            public int MaxSpeed { get; set; }
            public string PetName { get; set; }

            private bool carIsDead;
            static public double distance = 0; // Додано статичне поле для пробігу

            // Конструктор за замовчуванням
            public Car()
            {
                MaxSpeed = 100;
            }

            // Конструктор з параметрами
            public Car(string name, int maxSp, int currSp)
            {
                MaxSpeed = maxSp;
                CurrentSpeed = currSp;
                PetName = name;
            }

            // Оголошення делегата
            public delegate void CarEngineHandler(string msgForCaller);

            // Оголошення змінної делегата
            CarEngineHandler listOfHandlers;

            // Реєстрація делегата: використовуємо += для багатоадресності
            public void RegisterWithCarEngine(CarEngineHandler metodToCall)
            {
                listOfHandlers += metodToCall;
            }

            public void Accelerate(int delta)
            {
                if (carIsDead)
                {
                    // Якщо авто зламалося
                    if (listOfHandlers != null)
                        listOfHandlers("Автомобіль зламався і не реагує на прискорення.");
                }
                else
                {
                    // Обчислення пробігу: вважаємо, що кожен виклик Accelerate - це 0.16 години (приблизно 10 хвилин)
                    distance += CurrentSpeed * 0.16;
                    CurrentSpeed += delta;

                    // Перевіряємо, чи не занадто велика швидкість
                    // (MaxSpeed - CurrentSpeed <= 10) - спрацює, коли швидкість 90 -> 100 або 80 -> 90.
                    // Згідно з методичкою, спрацьовує на 80 -> 90.
                    if ((MaxSpeed - CurrentSpeed <= 10) && (CurrentSpeed < MaxSpeed) && listOfHandlers != null)
                    {
                        listOfHandlers("Увага! Занадто велика швидкість!");
                    }
                    else
                    {
                        if (CurrentSpeed >= MaxSpeed)
                        {
                            carIsDead = true;
                            if (listOfHandlers != null)
                                listOfHandlers("Двигун перегорів. Автомобіль зламався.");
                        }
                        else
                        {
                            if (listOfHandlers != null)
                                listOfHandlers("Поточна швидкість=" + CurrentSpeed.ToString());
                        }
                    }
                }
            }
        } // Кінець класу Car

        // Метод 1: виводить повідомлення в label1
        public void OnCarEngineEvent1(string msg)
        {
            label1.Text = label1.Text + msg + "\n";
        }

        // Метод 2: виводить пробіг в label2
        public void OnCarEngineEvent2(string msg)
        {
            // Виводимо пробіг у label2, використовуючи статичне поле Car.distance
            label2.Text = label2.Text + "Пробіг:" + Car.distance.ToString("F1") + "км. \n";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Очищення міток перед запуском
            label1.Text = "";
            label2.Text = "";

            // Створюємо об'єкт типу Car
            Car myCar = new Car("Старенький Запорожець", 100, 0);
            Car.distance = 0; // Скидаємо пробіг

            // Створюємо два екземпляри делегата для двох різних методів
            Car.CarEngineHandler myDelegat1 = new Car.CarEngineHandler(OnCarEngineEvent1);
            Car.CarEngineHandler myDelegat2 = new Car.CarEngineHandler(OnCarEngineEvent2);

            // Реєструємо обидва делегати:
            myCar.RegisterWithCarEngine(myDelegat1);
            myCar.RegisterWithCarEngine(myDelegat2);

            // Початкове повідомлення
            OnCarEngineEvent1("Стартуємо");

            // Змінюємо швидкість автомобіля (11 ітерацій, щоб авто зламалося)
            for (int i = 0; i < 11; i++)
                myCar.Accelerate(10);
        }
    }
}