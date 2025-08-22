using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SL1_Log_Parser
{
    internal class Gl
    {
        public static List<string> LOG_TYPES = new List<string>();
        public static List<string> THREADS = new List<string>();
        public static List<int> DEVICES = new List<int>();
        public static List<string> REMOVE_PATTERNS = new List<string>();
        public static string HOST = string.Empty;
    }
}
