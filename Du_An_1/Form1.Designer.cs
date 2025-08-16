namespace Du_An_1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_frm1_tk = new System.Windows.Forms.TextBox();
            this.txt_frm1_mk = new System.Windows.Forms.TextBox();
            this.ckb_frm1_htmk = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.cbb_frm1_lc = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(138, 69);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(181, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "ĐĂNG NHẬP";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label2.Location = new System.Drawing.Point(74, 149);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tài khoản";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label3.Location = new System.Drawing.Point(72, 185);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 19);
            this.label3.TabIndex = 2;
            this.label3.Text = "Mật khẩu";
            // 
            // txt_frm1_tk
            // 
            this.txt_frm1_tk.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_frm1_tk.Location = new System.Drawing.Point(144, 143);
            this.txt_frm1_tk.Margin = new System.Windows.Forms.Padding(2);
            this.txt_frm1_tk.Name = "txt_frm1_tk";
            this.txt_frm1_tk.Size = new System.Drawing.Size(217, 25);
            this.txt_frm1_tk.TabIndex = 3;
            this.txt_frm1_tk.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_frm1_tk_KeyPress);
            // 
            // txt_frm1_mk
            // 
            this.txt_frm1_mk.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_frm1_mk.Location = new System.Drawing.Point(144, 179);
            this.txt_frm1_mk.Margin = new System.Windows.Forms.Padding(2);
            this.txt_frm1_mk.Name = "txt_frm1_mk";
            this.txt_frm1_mk.Size = new System.Drawing.Size(217, 25);
            this.txt_frm1_mk.TabIndex = 4;
            this.txt_frm1_mk.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_frm1_mk_KeyPress);
            // 
            // ckb_frm1_htmk
            // 
            this.ckb_frm1_htmk.AutoSize = true;
            this.ckb_frm1_htmk.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ckb_frm1_htmk.Location = new System.Drawing.Point(223, 249);
            this.ckb_frm1_htmk.Margin = new System.Windows.Forms.Padding(2);
            this.ckb_frm1_htmk.Name = "ckb_frm1_htmk";
            this.ckb_frm1_htmk.Size = new System.Drawing.Size(138, 23);
            this.ckb_frm1_htmk.TabIndex = 5;
            this.ckb_frm1_htmk.Text = "Hiển thị mật khẩu";
            this.ckb_frm1_htmk.UseVisualStyleBackColor = true;
            this.ckb_frm1_htmk.CheckedChanged += new System.EventHandler(this.ckb_frm1_htmk_CheckedChanged);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.button1.Location = new System.Drawing.Point(109, 296);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(99, 33);
            this.button1.TabIndex = 6;
            this.button1.Text = "Đăng nhập";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.button2.Location = new System.Drawing.Point(247, 296);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(99, 33);
            this.button2.TabIndex = 7;
            this.button2.Text = "Thoát";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label4.Location = new System.Drawing.Point(75, 225);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 19);
            this.label4.TabIndex = 8;
            this.label4.Text = "Lựa chọn";
            // 
            // cbb_frm1_lc
            // 
            this.cbb_frm1_lc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbb_frm1_lc.FormattingEnabled = true;
            this.cbb_frm1_lc.Location = new System.Drawing.Point(145, 219);
            this.cbb_frm1_lc.Name = "cbb_frm1_lc";
            this.cbb_frm1_lc.Size = new System.Drawing.Size(216, 25);
            this.cbb_frm1_lc.TabIndex = 9;
            this.cbb_frm1_lc.SelectedIndexChanged += new System.EventHandler(this.cbb_frm1_lc_SelectedIndexChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(452, 386);
            this.Controls.Add(this.cbb_frm1_lc);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_frm1_mk);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.txt_frm1_tk);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.ckb_frm1_htmk);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label3);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_frm1_tk;
        private System.Windows.Forms.TextBox txt_frm1_mk;
        private System.Windows.Forms.CheckBox ckb_frm1_htmk;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbb_frm1_lc;
    }
}

