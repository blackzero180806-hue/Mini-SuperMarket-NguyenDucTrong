namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        private System.ComponentModel.IContainer components = null;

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
            txtId = new System.Windows.Forms.TextBox();
            txtCategoryName = new System.Windows.Forms.TextBox();
            txtDescription = new System.Windows.Forms.TextBox();
            txtKeyword = new System.Windows.Forms.TextBox();
            btnLoad = new System.Windows.Forms.Button();
            btnAdd = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btnSearch = new System.Windows.Forms.Button();
            dgvCategories = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();

            // txtId
            txtId.Location = new System.Drawing.Point(25, 25);
            txtId.Name = "txtId";
            txtId.PlaceholderText = "ID";
            txtId.ReadOnly = true;
            txtId.Size = new System.Drawing.Size(80, 23);
            txtId.TabIndex = 0;

            // txtCategoryName
            txtCategoryName.Location = new System.Drawing.Point(125, 25);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.PlaceholderText = "Tên nhóm hàng";
            txtCategoryName.Size = new System.Drawing.Size(180, 23);
            txtCategoryName.TabIndex = 1;

            // txtDescription
            txtDescription.Location = new System.Drawing.Point(325, 25);
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Mô tả";
            txtDescription.Size = new System.Drawing.Size(200, 23);
            txtDescription.TabIndex = 2;

            // txtKeyword
            txtKeyword.Location = new System.Drawing.Point(545, 25);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Tìm kiếm...";
            txtKeyword.Size = new System.Drawing.Size(190, 23);
            txtKeyword.TabIndex = 3;

            // btnLoad
            btnLoad.Location = new System.Drawing.Point(25, 70);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new System.Drawing.Size(110, 30);
            btnLoad.TabIndex = 4;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;

            // btnAdd
            btnAdd.Location = new System.Drawing.Point(175, 70);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(110, 30);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            // btnUpdate
            btnUpdate.Location = new System.Drawing.Point(325, 70);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(110, 30);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.Location = new System.Drawing.Point(475, 70);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(110, 30);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            // btnSearch
            btnSearch.Location = new System.Drawing.Point(625, 70);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new System.Drawing.Size(110, 30);
            btnSearch.TabIndex = 8;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            // dgvCategories
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new System.Drawing.Point(25, 120);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new System.Drawing.Size(710, 315);
            dgvCategories.TabIndex = 9;
            dgvCategories.CellClick += dgvCategories_CellClick;

            // FormCategoryManagement
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(760, 460);
            Controls.Add(dgvCategories);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(txtKeyword);
            Controls.Add(txtDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(txtId);
            Name = "FormCategoryManagement";
            Text = "Quản lý nhóm hàng";
            Load += FormCategoryManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtCategoryName;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvCategories;
    }
}