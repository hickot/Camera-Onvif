namespace CameraOnvifApp;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem camerasToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem addCameraToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem manageCamerasToolStripMenuItem;
    private System.Windows.Forms.TableLayoutPanel panelContainer;
    private System.Windows.Forms.Button buttonReconnect;
    private System.Windows.Forms.Label statusLabel;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.menuStrip1 = new System.Windows.Forms.MenuStrip();
        this.camerasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.addCameraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.manageCamerasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.panelContainer = new System.Windows.Forms.TableLayoutPanel();
        this.buttonReconnect = new System.Windows.Forms.Button();
        this.statusLabel = new System.Windows.Forms.Label();
        this.menuStrip1.SuspendLayout();
        this.SuspendLayout();
        // 
        // menuStrip1
        // 
        this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.camerasToolStripMenuItem});
        this.menuStrip1.Location = new System.Drawing.Point(0, 0);
        this.menuStrip1.Name = "menuStrip1";
        this.menuStrip1.Size = new System.Drawing.Size(800, 24);
        this.menuStrip1.TabIndex = 0;
        this.menuStrip1.Text = "menuStrip1";
        // 
        // camerasToolStripMenuItem
        // 
        this.camerasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addCameraToolStripMenuItem,
            this.manageCamerasToolStripMenuItem});
        this.camerasToolStripMenuItem.Name = "camerasToolStripMenuItem";
        this.camerasToolStripMenuItem.Size = new System.Drawing.Size(63, 20);
        this.camerasToolStripMenuItem.Text = "Câmeras";
        // 
        // addCameraToolStripMenuItem
        // 
        this.addCameraToolStripMenuItem.Name = "addCameraToolStripMenuItem";
        this.addCameraToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.addCameraToolStripMenuItem.Text = "Adicionar...";
        this.addCameraToolStripMenuItem.Click += new System.EventHandler(this.addCameraToolStripMenuItem_Click);
        // 
        // manageCamerasToolStripMenuItem
        // 
        this.manageCamerasToolStripMenuItem.Name = "manageCamerasToolStripMenuItem";
        this.manageCamerasToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.manageCamerasToolStripMenuItem.Text = "Gerenciar...";
        this.manageCamerasToolStripMenuItem.Click += new System.EventHandler(this.manageCamerasToolStripMenuItem_Click);
        // 
        // panelContainer
        // 
        this.panelContainer.ColumnCount = 1;
        this.panelContainer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.panelContainer.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panelContainer.Location = new System.Drawing.Point(0, 24);
        this.panelContainer.Name = "panelContainer";
        this.panelContainer.RowCount = 1;
        this.panelContainer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.panelContainer.Size = new System.Drawing.Size(800, 426);
        this.panelContainer.TabIndex = 1;
        // 
        // buttonReconnect
        // 
        this.buttonReconnect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.buttonReconnect.Location = new System.Drawing.Point(672, 0);
        this.buttonReconnect.Name = "buttonReconnect";
        this.buttonReconnect.Size = new System.Drawing.Size(116, 24);
        this.buttonReconnect.TabIndex = 2;
        this.buttonReconnect.Text = "Reconectar";
        this.buttonReconnect.UseVisualStyleBackColor = true;
        this.buttonReconnect.Click += new System.EventHandler(this.buttonReconnect_Click);
        // 
        // statusLabel
        // 
        this.statusLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.statusLabel.AutoSize = true;
        this.statusLabel.BackColor = System.Drawing.Color.Black;
        this.statusLabel.ForeColor = System.Drawing.Color.White;
        this.statusLabel.Location = new System.Drawing.Point(12, 410);
        this.statusLabel.Name = "statusLabel";
        this.statusLabel.Size = new System.Drawing.Size(91, 15);
        this.statusLabel.TabIndex = 3;
        this.statusLabel.Text = "Aguardando...";
        // 
        // Form1
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 450);
        this.Controls.Add(this.panelContainer);
        this.Controls.Add(this.statusLabel);
        this.Controls.Add(this.buttonReconnect);
        this.Controls.Add(this.menuStrip1);
        this.MainMenuStrip = this.menuStrip1;
        this.Name = "Form1";
        this.Text = "ONVIF Camera Viewer";
        this.menuStrip1.ResumeLayout(false);
        this.menuStrip1.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion
}
