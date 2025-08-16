namespace Du_An_1
{
    partial class FormDuyetDonHang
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgv_fddh_dsdhcd = new System.Windows.Forms.DataGridView();
            this.btn_fddh_xn = new System.Windows.Forms.Button();
            this.btn_fddh_kxn = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_fddh_dsdhcd)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgv_fddh_dsdhcd);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(714, 165);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Danh sách đơn hàng cần duyệt";
            // 
            // dgv_fddh_dsdhcd
            // 
            this.dgv_fddh_dsdhcd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_fddh_dsdhcd.Location = new System.Drawing.Point(6, 19);
            this.dgv_fddh_dsdhcd.Name = "dgv_fddh_dsdhcd";
            this.dgv_fddh_dsdhcd.Size = new System.Drawing.Size(700, 140);
            this.dgv_fddh_dsdhcd.TabIndex = 0;
            // 
            // btn_fddh_xn
            // 
            this.btn_fddh_xn.Location = new System.Drawing.Point(104, 212);
            this.btn_fddh_xn.Name = "btn_fddh_xn";
            this.btn_fddh_xn.Size = new System.Drawing.Size(75, 34);
            this.btn_fddh_xn.TabIndex = 1;
            this.btn_fddh_xn.Text = "Xác nhận";
            this.btn_fddh_xn.UseVisualStyleBackColor = true;
            this.btn_fddh_xn.Click += new System.EventHandler(this.btn_fddh_xn_Click);
            // 
            // btn_fddh_kxn
            // 
            this.btn_fddh_kxn.Location = new System.Drawing.Point(239, 212);
            this.btn_fddh_kxn.Name = "btn_fddh_kxn";
            this.btn_fddh_kxn.Size = new System.Drawing.Size(75, 34);
            this.btn_fddh_kxn.TabIndex = 2;
            this.btn_fddh_kxn.Text = "Từ chối";
            this.btn_fddh_kxn.UseVisualStyleBackColor = true;
            this.btn_fddh_kxn.Click += new System.EventHandler(this.btn_fddh_kxn_Click);
            // 
            // FormDuyetDonHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(742, 274);
            this.Controls.Add(this.btn_fddh_kxn);
            this.Controls.Add(this.btn_fddh_xn);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormDuyetDonHang";
            this.Text = "FormDuyetDonHang";
            this.Load += new System.EventHandler(this.FormDuyetDonHang_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_fddh_dsdhcd)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgv_fddh_dsdhcd;
        private System.Windows.Forms.Button btn_fddh_xn;
        private System.Windows.Forms.Button btn_fddh_kxn;
    }
}