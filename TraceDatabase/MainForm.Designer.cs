using System.Drawing;
using System.Windows.Forms;

namespace TraceDatabase
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // Connection
        private GroupBox gbConnect;
        private Label lblHost;
        private Label lblPort;
        private Label lblUser;
        private Label lblPass;
        private TextBox txtHost;
        private TextBox txtPort;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnConnect;
        private Label lblConnStatus;

        // Database select
        private GroupBox gbDbSelect;
        private ComboBox cbDatabases;
        private Button btnSelectDb;

        // Trace panel
        private GroupBox gbTrace;
        private Label lblNpcActionId;
        private TextBox txtNpcActionId;
        private Button btnTrace;

        // Output
        private GroupBox gbOutput;
        private RichTextBox rtbOutput;
        private FlowLayoutPanel pnlOutputBtns;
        private Button btnSelectAll;
        private Button btnCopyAll;
        private Button btnClear;

        // Layout
        private TableLayoutPanel tableMain;
        private TableLayoutPanel rowDbTrace; // NEW: 2 columns container

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            tableMain = new TableLayoutPanel();
            gbConnect = new GroupBox();
            lblHost = new Label();
            txtHost = new TextBox();
            lblPort = new Label();
            txtPort = new TextBox();
            lblUser = new Label();
            txtUser = new TextBox();
            lblPass = new Label();
            txtPass = new TextBox();
            btnConnect = new Button();
            lblConnStatus = new Label();
            rowDbTrace = new TableLayoutPanel();
            gbDbSelect = new GroupBox();
            cbDatabases = new ComboBox();
            btnSelectDb = new Button();
            gbTrace = new GroupBox();
            lblNpcActionId = new Label();
            txtNpcActionId = new TextBox();
            btnTrace = new Button();
            gbOutput = new GroupBox();
            pnlOutputBtns = new FlowLayoutPanel();
            btnSelectAll = new Button();
            btnCopyAll = new Button();
            btnClear = new Button();
            rtbOutput = new RichTextBox();
            tableMain.SuspendLayout();
            gbConnect.SuspendLayout();
            rowDbTrace.SuspendLayout();
            gbDbSelect.SuspendLayout();
            gbTrace.SuspendLayout();
            gbOutput.SuspendLayout();
            pnlOutputBtns.SuspendLayout();
            SuspendLayout();
            // 
            // tableMain
            // 
            tableMain.ColumnCount = 1;
            tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableMain.Controls.Add(gbConnect, 0, 0);
            tableMain.Controls.Add(rowDbTrace, 0, 1);
            tableMain.Controls.Add(gbOutput, 0, 2);
            tableMain.Dock = DockStyle.Fill;
            tableMain.Location = new Point(0, 0);
            tableMain.Name = "tableMain";
            tableMain.Padding = new Padding(12);
            tableMain.RowCount = 3;
            tableMain.RowStyles.Add(new RowStyle());
            tableMain.RowStyles.Add(new RowStyle());
            tableMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableMain.Size = new Size(964, 935);
            tableMain.TabIndex = 0;
            // 
            // gbConnect
            // 
            gbConnect.Controls.Add(lblHost);
            gbConnect.Controls.Add(txtHost);
            gbConnect.Controls.Add(lblPort);
            gbConnect.Controls.Add(txtPort);
            gbConnect.Controls.Add(lblUser);
            gbConnect.Controls.Add(txtUser);
            gbConnect.Controls.Add(lblPass);
            gbConnect.Controls.Add(txtPass);
            gbConnect.Controls.Add(btnConnect);
            gbConnect.Controls.Add(lblConnStatus);
            gbConnect.Dock = DockStyle.Top;
            gbConnect.Location = new Point(15, 15);
            gbConnect.Name = "gbConnect";
            gbConnect.Padding = new Padding(12);
            gbConnect.Size = new Size(934, 94);
            gbConnect.TabIndex = 0;
            gbConnect.TabStop = false;
            gbConnect.Text = "Connection";
            // 
            // lblHost
            // 
            lblHost.AutoSize = true;
            lblHost.Location = new Point(16, 32);
            lblHost.Name = "lblHost";
            lblHost.Size = new Size(53, 15);
            lblHost.TabIndex = 0;
            lblHost.Text = "IP / Host";
            // 
            // txtHost
            // 
            txtHost.Location = new Point(100, 28);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(100, 23);
            txtHost.TabIndex = 1;
            txtHost.Text = "127.0.0.1";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(206, 32);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(29, 15);
            lblPort.TabIndex = 2;
            lblPort.Text = "Port";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(290, 28);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(100, 23);
            txtPort.TabIndex = 3;
            txtPort.Text = "3306";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(396, 30);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(30, 15);
            lblUser.TabIndex = 4;
            lblUser.Text = "User";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(480, 26);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(100, 23);
            txtUser.TabIndex = 5;
            txtUser.Text = "test";
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Location = new Point(585, 30);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(57, 15);
            lblPass.TabIndex = 6;
            lblPass.Text = "Password";
            // 
            // txtPass
            // 
            txtPass.Location = new Point(669, 26);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(100, 23);
            txtPass.TabIndex = 7;
            txtPass.Text = "test123";
            txtPass.UseSystemPasswordChar = true;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(785, 24);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(110, 30);
            btnConnect.TabIndex = 8;
            btnConnect.Text = "Connect";
            // 
            // lblConnStatus
            // 
            lblConnStatus.AutoSize = true;
            lblConnStatus.ForeColor = Color.DimGray;
            lblConnStatus.Location = new Point(16, 65);
            lblConnStatus.Name = "lblConnStatus";
            lblConnStatus.Size = new Size(124, 15);
            lblConnStatus.TabIndex = 9;
            lblConnStatus.Text = "Status: Not connected";
            // 
            // rowDbTrace
            // 
            rowDbTrace.ColumnCount = 2;
            rowDbTrace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47.87234F));
            rowDbTrace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52.12766F));
            rowDbTrace.Controls.Add(gbDbSelect, 0, 0);
            rowDbTrace.Controls.Add(gbTrace, 1, 0);
            rowDbTrace.Dock = DockStyle.Top;
            rowDbTrace.Location = new Point(12, 118);
            rowDbTrace.Margin = new Padding(0, 6, 0, 6);
            rowDbTrace.Name = "rowDbTrace";
            rowDbTrace.RowCount = 1;
            rowDbTrace.RowStyles.Add(new RowStyle());
            rowDbTrace.Size = new Size(940, 90);
            rowDbTrace.TabIndex = 10;
            // 
            // gbDbSelect
            // 
            gbDbSelect.Controls.Add(cbDatabases);
            gbDbSelect.Controls.Add(btnSelectDb);
            gbDbSelect.Dock = DockStyle.Fill;
            gbDbSelect.Location = new Point(0, 0);
            gbDbSelect.Margin = new Padding(0, 0, 6, 0);
            gbDbSelect.Name = "gbDbSelect";
            gbDbSelect.Padding = new Padding(12);
            gbDbSelect.Size = new Size(444, 90);
            gbDbSelect.TabIndex = 1;
            gbDbSelect.TabStop = false;
            gbDbSelect.Text = "Select Database";
            // 
            // cbDatabases
            // 
            cbDatabases.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbDatabases.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDatabases.Enabled = false;
            cbDatabases.Location = new Point(19, 35);
            cbDatabases.Name = "cbDatabases";
            cbDatabases.Size = new Size(313, 23);
            cbDatabases.TabIndex = 0;
            // 
            // btnSelectDb
            // 
            btnSelectDb.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSelectDb.Enabled = false;
            btnSelectDb.Location = new Point(341, 34);
            btnSelectDb.Name = "btnSelectDb";
            btnSelectDb.Size = new Size(90, 26);
            btnSelectDb.TabIndex = 1;
            btnSelectDb.Text = "Select";
            // 
            // gbTrace
            // 
            gbTrace.Controls.Add(lblNpcActionId);
            gbTrace.Controls.Add(txtNpcActionId);
            gbTrace.Controls.Add(btnTrace);
            gbTrace.Dock = DockStyle.Fill;
            gbTrace.Location = new Point(456, 0);
            gbTrace.Margin = new Padding(6, 0, 0, 0);
            gbTrace.Name = "gbTrace";
            gbTrace.Padding = new Padding(12);
            gbTrace.Size = new Size(484, 90);
            gbTrace.TabIndex = 2;
            gbTrace.TabStop = false;
            gbTrace.Text = "Trace Action";
            // 
            // lblNpcActionId
            // 
            lblNpcActionId.AutoSize = true;
            lblNpcActionId.Location = new Point(14, 40);
            lblNpcActionId.Name = "lblNpcActionId";
            lblNpcActionId.Size = new Size(83, 15);
            lblNpcActionId.TabIndex = 0;
            lblNpcActionId.Text = "NPC Action ID";
            // 
            // txtNpcActionId
            // 
            txtNpcActionId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNpcActionId.Enabled = false;
            txtNpcActionId.Location = new Point(118, 36);
            txtNpcActionId.Name = "txtNpcActionId";
            txtNpcActionId.Size = new Size(262, 23);
            txtNpcActionId.TabIndex = 1;
            // 
            // btnTrace
            // 
            btnTrace.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTrace.Enabled = false;
            btnTrace.Location = new Point(390, 35);
            btnTrace.Name = "btnTrace";
            btnTrace.Size = new Size(75, 26);
            btnTrace.TabIndex = 2;
            btnTrace.Text = "Trace ->";
            // 
            // gbOutput
            // 
            gbOutput.Controls.Add(pnlOutputBtns);
            gbOutput.Controls.Add(rtbOutput);
            gbOutput.Dock = DockStyle.Fill;
            gbOutput.Location = new Point(15, 217);
            gbOutput.Name = "gbOutput";
            gbOutput.Padding = new Padding(12);
            gbOutput.Size = new Size(934, 703);
            gbOutput.TabIndex = 3;
            gbOutput.TabStop = false;
            gbOutput.Text = "Output";
            // 
            // pnlOutputBtns
            // 
            pnlOutputBtns.Controls.Add(btnSelectAll);
            pnlOutputBtns.Controls.Add(btnCopyAll);
            pnlOutputBtns.Controls.Add(btnClear);
            pnlOutputBtns.Dock = DockStyle.Top;
            pnlOutputBtns.Location = new Point(12, 28);
            pnlOutputBtns.Margin = new Padding(0, 0, 0, 8);
            pnlOutputBtns.Name = "pnlOutputBtns";
            pnlOutputBtns.Size = new Size(910, 31);
            pnlOutputBtns.TabIndex = 0;
            // 
            // btnSelectAll
            // 
            btnSelectAll.AutoSize = true;
            btnSelectAll.Location = new Point(3, 3);
            btnSelectAll.Name = "btnSelectAll";
            btnSelectAll.Size = new Size(75, 25);
            btnSelectAll.TabIndex = 0;
            btnSelectAll.Text = "Select All";
            // 
            // btnCopyAll
            // 
            btnCopyAll.AutoSize = true;
            btnCopyAll.Location = new Point(84, 3);
            btnCopyAll.Name = "btnCopyAll";
            btnCopyAll.Size = new Size(75, 25);
            btnCopyAll.TabIndex = 1;
            btnCopyAll.Text = "Copy All";
            // 
            // btnClear
            // 
            btnClear.AutoSize = true;
            btnClear.Location = new Point(165, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 25);
            btnClear.TabIndex = 2;
            btnClear.Text = "Clear";
            // 
            // rtbOutput
            // 
            rtbOutput.Dock = DockStyle.Fill;
            rtbOutput.Font = new Font("Consolas", 10F);
            rtbOutput.Location = new Point(12, 28);
            rtbOutput.Name = "rtbOutput";
            rtbOutput.Size = new Size(910, 663);
            rtbOutput.TabIndex = 1;
            rtbOutput.Text = "";
            rtbOutput.WordWrap = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(964, 935);
            Controls.Add(tableMain);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(980, 680);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trace Database | DuaSelipar Tools";
            tableMain.ResumeLayout(false);
            gbConnect.ResumeLayout(false);
            gbConnect.PerformLayout();
            rowDbTrace.ResumeLayout(false);
            gbDbSelect.ResumeLayout(false);
            gbTrace.ResumeLayout(false);
            gbTrace.PerformLayout();
            gbOutput.ResumeLayout(false);
            pnlOutputBtns.ResumeLayout(false);
            pnlOutputBtns.PerformLayout();
            ResumeLayout(false);
        }
    }
}
