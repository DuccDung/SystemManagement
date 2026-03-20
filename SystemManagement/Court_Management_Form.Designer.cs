namespace SystemManagement
{
    partial class Court_Management_Form
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblHeader;

        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Label lblCourtCode;
        private System.Windows.Forms.TextBox txtCourtCode;
        private System.Windows.Forms.Label lblCourtName;
        private System.Windows.Forms.TextBox txtCourtName;
        private System.Windows.Forms.Label lblHourlyRate;
        private System.Windows.Forms.TextBox txtHourlyRate;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnRefresh;

        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.DataGridView dgvCourts;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelTop = new Panel();
            lblHeader = new Label();
            panelForm = new Panel();
            btnRefresh = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            txtNotes = new TextBox();
            lblNotes = new Label();
            cboStatus = new ComboBox();
            lblStatus = new Label();
            txtHourlyRate = new TextBox();
            lblHourlyRate = new Label();
            txtCourtName = new TextBox();
            lblCourtName = new Label();
            txtCourtCode = new TextBox();
            lblCourtCode = new Label();
            panelGrid = new Panel();
            dgvCourts = new DataGridView();
            lblTotal = new Label();
            panelTop.SuspendLayout();
            panelForm.SuspendLayout();
            panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCourts).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(lblHeader);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(3, 4, 3, 4);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1280, 88);
            panelTop.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(24, 30, 54);
            lblHeader.Location = new Point(24, 21);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(214, 37);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Quản lý sân tập";
            // 
            // panelForm
            // 
            panelForm.BackColor = Color.White;
            panelForm.BorderStyle = BorderStyle.FixedSingle;
            panelForm.Controls.Add(btnRefresh);
            panelForm.Controls.Add(btnUpdate);
            panelForm.Controls.Add(btnAdd);
            panelForm.Controls.Add(txtNotes);
            panelForm.Controls.Add(lblNotes);
            panelForm.Controls.Add(cboStatus);
            panelForm.Controls.Add(lblStatus);
            panelForm.Controls.Add(txtHourlyRate);
            panelForm.Controls.Add(lblHourlyRate);
            panelForm.Controls.Add(txtCourtName);
            panelForm.Controls.Add(lblCourtName);
            panelForm.Controls.Add(txtCourtCode);
            panelForm.Controls.Add(lblCourtCode);
            panelForm.Location = new Point(20, 106);
            panelForm.Margin = new Padding(3, 4, 3, 4);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(1240, 274);
            panelForm.TabIndex = 1;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.DimGray;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(450, 225);
            btnRefresh.Margin = new Padding(3, 4, 3, 4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 44);
            btnRefresh.TabIndex = 13;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.RoyalBlue;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(300, 225);
            btnUpdate.Margin = new Padding(3, 4, 3, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 44);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.SeaGreen;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(160, 225);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 44);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtNotes
            // 
            txtNotes.Font = new Font("Segoe UI", 10F);
            txtNotes.Location = new Point(160, 148);
            txtNotes.Margin = new Padding(3, 4, 3, 4);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(1020, 62);
            txtNotes.TabIndex = 9;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNotes.Location = new Point(24, 152);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(70, 23);
            lblNotes.TabIndex = 8;
            lblNotes.Text = "Ghi chú";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 10F);
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(160, 85);
            cboStatus.Margin = new Padding(3, 4, 3, 4);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(250, 31);
            cboStatus.TabIndex = 7;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.Location = new Point(24, 90);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(92, 23);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Trạng thái";
            // 
            // txtHourlyRate
            // 
            txtHourlyRate.Font = new Font("Segoe UI", 10F);
            txtHourlyRate.Location = new Point(960, 22);
            txtHourlyRate.Margin = new Padding(3, 4, 3, 4);
            txtHourlyRate.Name = "txtHourlyRate";
            txtHourlyRate.Size = new Size(220, 30);
            txtHourlyRate.TabIndex = 5;
            // 
            // lblHourlyRate
            // 
            lblHourlyRate.AutoSize = true;
            lblHourlyRate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHourlyRate.Location = new Point(860, 28);
            lblHourlyRate.Name = "lblHourlyRate";
            lblHourlyRate.Size = new Size(81, 23);
            lblHourlyRate.TabIndex = 4;
            lblHourlyRate.Text = "Giá / giờ";
            // 
            // txtCourtName
            // 
            txtCourtName.Font = new Font("Segoe UI", 10F);
            txtCourtName.Location = new Point(570, 22);
            txtCourtName.Margin = new Padding(3, 4, 3, 4);
            txtCourtName.Name = "txtCourtName";
            txtCourtName.Size = new Size(260, 30);
            txtCourtName.TabIndex = 3;
            // 
            // lblCourtName
            // 
            lblCourtName.AutoSize = true;
            lblCourtName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCourtName.Location = new Point(450, 28);
            lblCourtName.Name = "lblCourtName";
            lblCourtName.Size = new Size(68, 23);
            lblCourtName.TabIndex = 2;
            lblCourtName.Text = "Tên sân";
            // 
            // txtCourtCode
            // 
            txtCourtCode.Font = new Font("Segoe UI", 10F);
            txtCourtCode.Location = new Point(160, 22);
            txtCourtCode.Margin = new Padding(3, 4, 3, 4);
            txtCourtCode.Name = "txtCourtCode";
            txtCourtCode.Size = new Size(250, 30);
            txtCourtCode.TabIndex = 1;
            // 
            // lblCourtCode
            // 
            lblCourtCode.AutoSize = true;
            lblCourtCode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCourtCode.Location = new Point(24, 28);
            lblCourtCode.Name = "lblCourtCode";
            lblCourtCode.Size = new Size(66, 23);
            lblCourtCode.TabIndex = 0;
            lblCourtCode.Text = "Mã sân";
            // 
            // panelGrid
            // 
            panelGrid.BackColor = Color.White;
            panelGrid.BorderStyle = BorderStyle.FixedSingle;
            panelGrid.Controls.Add(dgvCourts);
            panelGrid.Controls.Add(lblTotal);
            panelGrid.Location = new Point(20, 400);
            panelGrid.Margin = new Padding(3, 4, 3, 4);
            panelGrid.Name = "panelGrid";
            panelGrid.Size = new Size(1240, 474);
            panelGrid.TabIndex = 2;
            // 
            // dgvCourts
            // 
            dgvCourts.BackgroundColor = Color.White;
            dgvCourts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCourts.Dock = DockStyle.Bottom;
            dgvCourts.Location = new Point(0, 47);
            dgvCourts.Margin = new Padding(3, 4, 3, 4);
            dgvCourts.Name = "dgvCourts";
            dgvCourts.RowHeadersWidth = 51;
            dgvCourts.RowTemplate.Height = 24;
            dgvCourts.Size = new Size(1238, 425);
            dgvCourts.TabIndex = 1;
            dgvCourts.CellClick += dgvCourts_CellClick;
            // 
            // lblTotal
            // 
            lblTotal.Dock = DockStyle.Top;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(24, 30, 54);
            lblTotal.Location = new Point(0, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Padding = new Padding(12, 0, 0, 0);
            lblTotal.Size = new Size(1238, 48);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Tổng số sân: 0";
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Court_Management_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1280, 900);
            Controls.Add(panelGrid);
            Controls.Add(panelForm);
            Controls.Add(panelTop);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Court_Management_Form";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý sân tập";
            Load += Court_Management_Form_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCourts).EndInit();
            ResumeLayout(false);
        }
    }
}