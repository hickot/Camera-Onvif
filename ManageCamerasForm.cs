using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CameraOnvifApp
{
    public class ManageCamerasForm : Form
    {
        private ListBox listBox;
        private Button btnOk;
        private Button btnRemove;

        public List<Form1.CameraInfo> Remaining { get; private set; }

        public ManageCamerasForm(List<Form1.CameraInfo> current)
        {
            Text = "Gerenciar Câmeras";
            Width = 400;
            Height = 300;
            StartPosition = FormStartPosition.CenterParent;

            listBox = new ListBox { Left = 10, Top = 10, Width = 360, Height = 200 };
            btnRemove = new Button { Text = "Remover", Left = 10, Top = 220, Width = 100 };
            btnOk = new Button { Text = "OK", Left = 270, Top = 220, Width = 100, DialogResult = DialogResult.OK };

            foreach (var c in current)
                listBox.Items.Add(new ListItem(c));

            btnRemove.Click += BtnRemove_Click;

            Controls.Add(listBox);
            Controls.Add(btnRemove);
            Controls.Add(btnOk);

            Remaining = current.ToList();
        }

        private void BtnRemove_Click(object? sender, EventArgs e)
        {
            if (listBox.SelectedItem is ListItem it)
            {
                Remaining.RemoveAll(r => r.Name == it.Info.Name && r.Url == it.Info.Url);
                listBox.Items.Remove(it);
            }
        }

        private class ListItem
        {
            public Form1.CameraInfo Info { get; }
            public ListItem(Form1.CameraInfo info) { Info = info; }
            public override string ToString() => $"{Info.Name} - {Info.Url}";
        }
    }
}
