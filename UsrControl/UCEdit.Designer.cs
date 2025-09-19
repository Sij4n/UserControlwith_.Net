namespace UsrControl
{
    partial class UCEdit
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
            this.btn_find = new System.Windows.Forms.Button();
            this.txt_mobno = new System.Windows.Forms.TextBox();
            this.txt_fname = new System.Windows.Forms.TextBox();
            this.lbl_mobno = new System.Windows.Forms.Label();
            this.lbl_fname = new System.Windows.Forms.Label();
            this.lbl_edit = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_find
            // 
            this.btn_find.Location = new System.Drawing.Point(107, 155);
            this.btn_find.Name = "btn_find";
            this.btn_find.Size = new System.Drawing.Size(75, 23);
            this.btn_find.TabIndex = 11;
            this.btn_find.Text = "Find";
            this.btn_find.UseVisualStyleBackColor = true;
            this.btn_find.Click += new System.EventHandler(this.btn_find_Click);
            // 
            // txt_mobno
            // 
            this.txt_mobno.Location = new System.Drawing.Point(138, 108);
            this.txt_mobno.Name = "txt_mobno";
            this.txt_mobno.Size = new System.Drawing.Size(119, 20);
            this.txt_mobno.TabIndex = 9;
            this.txt_mobno.TextChanged += new System.EventHandler(this.txt_mobno_TextChanged);
            // 
            // txt_fname
            // 
            this.txt_fname.Location = new System.Drawing.Point(138, 55);
            this.txt_fname.Name = "txt_fname";
            this.txt_fname.Size = new System.Drawing.Size(119, 20);
            this.txt_fname.TabIndex = 10;
            this.txt_fname.TextChanged += new System.EventHandler(this.txt_fname_TextChanged);
            // 
            // lbl_mobno
            // 
            this.lbl_mobno.AutoSize = true;
            this.lbl_mobno.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_mobno.Location = new System.Drawing.Point(52, 112);
            this.lbl_mobno.Name = "lbl_mobno";
            this.lbl_mobno.Size = new System.Drawing.Size(72, 16);
            this.lbl_mobno.TabIndex = 8;
            this.lbl_mobno.Text = "Mobile No.";
            this.lbl_mobno.Click += new System.EventHandler(this.lbl_mobno_Click);
            // 
            // lbl_fname
            // 
            this.lbl_fname.AutoSize = true;
            this.lbl_fname.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fname.Location = new System.Drawing.Point(49, 59);
            this.lbl_fname.Name = "lbl_fname";
            this.lbl_fname.Size = new System.Drawing.Size(72, 16);
            this.lbl_fname.TabIndex = 7;
            this.lbl_fname.Text = "First Name";
            this.lbl_fname.Click += new System.EventHandler(this.lbl_fname_Click);
            // 
            // lbl_edit
            // 
            this.lbl_edit.BackColor = System.Drawing.Color.Blue;
            this.lbl_edit.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_edit.Location = new System.Drawing.Point(-4, 8);
            this.lbl_edit.Name = "lbl_edit";
            this.lbl_edit.Size = new System.Drawing.Size(365, 30);
            this.lbl_edit.TabIndex = 6;
            this.lbl_edit.Text = "Edit Student";
            this.lbl_edit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // UCEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btn_find);
            this.Controls.Add(this.txt_mobno);
            this.Controls.Add(this.txt_fname);
            this.Controls.Add(this.lbl_mobno);
            this.Controls.Add(this.lbl_fname);
            this.Controls.Add(this.lbl_edit);
            this.Name = "UCEdit";
            this.Size = new System.Drawing.Size(365, 287);
            this.Load += new System.EventHandler(this.UCEdit_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_find;
        private System.Windows.Forms.TextBox txt_mobno;
        private System.Windows.Forms.TextBox txt_fname;
        private System.Windows.Forms.Label lbl_mobno;
        private System.Windows.Forms.Label lbl_fname;
        private System.Windows.Forms.Label lbl_edit;
    }
}
