using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_OCP
{
    public class DatebaseLogger: ILogger
    {
        public void Log(string message)
        {
            // Code to log message to a database
            Console.WriteLine($"DatabaseLogger: {message}");
        }
    }
}
