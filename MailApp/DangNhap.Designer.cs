namespace MailApp
{
    partial class DangNhap
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lb_email = new Label();
            lb_appPsswd = new Label();
            btn_dangNhap = new Button();
            txt_email = new TextBox();
            txt_psswd = new TextBox();
            cb_showPsswd = new CheckBox();
            SuspendLayout();
            // 
            // lb_email
            // 
            lb_email.AutoSize = true;
            lb_email.Font = new Font("Times New Roman", 12F);
            lb_email.Location = new Point(171, 154);
            lb_email.Name = "lb_email";
            lb_email.Size = new Size(57, 19);
            lb_email.TabIndex = 0;
            lb_email.Text = "EMAIL";
            lb_email.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lb_appPsswd
            // 
            lb_appPsswd.AutoSize = true;
            lb_appPsswd.Font = new Font("Times New Roman", 12F);
            lb_appPsswd.Location = new Point(102, 225);
            lb_appPsswd.Name = "lb_appPsswd";
            lb_appPsswd.Size = new Size(126, 19);
            lb_appPsswd.TabIndex = 1;
            lb_appPsswd.Text = "APP PASSWORD";
            lb_appPsswd.TextAlign = ContentAlignment.BottomLeft;
            // 
            // btn_dangNhap
            // 
            btn_dangNhap.Location = new Point(309, 273);
            btn_dangNhap.Name = "btn_dangNhap";
            btn_dangNhap.Size = new Size(97, 27);
            btn_dangNhap.TabIndex = 2;
            btn_dangNhap.Text = "Đăng nhập";
            btn_dangNhap.UseVisualStyleBackColor = true;
            btn_dangNhap.Click += btn_dangNhap_Click;
            // 
            // txt_email
            // 
            txt_email.Location = new Point(234, 150);
            txt_email.Name = "txt_email";
            txt_email.Size = new Size(296, 23);
            txt_email.TabIndex = 3;
            // 
            // txt_psswd
            // 
            txt_psswd.Location = new Point(234, 221);
            txt_psswd.Name = "txt_psswd";
            txt_psswd.Size = new Size(296, 23);
            txt_psswd.TabIndex = 4;
            txt_psswd.UseSystemPasswordChar = true;
            // 
            // cb_showPsswd
            // 
            cb_showPsswd.AutoSize = true;
            cb_showPsswd.Location = new Point(536, 227);
            cb_showPsswd.Name = "cb_showPsswd";
            cb_showPsswd.Size = new Size(104, 19);
            cb_showPsswd.TabIndex = 5;
            cb_showPsswd.Text = "Hiện mật khẩu";
            cb_showPsswd.UseVisualStyleBackColor = true;
            cb_showPsswd.CheckedChanged += cb_showPsswd_CheckedChanged;
            // 
            // DangNhap
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cb_showPsswd);
            Controls.Add(txt_psswd);
            Controls.Add(txt_email);
            Controls.Add(btn_dangNhap);
            Controls.Add(lb_appPsswd);
            Controls.Add(lb_email);
            Name = "DangNhap";
            Text = "Main";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lb_email;
        private Label lb_appPsswd;
        private Button btn_dangNhap;
        private TextBox txt_email;
        private TextBox txt_psswd;
        private CheckBox cb_showPsswd;
    }
}
