using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Data;
using System.Runtime.CompilerServices;

namespace SL1_Log_Parser
{
    internal class Utils
    {
        private const double KB = 1024.0;
        private const double MB = KB * 1000;
        private const double GB = MB * 1000;

        
        /// <summary>
        /// Show Bytes as a string - KB/MB/GB
        /// </summary>
        /// <param name="kb"></param>
        /// <returns></returns>
        public static string BytesToString(long kb)
        {
            if (kb > GB) { return string.Format("{0:0.0##} GB",(double)((double)(kb) / GB)); }
            if (kb > MB) { return string.Format("{0:0.0##} MB", (double)((double)(kb) / MB)); }
            return string.Format("{0:0.0##} KB", kb / KB);
        }

        /// <summary>
        /// Remove garbage from the line
        /// </summary>
        /// <param name="line"></param>
        /// <returns></returns>
        private static string CleanLine(string line)
        {
            string cleaned = line;

            // Remove duplicate lines - indicated by "powershell_collector-powershell_collector-1 |"
            string[] ignore = line.Split('|');
            if (Regex.Match(ignore[0], "powershell_collector-powershell_collector-1").Success)
            {
                if (Gl.HOST == string.Empty) { Gl.HOST = ignore[0].Split(' ')[1]; }
                return string.Empty;
            }

            // Remove localhost powershell_collector[1541]: "2023-09-18 00:00:22,399"
            string check = cleaned.Split(':')[0];
            if (Regex.Match(check, "powershell_collector").Success)
            {
                cleaned = cleaned.Substring(check.Length + 1, cleaned.Length - (check.Length + 1));
            }

            // Remove 2nd timestamp... "2023-09-18 00:00:22,399",
            string pattern = "(20[2-9][0-9])-([0-1][1-9])-([0-3][0-9]) ([0-1])([0-9]):([0-5])([0-9]):([0-5])([0-9])";
            string checkTS = cleaned.Split(',')[0];
            if (Regex.Match(checkTS, pattern).Success)
            {
                // Use 6 to remove the ",399"
                cleaned = cleaned.Substring(checkTS.Length + 6, cleaned.Length - (checkTS.Length + 6));
            }

            // Remove control characters that were made strings
            foreach (string s in Gl.REMOVE_PATTERNS)
            {
                cleaned = Regex.Replace(cleaned, s, "");
            }

            return cleaned;
        }

        /// <summary>
        /// Turn yyyy-mm-ddThh:mm:ss+offset into just date and time
        /// </summary>
        /// <param name="timestamp"></param>
        /// <returns></returns>
        private static string MakeDateTime(string timestamp)
        {
            string cleaned = timestamp.Split('+')[0];
            return cleaned.Replace("T", " ");

        }
        // Only read the data that we want
        public static DataTable ParseLogData(string[] logData)
        {
            Gl.REMOVE_PATTERNS.Add("#012");
            Gl.REMOVE_PATTERNS.Add("#015");
            string tsPattern = "(20[2-9][0-9])-([0-1][1-9])-([0-3][0-9])T";
            int index = 0;
            string oldTimestamp = "2025-01-01T00:00+00:00";
            string oldType = "INFO";

            Gl.LOG_TYPES.Clear();
            Gl.LOG_TYPES.Add(oldType);

            DataTable dt = new DataTable("LogData");
            dt.Columns.Add("idx", typeof(int));
            dt.Columns.Add("timestamp", typeof(string));
            dt.Columns.Add("type", typeof(string));
            dt.Columns.Add("thread", typeof (string));
            dt.Columns.Add("did", typeof(int));
            dt.Columns.Add("data", typeof(string));

            foreach (string line in logData)
            {
                string timestamp = line.Split(' ')[0];
                string addTimestamp = string.Empty;
                string addData = string.Empty ;

                if (Regex.Match(timestamp, tsPattern, RegexOptions.IgnoreCase).Success)
                {
                    addTimestamp = timestamp;
                    addData = CleanLine(line.Substring(timestamp.Length, line.Length - timestamp.Length));
                }
                else
                {
                    addTimestamp = oldTimestamp;
                    addData = CleanLine(line);
                }

                // Only add if the line is not blank
                if (addData.Length > 0 && addData != string.Empty)
                {
                    // Get the type - ie INFO/DEBUG/ERROR
                    string type = addData.Split(',')[0];
                    string typePattern = "(ERROR)|(DEBUG)|(WARNING)|(CRITICAL)|(EXCEPTION)|(INFO)";
                    if (Regex.Match(type, typePattern).Success)
                    {
                        addData = addData.Substring(type.Length + 1, addData.Length - (type.Length + 1));
                        type = type.Replace("\"", "");
                        
                        if(!Gl.LOG_TYPES.Contains(type)) { Gl.LOG_TYPES.Add(type); }
                    }
                    else { type = oldType; }

                    // Find Thread information
                    string threadPattern = "ThreadPoolExecutor-";
                    string thread = "None";
                    if (Regex.Match(addData, threadPattern).Success)
                    {
                        // Gotta be a faster/better way with RegEx
                        int start = addData.IndexOf(threadPattern) + threadPattern.Length;
                        string dummy = addData.Substring(start, addData.Length - start);
                        int end = dummy.IndexOf("\"");
                        thread = dummy.Substring(0, end);
                        if (!Gl.THREADS.Contains(thread)) { Gl.THREADS.Add(thread);}
                    }

                    string didPattern = "DID:";
                    int did = 0;
                    if (Regex.Match(addData, didPattern).Success)
                    {
                        int start = addData.IndexOf(didPattern) + didPattern.Length;
                        string dummy= addData.Substring(start, addData.Length - start).Trim().Replace("]", " ").Replace(",", " ");
                        int end = dummy.IndexOf(" ");

                        // Should catch this in case it's not a number
                        did = Convert.ToInt32(dummy.Substring(0, end).Trim());
                        if (!Gl.DEVICES.Contains(did)) { Gl.DEVICES.Add(did); }
                    }

                    DataRow row = dt.NewRow();
                    row["idx"] = index;
                    row["timestamp"] = MakeDateTime(addTimestamp);
                    row["type"] = type;
                    row["thread"] = thread;
                    row["did"] = did;
                    row["data"] = addData;
                    dt.Rows.Add(row);


                    index += 1;
                    oldTimestamp = timestamp;
                    oldType = type;
                }
            }
            return dt;
        }

        /// <summary>
        /// Set a column size for grid - up to a max (0 is no max)
        /// </summary>
        /// <param name="width"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        public static int FigureColumnSize(int width, int percent, int max)
        {
            int newSize = (width/100) * percent;
            if (newSize > max) {return max;} else { return newSize; }
        }
    }
}
