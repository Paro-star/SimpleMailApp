namespace MailApp
{
    partial class Mailtem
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
            lbl_nguoiGui = new Label();
            lb_noiDungTT = new Label();
            lb_thoiGian = new Label();
            SuspendLayout();
            // 
            // lbl_nguoiGui
            // 
            lbl_nguoiGui.Location = new Point(12, 10);
            lbl_nguoiGui.Name = "lbl_nguoiGui";
            lbl_nguoiGui.Size = new Size(170, 20);
            lbl_nguoiGui.TabIndex = 0;
            lbl_nguoiGui.Text = "label1";
            // 
            // lb_noiDungTT
            // 
            lb_noiDungTT.AutoEllipsis = true;
            lb_noiDungTT.Location = new Point(190, 10);
            lb_noiDungTT.Name = "lb_noiDungTT";
            lb_noiDungTT.Size = new Size(460, 20);
            lb_noiDungTT.TabIndex = 1;
            lb_noiDungTT.Text = "label1";
            // 
            // lb_thoiGian
            // 
            lb_thoiGian.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lb_thoiGian.AutoSize = true;
            lb_thoiGian.Location = new Point(665, 10);
            lb_thoiGian.Name = "lb_thoiGian";
            lb_thoiGian.Size = new Size(38, 15);
            lb_thoiGian.TabIndex = 2;
            lb_thoiGian.Text = "label1";
            lb_thoiGian.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Mailtem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lb_thoiGian);
            Controls.Add(lb_noiDungTT);
            Controls.Add(lbl_nguoiGui);
            Cursor = Cursors.Hand;
            Margin = new Padding(0, 0, 0, 1);
            Name = "Mailtem";
            Size = new Size(750, 40);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_nguoiGui;
        private Label lb_noiDungTT;
        private Label lb_thoiGian;
    }
}
