namespace MailApp
{
    partial class HomThu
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
            flpn_frame = new FlowLayoutPanel();
            btn_soanThu = new Button();
            btn_lamMoi = new Button();
            SuspendLayout();
            // 
            // flpn_frame
            // 
            flpn_frame.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpn_frame.AutoScroll = true;
            flpn_frame.FlowDirection = FlowDirection.TopDown;
            flpn_frame.Location = new Point(0, 0);
            flpn_frame.Name = "flpn_frame";
            flpn_frame.Padding = new Padding(0, 0, 0, 60);
            flpn_frame.Size = new Size(800, 450);
            flpn_frame.TabIndex = 0;
            flpn_frame.WrapContents = false;
            // 
            // btn_soanThu
            // 
            btn_soanThu.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_soanThu.Font = new Font("Times New Roman", 9.75F);
            btn_soanThu.Location = new Point(680, 380);
            btn_soanThu.Name = "btn_soanThu";
            btn_soanThu.Size = new Size(98, 48);
            btn_soanThu.TabIndex = 0;
            btn_soanThu.Text = "Soạn thư";
            btn_soanThu.UseVisualStyleBackColor = true;
            btn_soanThu.Click += btn_soanThu_Click;
            // 
            // btn_lamMoi
            // 
            btn_lamMoi.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_lamMoi.Font = new Font("Times New Roman", 9.75F);
            btn_lamMoi.Location = new Point(580, 380);
            btn_lamMoi.Name = "btn_lamMoi";
            btn_lamMoi.Size = new Size(93, 51);
            btn_lamMoi.TabIndex = 1;
            btn_lamMoi.Text = "Làm mới";
            btn_lamMoi.UseVisualStyleBackColor = true;
            btn_lamMoi.Click += btn_lamMoi_Click;
            // 
            // HomThu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_soanThu);
            Controls.Add(btn_lamMoi);
            Controls.Add(flpn_frame);
            Name = "HomThu";
            Text = "HomThu";
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flpn_frame;
        private Button btn_lamMoi;
        private Button btn_soanThu;
    }
}