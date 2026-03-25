using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace pr14._2_Moskvina
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnTask3_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtInput.Text))
                {
                    MessageBox.Show("Введите значение n", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtInput.Text, out int n) || n <= 0)
                {
                    MessageBox.Show("Введите корректное положительное число", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Queue<int> queue = new Queue<int>();
                listResult.Items.Clear();
                listResult.Items.Add($"Задание 3: Очередь от 1 до {n}");
                listResult.Items.Add("--- Заполнение очереди ---");

                for (int i = 1; i <= n; i++)
                {
                    queue.Enqueue(i);
                    listResult.Items.Add($"Добавлено: {i}");
                }

                listResult.Items.Add("--- Извлечение из очереди ---");

                while (queue.Count > 0)
                {
                    listResult.Items.Add($"Извлечено: {queue.Dequeue()}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTask4_Click(object sender, EventArgs e)
        {
            try
            {
                // Создаем тестовый файл с данными
                string filePath = "people.txt";
                CreatePeopleFile(filePath);

                Queue<Person> allPeople = new Queue<Person>();
                Queue<Person> youngPeople = new Queue<Person>();
                Queue<Person> oldPeople = new Queue<Person>();

                // Читаем файл
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        Person person = Person.Parse(line);
                        allPeople.Enqueue(person);

                        // Разделяем по возрасту
                        if (person.Age < 40)
                        {
                            youngPeople.Enqueue(person);
                        }
                        else
                        {
                            oldPeople.Enqueue(person);
                        }
                    }
                }

                listResult.Items.Clear();
                listResult.Items.Add("Задание 4: Фильтр по возрасту");
                listResult.Items.Add("=== Люди младше 40 лет ===");

                // Выводим молодых
                while (youngPeople.Count > 0)
                {
                    listResult.Items.Add(youngPeople.Dequeue().ToString());
                }

                listResult.Items.Add("=== Люди 40 лет и старше ===");

                // Выводим остальных
                while (oldPeople.Count > 0)
                {
                    listResult.Items.Add(oldPeople.Dequeue().ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnTask5_Click(object sender, EventArgs e)
        {
            try
            {
                // Создаем тестовые файлы
                CreatePeopleFiles();

                Queue<Person> people = new Queue<Person>();

                // Читаем файл с ФИО
                string[] namesLines = File.ReadAllLines("names.txt");
                // Читаем файл с возрастом и весом
                string[] dataLines = File.ReadAllLines("data.txt");

                if (namesLines.Length != dataLines.Length)
                {
                    MessageBox.Show("Несовпадение количества записей в файлах",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                for (int i = 0; i < namesLines.Length; i++)
                {
                    if (!string.IsNullOrWhiteSpace(namesLines[i]) &&
                        !string.IsNullOrWhiteSpace(dataLines[i]))
                    {
                        Person person = Person.Parse($"{namesLines[i]} {dataLines[i]}");
                        people.Enqueue(person);
                    }
                }

                // Преобразуем в список для сортировки
                List<Person> peopleList = people.ToList();

                // Сортируем по возрасту
                var sortedByAge = peopleList.OrderBy(p => p.Age).ToList();

                // Группируем по первой букве фамилии
                var groupedByFirstLetter = sortedByAge
                    .GroupBy(p => p.LastName[0])
                    .OrderBy(g => g.Key);

                listResult.Items.Clear();
                listResult.Items.Add("Задание 5: Сортировка по возрасту с группировкой");
                listResult.Items.Add("================================================");

                foreach (var group in groupedByFirstLetter)
                {
                    listResult.Items.Add($"\n=== Группа: {group.Key} ===");

                    foreach (Person person in group)
                    {
                        listResult.Items.Add($"  {person}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CreatePeopleFile(string filePath)
        {
            string[] data = {
                "Иванов Сергей Николаевич 21 64",
                "Петров Игорь Юрьевич 45 88",
                "Семёнов Михаил Алексеевич 20 70",
                "Пиманов Александр Дмитриевич 53 101",
                "Сидорова Анна Ивановна 35 58",
                "Козлов Петр Сергеевич 48 92"
            };

            File.WriteAllLines(filePath, data);
        }

        private void CreatePeopleFiles()
        {
            // Файл с ФИО
            string[] names = {
                "Иванов Сергей Николаевич",
                "Петров Игорь Юрьевич",
                "Семёнов Михаил Алексеевич",
                "Пиманов Александр Дмитриевич",
                "Сидорова Анна Ивановна",
                "Козлов Петр Сергеевич",
                "Андреева Елена Владимировна"
            };

            // Файл с возрастом и весом
            string[] data = {
                "21 64",
                "45 88",
                "20 70",
                "53 101",
                "35 58",
                "48 92",
                "28 63"
            };

            File.WriteAllLines("names.txt", names);
            File.WriteAllLines("data.txt", data);
        }

        
    }
}

