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
    }
}
