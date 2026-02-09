using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Has_a
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Performer worker1 = new Performer("Вениамин");
            Performer worker2 = new Performer("Роман");

            Task[] tasks = {new Task(worker1, "Выкопать яму."), new Task(worker2, "Вывезти грунт.") };

            Board shedule = new Board(tasks);

            shedule.ShowTasks();

        }
    }

    class Performer //исполнитель
    {
        public string Name;

        public Performer(string name)
        {
            Name = name;
        }

    }

    class Board //доска для задач
    {
        public Task[] Tasks;

        public Board(Task[] tasks)
        {
            Tasks = tasks;
        }

        public void ShowTasks()
        {
            for (int i = 0; i < Tasks.Length; i++)
            {
                Tasks[i].ShowInfo();
            }
        }
    }

    class Task //задача
    {
        public Performer Worker;
        public string Description;

        public Task(Performer worker, string description)
        {
            Worker = worker;
            Description = description;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Ответственный: {Worker.Name}\nОписание задачи: {Description}\n");
        }

    }

}
