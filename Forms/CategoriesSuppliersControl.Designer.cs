#nullable enable
using CafeStockManager.Utils;

namespace CafeStockManager.Forms;

partial class CategoriesSuppliersControl
{
    private System.ComponentModel.IContainer? components = null;
    private TabControl tabMain = null!;
    private TabPage tabCategories = null!;
    private TabPage tabSuppliers = null!;

    // Categories Tab Controls
    private Panel pnlCatBody = null!;
    private Panel pnlCatSpacer = null!;
    private RoundedPanel grpCatGrid = null!;
    private DataGridView dgvCategories = null!;
    private RoundedPanel grpCatEditor = null!;
    private Label lblCatName = null!;
    private TextBox txtCatName = null!;
    private Label lblCatDesc = null!;
    private TextBox txtCatDesc = null!;
    private Label lblCatRoleNotice = null!;
    private RoundedButton btnCatNew = null!;
    private RoundedButton btnCatAdd = null!;
    private RoundedButton btnCatUpdate = null!;
    private RoundedButton btnCatDelete = null!;

    // Suppliers Tab Controls
    private Panel pnlSupBody = null!;
    private Panel pnlSupSpacer = null!;
    private RoundedPanel grpSupGrid = null!;
    private DataGridView dgvSuppliers = null!;
    private RoundedPanel grpSupEditor = null!;
    private Label lblCompanyName = null!;
    private TextBox txtCompanyName = null!;
    private Label lblContactPerson = null!;
    private TextBox txtContactPerson = null!;
    private Label lblPhone = null!;
    private TextBox txtPhone = null!;
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblSupRoleNotice = null!;
    private RoundedButton btnSupNew = null!;
    private RoundedButton btnSupAdd = null!;
    private RoundedButton btnSupUpdate = null!;
    private RoundedButton btnSupDelete = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        tabMain = new TabControl();
        tabCategories = new TabPage();
        pnlCatBody = new Panel();
        pnlCatSpacer = new Panel();
        grpCatGrid = new RoundedPanel();
        dgvCategories = new DataGridView();
        grpCatEditor = new RoundedPanel();
        btnCatDelete = new RoundedButton();
        btnCatUpdate = new RoundedButton();
        btnCatAdd = new RoundedButton();
        btnCatNew = new RoundedButton();
        lblCatRoleNotice = new Label();
        txtCatDesc = new TextBox();
        lblCatDesc = new Label();
        txtCatName = new TextBox();
        lblCatName = new Label();
        tabSuppliers = new TabPage();
        pnlSupBody = new Panel();
        pnlSupSpacer = new Panel();
        grpSupGrid = new RoundedPanel();
        dgvSuppliers = new DataGridView();
        grpSupEditor = new RoundedPanel();
        btnSupDelete = new RoundedButton();
        btnSupUpdate = new RoundedButton();
        btnSupAdd = new RoundedButton();
        btnSupNew = new RoundedButton();
        lblSupRoleNotice = new Label();
        txtEmail = new TextBox();
        lblEmail = new Label();
        txtPhone = new TextBox();
        lblPhone = new Label();
        txtContactPerson = new TextBox();
        lblContactPerson = new Label();
        txtCompanyName = new TextBox();
        lblCompanyName = new Label();
        tabMain.SuspendLayout();
        tabCategories.SuspendLayout();
        pnlCatBody.SuspendLayout();
        grpCatGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
        grpCatEditor.SuspendLayout();
        tabSuppliers.SuspendLayout();
        pnlSupBody.SuspendLayout();
        grpSupGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSuppliers).BeginInit();
        grpSupEditor.SuspendLayout();
        SuspendLayout();
        // 
        // tabMain
        // 
        tabMain.Controls.Add(tabCategories);
        tabMain.Controls.Add(tabSuppliers);
        tabMain.Dock = DockStyle.Fill;
        tabMain.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular);
        tabMain.Location = new Point(16, 16);
        tabMain.Name = "tabMain";
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(888, 568);
        tabMain.TabIndex = 0;
        // 
        // tabCategories
        // 
        tabCategories.BackColor = Color.FromArgb(235, 242, 236);
        tabCategories.Controls.Add(pnlCatBody);
        tabCategories.Location = new Point(4, 29);
        tabCategories.Name = "tabCategories";
        tabCategories.Padding = new Padding(12);
        tabCategories.Size = new Size(880, 535);
        tabCategories.TabIndex = 0;
        tabCategories.Text = "Kategoriler";
        // 
        // pnlCatBody
        // 
        pnlCatBody.BackColor = Color.FromArgb(235, 242, 236);
        pnlCatBody.Controls.Add(grpCatGrid);
        pnlCatBody.Controls.Add(pnlCatSpacer);
        pnlCatBody.Controls.Add(grpCatEditor);
        pnlCatBody.Dock = DockStyle.Fill;
        pnlCatBody.Location = new Point(12, 12);
        pnlCatBody.Name = "pnlCatBody";
        pnlCatBody.Size = new Size(856, 511);
        pnlCatBody.TabIndex = 0;
        // 
        // grpCatGrid
        // 
        grpCatGrid.Controls.Add(dgvCategories);
        grpCatGrid.Dock = DockStyle.Fill;
        grpCatGrid.Location = new Point(0, 0);
        grpCatGrid.Name = "grpCatGrid";
        grpCatGrid.Padding = new Padding(14, 46, 14, 14);
        grpCatGrid.Size = new Size(502, 511);
        grpCatGrid.TabIndex = 0;
        grpCatGrid.Text = "Kategori Listesi";
        // 
        // dgvCategories
        // 
        dgvCategories.Dock = DockStyle.Fill;
        dgvCategories.Location = new Point(14, 46);
        dgvCategories.Name = "dgvCategories";
        dgvCategories.Size = new Size(474, 451);
        dgvCategories.TabIndex = 0;
        dgvCategories.CellClick += dgvCategories_CellClick;
        // 
        // pnlCatSpacer
        // 
        pnlCatSpacer.BackColor = Color.FromArgb(235, 242, 236);
        pnlCatSpacer.Dock = DockStyle.Right;
        pnlCatSpacer.Location = new Point(502, 0);
        pnlCatSpacer.Name = "pnlCatSpacer";
        pnlCatSpacer.Size = new Size(14, 511);
        pnlCatSpacer.TabIndex = 2;
        // 
        // grpCatEditor
        // 
        grpCatEditor.Controls.Add(btnCatDelete);
        grpCatEditor.Controls.Add(btnCatUpdate);
        grpCatEditor.Controls.Add(btnCatAdd);
        grpCatEditor.Controls.Add(btnCatNew);
        grpCatEditor.Controls.Add(lblCatRoleNotice);
        grpCatEditor.Controls.Add(txtCatDesc);
        grpCatEditor.Controls.Add(lblCatDesc);
        grpCatEditor.Controls.Add(txtCatName);
        grpCatEditor.Controls.Add(lblCatName);
        grpCatEditor.Dock = DockStyle.Right;
        grpCatEditor.Location = new Point(516, 0);
        grpCatEditor.Name = "grpCatEditor";
        grpCatEditor.Padding = new Padding(16, 46, 16, 16);
        grpCatEditor.Size = new Size(340, 511);
        grpCatEditor.TabIndex = 1;
        grpCatEditor.Text = "Kategori Bilgileri";
        // 
        // lblCatName
        // 
        lblCatName.AutoSize = true;
        lblCatName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblCatName.ForeColor = Color.FromArgb(46, 37, 32);
        lblCatName.Location = new Point(16, 50);
        lblCatName.Name = "lblCatName";
        lblCatName.Size = new Size(88, 17);
        lblCatName.TabIndex = 0;
        lblCatName.Text = "Kategori Adı:";
        // 
        // txtCatName
        // 
        txtCatName.BorderStyle = BorderStyle.FixedSingle;
        txtCatName.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtCatName.Location = new Point(16, 70);
        txtCatName.Name = "txtCatName";
        txtCatName.Size = new Size(306, 26);
        txtCatName.TabIndex = 1;
        // 
        // lblCatDesc
        // 
        lblCatDesc.AutoSize = true;
        lblCatDesc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblCatDesc.ForeColor = Color.FromArgb(46, 37, 32);
        lblCatDesc.Location = new Point(16, 108);
        lblCatDesc.Name = "lblCatDesc";
        lblCatDesc.Size = new Size(68, 17);
        lblCatDesc.TabIndex = 2;
        lblCatDesc.Text = "Açıklama:";
        // 
        // txtCatDesc
        // 
        txtCatDesc.BorderStyle = BorderStyle.FixedSingle;
        txtCatDesc.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtCatDesc.Location = new Point(16, 128);
        txtCatDesc.Multiline = true;
        txtCatDesc.Name = "txtCatDesc";
        txtCatDesc.Size = new Size(306, 92);
        txtCatDesc.TabIndex = 3;
        // 
        // lblCatRoleNotice
        // 
        lblCatRoleNotice.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblCatRoleNotice.ForeColor = Color.FromArgb(184, 118, 72);
        lblCatRoleNotice.Location = new Point(16, 232);
        lblCatRoleNotice.Name = "lblCatRoleNotice";
        lblCatRoleNotice.Size = new Size(306, 34);
        lblCatRoleNotice.TabIndex = 4;
        lblCatRoleNotice.Text = "Salt okunur mod: Kategori ekleme, güncelleme ve silme yalnızca Admin yetkisindedir.";
        lblCatRoleNotice.Visible = false;
        // 
        // btnCatNew
        // 
        btnCatNew.Location = new Point(16, 278);
        btnCatNew.Name = "btnCatNew";
        btnCatNew.Size = new Size(146, 36);
        btnCatNew.TabIndex = 5;
        btnCatNew.Text = "Yeni";
        btnCatNew.Click += btnCatNew_Click;
        // 
        // btnCatAdd
        // 
        btnCatAdd.Location = new Point(176, 278);
        btnCatAdd.Name = "btnCatAdd";
        btnCatAdd.Size = new Size(146, 36);
        btnCatAdd.TabIndex = 6;
        btnCatAdd.Text = "+ Ekle";
        btnCatAdd.Click += btnCatAdd_Click;
        // 
        // btnCatUpdate
        // 
        btnCatUpdate.Location = new Point(16, 326);
        btnCatUpdate.Name = "btnCatUpdate";
        btnCatUpdate.Size = new Size(146, 36);
        btnCatUpdate.TabIndex = 7;
        btnCatUpdate.Text = "✎ Güncelle";
        btnCatUpdate.Click += btnCatUpdate_Click;
        // 
        // btnCatDelete
        // 
        btnCatDelete.Location = new Point(176, 326);
        btnCatDelete.Name = "btnCatDelete";
        btnCatDelete.Size = new Size(146, 36);
        btnCatDelete.TabIndex = 8;
        btnCatDelete.Text = "✕ Sil";
        btnCatDelete.Click += btnCatDelete_Click;
        // 
        // tabSuppliers
        // 
        tabSuppliers.BackColor = Color.FromArgb(235, 242, 236);
        tabSuppliers.Controls.Add(pnlSupBody);
        tabSuppliers.Location = new Point(4, 29);
        tabSuppliers.Name = "tabSuppliers";
        tabSuppliers.Padding = new Padding(12);
        tabSuppliers.Size = new Size(880, 535);
        tabSuppliers.TabIndex = 1;
        tabSuppliers.Text = "Tedarikçiler";
        // 
        // pnlSupBody
        // 
        pnlSupBody.BackColor = Color.FromArgb(235, 242, 236);
        pnlSupBody.Controls.Add(grpSupGrid);
        pnlSupBody.Controls.Add(pnlSupSpacer);
        pnlSupBody.Controls.Add(grpSupEditor);
        pnlSupBody.Dock = DockStyle.Fill;
        pnlSupBody.Location = new Point(12, 12);
        pnlSupBody.Name = "pnlSupBody";
        pnlSupBody.Size = new Size(856, 511);
        pnlSupBody.TabIndex = 0;
        // 
        // grpSupGrid
        // 
        grpSupGrid.Controls.Add(dgvSuppliers);
        grpSupGrid.Dock = DockStyle.Fill;
        grpSupGrid.Location = new Point(0, 0);
        grpSupGrid.Name = "grpSupGrid";
        grpSupGrid.Padding = new Padding(14, 46, 14, 14);
        grpSupGrid.Size = new Size(502, 511);
        grpSupGrid.TabIndex = 0;
        grpSupGrid.Text = "Tedarikçi Listesi";
        // 
        // dgvSuppliers
        // 
        dgvSuppliers.Dock = DockStyle.Fill;
        dgvSuppliers.Location = new Point(14, 46);
        dgvSuppliers.Name = "dgvSuppliers";
        dgvSuppliers.Size = new Size(474, 451);
        dgvSuppliers.TabIndex = 0;
        dgvSuppliers.CellClick += dgvSuppliers_CellClick;
        // 
        // pnlSupSpacer
        // 
        pnlSupSpacer.BackColor = Color.FromArgb(235, 242, 236);
        pnlSupSpacer.Dock = DockStyle.Right;
        pnlSupSpacer.Location = new Point(502, 0);
        pnlSupSpacer.Name = "pnlSupSpacer";
        pnlSupSpacer.Size = new Size(14, 511);
        pnlSupSpacer.TabIndex = 2;
        // 
        // grpSupEditor
        // 
        grpSupEditor.Controls.Add(btnSupDelete);
        grpSupEditor.Controls.Add(btnSupUpdate);
        grpSupEditor.Controls.Add(btnSupAdd);
        grpSupEditor.Controls.Add(btnSupNew);
        grpSupEditor.Controls.Add(lblSupRoleNotice);
        grpSupEditor.Controls.Add(txtEmail);
        grpSupEditor.Controls.Add(lblEmail);
        grpSupEditor.Controls.Add(txtPhone);
        grpSupEditor.Controls.Add(lblPhone);
        grpSupEditor.Controls.Add(txtContactPerson);
        grpSupEditor.Controls.Add(lblContactPerson);
        grpSupEditor.Controls.Add(txtCompanyName);
        grpSupEditor.Controls.Add(lblCompanyName);
        grpSupEditor.Dock = DockStyle.Right;
        grpSupEditor.Location = new Point(516, 0);
        grpSupEditor.Name = "grpSupEditor";
        grpSupEditor.Padding = new Padding(16, 46, 16, 16);
        grpSupEditor.Size = new Size(340, 511);
        grpSupEditor.TabIndex = 1;
        grpSupEditor.Text = "Tedarikçi Bilgileri";
        // 
        // lblCompanyName
        // 
        lblCompanyName.AutoSize = true;
        lblCompanyName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblCompanyName.ForeColor = Color.FromArgb(46, 37, 32);
        lblCompanyName.Location = new Point(16, 50);
        lblCompanyName.Name = "lblCompanyName";
        lblCompanyName.Size = new Size(79, 17);
        lblCompanyName.TabIndex = 0;
        lblCompanyName.Text = "Firma Adı:";
        // 
        // txtCompanyName
        // 
        txtCompanyName.BorderStyle = BorderStyle.FixedSingle;
        txtCompanyName.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtCompanyName.Location = new Point(16, 70);
        txtCompanyName.Name = "txtCompanyName";
        txtCompanyName.Size = new Size(306, 26);
        txtCompanyName.TabIndex = 1;
        // 
        // lblContactPerson
        // 
        lblContactPerson.AutoSize = true;
        lblContactPerson.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblContactPerson.ForeColor = Color.FromArgb(46, 37, 32);
        lblContactPerson.Location = new Point(16, 106);
        lblContactPerson.Name = "lblContactPerson";
        lblContactPerson.Size = new Size(88, 17);
        lblContactPerson.TabIndex = 2;
        lblContactPerson.Text = "Yetkili Kişi:";
        // 
        // txtContactPerson
        // 
        txtContactPerson.BorderStyle = BorderStyle.FixedSingle;
        txtContactPerson.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtContactPerson.Location = new Point(16, 126);
        txtContactPerson.Name = "txtContactPerson";
        txtContactPerson.Size = new Size(306, 26);
        txtContactPerson.TabIndex = 3;
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPhone.ForeColor = Color.FromArgb(46, 37, 32);
        lblPhone.Location = new Point(16, 162);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(60, 17);
        lblPhone.TabIndex = 4;
        lblPhone.Text = "Telefon:";
        // 
        // txtPhone
        // 
        txtPhone.BorderStyle = BorderStyle.FixedSingle;
        txtPhone.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtPhone.Location = new Point(16, 182);
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(306, 26);
        txtPhone.TabIndex = 5;
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblEmail.ForeColor = Color.FromArgb(46, 37, 32);
        lblEmail.Location = new Point(16, 218);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(57, 17);
        lblEmail.TabIndex = 6;
        lblEmail.Text = "E-Posta:";
        // 
        // txtEmail
        // 
        txtEmail.BorderStyle = BorderStyle.FixedSingle;
        txtEmail.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtEmail.Location = new Point(16, 238);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(306, 26);
        txtEmail.TabIndex = 7;
        // 
        // lblSupRoleNotice
        // 
        lblSupRoleNotice.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblSupRoleNotice.ForeColor = Color.FromArgb(184, 118, 72);
        lblSupRoleNotice.Location = new Point(16, 274);
        lblSupRoleNotice.Name = "lblSupRoleNotice";
        lblSupRoleNotice.Size = new Size(306, 34);
        lblSupRoleNotice.TabIndex = 8;
        lblSupRoleNotice.Text = "Salt okunur mod: Tedarikçi ekleme, güncelleme ve silme yalnızca Admin yetkisindedir.";
        lblSupRoleNotice.Visible = false;
        // 
        // btnSupNew
        // 
        btnSupNew.Location = new Point(16, 318);
        btnSupNew.Name = "btnSupNew";
        btnSupNew.Size = new Size(146, 36);
        btnSupNew.TabIndex = 9;
        btnSupNew.Text = "Yeni";
        btnSupNew.Click += btnSupNew_Click;
        // 
        // btnSupAdd
        // 
        btnSupAdd.Location = new Point(176, 318);
        btnSupAdd.Name = "btnSupAdd";
        btnSupAdd.Size = new Size(146, 36);
        btnSupAdd.TabIndex = 10;
        btnSupAdd.Text = "+ Ekle";
        btnSupAdd.Click += btnSupAdd_Click;
        // 
        // btnSupUpdate
        // 
        btnSupUpdate.Location = new Point(16, 366);
        btnSupUpdate.Name = "btnSupUpdate";
        btnSupUpdate.Size = new Size(146, 36);
        btnSupUpdate.TabIndex = 11;
        btnSupUpdate.Text = "✎ Güncelle";
        btnSupUpdate.Click += btnSupUpdate_Click;
        // 
        // btnSupDelete
        // 
        btnSupDelete.Location = new Point(176, 366);
        btnSupDelete.Name = "btnSupDelete";
        btnSupDelete.Size = new Size(146, 36);
        btnSupDelete.TabIndex = 12;
        btnSupDelete.Text = "✕ Sil";
        btnSupDelete.Click += btnSupDelete_Click;
        // 
        // CategoriesSuppliersControl
        // 
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(235, 242, 236);
        Controls.Add(tabMain);
        Name = "CategoriesSuppliersControl";
        Padding = new Padding(16);
        Size = new Size(920, 600);
        tabMain.ResumeLayout(false);
        tabCategories.ResumeLayout(false);
        pnlCatBody.ResumeLayout(false);
        grpCatGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
        grpCatEditor.ResumeLayout(false);
        grpCatEditor.PerformLayout();
        tabSuppliers.ResumeLayout(false);
        pnlSupBody.ResumeLayout(false);
        grpSupGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvSuppliers).EndInit();
        grpSupEditor.ResumeLayout(false);
        grpSupEditor.PerformLayout();
        ResumeLayout(false);
    }

    #endregion
}
