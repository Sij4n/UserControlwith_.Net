namespace UsrControl
{
    partial class UCSearch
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
            this.lbl_username = new System.Windows.Forms.Label();
            this.lbl_login = new System.Windows.Forms.Label();
            this.cbo_searchoption = new System.Windows.Forms.ComboBox();
            this.btn_search = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_username
            // 
            this.lbl_username.AutoSize = true;
            this.lbl_username.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_username.Location = new System.Drawing.Point(60, 53);
            this.lbl_username.Name = "lbl_username";
            this.lbl_username.Size = new System.Drawing.Size(92, 16);
            this.lbl_username.TabIndex = 3;
            this.lbl_username.Text = "Search Option";
            // 
            // lbl_login
            // 
            this.lbl_login.BackColor = System.Drawing.Color.Blue;
            this.lbl_login.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_login.Location = new System.Drawing.Point(6, 7);
            this.lbl_login.Name = "lbl_login";
            this.lbl_login.Size = new System.Drawing.Size(368, 30);
            this.lbl_login.TabIndex = 2;
            this.lbl_login.Text = "Search Student";
            this.lbl_login.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbo_searchoption
            // 
            this.cbo_searchoption.FormattingEnabled = true;
            this.cbo_searchoption.Items.AddRange(new object[] {
            "SELECT",
            "First Name",
            "Last Name",
            "Mobile No.",
            "State",
            "Email"});
            this.cbo_searchoption.Location = new System.Drawing.Point(167, 53);
            this.cbo_searchoption.Name = "cbo_searchoption";
            this.cbo_searchoption.Size = new System.Drawing.Size(121, 21);
            this.cbo_searchoption.TabIndex = 4;
            // 
            // btn_search
            // 
            this.btn_search.Location = new System.Drawing.Point(147, 94);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(75, 23);
            this.btn_search.TabIndex = 5;
            this.btn_search.Text = "Search";
            this.btn_search.UseVisualStyleBackColor = true;
            // 
            // UCSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btn_search);
            this.Controls.Add(this.cbo_searchoption);
            this.Controls.Add(this.lbl_username);
            this.Controls.Add(this.lbl_login);
            this.Name = "UCSearch";
            this.Size = new System.Drawing.Size(378, 259);
            this.Load += new System.EventHandler(this.UCSearch_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_username;
        private System.Windows.Forms.Label lbl_login;
        private System.Windows.Forms.ComboBox cbo_searchoption;
        private System.Windows.Forms.Button btn_search;
    }
}
