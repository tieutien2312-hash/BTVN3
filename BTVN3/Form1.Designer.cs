namespace BTVN3
{
    partial class frmDatHang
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
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem("Doraemon");
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem("Kính vạn hoa");
            System.Windows.Forms.ListViewItem listViewItem3 = new System.Windows.Forms.ListViewItem("Harry Poster");
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblKH = new System.Windows.Forms.Label();
            this.lblDT = new System.Windows.Forms.Label();
            this.lblDSSP = new System.Windows.Forms.Label();
            this.lblTTDH = new System.Windows.Forms.Label();
            this.lblTT = new System.Windows.Forms.Label();
            this.txtKH = new System.Windows.Forms.TextBox();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblTTKH = new System.Windows.Forms.Label();
            this.lsvDSSP = new System.Windows.Forms.ListView();
            this.cbbTT = new System.Windows.Forms.ComboBox();
            this.btnDH = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft YaHei", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.Location = new System.Drawing.Point(44, 9);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(210, 33);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Form Đặt Hàng";
            // 
            // lblKH
            // 
            this.lblKH.AutoSize = true;
            this.lblKH.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKH.Location = new System.Drawing.Point(43, 61);
            this.lblKH.Name = "lblKH";
            this.lblKH.Size = new System.Drawing.Size(96, 18);
            this.lblKH.TabIndex = 0;
            this.lblKH.Text = "Khách hàng";
            // 
            // lblDT
            // 
            this.lblDT.AutoSize = true;
            this.lblDT.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDT.Location = new System.Drawing.Point(43, 102);
            this.lblDT.Name = "lblDT";
            this.lblDT.Size = new System.Drawing.Size(84, 18);
            this.lblDT.TabIndex = 0;
            this.lblDT.Text = "Điện thoại";
            // 
            // lblDSSP
            // 
            this.lblDSSP.AutoSize = true;
            this.lblDSSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDSSP.Location = new System.Drawing.Point(43, 145);
            this.lblDSSP.Name = "lblDSSP";
            this.lblDSSP.Size = new System.Drawing.Size(166, 18);
            this.lblDSSP.TabIndex = 0;
            this.lblDSSP.Text = "Danh sách sản phẩm";
            // 
            // lblTTDH
            // 
            this.lblTTDH.AutoSize = true;
            this.lblTTDH.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTTDH.Location = new System.Drawing.Point(463, 61);
            this.lblTTDH.Name = "lblTTDH";
            this.lblTTDH.Size = new System.Drawing.Size(180, 18);
            this.lblTTDH.TabIndex = 0;
            this.lblTTDH.Text = "Thông tin đơn đặt hàng";
            // 
            // lblTT
            // 
            this.lblTT.AutoSize = true;
            this.lblTT.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTT.Location = new System.Drawing.Point(46, 318);
            this.lblTT.Name = "lblTT";
            this.lblTT.Size = new System.Drawing.Size(92, 18);
            this.lblTT.TabIndex = 0;
            this.lblTT.Text = "Thanh toán";
            // 
            // txtKH
            // 
            this.txtKH.Location = new System.Drawing.Point(153, 58);
            this.txtKH.Name = "txtKH";
            this.txtKH.Size = new System.Drawing.Size(195, 22);
            this.txtKH.TabIndex = 1;
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(153, 99);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(195, 22);
            this.txtSDT.TabIndex = 1;
            // 
            // lblTTKH
            // 
            this.lblTTKH.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTTKH.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTTKH.Location = new System.Drawing.Point(472, 99);
            this.lblTTKH.Name = "lblTTKH";
            this.lblTTKH.Size = new System.Drawing.Size(261, 310);
            this.lblTTKH.TabIndex = 2;
            // 
            // lsvDSSP
            // 
            this.lsvDSSP.HideSelection = false;
            this.lsvDSSP.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1,
            listViewItem2,
            listViewItem3});
            this.lsvDSSP.Location = new System.Drawing.Point(46, 177);
            this.lsvDSSP.Name = "lsvDSSP";
            this.lsvDSSP.Size = new System.Drawing.Size(306, 109);
            this.lsvDSSP.TabIndex = 3;
            this.lsvDSSP.UseCompatibleStateImageBehavior = false;
            this.lsvDSSP.View = System.Windows.Forms.View.List;
            // 
            // cbbTT
            // 
            this.cbbTT.FormattingEnabled = true;
            this.cbbTT.Items.AddRange(new object[] {
            "ATM",
            "Momo",
            "E- Banking",
            "VNPay"});
            this.cbbTT.Location = new System.Drawing.Point(46, 347);
            this.cbbTT.Name = "cbbTT";
            this.cbbTT.Size = new System.Drawing.Size(306, 24);
            this.cbbTT.TabIndex = 4;
            // 
            // btnDH
            // 
            this.btnDH.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnDH.Location = new System.Drawing.Point(46, 396);
            this.btnDH.Name = "btnDH";
            this.btnDH.Size = new System.Drawing.Size(94, 28);
            this.btnDH.TabIndex = 5;
            this.btnDH.Text = "Đặt hàng";
            this.btnDH.UseVisualStyleBackColor = false;
            this.btnDH.Click += new System.EventHandler(this.btnDH_Click);
            // 
            // frmDatHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnDH);
            this.Controls.Add(this.cbbTT);
            this.Controls.Add(this.lsvDSSP);
            this.Controls.Add(this.lblTTKH);
            this.Controls.Add(this.txtSDT);
            this.Controls.Add(this.txtKH);
            this.Controls.Add(this.lblTT);
            this.Controls.Add(this.lblTTDH);
            this.Controls.Add(this.lblDSSP);
            this.Controls.Add(this.lblDT);
            this.Controls.Add(this.lblKH);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmDatHang";
            this.Text = "Chương trình đặt hàng";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblKH;
        private System.Windows.Forms.Label lblDT;
        private System.Windows.Forms.Label lblDSSP;
        private System.Windows.Forms.Label lblTTDH;
        private System.Windows.Forms.Label lblTT;
        private System.Windows.Forms.TextBox txtKH;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblTTKH;
        private System.Windows.Forms.ListView lsvDSSP;
        private System.Windows.Forms.ComboBox cbbTT;
        private System.Windows.Forms.Button btnDH;
    }
}

