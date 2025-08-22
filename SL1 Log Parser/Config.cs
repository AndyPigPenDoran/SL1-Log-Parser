using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SL1_Log_Parser
{
    internal class Config
    {
        // My Name
        public const string APP_NAME = "SL1 Concurrent PowerShell Log Reader";

        // Reg entries
        public const string REG_ROOT = "Software\\ScienceLogic\\LogReader";
        
        // Main form settings
        public const string REG_FORM_MAIN = REG_ROOT + "\\Form Main";
        public const string REG_FORM_MAIN_TOP = "Top";
        public const string REG_FORM_MAIN_HEIGHT = "Height";
        public const string REG_FORM_MAIN_LEFT = "Left";
        public const string REG_FORM_MAIN_WIDTH = "Width";
        public const string REG_FORM_MAIN_TITLE = "Title";

        // Unset int value
        public const int UNSET = -1;

        // Form Main properties
        public struct FORM_MAIN
        {
            public string name;
            public int top;
            public int height;
            public int left;
            public int width;
            public bool centre;
        }

        // Formlog properties
        public const int DG_LOG_C1_MAX = 50;
        public const int DG_LOG_C2_MAX = 150;
        public const int DG_LOG_C3_MAX = 50;
    }
}
