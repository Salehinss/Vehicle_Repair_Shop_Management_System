namespace Vehicle_Repair_Shop_management_System
{
    partial class Adminpanel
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
            this.admin_Name = new System.Windows.Forms.TextBox();
            this.serviceManagement = new System.Windows.Forms.Button();
            this.emp = new System.Windows.Forms.Button();
            this.report = new System.Windows.Forms.Button();
            this.Acc = new System.Windows.Forms.Button();
            this.tech = new System.Windows.Forms.Button();
            this.admin_Id = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // admin_Name
            // 
            this.admin_Name.BackColor = System.Drawing.Color.LightSteelBlue;
            this.admin_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.admin_Name.Location = new System.Drawing.Point(12, 12);
            this.admin_Name.Name = "admin_Name";
            this.admin_Name.ReadOnly = true;
            this.admin_Name.Size = new System.Drawing.Size(250, 29);
            this.admin_Name.TabIndex = 0;
            // 
            // serviceManagement
            // 
            this.serviceManagement.BackColor = System.Drawing.Color.SteelBlue;
            this.serviceManagement.Font = new System.Drawing.Font("Lucida Fax", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.serviceManagement.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.serviceManagement.Location = new System.Drawing.Point(131, 140);
            this.serviceManagement.Name = "serviceManagement";
            this.serviceManagement.Size = new System.Drawing.Size(250, 95);
            this.serviceManagement.TabIndex = 1;
            this.serviceManagement.Text = "Service Management>";
            this.serviceManagement.UseVisualStyleBackColor = false;
            // 
            // emp
            // 
            this.emp.BackColor = System.Drawing.Color.SteelBlue;
            this.emp.Font = new System.Drawing.Font("Lucida Fax", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emp.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.emp.Location = new System.Drawing.Point(516, 140);
            this.emp.Name = "emp";
            this.emp.Size = new System.Drawing.Size(250, 95);
            this.emp.TabIndex = 2;
            this.emp.Text = "Front Desk Employee>";
            this.emp.UseVisualStyleBackColor = false;
            this.emp.Click += new System.EventHandler(this.button2_Click);
            // 
            // report
            // 
            this.report.BackColor = System.Drawing.Color.DarkGray;
            this.report.Font = new System.Drawing.Font("Lucida Fax", 15.75F, System.Drawing.FontStyle.Bold);
            this.report.Location = new System.Drawing.Point(322, 490);
            this.report.Name = "report";
            this.report.Size = new System.Drawing.Size(250, 75);
            this.report.TabIndex = 4;
            this.report.Text = "Show Details>>";
            this.report.UseVisualStyleBackColor = false;
            this.report.Click += new System.EventHandler(this.report_Click);
            // 
            // Acc
            // 
            this.Acc.BackColor = System.Drawing.Color.SteelBlue;
            this.Acc.Font = new System.Drawing.Font("Lucida Fax", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Acc.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Acc.Location = new System.Drawing.Point(516, 340);
            this.Acc.Name = "Acc";
            this.Acc.Size = new System.Drawing.Size(250, 95);
            this.Acc.TabIndex = 5;
            this.Acc.Text = "Accountants>";
            this.Acc.UseVisualStyleBackColor = false;
            // 
            // tech
            // 
            this.tech.BackColor = System.Drawing.Color.SteelBlue;
            this.tech.Font = new System.Drawing.Font("Lucida Fax", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tech.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.tech.Location = new System.Drawing.Point(131, 340);
            this.tech.Name = "tech";
            this.tech.Size = new System.Drawing.Size(250, 95);
            this.tech.TabIndex = 6;
            this.tech.Text = "Technicians>";
            this.tech.UseVisualStyleBackColor = false;
            // 
            // admin_Id
            // 
            this.admin_Id.BackColor = System.Drawing.Color.LightSteelBlue;
            this.admin_Id.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.admin_Id.Location = new System.Drawing.Point(12, 47);
            this.admin_Id.Name = "admin_Id";
            this.admin_Id.ReadOnly = true;
            this.admin_Id.Size = new System.Drawing.Size(250, 29);
            this.admin_Id.TabIndex = 7;
            // 
            // Adminpanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.ClientSize = new System.Drawing.Size(884, 611);
            this.Controls.Add(this.admin_Id);
            this.Controls.Add(this.tech);
            this.Controls.Add(this.Acc);
            this.Controls.Add(this.report);
            this.Controls.Add(this.emp);
            this.Controls.Add(this.serviceManagement);
            this.Controls.Add(this.admin_Name);
            this.Name = "Adminpanel";
            this.Text = "Admin Panel";
            this.Load += new System.EventHandler(this.Adminpanel_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox admin_Name;
        private System.Windows.Forms.Button serviceManagement;
        private System.Windows.Forms.Button emp;
        private System.Windows.Forms.Button report;
        private System.Windows.Forms.Button Acc;
        private System.Windows.Forms.Button tech;
        private System.Windows.Forms.TextBox admin_Id;
    }
}