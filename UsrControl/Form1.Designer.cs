namespace UsrControl
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pnl_Header = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnl_footer = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbl_exit = new System.Windows.Forms.Label();
            this.lbl_Attendance = new System.Windows.Forms.Label();
            this.lbl_Editstudent = new System.Windows.Forms.Label();
            this.lbl_search = new System.Windows.Forms.Label();
            this.lbl_AddStudent = new System.Windows.Forms.Label();
            this.lbl_login = new System.Windows.Forms.Label();
            this.pnl_content = new System.Windows.Forms.Panel();
            this.pnl_Header.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Header
            // 
            this.pnl_Header.BackColor = System.Drawing.Color.IndianRed;
            this.pnl_Header.Controls.Add(this.label2);
            this.pnl_Header.Controls.Add(this.label1);
            this.pnl_Header.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_Header.Location = new System.Drawing.Point(0, 0);
            this.pnl_Header.Name = "pnl_Header";
            this.pnl_Header.Size = new System.Drawing.Size(753, 122);
            this.pnl_Header.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(82, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Baneshwor, Kathmandu";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.label1.Location = new System.Drawing.Point(-6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(304, 45);
            this.label1.TabIndex = 0;
            this.label1.Text = "TECH ASPIRE";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnl_footer
            // 
            this.pnl_footer.BackColor = System.Drawing.Color.Aqua;
            this.pnl_footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_footer.Location = new System.Drawing.Point(0, 484);
            this.pnl_footer.Name = "pnl_footer";
            this.pnl_footer.Size = new System.Drawing.Size(753, 62);
            this.pnl_footer.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Gray;
            this.panel1.Controls.Add(this.lbl_exit);
            this.panel1.Controls.Add(this.lbl_Attendance);
            this.panel1.Controls.Add(this.lbl_Editstudent);
            this.panel1.Controls.Add(this.lbl_search);
            this.panel1.Controls.Add(this.lbl_AddStudent);
            this.panel1.Controls.Add(this.lbl_login);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 122);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(142, 362);
            this.panel1.TabIndex = 2;
            // 
            // lbl_exit
            // 
            this.lbl_exit.BackColor = System.Drawing.Color.Tomato;
            this.lbl_exit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbl_exit.Cursor = System.Windows.Forms.Cursors.No;
            this.lbl_exit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_exit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbl_exit.Location = new System.Drawing.Point(12, 239);
            this.lbl_exit.Name = "lbl_exit";
            this.lbl_exit.Size = new System.Drawing.Size(112, 23);
            this.lbl_exit.TabIndex = 5;
            this.lbl_exit.Text = "Exit";
            this.lbl_exit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_exit.Click += new System.EventHandler(this.lbl_exit_Click);
            // 
            // lbl_Attendance
            // 
            this.lbl_Attendance.BackColor = System.Drawing.Color.Tomato;
            this.lbl_Attendance.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbl_Attendance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Attendance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Attendance.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbl_Attendance.Location = new System.Drawing.Point(12, 202);
            this.lbl_Attendance.Name = "lbl_Attendance";
            this.lbl_Attendance.Size = new System.Drawing.Size(112, 23);
            this.lbl_Attendance.TabIndex = 4;
            this.lbl_Attendance.Text = "View Details";
            this.lbl_Attendance.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_Attendance.Click += new System.EventHandler(this.lbl_Attendance_Click);
            // 
            // lbl_Editstudent
            // 
            this.lbl_Editstudent.BackColor = System.Drawing.Color.Tomato;
            this.lbl_Editstudent.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbl_Editstudent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Editstudent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Editstudent.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbl_Editstudent.Location = new System.Drawing.Point(12, 120);
            this.lbl_Editstudent.Name = "lbl_Editstudent";
            this.lbl_Editstudent.Size = new System.Drawing.Size(112, 23);
            this.lbl_Editstudent.TabIndex = 3;
            this.lbl_Editstudent.Text = "Edit Student";
            this.lbl_Editstudent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_Editstudent.Click += new System.EventHandler(this.lbl_Editstudent_Click);
            // 
            // lbl_search
            // 
            this.lbl_search.BackColor = System.Drawing.Color.Tomato;
            this.lbl_search.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbl_search.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_search.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_search.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbl_search.Location = new System.Drawing.Point(12, 163);
            this.lbl_search.Name = "lbl_search";
            this.lbl_search.Size = new System.Drawing.Size(112, 23);
            this.lbl_search.TabIndex = 2;
            this.lbl_search.Text = "Search Student";
            this.lbl_search.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_search.Click += new System.EventHandler(this.lbl_search_Click);
            // 
            // lbl_AddStudent
            // 
            this.lbl_AddStudent.BackColor = System.Drawing.Color.Tomato;
            this.lbl_AddStudent.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbl_AddStudent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_AddStudent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_AddStudent.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbl_AddStudent.Location = new System.Drawing.Point(12, 77);
            this.lbl_AddStudent.Name = "lbl_AddStudent";
            this.lbl_AddStudent.Size = new System.Drawing.Size(112, 23);
            this.lbl_AddStudent.TabIndex = 1;
            this.lbl_AddStudent.Text = "Add Student";
            this.lbl_AddStudent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_AddStudent.ClientSizeChanged += new System.EventHandler(this.lbl_AddStudent_ClientSizeChanged);
            this.lbl_AddStudent.Click += new System.EventHandler(this.lbl_AddStudent_Click);
            this.lbl_AddStudent.MouseLeave += new System.EventHandler(this.lbl_AddStudent_MouseLeave);
            this.lbl_AddStudent.MouseHover += new System.EventHandler(this.lbl_AddStudent_MouseHover);
            // 
            // lbl_login
            // 
            this.lbl_login.BackColor = System.Drawing.Color.Tomato;
            this.lbl_login.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbl_login.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_login.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_login.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbl_login.Location = new System.Drawing.Point(12, 34);
            this.lbl_login.Name = "lbl_login";
            this.lbl_login.Size = new System.Drawing.Size(112, 23);
            this.lbl_login.TabIndex = 0;
            this.lbl_login.Text = "Add User";
            this.lbl_login.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_login.Click += new System.EventHandler(this.lbl_login_Click);
            this.lbl_login.MouseLeave += new System.EventHandler(this.lbl_login_MouseLeave);
            this.lbl_login.MouseHover += new System.EventHandler(this.lbl_login_MouseHover);
            // 
            // pnl_content
            // 
            this.pnl_content.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.pnl_content.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnl_content.BackgroundImage")));
            this.pnl_content.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnl_content.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_content.Location = new System.Drawing.Point(142, 122);
            this.pnl_content.Name = "pnl_content";
            this.pnl_content.Size = new System.Drawing.Size(611, 362);
            this.pnl_content.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(753, 546);
            this.Controls.Add(this.pnl_content);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnl_footer);
            this.Controls.Add(this.pnl_Header);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User Control";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnl_Header.ResumeLayout(false);
            this.pnl_Header.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Header;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnl_footer;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnl_content;
        private System.Windows.Forms.Label lbl_Attendance;
        private System.Windows.Forms.Label lbl_Editstudent;
        private System.Windows.Forms.Label lbl_search;
        private System.Windows.Forms.Label lbl_AddStudent;
        private System.Windows.Forms.Label lbl_login;
        private System.Windows.Forms.Label lbl_exit;
    }
}

