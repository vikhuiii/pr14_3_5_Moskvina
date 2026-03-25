using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr14._2_Moskvina
{
    internal class Person
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public int Age { get; set; }
        public int Weight { get; set; }

        public static Person Parse(string line)
        {
            string[] parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length >= 5)
            {
                return new Person
                {
                    LastName = parts[0],
                    FirstName = parts[1],
                    Patronymic = parts[2],
                    Age = int.Parse(parts[3]),
                    Weight = int.Parse(parts[4])
                };
            }

            throw new ArgumentException("Неверный формат строки");
        }

        public override string ToString()
        {
            return $"{LastName} {FirstName} {Patronymic}, возраст: {Age}, вес: {Weight}";
        }
    }
}
