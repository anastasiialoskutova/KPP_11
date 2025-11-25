using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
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

        // Клас FordMustang (Публікатор)
        public class FordMustang
        {
            public int CurrentSpeed { get; set; }
            public int MaxSpeed { get; } = 250; // Максимальна швидкість Ford Mustang

            // Критична швидкість для активації аварійних систем
            private const int CRITICAL_SPEED = 180;

            private bool engineIsFine = true; // Стан двигуна

            // Оголошення делегата, який приймає повідомлення
            public delegate void CarEventHandler(string msg);

            // Змінна делегата
            CarEventHandler listOfHandlers;

            // Реєстрація обробників (використовуємо += для багатоадресності)
            public void RegisterHandler(CarEventHandler methodToCall)
            {
                listOfHandlers += methodToCall;
            }

            public void Accelerate(int delta)
            {
                if (!engineIsFine)
                {
                    if (listOfHandlers != null)
                        listOfHandlers($"[СИСТЕМА] Автомобіль зупинено. Швидкість: {CurrentSpeed} км/год.");
                    return; // Припиняємо прискорення
                }

                CurrentSpeed += delta;

                // Перевірка 1: Критична швидкість (викликає кілька обробників)
                if (CurrentSpeed >= CRITICAL_SPEED && CurrentSpeed - delta < CRITICAL_SPEED)
                {
                    if (listOfHandlers != null)
                    {
                        // Виклик делегата активує ОБИДВА підписані методи!
                        listOfHandlers($"[ПОПЕРЕДЖЕННЯ] Критична швидкість {CRITICAL_SPEED} км/год досягнута!");
                    }
                }

                // Перевірка 2: Максимальна швидкість (зупинка двигуна)
                if (CurrentSpeed >= MaxSpeed)
                {
                    engineIsFine = false;
                    CurrentSpeed = MaxSpeed;
                    if (listOfHandlers != null)
                        listOfHandlers($"[КРАХ] Двигун перегрівся на швидкості {MaxSpeed} км/год.");
                }

                // Передача поточної швидкості
                if (engineIsFine)
                {
                    if (listOfHandlers != null)
                        listOfHandlers($"Поточна швидкість: {CurrentSpeed} км/год.");
                }
            }

            // Метод, який буде викликаний через делегат для примусової зупинки
            public void EmergencyStop()
            {
                engineIsFine = false;
                CurrentSpeed = 0;
            }

        } // Кінець класу FordMustang

        // --- Обробники Подій (Методи-Підписники) ---

        // Обробник 1: Відображає повідомлення про швидкість у label1
        public void SpeedMonitor(string msg)
        {
            label1.Text = label1.Text + msg + "\n";
        }

        // Обробник 2: Спеціалізований обробник для label2 (Аварійна система)
        public void EmergencySystem(string msg)
        {
            // Цей обробник реагує лише на критичне попередження
            if (msg.Contains("Критична швидкість"))
            {
                label2.Text += $"--- АКТИВОВАНО! --- \n";
                label2.Text += "Автоматичне зниження швидкості ініційовано!\n";

                // Додаткова логіка: після попередження можемо примусово зупинити
                // Але для демонстрації делегатів, ми просто виводимо статус.
            }
            else if (msg.Contains("зупинено"))
            {
                label2.Text += $"[ЗУПИНКА] Аварійне гальмування успішне.\n";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Очищення міток перед запуском
            label1.Text = "Статус швидкості:\n";
            label2.Text = "Аварійна система:\n";

            // Створюємо об'єкт
            FordMustang myMustang = new FordMustang();

            // Створюємо екземпляри делегатів для двох різних методів
            FordMustang.CarEventHandler speedDelegat = new FordMustang.CarEventHandler(SpeedMonitor);
            FordMustang.CarEventHandler emergencyDelegat = new FordMustang.CarEventHandler(EmergencySystem);

            // Реєструємо обидва делегати:
            myMustang.RegisterHandler(speedDelegat); // Реєструємо монітор швидкості
            myMustang.RegisterHandler(emergencyDelegat); // Реєструємо аварійну систему

            label1.Text += "Ford Mustang запустився. Початок розгону...\n";

            // Розгін автомобіля
            for (int i = 0; i < 30; i++)
            {
                myMustang.Accelerate(10); // Прискорення на 10 км/год
                System.Threading.Thread.Sleep(50); // Невелика затримка для симуляції
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}