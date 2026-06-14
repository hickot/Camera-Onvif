using System;
using System.Windows.Forms;

namespace CameraOnvifApp
{
    public class AddCameraForm : Form
    {
        private TextBox txtName;
        private TextBox txtUrl;
        private Button btnOk;
        private Button btnCancel;

        public string CameraName => txtName.Text.Trim();
        public string CameraUrl => txtUrl.Text.Trim();

        public AddCameraForm()
        {
            Text = "Adicionar Câmera";
            Width = 400;
            Height = 180;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            var lbl1 = new Label { Text = "Nome:", Left = 10, Top = 15, Width = 50 };
            txtName = new TextBox { Left = 70, Top = 12, Width = 300 };

            var lbl2 = new Label { Text = "URL RTSP:", Left = 10, Top = 50, Width = 60 };
            txtUrl = new TextBox { Left = 70, Top = 47, Width = 300 };

            btnOk = new Button { Text = "OK", Left = 210, Width = 75, Top = 90, DialogResult = DialogResult.OK };
            btnCancel = new Button { Text = "Cancelar", Left = 295, Width = 75, Top = 90, DialogResult = DialogResult.Cancel };

            Controls.Add(lbl1);
            Controls.Add(txtName);
            Controls.Add(lbl2);
            Controls.Add(txtUrl);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);

            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }
    }
}
