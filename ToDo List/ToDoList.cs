using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDo_List
{
    public class ToDoList
    {
        List<Item> tasks;

        public ToDoList()
        {
            tasks = new List<Item>();
        }
        public void AddTask(string describtion)
        {
            Item newItem = new Item(describtion);
            tasks.Add(newItem);
            Program.SetTextColor("One Task Added!", ConsoleColor.Red);

        }
        public void ViewTasks()
        {
            if (tasks.Count == 0)
                Program.SetTextColor("No Tasks yet!", ConsoleColor.Red);
            else
            {
                for (int i = 0; i < tasks.Count; i++)
                {
                    Console.WriteLine($"{i + 1} {tasks[i].describtion}");
                    Program.SetTextColor(tasks[i].status, ConsoleColor.Red);

                }
            }
        }
        public void RemoveTask()
        {
            if (tasks.Count == 0)
                Program.SetTextColor("No Tasks yet!", ConsoleColor.Red);
            else
            {

                ViewTasks();
                Program.SetTextColor("Which one ? Enter the number :", ConsoleColor.Red);
                string input = Console.ReadLine();
                int index;
                if (!int.TryParse(input, out index) || index > tasks.Count || index < 1)
                    Program.SetTextColor("Enter a valid number ", ConsoleColor.Red);
                else
                {
                    tasks.RemoveAt(index - 1);
                    Program.SetTextColor("Removed Successfully! ", ConsoleColor.Red);
                }
            }


        }
        public void MarkAsCompleted()
        {
            if (tasks.Count == 0)
                Program.SetTextColor("No Tasks yet!", ConsoleColor.Red);
            else
            {
                ViewTasks();
                Program.SetTextColor("Which one ? Enter the number :", ConsoleColor.Red);
                string input = Console.ReadLine();
                int index;
                if (!int.TryParse(input, out index) || index > tasks.Count || index < 1)
                    Program.SetTextColor("Enter a valid number ", ConsoleColor.Red);
                else
                {
                    tasks[index - 1].SetAsCompleted();
                    Program.SetTextColor("it is complete! setting done! ", ConsoleColor.Red);
                }
            }


        }
    }
}
