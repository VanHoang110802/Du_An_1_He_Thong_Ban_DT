namespace Du_An_1
{
    partial class FormXemDonHang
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
            this.dgv_fxdm_dsdh = new System.Windows.Forms.DataGridView();
            this.dgv_fxdm_ctdsdh = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_fxdm_dsdh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_fxdm_ctdsdh)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgv_fxdm_dsdh
            // 
            this.dgv_fxdm_dsdh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_fxdm_dsdh.Location = new System.Drawing.Point(6, 19);
            this.dgv_fxdm_dsdh.Name = "dgv_fxdm_dsdh";
            this.dgv_fxdm_dsdh.Size = new System.Drawing.Size(455, 181);
            this.dgv_fxdm_dsdh.TabIndex = 0;
            this.dgv_fxdm_dsdh.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_fxdm_dsdh_CellClick);
            // 
            // dgv_fxdm_ctdsdh
            // 
            this.dgv_fxdm_ctdsdh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_fxdm_ctdsdh.Location = new System.Drawing.Point(6, 19);
            this.dgv_fxdm_ctdsdh.Name = "dgv_fxdm_ctdsdh";
            this.dgv_fxdm_ctdsdh.Size = new System.Drawing.Size(664, 181);
            this.dgv_fxdm_ctdsdh.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgv_fxdm_ctdsdh);
            this.groupBox1.Location = new System.Drawing.Point(12, 239);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(676, 208);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Chi tiết đơn hàng";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgv_fxdm_dsdh);
            this.groupBox2.Location = new System.Drawing.Point(18, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(467, 206);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Tổng quan đơn hàng";
            // 
            // FormXemDonHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 489);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormXemDonHang";
            this.Text = "FormXemDonHang";
            this.Load += new System.EventHandler(this.FormXemDonHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_fxdm_dsdh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_fxdm_ctdsdh)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_fxdm_dsdh;
        private System.Windows.Forms.DataGridView dgv_fxdm_ctdsdh;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}