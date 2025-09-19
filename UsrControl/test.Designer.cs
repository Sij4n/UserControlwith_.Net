namespace UsrControl
{
    partial class test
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
            this.lbl_head = new System.Windows.Forms.Label();
            this.lbl_address = new System.Windows.Forms.Label();
            this.panel_foot = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.panel_side = new System.Windows.Forms.Panel();
            this.panel_main = new System.Windows.Forms.Panel();
            this.lbl_login = new System.Windows.Forms.Label();
            this.lbl_add = new System.Windows.Forms.Label();
            this.lbl_edit = new System.Windows.Forms.Label();
            this.lbl_search = new System.Windows.Forms.Label();
            this.lbl_view = new System.Windows.Forms.Label();
            this.lbl_exit = new System.Windows.Forms.Label();
            this.panel_header.SuspendLayout();
            this.panel_foot.SuspendLayout();
            this.panel_side.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_header
            // 
            this.panel_header.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.panel_header.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_header.Controls.Add(this.lbl_address);
            this.panel_header.Controls.Add(this.lbl_head);
            this.panel_header.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_header.Location = new System.Drawing.Point(0, 0);
            this.panel_header.Name = "panel_header";
            this.panel_header.Size = new System.Drawing.Size(787, 76);
            this.panel_header.TabIndex = 0;
            // 
            // lbl_head
            // 
            this.lbl_head.Font = new System.Drawing.Font("Vladimir Script", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_head.ForeColor = System.Drawing.Color.Orange;
            this.lbl_head.Location = new System.Drawing.Point(3, 8);
            this.lbl_head.Name = "lbl_head";
            this.lbl_head.Size = new System.Drawing.Size(420, 37);
            this.lbl_head.TabIndex = 0;
            this.lbl_head.Text = "TECH ASPIRE COLLEGE";
            this.lbl_head.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_address
            // 
            this.lbl_address.AutoSize = true;
            this.lbl_address.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_address.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lbl_address.Location = new System.Drawing.Point(80, 45);
            this.lbl_address.Name = "lbl_address";
            this.lbl_address.Size = new System.Drawing.Size(139, 20);
            this.lbl_address.TabIndex = 1;
            this.lbl_address.Text = "Baneshwor, Nepal";
            this.lbl_address.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel_foot
            // 
            this.panel_foot.BackColor = System.Drawing.Color.Ivory;
            this.panel_foot.Controls.Add(this.label2);
            this.panel_foot.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel_foot.Location = new System.Drawing.Point(0, 478);
            this.panel_foot.Name = "panel_foot";
            this.panel_foot.Size = new System.Drawing.Size(787, 42);
            this.panel_foot.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(3, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(194, 23);
            this.label2.TabIndex = 0;
            this.label2.Text = "Copyright 2025";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel_side
            // 
            this.panel_side.BackColor = System.Drawing.Color.LightSalmon;
            this.panel_side.Controls.Add(this.lbl_exit);
            this.panel_side.Controls.Add(this.lbl_view);
            this.panel_side.Controls.Add(this.lbl_search);
            this.panel_side.Controls.Add(this.lbl_edit);
            this.panel_side.Controls.Add(this.lbl_add);
            this.panel_side.Controls.Add(this.lbl_login);
            this.panel_side.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel_side.Location = new System.Drawing.Point(0, 76);
            this.panel_side.Name = "panel_side";
            this.panel_side.Size = new System.Drawing.Size(126, 402);
            this.panel_side.TabIndex = 2;
            // 
            // panel_main
            // 
            this.panel_main.BackColor = System.Drawing.Color.Transparent;
            this.panel_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_main.Location = new System.Drawing.Point(126, 76);
            this.panel_main.Name = "panel_main";
            this.panel_main.Size = new System.Drawing.Size(661, 402);
            this.panel_main.TabIndex = 3;
            // 
            // lbl_login
            // 
            this.lbl_login.BackColor = System.Drawing.Color.DimGray;
            this.lbl_login.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbl_login.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_login.ForeColor = System.Drawing.Color.Goldenrod;
            this.lbl_login.Location = new System.Drawing.Point(12, 24);
            this.lbl_login.Name = "lbl_login";
            this.lbl_login.Size = new System.Drawing.Size(92, 23);
            this.lbl_login.TabIndex = 0;
            this.lbl_login.Text = "Login";
            this.lbl_login.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_login.MouseLeave += new System.EventHandler(this.lbl_login_MouseLeave);
            this.lbl_login.MouseHover += new System.EventHandler(this.lbl_login_MouseHover);
            // 
            // lbl_add
            // 
            this.lbl_add.BackColor = System.Drawing.Color.DimGray;
            this.lbl_add.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbl_add.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_add.ForeColor = System.Drawing.Color.Goldenrod;
            this.lbl_add.Location = new System.Drawing.Point(12, 66);
            this.lbl_add.Name = "lbl_add";
            this.lbl_add.Size = new System.Drawing.Size(92, 23);
            this.lbl_add.TabIndex = 1;
            this.lbl_add.Text = "Add Student";
            this.lbl_add.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_edit
            // 
            this.lbl_edit.BackColor = System.Drawing.Color.DimGray;
            this.lbl_edit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbl_edit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_edit.ForeColor = System.Drawing.Color.Goldenrod;
            this.lbl_edit.Location = new System.Drawing.Point(12, 108);
            this.lbl_edit.Name = "lbl_edit";
            this.lbl_edit.Size = new System.Drawing.Size(92, 23);
            this.lbl_edit.TabIndex = 2;
            this.lbl_edit.Text = " Edit Student";
            this.lbl_edit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_search
            // 
            this.lbl_search.BackColor = System.Drawing.Color.DimGray;
            this.lbl_search.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbl_search.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_search.ForeColor = System.Drawing.Color.Goldenrod;
            this.lbl_search.Location = new System.Drawing.Point(12, 150);
            this.lbl_search.Name = "lbl_search";
            this.lbl_search.Size = new System.Drawing.Size(92, 23);
            this.lbl_search.TabIndex = 3;
            this.lbl_search.Text = "Search Student";
            this.lbl_search.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_view
            // 
            this.lbl_view.BackColor = System.Drawing.Color.DimGray;
            this.lbl_view.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbl_view.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_view.ForeColor = System.Drawing.Color.Goldenrod;
            this.lbl_view.Location = new System.Drawing.Point(13, 192);
            this.lbl_view.Name = "lbl_view";
            this.lbl_view.Size = new System.Drawing.Size(92, 23);
            this.lbl_view.TabIndex = 4;
            this.lbl_view.Text = "View Student";
            this.lbl_view.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_exit
            // 
            this.lbl_exit.BackColor = System.Drawing.Color.DimGray;
            this.lbl_exit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbl_exit.Cursor = System.Windows.Forms.Cursors.No;
            this.lbl_exit.ForeColor = System.Drawing.Color.Goldenrod;
            this.lbl_exit.Location = new System.Drawing.Point(14, 234);
            this.lbl_exit.Name = "lbl_exit";
            this.lbl_exit.Size = new System.Drawing.Size(92, 23);
            this.lbl_exit.TabIndex = 5;
            this.lbl_exit.Text = "Exit";
            this.lbl_exit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // test
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(787, 520);
            this.Controls.Add(this.panel_main);
            this.Controls.Add(this.panel_side);
            this.Controls.Add(this.panel_foot);
            this.Controls.Add(this.panel_header);
            this.Name = "test";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Usr_Control";
            this.panel_header.ResumeLayout(false);
            this.panel_header.PerformLayout();
            this.panel_foot.ResumeLayout(false);
            this.panel_side.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_header;
        private System.Windows.Forms.Label lbl_head;
        private System.Windows.Forms.Label lbl_address;
        private System.Windows.Forms.Panel panel_foot;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel_side;
        private System.Windows.Forms.Panel panel_main;
        private System.Windows.Forms.Label lbl_login;
        private System.Windows.Forms.Label lbl_view;
        private System.Windows.Forms.Label lbl_search;
        private System.Windows.Forms.Label lbl_edit;
        private System.Windows.Forms.Label lbl_add;
        private System.Windows.Forms.Label lbl_exit;
    }
}