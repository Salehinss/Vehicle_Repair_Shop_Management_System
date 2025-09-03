namespace Vehicle_Repair_Shop_management_System
{
    partial class serviceMngmnt
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtService_Id = new System.Windows.Forms.TextBox();
            this.serviceId = new System.Windows.Forms.Label();
            this.serviceName = new System.Windows.Forms.Label();
            this.txtService_Name = new System.Windows.Forms.TextBox();
            this.price = new System.Windows.Forms.Label();
            this.textPrice = new System.Windows.Forms.TextBox();
            this.category = new System.Windows.Forms.Label();
            this.serviceCategory = new System.Windows.Forms.ComboBox();
            this.search = new System.Windows.Forms.Label();
            this.txtSrch = new System.Windows.Forms.TextBox();
            this.addBtn = new System.Windows.Forms.Button();
            this.deleteBtn = new System.Windows.Forms.Button();
            this.showBtn = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.service_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.service_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.s_price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ctg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.backBtn = new System.Windows.Forms.Button();
            this.logoutBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtService_Id
            // 
            this.txtService_Id.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.txtService_Id.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.txtService_Id.Location = new System.Drawing.Point(230, 26);
            this.txtService_Id.Name = "txtService_Id";
            this.txtService_Id.ReadOnly = true;
            this.txtService_Id.Size = new System.Drawing.Size(250, 29);
            this.txtService_Id.TabIndex = 0;
            // 
            // serviceId
            // 
            this.serviceId.AutoSize = true;
            this.serviceId.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.serviceId.Location = new System.Drawing.Point(40, 29);
            this.serviceId.Name = "serviceId";
            this.serviceId.Size = new System.Drawing.Size(105, 24);
            this.serviceId.TabIndex = 1;
            this.serviceId.Text = "Service ID";
            this.serviceId.Click += new System.EventHandler(this.service_Id_Click);
            // 
            // serviceName
            // 
            this.serviceName.AutoSize = true;
            this.serviceName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.serviceName.Location = new System.Drawing.Point(40, 87);
            this.serviceName.Name = "serviceName";
            this.serviceName.Size = new System.Drawing.Size(141, 24);
            this.serviceName.TabIndex = 2;
            this.serviceName.Text = "Service Name";
            // 
            // txtService_Name
            // 
            this.txtService_Name.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtService_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.txtService_Name.Location = new System.Drawing.Point(230, 84);
            this.txtService_Name.Name = "txtService_Name";
            this.txtService_Name.Size = new System.Drawing.Size(250, 29);
            this.txtService_Name.TabIndex = 3;
            this.txtService_Name.Click += new System.EventHandler(this.label2_Click);
            // 
            // price
            // 
            this.price.AutoSize = true;
            this.price.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.price.Location = new System.Drawing.Point(40, 145);
            this.price.Name = "price";
            this.price.Size = new System.Drawing.Size(134, 24);
            this.price.TabIndex = 4;
            this.price.Text = "Service Price";
            this.price.Click += new System.EventHandler(this.label2_Click);
            // 
            // textPrice
            // 
            this.textPrice.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.textPrice.Location = new System.Drawing.Point(230, 142);
            this.textPrice.Name = "textPrice";
            this.textPrice.Size = new System.Drawing.Size(250, 29);
            this.textPrice.TabIndex = 5;
            this.textPrice.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // category
            // 
            this.category.AutoSize = true;
            this.category.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.category.Location = new System.Drawing.Point(40, 203);
            this.category.Name = "category";
            this.category.Size = new System.Drawing.Size(93, 24);
            this.category.TabIndex = 6;
            this.category.Text = "Category";
            // 
            // serviceCategory
            // 
            this.serviceCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.serviceCategory.FormattingEnabled = true;
            this.serviceCategory.Items.AddRange(new object[] {
            "🔧 General Services",
            "🚗 Mechanical Services",
            "⚡ Electrical & Electronics",
            "🛠️ Body & Exterior",
            "🧰 Advanced / Specialized"});
            this.serviceCategory.Location = new System.Drawing.Point(230, 203);
            this.serviceCategory.Name = "serviceCategory";
            this.serviceCategory.Size = new System.Drawing.Size(250, 26);
            this.serviceCategory.TabIndex = 7;
            // 
            // search
            // 
            this.search.AutoSize = true;
            this.search.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.search.Location = new System.Drawing.Point(40, 261);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(76, 24);
            this.search.TabIndex = 8;
            this.search.Text = "Search";
            // 
            // txtSrch
            // 
            this.txtSrch.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtSrch.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.txtSrch.Location = new System.Drawing.Point(230, 261);
            this.txtSrch.Name = "txtSrch";
            this.txtSrch.Size = new System.Drawing.Size(250, 29);
            this.txtSrch.TabIndex = 9;
            // 
            // addBtn
            // 
            this.addBtn.BackColor = System.Drawing.Color.Black;
            this.addBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.addBtn.Location = new System.Drawing.Point(570, 80);
            this.addBtn.Name = "addBtn";
            this.addBtn.Size = new System.Drawing.Size(90, 40);
            this.addBtn.TabIndex = 10;
            this.addBtn.Text = "ADD";
            this.addBtn.UseVisualStyleBackColor = false;
            this.addBtn.Click += new System.EventHandler(this.addBtn_Click);
            // 
            // deleteBtn
            // 
            this.deleteBtn.BackColor = System.Drawing.Color.Black;
            this.deleteBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.deleteBtn.Location = new System.Drawing.Point(680, 80);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(90, 40);
            this.deleteBtn.TabIndex = 11;
            this.deleteBtn.Text = "DELETE";
            this.deleteBtn.UseVisualStyleBackColor = false;
            this.deleteBtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // showBtn
            // 
            this.showBtn.BackColor = System.Drawing.Color.Black;
            this.showBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.showBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.showBtn.Location = new System.Drawing.Point(570, 142);
            this.showBtn.Name = "showBtn";
            this.showBtn.Size = new System.Drawing.Size(200, 40);
            this.showBtn.TabIndex = 12;
            this.showBtn.Text = "SHOW>>";
            this.showBtn.UseVisualStyleBackColor = false;
            this.showBtn.Click += new System.EventHandler(this.showBtn_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.service_Id,
            this.service_name,
            this.s_price,
            this.ctg});
            this.dataGridView1.GridColor = System.Drawing.SystemColors.Desktop;
            this.dataGridView1.Location = new System.Drawing.Point(37, 310);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(820, 265);
            this.dataGridView1.TabIndex = 13;
            // 
            // service_Id
            // 
            this.service_Id.FillWeight = 93.75647F;
            this.service_Id.HeaderText = "Service ID";
            this.service_Id.Name = "service_Id";
            // 
            // service_name
            // 
            this.service_name.FillWeight = 102.3158F;
            this.service_name.HeaderText = "Service Name";
            this.service_name.Name = "service_name";
            // 
            // s_price
            // 
            this.s_price.FillWeight = 104.0564F;
            this.s_price.HeaderText = "Service Price";
            this.s_price.Name = "s_price";
            // 
            // ctg
            // 
            this.ctg.FillWeight = 99.8713F;
            this.ctg.HeaderText = "Category";
            this.ctg.Name = "ctg";
            // 
            // backBtn
            // 
            this.backBtn.BackColor = System.Drawing.Color.Black;
            this.backBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.backBtn.Location = new System.Drawing.Point(10, 580);
            this.backBtn.Name = "backBtn";
            this.backBtn.Size = new System.Drawing.Size(81, 26);
            this.backBtn.TabIndex = 14;
            this.backBtn.Text = "<Back";
            this.backBtn.UseVisualStyleBackColor = false;
            // 
            // logoutBtn
            // 
            this.logoutBtn.BackColor = System.Drawing.Color.Black;
            this.logoutBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logoutBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.logoutBtn.Location = new System.Drawing.Point(791, 580);
            this.logoutBtn.Name = "logoutBtn";
            this.logoutBtn.Size = new System.Drawing.Size(81, 26);
            this.logoutBtn.TabIndex = 15;
            this.logoutBtn.Text = "Log Out";
            this.logoutBtn.UseVisualStyleBackColor = false;
            // 
            // serviceMngmnt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.ClientSize = new System.Drawing.Size(884, 611);
            this.Controls.Add(this.logoutBtn);
            this.Controls.Add(this.backBtn);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.showBtn);
            this.Controls.Add(this.deleteBtn);
            this.Controls.Add(this.addBtn);
            this.Controls.Add(this.txtSrch);
            this.Controls.Add(this.search);
            this.Controls.Add(this.serviceCategory);
            this.Controls.Add(this.category);
            this.Controls.Add(this.textPrice);
            this.Controls.Add(this.price);
            this.Controls.Add(this.txtService_Name);
            this.Controls.Add(this.serviceName);
            this.Controls.Add(this.serviceId);
            this.Controls.Add(this.txtService_Id);
            this.Name = "serviceMngmnt";
            this.Text = "Service Management";
            this.Load += new System.EventHandler(this.serviceMngmnt_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtService_Id;
        private System.Windows.Forms.Label serviceId;
        private System.Windows.Forms.Label serviceName;
        private System.Windows.Forms.TextBox txtService_Name;
        private System.Windows.Forms.Label price;
        private System.Windows.Forms.TextBox textPrice;
        private System.Windows.Forms.Label category;
        private System.Windows.Forms.ComboBox serviceCategory;
        private System.Windows.Forms.Label search;
        private System.Windows.Forms.TextBox txtSrch;
        private System.Windows.Forms.Button addBtn;
        private System.Windows.Forms.Button deleteBtn;
        private System.Windows.Forms.Button showBtn;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn service_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn service_name;
        private System.Windows.Forms.DataGridViewTextBoxColumn s_price;
        private System.Windows.Forms.DataGridViewTextBoxColumn ctg;
        private System.Windows.Forms.Button backBtn;
        private System.Windows.Forms.Button logoutBtn;
    }
}