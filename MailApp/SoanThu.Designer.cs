namespace MailApp
{
    partial class SoanThu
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
            lb_nguoiNhan = new Label();
            lb_tieuDe = new Label();
            btn_gui = new Button();
            txt_nguoiNhan = new TextBox();
            txt_tieuDe = new TextBox();
            rtxt_noiDung = new RichTextBox();
            btn_them = new Button();
            flpn_dinhKem = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // lb_nguoiNhan
            // 
            lb_nguoiNhan.Font = new Font("Times New Roman", 9.75F);
            lb_nguoiNhan.Location = new Point(28, 40);
            lb_nguoiNhan.Name = "lb_nguoiNhan";
            lb_nguoiNhan.Size = new Size(100, 23);
            lb_nguoiNhan.TabIndex = 0;
            lb_nguoiNhan.Text = "Người Nhận";
            // 
            // lb_tieuDe
            // 
            lb_tieuDe.Font = new Font("Times New Roman", 9.75F);
            lb_tieuDe.Location = new Point(49, 93);
            lb_tieuDe.Name = "lb_tieuDe";
            lb_tieuDe.Size = new Size(63, 23);
            lb_tieuDe.TabIndex = 1;
            lb_tieuDe.Text = "Tiêu đề";
            // 
            // btn_gui
            // 
            btn_gui.Location = new Point(28, 394);
            btn_gui.Name = "btn_gui";
            btn_gui.Size = new Size(75, 23);
            btn_gui.TabIndex = 2;
            btn_gui.Text = "GỬI";
            btn_gui.UseVisualStyleBackColor = true;
            btn_gui.Click += btn_gui_Click;
            // 
            // txt_nguoiNhan
            // 
            txt_nguoiNhan.Location = new Point(118, 37);
            txt_nguoiNhan.Name = "txt_nguoiNhan";
            txt_nguoiNhan.Size = new Size(619, 23);
            txt_nguoiNhan.TabIndex = 3;
            // 
            // txt_tieuDe
            // 
            txt_tieuDe.Location = new Point(118, 90);
            txt_tieuDe.Name = "txt_tieuDe";
            txt_tieuDe.Size = new Size(619, 23);
            txt_tieuDe.TabIndex = 4;
            // 
            // rtxt_noiDung
            // 
            rtxt_noiDung.Location = new Point(118, 131);
            rtxt_noiDung.Name = "rtxt_noiDung";
            rtxt_noiDung.Size = new Size(619, 286);
            rtxt_noiDung.TabIndex = 5;
            rtxt_noiDung.Text = "";
            // 
            // btn_them
            // 
            btn_them.Location = new Point(28, 351);
            btn_them.Name = "btn_them";
            btn_them.Size = new Size(75, 23);
            btn_them.TabIndex = 6;
            btn_them.Text = "THÊM FILE";
            btn_them.UseVisualStyleBackColor = true;
            btn_them.Click += btn_them_Click;
            // 
            // flpn_dinhKem
            // 
            flpn_dinhKem.AutoScroll = true;
            flpn_dinhKem.Location = new Point(118, 414);
            flpn_dinhKem.Name = "flpn_dinhKem";
            flpn_dinhKem.Size = new Size(619, 36);
            flpn_dinhKem.TabIndex = 7;
            flpn_dinhKem.WrapContents = false;
            // 
            // SoanThu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(flpn_dinhKem);
            Controls.Add(btn_them);
            Controls.Add(rtxt_noiDung);
            Controls.Add(txt_tieuDe);
            Controls.Add(txt_nguoiNhan);
            Controls.Add(btn_gui);
            Controls.Add(lb_tieuDe);
            Controls.Add(lb_nguoiNhan);
            Name = "SoanThu";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lb_nguoiNhan;
        private Label lb_tieuDe;
        private Button btn_gui;
        private TextBox txt_nguoiNhan;
        private TextBox txt_tieuDe;
        private RichTextBox rtxt_noiDung;
        private Button btn_them;
        private FlowLayoutPanel flpn_dinhKem;
    }
}