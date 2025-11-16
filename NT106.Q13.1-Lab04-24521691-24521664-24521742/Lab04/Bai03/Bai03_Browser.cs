using Microsoft.Web.WebView2.WinForms;
using HtmlAgilityPack;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Windows.Forms;
using Lab04.Bai03;

namespace Lab04.Bai03
{
    public partial class Bai03_Browser : Form
    {
        public Bai03_Browser()
        {
            InitializeComponent();

            Btn_Load.Click += Btn_Load_Click;
            Btn_Reload.Click += Btn_Reload_Click;
            Btn_ViewSource.Click += Btn_ViewSource_Click;
            Btn_DownFile.Click += Btn_DownFile_Click;
            Btn_DownResources.Click += Btn_DownResources_Click;
        }

        // 1. LOAD URL
        private async void Btn_Load_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Vui lòng nhập URL!");
                return;
            }

            try
            {
                await WVw_WebContent.EnsureCoreWebView2Async(null);
                WVw_WebContent.CoreWebView2.Navigate(textBox1.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể load trang: " + ex.Message);
            }
        }

        // 2. RELOAD
        private void Btn_Reload_Click(object? sender, EventArgs e)
        {
            try
            {
                WVw_WebContent.CoreWebView2?.Reload();
            }
            catch { }
        }

        
        // 3. VIEW SOURCE        
        private async void Btn_ViewSource_Click(object? sender, EventArgs e)
        {
            try
            {
                string html = await WVw_WebContent.CoreWebView2.ExecuteScriptAsync("document.documentElement.outerHTML;");
                html = System.Text.Json.JsonSerializer.Deserialize<string>(html); // WebView2 trả string dạng escaped

                Bai03_ViewSource view = new Bai03_ViewSource(html);
                view.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy source: " + ex.Message);
            }
        }

       
        // 4. DOWNLOAD FILE HTML
        private void Btn_DownFile_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Vui lòng nhập URL!");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "HTML File|*.html";
            sfd.FileName = "download.html";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    WebClient wc = new WebClient();
                    wc.DownloadFile(textBox1.Text, sfd.FileName);
                    MessageBox.Show("Download HTML thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi download: " + ex.Message);
                }
            }
        }

       
        // 5. DOWNLOAD RESOURCES (images)
        private async void Btn_DownResources_Click(object? sender, EventArgs e)
        {
            try
            {
                string html = await WVw_WebContent.CoreWebView2.ExecuteScriptAsync("document.documentElement.outerHTML;");
                html = System.Text.Json.JsonSerializer.Deserialize<string>(html);

                FolderBrowserDialog fbd = new FolderBrowserDialog();
                fbd.Description = "Chọn nơi lưu ảnh";

                if (fbd.ShowDialog() != DialogResult.OK) return;

                var doc = new HtmlAgilityPack.HtmlDocument();
                doc.LoadHtml(html);

                var imgNodes = doc.DocumentNode.SelectNodes("//img");

                if (imgNodes == null || imgNodes.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy hình ảnh nào!");
                    return;
                }

                using HttpClient client = new HttpClient();

                int count = 0;
                foreach (var img in imgNodes)
                {
                    string src = img.GetAttributeValue("src", "");

                    if (string.IsNullOrWhiteSpace(src)) continue;

                    // Xử lý URL tương đối
                    if (!src.StartsWith("http"))
                    {
                        Uri baseUri = new Uri(textBox1.Text);
                        src = new Uri(baseUri, src).ToString();
                    }

                    try
                    {
                        byte[] data = await client.GetByteArrayAsync(src);
                        string filename = Path.Combine(fbd.SelectedPath, $"img_{count++}.jpg");
                        File.WriteAllBytes(filename, data);
                    }
                    catch { continue; }
                }

                MessageBox.Show($"Tải xong {count} ảnh!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải resource: " + ex.Message);
            }
        }
    }
}
