using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Text;
using System.Collections;
using System.Threading;
using System;

namespace CODashboard
{
    public class ErrorLogHelper
    {

        public static void LogException(Exception exception, string pagename = null)
        {

            try
            {
                if (exception != null && exception.GetType().IsAssignableFrom(typeof(System.Threading.ThreadAbortException)))
                {
                    //what you want to do when ThreadAbortException occurs
                    return;
                }
                string filename = "Sample.txt";
                if (pagename != null)
                {
                    filename = pagename + ".txt";
                }

                FileStream stream = null;
                StringBuilder builder = new StringBuilder();
                StreamWriter writer = null;

                string filePath = AppDomain.CurrentDomain.BaseDirectory + "\\ErrorHandler\\" + filename;//@"D:\Report Tool\ReportingTool\ReportingTool\ErrorHandler\Sample.txt";
                if (!File.Exists(filePath))
                {

                    stream = new FileStream(filePath, FileMode.Create, FileAccess.ReadWrite);
                }
                else
                {
                    stream = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite);
                    StreamReader reader = new StreamReader(stream);
                    builder.Append(reader.ReadToEnd());
                }
                if (stream != null)
                {
                    writer = new StreamWriter(stream);
                    if (builder != null && builder.Capacity > 0)
                    {
                        // writer.Write(builder.ToString());
                        writer.NewLine = ".....................";

                    }
                    writer.NewLine = Environment.NewLine;
                    writer.WriteLine(DateTime.Now);
                    writer.WriteLine("\n");
                    writer.WriteLine(exception.ToString());
                    writer.WriteLine("\n");
                    writer.WriteLine("\n");
                    writer.Close();
                    stream.Close();
                }
            }
            catch (Exception)
            {

                //ErrorLogHelper.LogException(ex);
            }
        }
    }
}