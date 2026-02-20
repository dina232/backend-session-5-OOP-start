using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDo_List
{
    public class Item
    {

        public string describtion;
        public string status;

        public Item(string describtion)
        {
            this.describtion = describtion;
            status = "Pending";

        }
        public void SetAsCompleted()
        {
            status = "Completed";
        }
    }
}
