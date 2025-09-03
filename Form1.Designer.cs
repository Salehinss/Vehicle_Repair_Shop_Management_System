namespace Vehicle_Repair_Shop_management_System
{
    partial class Login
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
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.logintitle = new System.Windows.Forms.Label();
            this.usernamelevel = new System.Windows.Forms.Label();
            this.passlevel = new System.Windows.Forms.Label();
            this.vrms = new System.Windows.Forms.Label();
            this.btnNext = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.SystemColors.Window;
            this.txtUsername.Font = new System.Drawing.Font("Georgia", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsername.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txtUsername.Location = new System.Drawing.Point(390, 300);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(250, 31);
            this.txtUsername.TabIndex = 2;
            this.txtUsername.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.SystemColors.Window;
            this.txtPassword.Font = new System.Drawing.Font("Georgia", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txtPassword.Location = new System.Drawing.Point(390, 350);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(250, 31);
            this.txtPassword.TabIndex = 3;
            this.txtPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // logintitle
            // 
            this.logintitle.BackColor = System.Drawing.Color.LightSteelBlue;
            this.logintitle.Font = new System.Drawing.Font("Lucida Calligraphy", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logintitle.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.logintitle.Location = new System.Drawing.Point(372, 210);
            this.logintitle.Name = "logintitle";
            this.logintitle.Size = new System.Drawing.Size(150, 40);
            this.logintitle.TabIndex = 0;
            this.logintitle.Text = "LOGIN";
            // 
            // usernamelevel
            // 
            this.usernamelevel.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.usernamelevel.Font = new System.Drawing.Font("Rockwell Condensed", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usernamelevel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.usernamelevel.Location = new System.Drawing.Point(250, 300);
            this.usernamelevel.Name = "usernamelevel";
            this.usernamelevel.Size = new System.Drawing.Size(100, 30);
            this.usernamelevel.TabIndex = 4;
            this.usernamelevel.Text = "Username :";
            this.usernamelevel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // passlevel
            // 
            this.passlevel.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.passlevel.Font = new System.Drawing.Font("Rockwell Condensed", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passlevel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.passlevel.Location = new System.Drawing.Point(250, 350);
            this.passlevel.Name = "passlevel";
            this.passlevel.Size = new System.Drawing.Size(100, 30);
            this.passlevel.TabIndex = 5;
            this.passlevel.Text = "Password :";
            this.passlevel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // vrms
            // 
            this.vrms.AutoSize = true;
            this.vrms.Font = new System.Drawing.Font("Cambria", 27.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vrms.ForeColor = System.Drawing.Color.Maroon;
            this.vrms.Location = new System.Drawing.Point(101, 80);
            this.vrms.Name = "vrms";
            this.vrms.Size = new System.Drawing.Size(692, 43);
            this.vrms.TabIndex = 6;
            this.vrms.Text = "Vehicle Repair Shop Management System";
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnNext.Font = new System.Drawing.Font("Cambria", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.Location = new System.Drawing.Point(752, 536);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(94, 46);
            this.btnNext.TabIndex = 7;
            this.btnNext.Text = "NEXT>>";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.ClientSize = new System.Drawing.Size(884, 611);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.vrms);
            this.Controls.Add(this.passlevel);
            this.Controls.Add(this.usernamelevel);
            this.Controls.Add(this.logintitle);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUsername);
            this.Name = "Login";
            this.Text = "Login Page";
            this.Load += new System.EventHandler(this.Login_Load_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label logintitle;
        private System.Windows.Forms.Label usernamelevel;
        private System.Windows.Forms.Label passlevel;
        private System.Windows.Forms.Label vrms;
        private System.Windows.Forms.Button btnNext;
    }
}

