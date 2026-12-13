namespace CustomerManagement.WinForms;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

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
        gbFilter = new GroupBox();
        lblFilter = new Label();
        txtFilter = new TextBox();
        btnQuery = new Button();
        btnRefresh = new Button();
        gbInput = new GroupBox();
        lblName = new Label();
        txtName = new TextBox();
        lblIdNumber = new Label();
        txtIdNumber = new TextBox();
        lblPhone = new Label();
        txtPhone = new TextBox();
        lblRemark = new Label();
        txtRemark = new TextBox();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClearForm = new Button();
        btnImport = new Button();
        cmsImport = new ContextMenuStrip();
        miImportExcel = new ToolStripMenuItem();
        miImportWord = new ToolStripMenuItem();
        miImportTxt = new ToolStripMenuItem();
        dgv = new DataGridView();
        colName = new DataGridViewTextBoxColumn();
        colIdNumber = new DataGridViewTextBoxColumn();
        colPhone = new DataGridViewTextBoxColumn();
        colRemark = new DataGridViewTextBoxColumn();
        colTime = new DataGridViewTextBoxColumn();
        ss = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        gbFilter.SuspendLayout();
        gbInput.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        ss.SuspendLayout();
        SuspendLayout();
        // 
        // gbFilter
        // 
        gbFilter.Controls.Add(lblFilter);
        gbFilter.Controls.Add(txtFilter);
        gbFilter.Controls.Add(btnQuery);
        gbFilter.Controls.Add(btnRefresh);
        gbFilter.Controls.Add(btnImport);
        gbFilter.Location = new Point(12, 12);
        gbFilter.Name = "gbFilter";
        gbFilter.Size = new Size(860, 56);
        gbFilter.TabIndex = 0;
        gbFilter.TabStop = false;
        gbFilter.Text = "查询客户";
        // 
        // lblFilter
        // 
        lblFilter.AutoSize = true;
        lblFilter.Location = new Point(20, 28);
        lblFilter.Name = "lblFilter";
        lblFilter.Size = new Size(62, 20);
        lblFilter.TabIndex = 0;
        lblFilter.Text = "关键字：";
        // 
        // txtFilter
        // 
        txtFilter.Location = new Point(86, 25);
        txtFilter.Name = "txtFilter";
        txtFilter.Size = new Size(240, 27);
        txtFilter.TabIndex = 1;
        // 
        // btnQuery
        // 
        btnQuery.Location = new Point(336, 23);
        btnQuery.Name = "btnQuery";
        btnQuery.Size = new Size(88, 30);
        btnQuery.TabIndex = 2;
        btnQuery.Text = "查询";
        btnQuery.UseVisualStyleBackColor = true;
        btnQuery.Click += btnQuery_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.Location = new Point(432, 23);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(88, 30);
        btnRefresh.TabIndex = 3;
        btnRefresh.Text = "刷新";
        btnRefresh.UseVisualStyleBackColor = true;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // gbInput
        // 
        gbInput.Controls.Add(lblName);
        gbInput.Controls.Add(txtName);
        gbInput.Controls.Add(lblIdNumber);
        gbInput.Controls.Add(txtIdNumber);
        gbInput.Controls.Add(lblPhone);
        gbInput.Controls.Add(txtPhone);
        gbInput.Controls.Add(lblRemark);
        gbInput.Controls.Add(txtRemark);
        gbInput.Controls.Add(btnAdd);
        gbInput.Controls.Add(btnUpdate);
        gbInput.Controls.Add(btnDelete);
        gbInput.Controls.Add(btnClearForm);
        gbInput.Location = new Point(12, 76);
        gbInput.Name = "gbInput";
        gbInput.Size = new Size(860, 110);
        gbInput.TabIndex = 1;
        gbInput.TabStop = false;
        gbInput.Text = "录入 / 编辑（双击列表行可回填）";
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Location = new Point(20, 33);
        lblName.Name = "lblName";
        lblName.Size = new Size(54, 20);
        lblName.TabIndex = 0;
        lblName.Text = "姓名：";
        // 
        // txtName
        // 
        txtName.Location = new Point(86, 30);
        txtName.Name = "txtName";
        txtName.Size = new Size(190, 27);
        txtName.TabIndex = 0;
        // 
        // lblIdNumber
        // 
        lblIdNumber.AutoSize = true;
        lblIdNumber.Location = new Point(20, 66);
        lblIdNumber.Name = "lblIdNumber";
        lblIdNumber.Size = new Size(70, 20);
        lblIdNumber.TabIndex = 2;
        lblIdNumber.Text = "身份证：";
        // 
        // txtIdNumber
        // 
        txtIdNumber.Location = new Point(86, 63);
        txtIdNumber.Name = "txtIdNumber";
        txtIdNumber.Size = new Size(190, 27);
        txtIdNumber.TabIndex = 1;
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.Location = new Point(296, 33);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(54, 20);
        lblPhone.TabIndex = 4;
        lblPhone.Text = "电话：";
        // 
        // txtPhone
        // 
        txtPhone.Location = new Point(362, 30);
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(190, 27);
        txtPhone.TabIndex = 2;
        // 
        // lblRemark
        // 
        lblRemark.AutoSize = true;
        lblRemark.Location = new Point(296, 66);
        lblRemark.Name = "lblRemark";
        lblRemark.Size = new Size(54, 20);
        lblRemark.TabIndex = 6;
        lblRemark.Text = "备注：";
        // 
        // txtRemark
        // 
        txtRemark.Location = new Point(362, 63);
        txtRemark.Name = "txtRemark";
        txtRemark.Size = new Size(190, 27);
        txtRemark.TabIndex = 3;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(572, 25);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(88, 32);
        btnAdd.TabIndex = 4;
        btnAdd.Text = "新增";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnUpdate
        // 
        btnUpdate.Location = new Point(668, 25);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(88, 32);
        btnUpdate.TabIndex = 5;
        btnUpdate.Text = "修改";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += btnUpdate_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(572, 63);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(88, 32);
        btnDelete.TabIndex = 6;
        btnDelete.Text = "删除";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        // 
        // btnClearForm
        // 
        btnClearForm.Location = new Point(668, 63);
        btnClearForm.Name = "btnClearForm";
        btnClearForm.Size = new Size(88, 32);
        btnClearForm.TabIndex = 7;
        btnClearForm.Text = "清空";
        btnClearForm.UseVisualStyleBackColor = true;
        btnClearForm.Click += btnClearForm_Click;
        // 
        // btnImport
        // 
        btnImport.Location = new Point(528, 23);
        btnImport.Name = "btnImport";
        btnImport.Size = new Size(88, 30);
        btnImport.TabIndex = 4;
        btnImport.Text = "导入▾";
        btnImport.UseVisualStyleBackColor = true;
        btnImport.Click += btnImport_Click;
        // 
        // cmsImport
        // 
        cmsImport.ImageScalingSize = new Size(20, 20);
        cmsImport.Items.AddRange(new ToolStripItem[] { miImportExcel, miImportWord, miImportTxt });
        cmsImport.Name = "cmsImport";
        cmsImport.Size = new Size(211, 84);
        // 
        // miImportExcel
        // 
        miImportExcel.Name = "miImportExcel";
        miImportExcel.Size = new Size(210, 26);
        miImportExcel.Text = "导入 Excel 文件";
        miImportExcel.Click += miImportExcel_Click;
        // 
        // miImportWord
        // 
        miImportWord.Name = "miImportWord";
        miImportWord.Size = new Size(210, 26);
        miImportWord.Text = "导入 Word 文件";
        miImportWord.Click += miImportWord_Click;
        // 
        // miImportTxt
        // 
        miImportTxt.Name = "miImportTxt";
        miImportTxt.Size = new Size(210, 26);
        miImportTxt.Text = "导入 TXT / CSV 文件";
        miImportTxt.Click += miImportTxt_Click;
        // 
        // dgv
        // 
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgv.Columns.AddRange(new DataGridViewColumn[] { colName, colIdNumber, colPhone, colRemark, colTime });
        dgv.Location = new Point(12, 194);
        dgv.MultiSelect = false;
        dgv.Name = "dgv";
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(860, 384);
        dgv.TabIndex = 2;
        dgv.CellDoubleClick += dgv_CellDoubleClick;
        // 
        // colName
        // 
        colName.HeaderText = "姓名";
        colName.MinimumWidth = 6;
        colName.Name = "colName";
        colName.ReadOnly = true;
        colName.Width = 110;
        // 
        // colIdNumber
        // 
        colIdNumber.HeaderText = "身份证号";
        colIdNumber.MinimumWidth = 6;
        colIdNumber.Name = "colIdNumber";
        colIdNumber.ReadOnly = true;
        colIdNumber.Width = 175;
        // 
        // colPhone
        // 
        colPhone.HeaderText = "电话";
        colPhone.MinimumWidth = 6;
        colPhone.Name = "colPhone";
        colPhone.ReadOnly = true;
        colPhone.Width = 125;
        // 
        // colRemark
        // 
        colRemark.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colRemark.HeaderText = "备注";
        colRemark.MinimumWidth = 6;
        colRemark.Name = "colRemark";
        colRemark.ReadOnly = true;
        // 
        // colTime
        // 
        colTime.HeaderText = "创建时间";
        colTime.MinimumWidth = 6;
        colTime.Name = "colTime";
        colTime.ReadOnly = true;
        colTime.Width = 150;
        // 
        // ss
        // 
        ss.ImageScalingSize = new Size(20, 20);
        ss.Items.AddRange(new ToolStripItem[] { lblStatus });
        ss.Location = new Point(0, 582);
        ss.Name = "ss";
        ss.Size = new Size(884, 26);
        ss.TabIndex = 3;
        ss.Text = "statusStrip1";
        // 
        // lblStatus
        // 
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(0, 20);
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(884, 608);
        Controls.Add(ss);
        Controls.Add(dgv);
        Controls.Add(gbInput);
        Controls.Add(gbFilter);
        Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "客户管理系统（ABP API 客户端）";
        Load += Form1_Load;
        gbFilter.ResumeLayout(false);
        gbFilter.PerformLayout();
        gbInput.ResumeLayout(false);
        gbInput.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ss.ResumeLayout(false);
        ss.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private GroupBox gbFilter;
    private Label lblFilter;
    private TextBox txtFilter;
    private Button btnQuery;
    private Button btnRefresh;
    private GroupBox gbInput;
    private Label lblName;
    private TextBox txtName;
    private Label lblIdNumber;
    private TextBox txtIdNumber;
    private Label lblPhone;
    private TextBox txtPhone;
    private Label lblRemark;
    private TextBox txtRemark;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClearForm;
    private Button btnImport;
    private ContextMenuStrip cmsImport;
    private ToolStripMenuItem miImportExcel;
    private ToolStripMenuItem miImportWord;
    private ToolStripMenuItem miImportTxt;
    private DataGridView dgv;
    private DataGridViewTextBoxColumn colName;
    private DataGridViewTextBoxColumn colIdNumber;
    private DataGridViewTextBoxColumn colPhone;
    private DataGridViewTextBoxColumn colRemark;
    private DataGridViewTextBoxColumn colTime;
    private StatusStrip ss;
    private ToolStripStatusLabel lblStatus;
}
