// GoodbyeDPI tepsi başlatıcısı: GoodbyeDPI'ı pencere açmadan "-9" ile çalıştırır
// (Yandex DNS yönlendirmesi YOK), sağ alttaki simgeden durdurulup kapatılır.
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;

class GoodbyeDPITepsi : ApplicationContext
{
    NotifyIcon simge;
    ToolStripMenuItem durdurBaslat;
    Process dpi;
    string exeYolu;
    Icon acikIkon, kapaliIkon;

    [STAThread]
    static void Main()
    {
        bool yeni;
        using (var m = new Mutex(true, "GoodbyeDPITepsi_tek", out yeni))
        {
            if (!yeni) return; // zaten açık
            Application.EnableVisualStyles();
            Application.Run(new GoodbyeDPITepsi());
        }
    }

    GoodbyeDPITepsi()
    {
        string kok = Path.GetDirectoryName(Path.GetDirectoryName(Application.ExecutablePath));
        string arch = Environment.Is64BitOperatingSystem ? "x86_64" : "x86";
        exeYolu = Path.Combine(Path.Combine(kok, arch), "goodbyedpi.exe");

        acikIkon = IkonYap(Color.FromArgb(40, 180, 90));
        kapaliIkon = IkonYap(Color.FromArgb(150, 150, 150));

        durdurBaslat = new ToolStripMenuItem("Durdur", null, delegate { if (Calisiyor()) Durdur(); else Baslat(); });
        var menu = new ContextMenuStrip();
        menu.Items.Add(durdurBaslat);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(new ToolStripMenuItem("Kapat", null, delegate { Cikis(); }));

        simge = new NotifyIcon { ContextMenuStrip = menu, Visible = true };
        simge.MouseClick += delegate(object s, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                typeof(NotifyIcon).GetMethod("ShowContextMenu",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    .Invoke(simge, null);
        };

        foreach (var p in Process.GetProcessesByName("goodbyedpi"))
            try { p.Kill(); p.WaitForExit(3000); } catch { }

        Baslat();
    }

    bool Calisiyor() { return dpi != null && !dpi.HasExited; }

    void Baslat()
    {
        if (!File.Exists(exeYolu))
        {
            MessageBox.Show("goodbyedpi.exe bulunamadı:\n" + exeYolu, "GoodbyeDPI");
            Guncelle();
            return;
        }
        try
        {
            var psi = new ProcessStartInfo(exeYolu, "-9")
            {
                WorkingDirectory = Path.GetDirectoryName(exeYolu),
                UseShellExecute = false,
                CreateNoWindow = true
            };
            dpi = Process.Start(psi);
            dpi.EnableRaisingEvents = true;
            dpi.Exited += delegate { simge.ContextMenuStrip.BeginInvoke((Action)Guncelle); };
        }
        catch (Exception ex)
        {
            MessageBox.Show("GoodbyeDPI başlatılamadı (yönetici izni gerekli olabilir):\n" + ex.Message, "GoodbyeDPI");
        }
        Guncelle();
    }

    void Durdur()
    {
        if (Calisiyor()) { try { dpi.Kill(); dpi.WaitForExit(3000); } catch { } }
        Guncelle();
    }

    void Guncelle()
    {
        bool acik = Calisiyor();
        simge.Icon = acik ? acikIkon : kapaliIkon;
        simge.Text = acik ? "GoodbyeDPI: AÇIK" : "GoodbyeDPI: KAPALI";
        durdurBaslat.Text = acik ? "Durdur" : "Başlat";
    }

    void Cikis()
    {
        Durdur();
        simge.Visible = false;
        simge.Dispose();
        ExitThread();
    }

    static Icon IkonYap(Color renk)
    {
        var bmp = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            using (var b = new SolidBrush(renk)) g.FillEllipse(b, 2, 2, 28, 28);
            using (var f = new Font("Segoe UI", 13, FontStyle.Bold))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                g.DrawString("D", f, Brushes.White, new RectangleF(0, 1, 32, 32), sf);
        }
        return Icon.FromHandle(bmp.GetHicon());
    }
}
