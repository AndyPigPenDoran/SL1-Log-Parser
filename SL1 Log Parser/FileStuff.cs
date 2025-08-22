using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security;

namespace SL1_Log_Parser
{
    internal class FileStuff
    {
        /// <summary>
        /// Given a file, get the size
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="error"></param>
        /// <returns></returns>
        public static long GetFileSize(string filePath, out string error)
        {
            error = string.Empty;
            long filesize = -1;

            try { filesize = new FileInfo(filePath).Length; }
            catch (Exception e) when (e is SecurityException || e is UnauthorizedAccessException)
            {
                error = string.Format("Access denied to file: {0}", filePath);
            }
            catch (Exception e)
            {
                error = string.Format("Unknown error accessing file: {0}\n\nError: {1}", filePath, e);
            }

            return filesize;
        }

        /// <summary>
        /// Read the log into an array
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static string[] ReadLog(string filePath)
        {
            string[] data = File.ReadAllLines(filePath);
            return data;
        }
    }
}
