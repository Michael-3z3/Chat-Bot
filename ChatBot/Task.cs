using System;
using System.Collections.Generic;
using System.Text;

namespace ChatBot
{
    internal class Task
    {
        public int TaskID{ get; set; }
        public string Title{ get; set; }
        public string Description{ get; set; }
        public DateTime? Reminder{ get; set; }
        public string Checkbox{ get; set; }
    }
}
