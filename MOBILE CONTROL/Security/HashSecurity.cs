using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MOBILE_CONTROL
{
    public class HashSecurity
    {
        public static async void SecureApp(string HashUrl)
        {
            while (true)
            {
                SecureCheck(HashUrl);

                
                
                await Task.Delay(TimeSpan.FromSeconds(15)); //  CHECK EVERY 15 SEC
            }
        }

        
        public static async void SecureCheck(string HASH)
        {


            string localHash = CalculateHash();
            string ExpectedHash = await FetchHashFromWeb(HASH); // GET FROM PROVIDED GITHUB URL

            // IF HASH NOT MATCH
            if (localHash.ToUpper() != ExpectedHash.ToUpper())
            {

                // THIS PROJECT MADE BY PURPLE CHEAT 
                // DISCORD SERVER : https://discord.gg/jr4exEqWPp
                // IF YOU SHARE THIS PROJECT WIHTHOUT CREDIT YOU ARE A GAY

                // THIS PROJECT MADE BY PURPLE CHEAT 
                // DISCORD SERVER : https://discord.gg/jr4exEqWPp
                // IF YOU SHARE THIS PROJECT WIHTHOUT CREDIT YOU ARE A GAY

                // THIS PROJECT MADE BY PURPLE CHEAT 
                // DISCORD SERVER : https://discord.gg/jr4exEqWPp
                // IF YOU SHARE THIS PROJECT WIHTHOUT CREDIT YOU ARE A GAY

                // THIS PROJECT MADE BY PURPLE CHEAT 
                // DISCORD SERVER : https://discord.gg/jr4exEqWPp
                // IF YOU SHARE THIS PROJECT WIHTHOUT CREDIT YOU ARE A GAY

                // THIS PROJECT MADE BY PURPLE CHEAT 
                // DISCORD SERVER : https://discord.gg/jr4exEqWPp
                // IF YOU SHARE THIS PROJECT WIHTHOUT CREDIT YOU ARE A GAY

                // THIS PROJECT MADE BY PURPLE CHEAT 
                // DISCORD SERVER : https://discord.gg/jr4exEqWPp
                // IF YOU SHARE THIS PROJECT WIHTHOUT CREDIT YOU ARE A GAY

                FailedOption("Hash Mismatch Detected! This EXE Is Currepted By Its Owner Please Contact With The Developer As Soon As Possible!");
                Environment.Exit(0);
            }
        }

        // GET CURRENT EXE HASH
        private static string CalculateHash()
        {
            string filePath = Process.GetCurrentProcess().MainModule.FileName;

            using (var sha256 = SHA256.Create())
            {
                using (var stream = File.OpenRead(filePath))
                {
                    var hash = sha256.ComputeHash(stream);
                    return BitConverter.ToString(hash).Replace("-", "").ToLower();
                }
            }
        }

        // FETCH HASH FROM WEB
        private static async Task<string> FetchHashFromWeb(string url)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string fatchedContent = await client.GetStringAsync(url);
                    return fatchedContent.Trim();
                }
                catch (Exception ex)
                {
                    

                    FailedOption("Error Fetching Hash");
                    //MessageBox.Show("Error Fetching Hash");
                    //Environment.Exit(1);
                    return null;
                }
            }
        }

        private static void FailedOption(string message)
        {
            Task.Run(() =>
            {
                MessageBox.Show(
                    message,
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            });

            Task.Run(async () =>
            {
                await Task.Delay(3000); // Wait 3 seconds
                Environment.Exit(0);    // Force app exit
            });
        }
    }
}
