using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
namespace Imenik
{
    internal class Logger
    {
        private static readonly string LogPutanja = Path.Combine(Application.StartupPath, "log.txt");

        public static void Upisi(string poruka, Exception ex = null)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(LogPutanja, true))
                {
                    sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " - " + poruka);
                    if (ex != null)
                        sw.WriteLine(ex.ToString());
                }
            }
            catch
            {
                // Ako ne možemo da upišemo u log, ne radimo ništa.
            }
        }
    }
}




