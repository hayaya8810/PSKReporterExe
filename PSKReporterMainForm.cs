using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PSKReporterEXE
{
    public partial class PSKReporterMainForm : Form
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public PSKReporterMainForm()
        {
            InitializeComponent();
            InitializeWebMapView();
        }

        /// <summary>
        /// WebView2初期化
        /// </summary>
        async void InitializeWebMapView()
        {
            WebViewPSKReporter.Source = new Uri("https://pskreporter.info/pskmap.html");
            await WebViewPSKReporter.EnsureCoreWebView2Async(null);
        }

        /// <summary>
        /// メインフォーム閉じイベント
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PSKReporterMainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Properties.Settings.Default.FormState = this.WindowState;
            if( this.WindowState == FormWindowState.Normal)
            {
                Properties.Settings.Default.FormLocation = this.Location;
                Properties.Settings.Default.FormSize = this.Size;
            }
            else
            {
                Properties.Settings.Default.FormLocation = this.RestoreBounds.Location;
                Properties.Settings.Default.FormSize = this.RestoreBounds.Size;
            }
            Properties.Settings.Default.Save();

        }

        /// <summary>
        /// メインフォームロードイベント
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PSKReporterMainForm_Load(object sender, EventArgs e)
        {
            if( Properties.Settings.Default.FormSize.Width == 0)
            {
                Properties.Settings.Default.Upgrade();
            }

            if( (Properties.Settings.Default.FormSize.Width == 0) || (Properties.Settings.Default.FormSize.Height== 0))
            {
                // nothing to do
            }
            else
            {
                this.WindowState = Properties.Settings.Default.FormState;
                if( this.WindowState == FormWindowState.Minimized)
                {
                    this.WindowState = FormWindowState.Normal;
                }

                this.Location = Properties.Settings.Default.FormLocation;
                this.Size = Properties.Settings.Default.FormSize;
            }

        }
    }
}
