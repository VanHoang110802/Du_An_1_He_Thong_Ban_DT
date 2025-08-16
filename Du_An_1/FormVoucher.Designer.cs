namespace Du_An_1
{
    partial class FormVoucher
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
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.dgv_frmvch_dsvch = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.txt_frmvch_ma = new System.Windows.Forms.TextBox();
            this.txt_frmvch_ten = new System.Windows.Forms.TextBox();
            this.txt_frmvch_gt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dtp_frmvch_nbd = new System.Windows.Forms.DateTimePicker();
            this.dtp_frmvch_nkt = new System.Windows.Forms.DateTimePicker();
            this.txt_frmvch_tk = new System.Windows.Forms.TextBox();
            this.button4 = new System.Windows.Forms.Button();
            this.txt_frmvch_dktt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_frmvch_slsd = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_frmvch_dsvch)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgv_frmvch_dsvch);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(776, 136);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Danh sách voucher";
            // 
            // dgv_frmvch_dsvch
            // 
            this.dgv_frmvch_dsvch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_frmvch_dsvch.Location = new System.Drawing.Point(6, 19);
            this.dgv_frmvch_dsvch.Name = "dgv_frmvch_dsvch";
            this.dgv_frmvch_dsvch.Size = new System.Drawing.Size(764, 111);
            this.dgv_frmvch_dsvch.TabIndex = 0;
            this.dgv_frmvch_dsvch.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_frmvch_dsvch_CellClick);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(434, 341);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "Thêm";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(560, 341);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 2;
            this.button2.Text = "Xóa";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // txt_frmvch_ma
            // 
            this.txt_frmvch_ma.Location = new System.Drawing.Point(108, 180);
            this.txt_frmvch_ma.Name = "txt_frmvch_ma";
            this.txt_frmvch_ma.Size = new System.Drawing.Size(200, 20);
            this.txt_frmvch_ma.TabIndex = 4;
            // 
            // txt_frmvch_ten
            // 
            this.txt_frmvch_ten.Location = new System.Drawing.Point(108, 220);
            this.txt_frmvch_ten.Name = "txt_frmvch_ten";
            this.txt_frmvch_ten.Size = new System.Drawing.Size(198, 20);
            this.txt_frmvch_ten.TabIndex = 5;
            // 
            // txt_frmvch_gt
            // 
            this.txt_frmvch_gt.Location = new System.Drawing.Point(108, 265);
            this.txt_frmvch_gt.Name = "txt_frmvch_gt";
            this.txt_frmvch_gt.Size = new System.Drawing.Size(198, 20);
            this.txt_frmvch_gt.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(74, 183);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(22, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Mã";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 220);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Tên voucher";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(62, 268);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 11;
            this.label3.Text = "Giá trị";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(28, 305);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 13);
            this.label4.TabIndex = 12;
            this.label4.Text = "Ngày bắt đầu";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(28, 351);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 13);
            this.label5.TabIndex = 13;
            this.label5.Text = "Ngày kết thúc";
            // 
            // dtp_frmvch_nbd
            // 
            this.dtp_frmvch_nbd.Location = new System.Drawing.Point(106, 305);
            this.dtp_frmvch_nbd.Name = "dtp_frmvch_nbd";
            this.dtp_frmvch_nbd.Size = new System.Drawing.Size(200, 20);
            this.dtp_frmvch_nbd.TabIndex = 14;
            // 
            // dtp_frmvch_nkt
            // 
            this.dtp_frmvch_nkt.Location = new System.Drawing.Point(108, 345);
            this.dtp_frmvch_nkt.Name = "dtp_frmvch_nkt";
            this.dtp_frmvch_nkt.Size = new System.Drawing.Size(200, 20);
            this.dtp_frmvch_nkt.TabIndex = 15;
            // 
            // txt_frmvch_tk
            // 
            this.txt_frmvch_tk.Location = new System.Drawing.Point(609, 154);
            this.txt_frmvch_tk.Name = "txt_frmvch_tk";
            this.txt_frmvch_tk.Size = new System.Drawing.Size(173, 20);
            this.txt_frmvch_tk.TabIndex = 16;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(528, 154);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 21);
            this.button4.TabIndex = 17;
            this.button4.Text = "Tìm kiếm";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // txt_frmvch_dktt
            // 
            this.txt_frmvch_dktt.Location = new System.Drawing.Point(502, 220);
            this.txt_frmvch_dktt.Name = "txt_frmvch_dktt";
            this.txt_frmvch_dktt.Size = new System.Drawing.Size(200, 20);
            this.txt_frmvch_dktt.TabIndex = 18;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(404, 223);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 13);
            this.label6.TabIndex = 19;
            this.label6.Text = "Điều kiện tối thiểu";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(418, 260);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(78, 13);
            this.label7.TabIndex = 20;
            this.label7.Text = "Số lần sử dụng";
            // 
            // txt_frmvch_slsd
            // 
            this.txt_frmvch_slsd.Location = new System.Drawing.Point(502, 260);
            this.txt_frmvch_slsd.Name = "txt_frmvch_slsd";
            this.txt_frmvch_slsd.Size = new System.Drawing.Size(200, 20);
            this.txt_frmvch_slsd.TabIndex = 21;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(684, 341);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 22;
            this.button3.Text = "Làm mới";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // FormVoucher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 410);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.txt_frmvch_slsd);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txt_frmvch_dktt);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.txt_frmvch_tk);
            this.Controls.Add(this.dtp_frmvch_nkt);
            this.Controls.Add(this.dtp_frmvch_nbd);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_frmvch_gt);
            this.Controls.Add(this.txt_frmvch_ten);
            this.Controls.Add(this.txt_frmvch_ma);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormVoucher";
            this.Text = "FormVoucher";
            this.Load += new System.EventHandler(this.FormVoucher_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_frmvch_dsvch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.DataGridView dgv_frmvch_dsvch;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox txt_frmvch_ma;
        private System.Windows.Forms.TextBox txt_frmvch_ten;
        private System.Windows.Forms.TextBox txt_frmvch_gt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtp_frmvch_nbd;
        private System.Windows.Forms.DateTimePicker dtp_frmvch_nkt;
        private System.Windows.Forms.TextBox txt_frmvch_tk;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.TextBox txt_frmvch_dktt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txt_frmvch_slsd;
        private System.Windows.Forms.Button button3;
    }
}