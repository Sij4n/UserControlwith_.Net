namespace UsrControl
{
    partial class UClogin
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl_login = new System.Windows.Forms.Label();
            this.lbl_username = new System.Windows.Forms.Label();
            this.lbl_password = new System.Windows.Forms.Label();
            this.txt_username = new System.Windows.Forms.TextBox();
            this.txt_password = new System.Windows.Forms.TextBox();
            this.btn_adduser = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.lbl_repassword = new System.Windows.Forms.Label();
            this.txtretypepass = new System.Windows.Forms.TextBox();
            this.lbl_usertype = new System.Windows.Forms.Label();
            this.cbousertype = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_ID = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lbl_login
            // 
            this.lbl_login.BackColor = System.Drawing.Color.Blue;
            this.lbl_login.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_login.Location = new System.Drawing.Point(3, 10);
            this.lbl_login.Name = "lbl_login";
            this.lbl_login.Size = new System.Drawing.Size(409, 30);
            this.lbl_login.TabIndex = 0;
            this.lbl_login.Text = "Add User";
            this.lbl_login.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_username
            // 
            this.lbl_username.AutoSize = true;
            this.lbl_username.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_username.Location = new System.Drawing.Point(66, 94);
            this.lbl_username.Name = "lbl_username";
            this.lbl_username.Size = new System.Drawing.Size(70, 16);
            this.lbl_username.TabIndex = 1;
            this.lbl_username.Text = "Username";
            // 
            // lbl_password
            // 
            this.lbl_password.AutoSize = true;
            this.lbl_password.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_password.Location = new System.Drawing.Point(69, 140);
            this.lbl_password.Name = "lbl_password";
            this.lbl_password.Size = new System.Drawing.Size(67, 16);
            this.lbl_password.TabIndex = 2;
            this.lbl_password.Text = "Password";
            // 
            // txt_username
            // 
            this.txt_username.Location = new System.Drawing.Point(151, 94);
            this.txt_username.Name = "txt_username";
            this.txt_username.Size = new System.Drawing.Size(119, 20);
            this.txt_username.TabIndex = 1;
            // 
            // txt_password
            // 
            this.txt_password.Location = new System.Drawing.Point(151, 136);
            this.txt_password.Name = "txt_password";
            this.txt_password.PasswordChar = '*';
            this.txt_password.Size = new System.Drawing.Size(119, 20);
            this.txt_password.TabIndex = 2;
            // 
            // btn_adduser
            // 
            this.btn_adduser.Location = new System.Drawing.Point(115, 280);
            this.btn_adduser.Name = "btn_adduser";
            this.btn_adduser.Size = new System.Drawing.Size(75, 23);
            this.btn_adduser.TabIndex = 5;
            this.btn_adduser.Text = "Add User";
            this.btn_adduser.UseVisualStyleBackColor = true;
            this.btn_adduser.Click += new System.EventHandler(this.btn_login_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(212, 280);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(75, 23);
            this.btn_cancel.TabIndex = 6;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // lbl_repassword
            // 
            this.lbl_repassword.AutoSize = true;
            this.lbl_repassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_repassword.Location = new System.Drawing.Point(12, 182);
            this.lbl_repassword.Name = "lbl_repassword";
            this.lbl_repassword.Size = new System.Drawing.Size(124, 16);
            this.lbl_repassword.TabIndex = 1;
            this.lbl_repassword.Text = "Re-Type Password";
            // 
            // txtretypepass
            // 
            this.txtretypepass.Location = new System.Drawing.Point(151, 178);
            this.txtretypepass.Name = "txtretypepass";
            this.txtretypepass.PasswordChar = '*';
            this.txtretypepass.Size = new System.Drawing.Size(119, 20);
            this.txtretypepass.TabIndex = 3;
            // 
            // lbl_usertype
            // 
            this.lbl_usertype.AutoSize = true;
            this.lbl_usertype.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_usertype.Location = new System.Drawing.Point(65, 225);
            this.lbl_usertype.Name = "lbl_usertype";
            this.lbl_usertype.Size = new System.Drawing.Size(71, 16);
            this.lbl_usertype.TabIndex = 6;
            this.lbl_usertype.Text = "User Type";
            // 
            // cbousertype
            // 
            this.cbousertype.FormattingEnabled = true;
            this.cbousertype.Items.AddRange(new object[] {
            "Select",
            "Admin",
            "User"});
            this.cbousertype.Location = new System.Drawing.Point(151, 220);
            this.cbousertype.Name = "cbousertype";
            this.cbousertype.Size = new System.Drawing.Size(121, 21);
            this.cbousertype.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(116, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "ID";
            // 
            // txt_ID
            // 
            this.txt_ID.Location = new System.Drawing.Point(151, 50);
            this.txt_ID.Name = "txt_ID";
            this.txt_ID.Size = new System.Drawing.Size(119, 20);
            this.txt_ID.TabIndex = 0;
            // 
            // UClogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbousertype);
            this.Controls.Add(this.lbl_usertype);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.btn_adduser);
            this.Controls.Add(this.txt_password);
            this.Controls.Add(this.txtretypepass);
            this.Controls.Add(this.txt_ID);
            this.Controls.Add(this.txt_username);
            this.Controls.Add(this.lbl_password);
            this.Controls.Add(this.lbl_repassword);
            this.Controls.Add(this.lbl_username);
            this.Controls.Add(this.lbl_login);
            this.Name = "UClogin";
            this.Size = new System.Drawing.Size(415, 312);
            this.Load += new System.EventHandler(this.UClogin_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_login;
        private System.Windows.Forms.Label lbl_username;
        private System.Windows.Forms.Label lbl_password;
        private System.Windows.Forms.TextBox txt_username;
        private System.Windows.Forms.TextBox txt_password;
        private System.Windows.Forms.Button btn_adduser;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.Label lbl_repassword;
        private System.Windows.Forms.TextBox txtretypepass;
        private System.Windows.Forms.Label lbl_usertype;
        private System.Windows.Forms.ComboBox cbousertype;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_ID;
    }
}
