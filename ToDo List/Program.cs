using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ToDo_List
{

    internal class Program
    {
        public static void SetTextColor(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }
        static void Main(string[] args)
        {
            Program.SetTextColor("To-Do List App ", ConsoleColor.Red);
            Console.WriteLine("1- Add Tasks");
            Console.WriteLine("2- View Tasks");
            Console.WriteLine("3- Mark Task as Completed");
            Console.WriteLine("4- Remove Task");
            Console.WriteLine("5- Exit");

            ToDoList myList = new ToDoList();

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Choose an option :");
                string input = Console.ReadLine();
                int index;
                if (!int.TryParse(input, out index) || index > 5 || index < 1)
                {
                    Program.SetTextColor("Enter a valid number ", ConsoleColor.Red);
                    continue;
                }
                if(index == 1)
                {
                    Console.WriteLine("its describtion : ");
                    string input2 = Console.ReadLine();
                    myList.AddTask(input2);

                }
                else if (index == 2)
                {

                    myList.ViewTasks();

                }
               
                if (index == 3)
                {

                    myList.MarkAsCompleted();

                }
                if (index == 4)
                {

                    myList.RemoveTask();

                }
                if (index == 5)
                {
                    return;

                }




            }


        }
    }
}
