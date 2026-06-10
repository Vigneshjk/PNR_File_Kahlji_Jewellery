using System;
using System.Drawing;
using System.IO;
using System.Reflection;

namespace _2CQR
{
    /// <summary>
    /// Shared application helpers — logo loading, etc.
    /// </summary>
    public static class AppHelper
    {
        private static Image _logoCache;

        /// <summary>
        /// Loads 2CQR.ico as a Bitmap.
        /// Tries (in order):
        ///   1. Same folder as the running exe  (bin\Debug\2CQR.ico)
        ///   2. Assembly directory
        ///   3. Current working directory
        /// Returns null if not found anywhere.
        /// </summary>
        public static Image LoadLogo()
        {
            if (_logoCache != null) return _logoCache;

            // Candidate paths
            string[] candidates =
            {
                Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "", "2CQR.ico"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "2CQR.ico"),
                Path.Combine(Directory.GetCurrentDirectory(), "2CQR.ico"),
            };

            foreach (string path in candidates)
            {
                if (File.Exists(path))
                {
                    try
                    {
                        _logoCache = new Icon(path).ToBitmap();
                        return _logoCache;
                    }
                    catch { /* try next */ }
                }
            }

            return null;
        }
    }
}
