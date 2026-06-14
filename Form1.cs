using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace CameraOnvifApp;

public partial class Form1 : Form
{
    private LibVLC? _libVLC;
    private List<CameraInstance> _cameras = new List<CameraInstance>();

    public Form1()
    {
        InitializeComponent();

        Core.Initialize();
        _libVLC = new LibVLC("--no-video-title-show", "--rtsp-tcp", "--network-caching=800");

        Load += Form1_Load;
        FormClosing += Form1_FormClosing;
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        statusLabel.Text = "Pronto";

        // Load application icon from appicon.png if present in application folder
        try
        {
            var iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appicon.png");
            if (File.Exists(iconPath))
            {
                using var bmp = new Bitmap(iconPath);
                var hIcon = bmp.GetHicon();
                this.Icon = Icon.FromHandle(hIcon);
            }
        }
        catch
        {
            // ignore icon load errors
        }
        // Load saved cameras config
        LoadConfig();
    }

    private void addCameraToolStripMenuItem_Click(object sender, EventArgs e)
    {
        using var dlg = new AddCameraForm();
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            AddCamera(dlg.CameraName, dlg.CameraUrl, saveConfig: true);
        }
    }

    private void manageCamerasToolStripMenuItem_Click(object sender, EventArgs e)
    {
        using var dlg = new ManageCamerasForm(_cameras.Select(c => c.Info).ToList());
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            // apply removals
            var toKeep = dlg.Remaining;
            var removed = _cameras.Where(c => !toKeep.Any(r => r.Url == c.Info.Url && r.Name == c.Info.Name)).ToList();
            foreach (var r in removed)
                RemoveCamera(r);
            // persist changes
            SaveConfig();
        }
    }

    private void buttonReconnect_Click(object sender, EventArgs e)
    {
        foreach (var cam in _cameras)
        {
            RestartCamera(cam);
        }
    }

    private void AddCamera(string name, string url, bool saveConfig = false)
    {
        if (_libVLC is null) return;

        // create container panel with VideoView and a label showing the camera name
        var videoView = new VideoView { BackColor = System.Drawing.Color.Black, Dock = DockStyle.Fill };
        var nameLabel = new Label
        {
            Text = name,
            Dock = DockStyle.Top,
            Height = 28,
            TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
            BackColor = System.Drawing.Color.FromArgb(160, 0, 0, 0),
            ForeColor = System.Drawing.Color.White,
            Padding = new Padding(8, 0, 0, 0),
            AutoSize = false
        };

        var panel = new Panel { Dock = DockStyle.Fill, BackColor = System.Drawing.Color.Black };
        panel.Controls.Add(videoView);
        panel.Controls.Add(nameLabel);
        nameLabel.BringToFront();

        var instance = new CameraInstance
        {
            Info = new CameraInfo { Name = name, Url = url },
            VideoView = videoView,
            Container = panel,
            NameLabel = nameLabel
        };

        instance.MediaPlayer = new MediaPlayer(_libVLC);
        instance.VideoView.MediaPlayer = instance.MediaPlayer;

        instance.MediaPlayer.Buffering += (s, e) => Invoke(() => statusLabel.Text = $"{name}: Buffering {e.Cache:F0}%");
        instance.MediaPlayer.Playing += (s, e) => Invoke(() => statusLabel.Text = $"{name}: Reproduzindo");
        instance.MediaPlayer.EncounteredError += (s, e) => Invoke(() => statusLabel.Text = $"{name}: Erro");

        _cameras.Add(instance);
        ArrangeGrid();
        StartCamera(instance);
        if (saveConfig) SaveConfig();
    }

    private void StartCamera(CameraInstance cam)
    {
        if (_libVLC is null || cam.MediaPlayer is null) return;
        cam.Media?.Dispose();
        cam.Media = new Media(_libVLC, cam.Info.Url, FromType.FromLocation);
        cam.Media.AddOption(":rtsp-tcp");
        cam.Media.AddOption(":network-caching=800");
        cam.Media.AddOption(":no-video-title-show");
        cam.MediaPlayer.Play(cam.Media);
    }

    private void RestartCamera(CameraInstance cam)
    {
        cam.MediaPlayer?.Stop();
        StartCamera(cam);
    }

    private void RemoveCamera(CameraInstance cam)
    {
        cam.MediaPlayer?.Stop();
        cam.Media?.Dispose();
        cam.MediaPlayer?.Dispose();
        panelContainer.Controls.Remove(cam.Container ?? (Control)cam.VideoView);
        _cameras.Remove(cam);
        ArrangeGrid();
        SaveConfig();
    }

    private string ConfigPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cameras.json");

    private void SaveConfig()
    {
        try
        {
            var list = _cameras.Select(c => c.Info).ToList();
            var json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ConfigPath, json);
        }
        catch
        {
            // ignore save errors for now
        }
    }

    private void LoadConfig()
    {
        try
        {
            if (!File.Exists(ConfigPath)) return;
            var json = File.ReadAllText(ConfigPath);
            var list = JsonSerializer.Deserialize<List<CameraInfo>>(json);
            if (list == null) return;
            foreach (var info in list)
            {
                AddCamera(info.Name, info.Url, saveConfig: false);
            }
        }
        catch
        {
            // ignore load errors
        }
    }

    private void ArrangeGrid()
    {
        panelContainer.Controls.Clear();
        int n = _cameras.Count;
        if (n == 0) return;

        int cols = (int)Math.Ceiling(Math.Sqrt(n));
        int rows = (int)Math.Ceiling((double)n / cols);

        panelContainer.ColumnStyles.Clear();
        panelContainer.RowStyles.Clear();
        panelContainer.ColumnCount = cols;
        panelContainer.RowCount = rows;

        for (int c = 0; c < cols; c++)
            panelContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cols));
        for (int r = 0; r < rows; r++)
            panelContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));

        int index = 0;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (index >= _cameras.Count) break;
                var container = _cameras[index].Container ?? (Control)_cameras[index].VideoView;
                panelContainer.Controls.Add(container, c, r);
                index++;
            }
        }
    }

    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        foreach (var cam in _cameras)
        {
            cam.MediaPlayer?.Stop();
            cam.Media?.Dispose();
            cam.MediaPlayer?.Dispose();
        }
        _libVLC?.Dispose();
    }

    private class CameraInstance
    {
        public CameraInfo Info { get; set; } = new CameraInfo();
        public VideoView VideoView { get; set; } = default!;
        public Panel? Container { get; set; }
        public Label? NameLabel { get; set; }
        public MediaPlayer? MediaPlayer { get; set; }
        public Media? Media { get; set; }
    }

    public class CameraInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }
}
