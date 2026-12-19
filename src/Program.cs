using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("QuickTask Desktop")]
[assembly: AssemblyDescription("Desktop application packaged for Windows 10 and Windows 11.")]
[assembly: AssemblyCompany("Independent Developer")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace HtmlWrapper
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string htmlPath = Path.Combine(baseDir, "app", "index.html");
                if (!File.Exists(htmlPath))
                {
                    MessageBox.Show("Missing app\\index.html", "QuickTask Desktop", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string uri = new Uri(htmlPath).AbsoluteUri;
                string edgePath = FindEdge();
                if (edgePath != null)
                {
                    string profileDir = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "QuickTaskDesktop",
                        "WebProfile"
                    );
                    Directory.CreateDirectory(profileDir);
                    string args = "--app=\"" + uri + "\" --window-size=1080,720 --user-data-dir=\"" + profileDir + "\"";
                    ProcessStartInfo psi = new ProcessStartInfo(edgePath, args);
                    psi.UseShellExecute = false;
                    Process.Start(psi);
                }
                else
                {
                    ProcessStartInfo psi = new ProcessStartInfo(uri);
                    psi.UseShellExecute = true;
                    Process.Start(psi);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to launch application:\n" + ex.Message, "QuickTask Desktop", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        static string FindEdge()
        {
            string[] candidates = new[] {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Microsoft", "Edge", "Application", "msedge.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Microsoft", "Edge", "Application", "msedge.exe")
            };
            foreach (string p in candidates)
            {
                if (File.Exists(p)) return p;
            }
            return null;
        }
    }
}