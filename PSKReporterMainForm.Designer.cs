
namespace PSKReporterEXE
{
    partial class PSKReporterMainForm
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PSKReporterMainForm));
            this.WebViewPSKReporter = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)(this.WebViewPSKReporter)).BeginInit();
            this.SuspendLayout();
            // 
            // WebViewPSKReporter
            // 
            this.WebViewPSKReporter.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.WebViewPSKReporter.CreationProperties = null;
            this.WebViewPSKReporter.DefaultBackgroundColor = System.Drawing.Color.White;
            this.WebViewPSKReporter.Location = new System.Drawing.Point(3, 3);
            this.WebViewPSKReporter.Name = "WebViewPSKReporter";
            this.WebViewPSKReporter.Size = new System.Drawing.Size(897, 631);
            this.WebViewPSKReporter.TabIndex = 0;
            this.WebViewPSKReporter.ZoomFactor = 1D;
            // 
            // PSKReporterMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(904, 637);
            this.Controls.Add(this.WebViewPSKReporter);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PSKReporterMainForm";
            this.Text = "PSKReporterEXE";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PSKReporterMainForm_FormClosing);
            this.Load += new System.EventHandler(this.PSKReporterMainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.WebViewPSKReporter)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 WebViewPSKReporter;
    }
}

