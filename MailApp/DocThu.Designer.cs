namespace MailApp
{
    partial class DocThu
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
            lb_tieuDe = new Label();
            lb_nguoiGui = new Label();
            lb_thoiGian = new Label();
            webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            btn_back = new Button();
            ((System.ComponentModel.ISupportInitialize)webView21).BeginInit();
            SuspendLayout();
            // 
            // lb_tieuDe
            // 
            lb_tieuDe.Font = new Font("Times New Roman", 12F);
            lb_tieuDe.Location = new Point(50, 32);
            lb_tieuDe.Name = "lb_tieuDe";
            lb_tieuDe.Size = new Size(554, 62);
            lb_tieuDe.TabIndex = 0;
            lb_tieuDe.Text = "lb_tieuDe";
            // 
            // lb_nguoiGui
            // 
            lb_nguoiGui.Font = new Font("Times New Roman", 12F);
            lb_nguoiGui.Location = new Point(50, 112);
            lb_nguoiGui.Name = "lb_nguoiGui";
            lb_nguoiGui.Size = new Size(368, 23);
            lb_nguoiGui.TabIndex = 1;
            lb_nguoiGui.Text = "label2";
            // 
            // lb_thoiGian
            // 
            lb_thoiGian.Font = new Font("Times New Roman", 12F);
            lb_thoiGian.Location = new Point(634, 112);
            lb_thoiGian.Name = "lb_thoiGian";
            lb_thoiGian.Size = new Size(100, 23);
            lb_thoiGian.TabIndex = 2;
            lb_thoiGian.Text = "label3";
            // 
            // webView21
            // 
            webView21.AllowExternalDrop = true;
            webView21.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            webView21.CreationProperties = null;
            webView21.DefaultBackgroundColor = Color.White;
            webView21.Location = new Point(50, 172);
            webView21.Name = "webView21";
            webView21.Size = new Size(684, 410);
            webView21.TabIndex = 3;
            webView21.ZoomFactor = 1D;
            // 
            // btn_back
            // 
            btn_back.Location = new Point(634, 32);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(100, 34);
            btn_back.TabIndex = 4;
            btn_back.Text = "<----";
            btn_back.UseVisualStyleBackColor = true;
            btn_back.Click += btn_back_Click;
            // 
            // DocThu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 615);
            Controls.Add(btn_back);
            Controls.Add(webView21);
            Controls.Add(lb_thoiGian);
            Controls.Add(lb_nguoiGui);
            Controls.Add(lb_tieuDe);
            Name = "DocThu";
            Text = "DocThu";
            ((System.ComponentModel.ISupportInitialize)webView21).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lb_tieuDe;
        private Label lb_nguoiGui;
        private Label lb_thoiGian;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
        private Button btn_back;
    }
}