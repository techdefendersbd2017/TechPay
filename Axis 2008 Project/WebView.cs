using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace TechDefenderSbd_HRM
{
    public partial class WebView : Form
    {
        private WebView2 webView2;
        private string _pageUrl;
        private bool _initStarted = false;

        public string PageUrl
        {
            get { return _pageUrl; }
        }

        public WebView()
        {
            InitializeComponent();
        }

        public WebView(string pageUrl) : this()
        {
            _pageUrl = pageUrl;
        }

        // Designer-এ Load ইভেন্ট যুক্ত থাকলে এটি চলবে
        private async void WebView_Load(object sender, EventArgs e)
        {
            await InitWebViewAsync();
        }

        // Designer-এ Load ইভেন্ট যুক্ত না থাকলেও যেন চলে, তাই Shown-এও কল করা হলো
        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            await InitWebViewAsync();
        }

        private async Task InitWebViewAsync()
        {
            if (_initStarted) return;   // দুইবার চালু হওয়া আটকায়
            _initStarted = true;

            try
            {
                if (string.IsNullOrWhiteSpace(_pageUrl))
                {
                    MessageBox.Show("Page URL পাওয়া যায়নি।", "Tech Pay",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                webView2 = new WebView2
                {
                    Dock = DockStyle.Fill
                };

                // পেজ লোড ব্যর্থ হলে কারণ দেখাবে (যেমন: সার্ভার/ইন্টারনেট সমস্যা)
                webView2.NavigationCompleted += (s, ev) =>
                {
                    if (!ev.IsSuccess)
                    {
                        MessageBox.Show(
                            "পেজ লোড হয়নি।\nকারণ: " + ev.WebErrorStatus + "\nURL: " + _pageUrl,
                            "Tech Pay", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                };

                this.Controls.Add(webView2);
                webView2.BringToFront();    // অন্য কোনো কন্ট্রোল যেন ঢেকে না দেয়

                string userDataFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "TechDefenderSbd_HRM", "WebView2");

                var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
                await webView2.EnsureCoreWebView2Async(env);

                webView2.CoreWebView2.Settings.AreDevToolsEnabled = true;   // F12 চাপলে Console দেখা যাবে
                webView2.CoreWebView2.Navigate(_pageUrl);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "WebView2 চালু করা যায়নি। WebView2 Runtime ইনস্টল আছে কিনা দেখুন।\n\n" + ex.Message,
                    "Tech Pay", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
