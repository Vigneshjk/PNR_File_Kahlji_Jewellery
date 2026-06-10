using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Net.Sockets;
using System.Reflection;

namespace _2CQR
{
    class DC
    {
        public static string AppPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        public static string ERRFILELOC = AppPath + "\\Errlogs\\ErrLog" + DateTime.Now.ToString("yyyy_MM") + ".txt";
        public static string API = "API.txt";
        public static string Json_data = "";
        public static string LedgerKey = "";

        // Enum to hold the tab contents value of the form settings
        public enum dAName{
           
        };
        // Array to hold keys
        public static string[] dAKeys = {
        };

        // To hold the default values of the form contents
        public static string[] dAValue = { 
        };
        // To hold the actual value in the form
        public static string[] dAHolder = new string[26];
        // To open a log file
        public static void ErrorLogFile(string errFileLoc, string errMsg)
        {
            try
            {
                StreamWriter ErrorLog;
                if (!File.Exists(errFileLoc))
                {
                    ErrorLog = new StreamWriter(errFileLoc);
                }
                else
                {
                    ErrorLog = File.AppendText(errFileLoc);
                }
                // Write the Err Msg in Log
                ErrorLog.WriteLine("( " + DateTime.Now.ToString() + " ) - " + errMsg);
                // Close the Log
                ErrorLog.Close();
            }
            catch
            {
            }
        }

        // To get the response from the server
        public static string GetResponse(string result, string sep)
        {
            // Get the index
            int index = result.IndexOf(sep);
            // If sep present
            if (index >= 0)
            {
                // Leave sep and get the remaining string and return
                index += 3;
                string[] result1 = result.Substring(index).Split('|');
                return result1[0];
            }
            // else
            else
                // return null
                return null;
        }
    }
}
