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

        // Клас Car, оголошений у Form1
        public class Car
        {
            public int CurrentSpeed { get; set; }
            public int MaxSpeed { get; set; }
            public string PetName { get; set; }

            private bool carIsDead; // поле для перевірки, чи автомобіль не зламався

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

            // Оголошення делегата у класі Car
            public delegate void CarEngineHandler(string msgForCaller);

            // Оголошення закритої змінної listOfHandlers типу делегат
            CarEngineHandler listOfHandlers;

            // Додавання методу для доступу до змінної listOfHandlers ззовні класу
            public void RegisterWithCarEngine(CarEngineHandler metodToCall)
            {
                /* Змінній типу делегат присвоюємо метод, що має сигнатуру,
                 * яка вказана при оголошенні делегата */
                listOfHandlers = metodToCall;
            }

            /* Метод для зміни поточної швидкості автомобіля.
             * Залежно від швидкості автомобіля, будуть генеруватись різні повідомлення */
            public void Accelerate(int delta)
            {
                if (carIsDead)
                {
              
                    if (listOfHandlers != null)
                        listOfHandlers("Автомобіль зламався і не реагує на прискорення.");
                }
                else
                {
                    CurrentSpeed += delta;

                    // Перевіряємо, чи близько до максимальної швидкості
                    if ((MaxSpeed - CurrentSpeed < 10) && listOfHandlers != null)
                    {
                        // Викликаємо метод, записаний у делегаті
                        listOfHandlers("Увага! Занадто велика швидкість!");
                        listOfHandlers("На жаль автомобіль зламався");
                        // ВИПРАВЛЕННЯ: Встановлюємо стан поломки одразу тут
                        carIsDead = true;
                    }
                    else
                    {
                        if (CurrentSpeed >= MaxSpeed)
                        {
                            carIsDead = true;
                            // Додаткове повідомлення про поломку, якщо не спрацювало попередження
                            if (listOfHandlers != null)
                                listOfHandlers("Двигун перегрівся і вийшов з ладу.");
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

        // Метод, який буде викликатись через делегат і додавати повідомлення до мітки label1
        public void OnCarEngineEvent(string msg)
        {
            label1.Text = label1.Text + msg + "\n";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Створюємо об'єкт типу Car
            Car myCar = new Car("Старенький Запорожець", 100, 0);

            // Створимо змінну типу делегат і зашлемо в неї адресу методу, який буде викликатись через цю змінну
            Car.CarEngineHandler myDelegat = new Car.CarEngineHandler(OnCarEngineEvent);

            /* Звернемось до методу RegisterWithCarEngine, щоб вказати метод, який повинен викликатись (зареєструвати) */
            myCar.RegisterWithCarEngine(myDelegat);

            // Виклик методу OnCarEngineEvent поза делегатом для початкових повідомлень
            OnCarEngineEvent("Старенький Запорожець");
            OnCarEngineEvent("Вмикаємо запалювання");

            // Змінюємо швидкість автомобіля і відслідковуємо, що трапиться 
            for (int i = 0; i < 10; i++)
                myCar.Accelerate(10);
        }
    }
}