namespace Lab04.Bai03
{
    partial class Bai03_Browser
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
            Btn_Load = new Button();
            textBox1 = new TextBox();
            WVw_WebContent = new Microsoft.Web.WebView2.WinForms.WebView2();
            Btn_Reload = new Button();
            Btn_DownFile = new Button();
            Btn_DownResources = new Button();
            Btn_ViewSource = new Button();
            ((System.ComponentModel.ISupportInitialize)WVw_WebContent).BeginInit();
            SuspendLayout();
            // 
            // Btn_Load
            // 
            Btn_Load.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Btn_Load.Location = new Point(24, 22);
            Btn_Load.Name = "Btn_Load";
            Btn_Load.Size = new Size(104, 34);
            Btn_Load.TabIndex = 0;
            Btn_Load.Text = "Load";
            Btn_Load.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(158, 22);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(750, 34);
            textBox1.TabIndex = 1;
            // 
            // WVw_WebContent
            // 
            WVw_WebContent.AllowExternalDrop = true;
            WVw_WebContent.CreationProperties = null;
            WVw_WebContent.DefaultBackgroundColor = Color.White;
            WVw_WebContent.Location = new Point(24, 128);
            WVw_WebContent.Name = "WVw_WebContent";
            WVw_WebContent.Size = new Size(1030, 407);
            WVw_WebContent.TabIndex = 2;
            WVw_WebContent.ZoomFactor = 1D;
            // 
            // Btn_Reload
            // 
            Btn_Reload.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Btn_Reload.Location = new Point(950, 22);
            Btn_Reload.Name = "Btn_Reload";
            Btn_Reload.Size = new Size(104, 34);
            Btn_Reload.TabIndex = 3;
            Btn_Reload.Text = "Reload";
            Btn_Reload.UseVisualStyleBackColor = true;
            // 
            // Btn_DownFile
            // 
            Btn_DownFile.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Btn_DownFile.Location = new Point(659, 78);
            Btn_DownFile.Name = "Btn_DownFile";
            Btn_DownFile.Size = new Size(177, 34);
            Btn_DownFile.TabIndex = 4;
            Btn_DownFile.Text = "Down File";
            Btn_DownFile.UseVisualStyleBackColor = true;
            // 
            // Btn_DownResources
            // 
            Btn_DownResources.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Btn_DownResources.Location = new Point(864, 78);
            Btn_DownResources.Name = "Btn_DownResources";
            Btn_DownResources.Size = new Size(190, 34);
            Btn_DownResources.TabIndex = 5;
            Btn_DownResources.Text = "Down Resources";
            Btn_DownResources.UseVisualStyleBackColor = true;
            // 
            // Btn_ViewSource
            // 
            Btn_ViewSource.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Btn_ViewSource.Location = new Point(453, 78);
            Btn_ViewSource.Name = "Btn_ViewSource";
            Btn_ViewSource.Size = new Size(177, 34);
            Btn_ViewSource.TabIndex = 6;
            Btn_ViewSource.Text = "View Source";
            Btn_ViewSource.UseVisualStyleBackColor = true;
            // 
            // Bai03_Browser
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1093, 547);
            Controls.Add(Btn_ViewSource);
            Controls.Add(Btn_DownResources);
            Controls.Add(Btn_DownFile);
            Controls.Add(Btn_Reload);
            Controls.Add(WVw_WebContent);
            Controls.Add(textBox1);
            Controls.Add(Btn_Load);
            Name = "Bai03_Browser";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bai03_Browser";
            ((System.ComponentModel.ISupportInitialize)WVw_WebContent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Btn_Load;
        private TextBox textBox1;
        private Microsoft.Web.WebView2.WinForms.WebView2 WVw_WebContent;
        private Button Btn_Reload;
        private Button Btn_DownFile;
        private Button Btn_DownResources;
        private Button Btn_ViewSource;
    }
}