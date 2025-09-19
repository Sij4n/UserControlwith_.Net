namespace UsrControl
{
    partial class Design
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
            this.panel_header = new System.Windows.Forms.Panel();
            this.lbl_address = new System.Windows.Forms.Label();
            this.lbl_name = new System.Windows.Forms.Label();
            this.panel_footer = new System.Windows.Forms.Panel();
            this.lbl_cpyright = new System.Windows.Forms.Label();
            this.panel_sidebar = new System.Windows.Forms.Panel();
            this.exit = new System.Windows.Forms.Label();
            this.search = new System.Windows.Forms.Label();
            this.view_std = new System.Windows.Forms.Label();
            this.edit_std = new System.Windows.Forms.Label();
            this.Add_Student = new System.Windows.Forms.Label();
            this.add_user = new System.Windows.Forms.Label();
            this.Panel_container = new System.Windows.Forms.Panel();
            this.panel_header.SuspendLayout();
            this.panel_footer.SuspendLayout();
            this.panel_sidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_header
            // 
            this.panel_header.BackColor = System.Drawing.Color.Linen;
            this.panel_header.Controls.Add(this.lbl_address);
            this.panel_header.Controls.Add(this.lbl_name);
            this.panel_header.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_header.Location = new System.Drawing.Point(0, 0);
            this.panel_header.Name = "panel_header";
            this.panel_header.Size = new System.Drawing.Size(931, 98);
            this.panel_header.TabIndex = 0;
            // 
            // lbl_address
            // 
            this.lbl_address.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_address.ForeColor = System.Drawing.Color.Black;
            this.lbl_address.Location = new System.Drawing.Point(29, 45);
            this.lbl_address.Name = "lbl_address";
            this.lbl_address.Size = new System.Drawing.Size(244, 28);
            this.lbl_address.TabIndex = 1;
            this.lbl_address.Text = "Baneshwor, Kathmandu";
            this.lbl_address.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_name
            // 
            this.lbl_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name.ForeColor = System.Drawing.Color.IndianRed;
            this.lbl_name.Location = new System.Drawing.Point(12, 9);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(353, 36);
            this.lbl_name.TabIndex = 0;
            this.lbl_name.Text = "TECH ASPIRE COLLEGE";
            this.lbl_name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel_footer
            // 
            this.panel_footer.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.panel_footer.Controls.Add(this.lbl_cpyright);
            this.panel_footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel_footer.Location = new System.Drawing.Point(0, 603);
            this.panel_footer.Name = "panel_footer";
            this.panel_footer.Size = new System.Drawing.Size(931, 33);
            this.panel_footer.TabIndex = 1;
            // 
            // lbl_cpyright
            // 
            this.lbl_cpyright.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_cpyright.ForeColor = System.Drawing.Color.Transparent;
            this.lbl_cpyright.Location = new System.Drawing.Point(260, 3);
            this.lbl_cpyright.Name = "lbl_cpyright";
            this.lbl_cpyright.Size = new System.Drawing.Size(244, 28);
            this.lbl_cpyright.TabIndex = 2;
            this.lbl_cpyright.Text = "Copyright-2025";
            this.lbl_cpyright.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel_sidebar
            // 
            this.panel_sidebar.BackColor = System.Drawing.Color.LightPink;
            this.panel_sidebar.Controls.Add(this.exit);
            this.panel_sidebar.Controls.Add(this.search);
            this.panel_sidebar.Controls.Add(this.view_std);
            this.panel_sidebar.Controls.Add(this.edit_std);
            this.panel_sidebar.Controls.Add(this.Add_Student);
            this.panel_sidebar.Controls.Add(this.add_user);
            this.panel_sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel_sidebar.Location = new System.Drawing.Point(0, 98);
            this.panel_sidebar.Name = "panel_sidebar";
            this.panel_sidebar.Size = new System.Drawing.Size(165, 505);
            this.panel_sidebar.TabIndex = 2;
            // 
            // exit
            // 
            this.exit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.exit.Cursor = System.Windows.Forms.Cursors.No;
            this.exit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exit.ForeColor = System.Drawing.Color.Black;
            this.exit.Location = new System.Drawing.Point(13, 313);
            this.exit.Name = "exit";
            this.exit.Size = new System.Drawing.Size(125, 36);
            this.exit.TabIndex = 7;
            this.exit.Text = "Exit";
            this.exit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.exit.Click += new System.EventHandler(this.exit_Click);
            // 
            // search
            // 
            this.search.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.search.Cursor = System.Windows.Forms.Cursors.AppStarting;
            this.search.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.search.ForeColor = System.Drawing.Color.Black;
            this.search.Location = new System.Drawing.Point(13, 261);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(125, 36);
            this.search.TabIndex = 6;
            this.search.Text = "Search";
            this.search.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // view_std
            // 
            this.view_std.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.view_std.Cursor = System.Windows.Forms.Cursors.Hand;
            this.view_std.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.view_std.ForeColor = System.Drawing.Color.Black;
            this.view_std.Location = new System.Drawing.Point(13, 209);
            this.view_std.Name = "view_std";
            this.view_std.Size = new System.Drawing.Size(125, 36);
            this.view_std.TabIndex = 5;
            this.view_std.Text = "View Student";
            this.view_std.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // edit_std
            // 
            this.edit_std.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.edit_std.Cursor = System.Windows.Forms.Cursors.Hand;
            this.edit_std.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.edit_std.ForeColor = System.Drawing.Color.Black;
            this.edit_std.Location = new System.Drawing.Point(13, 157);
            this.edit_std.Name = "edit_std";
            this.edit_std.Size = new System.Drawing.Size(125, 36);
            this.edit_std.TabIndex = 4;
            this.edit_std.Text = "Edit Student";
            this.edit_std.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Add_Student
            // 
            this.Add_Student.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Add_Student.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Add_Student.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Add_Student.ForeColor = System.Drawing.Color.Black;
            this.Add_Student.Location = new System.Drawing.Point(13, 105);
            this.Add_Student.Name = "Add_Student";
            this.Add_Student.Size = new System.Drawing.Size(125, 36);
            this.Add_Student.TabIndex = 3;
            this.Add_Student.Text = "Add Student";
            this.Add_Student.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Add_Student.Click += new System.EventHandler(this.Add_Student_Click);
            // 
            // add_user
            // 
            this.add_user.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.add_user.Cursor = System.Windows.Forms.Cursors.Hand;
            this.add_user.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.add_user.ForeColor = System.Drawing.Color.Black;
            this.add_user.Location = new System.Drawing.Point(13, 53);
            this.add_user.Name = "add_user";
            this.add_user.Size = new System.Drawing.Size(125, 36);
            this.add_user.TabIndex = 2;
            this.add_user.Text = "Add User";
            this.add_user.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.add_user.Click += new System.EventHandler(this.login_Click);
            this.add_user.MouseLeave += new System.EventHandler(this.login_MouseLeave);
            this.add_user.MouseHover += new System.EventHandler(this.login_MouseHover);
            // 
            // Panel_container
            // 
            this.Panel_container.BackColor = System.Drawing.SystemColors.HighlightText;
            this.Panel_container.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Panel_container.Location = new System.Drawing.Point(165, 98);
            this.Panel_container.Name = "Panel_container";
            this.Panel_container.Size = new System.Drawing.Size(766, 505);
            this.Panel_container.TabIndex = 3;
            // 
            // Design
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(931, 636);
            this.Controls.Add(this.Panel_container);
            this.Controls.Add(this.panel_sidebar);
            this.Controls.Add(this.panel_footer);
            this.Controls.Add(this.panel_header);
            this.Name = "Design";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Design";
            this.Load += new System.EventHandler(this.Design_Load);
            this.panel_header.ResumeLayout(false);
            this.panel_footer.ResumeLayout(false);
            this.panel_sidebar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_header;
        private System.Windows.Forms.Panel panel_footer;
        private System.Windows.Forms.Panel panel_sidebar;
        private System.Windows.Forms.Panel Panel_container;
        private System.Windows.Forms.Label lbl_address;
        private System.Windows.Forms.Label lbl_name;
        private System.Windows.Forms.Label lbl_cpyright;
        public System.Windows.Forms.Label view_std;
        public System.Windows.Forms.Label edit_std;
        public System.Windows.Forms.Label Add_Student;
        public System.Windows.Forms.Label add_user;
        public System.Windows.Forms.Label exit;
        public System.Windows.Forms.Label search;
    }
}