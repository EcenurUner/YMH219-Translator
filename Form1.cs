using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace YMH219_Translator;

public partial class Form1 : Form
{
    private readonly CeviriServisi ceviriServisi;
    private readonly List<TranslationEntry> translationHistory = new();

    private ComboBox cmbSourceLang = null!;
    private ComboBox cmbTargetLang = null!;
    private Button btnSwap = null!;
    private Button btnTranslate = null!;
    private Button btnSpeak = null!;
    private Button btnSaveHistory = null!;
    private Button btnClear = null!;

    private TextBox txtSource = null!;
    private TextBox txtTarget = null!;
    private ListBox lstAlternatives = null!;
    private ListBox lstHistory = null!;
    private Label lblStatus = null!;

    public Form1()
    {
        InitializeComponent();
        ceviriServisi = new CeviriServisi();
        BuildCustomUi();
        LoadLanguages();
    }

    private void BuildCustomUi()
    {
        this.Text = "YMH219 - Çok Dilli Sözlük ve Çeviri Uygulaması (API)";
        this.Size = new Size(1050, 680);
        this.MinimumSize = new Size(880, 560);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        this.BackColor = Color.FromArgb(241, 245, 249);

        this.Controls.Clear();

        var headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(16, 10, 16, 10)
        };

        var lblHeader = new Label
        {
            Text = "🌐 YMH219 - Çok Dilli Sözlük & Çeviri Uygulaması (MyMemory API)",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        headerPanel.Controls.Add(lblHeader);

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.FromArgb(30, 41, 59),
            Padding = new Padding(14, 10, 14, 10),
            WrapContents = true
        };

        var lblFrom = CreateToolbarLabel("Kaynak Dil:");
        cmbSourceLang = new ComboBox
        {
            Width = 145,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5f),
            Margin = new Padding(4, 6, 8, 4)
        };

        btnSwap = CreateToolbarButton("⇄", Color.FromArgb(71, 85, 105), 44);
        btnSwap.Click += BtnSwap_Click;

        var lblTo = CreateToolbarLabel("Hedef Dil:");
        cmbTargetLang = new ComboBox
        {
            Width = 145,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5f),
            Margin = new Padding(4, 6, 14, 4)
        };

        btnTranslate = CreateToolbarButton("🚀 Çevir", Color.FromArgb(37, 99, 235), 115);
        btnTranslate.Click += BtnTranslate_Click;

        btnSpeak = CreateToolbarButton("🔊 Sesli Oku", Color.FromArgb(16, 185, 129), 130);
        btnSpeak.Click += BtnSpeak_Click;

        btnSaveHistory = CreateToolbarButton("💾 Geçmişi Kaydet", Color.FromArgb(245, 158, 11), 155);
        btnSaveHistory.Click += BtnSaveHistory_Click;

        btnClear = CreateToolbarButton("🧹 Temizle", Color.FromArgb(100, 116, 139), 110);
        btnClear.Click += BtnClear_Click;

        toolbar.Controls.Add(lblFrom);
        toolbar.Controls.Add(cmbSourceLang);
        toolbar.Controls.Add(btnSwap);
        toolbar.Controls.Add(lblTo);
        toolbar.Controls.Add(cmbTargetLang);
        toolbar.Controls.Add(btnTranslate);
        toolbar.Controls.Add(btnSpeak);
        toolbar.Controls.Add(btnSaveHistory);
        toolbar.Controls.Add(btnClear);

        var statusPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 34,
            BackColor = Color.FromArgb(226, 232, 240),
            Padding = new Padding(14, 6, 14, 6)
        };

        lblStatus = new Label
        {
            Text = "Durum: Hazır | API: MyMemory (Ücretsiz / Anahtarsız)",
            ForeColor = Color.FromArgb(30, 41, 59),
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        statusPanel.Controls.Add(lblStatus);

        var mainContainer = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14)
        };

        var translationTable = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        translationTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        translationTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        translationTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var sourcePanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 8, 0)
        };

        var lblSourceTitle = new Label
        {
            Text = "Kaynak Metin / Kelime",
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Dock = DockStyle.Top,
            Height = 28
        };

        txtSource = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 11.5f),
            PlaceholderText = "Çevirmek istediğiniz kelime veya cümleyi buraya yazın..."
        };

        sourcePanel.Controls.Add(txtSource);
        sourcePanel.Controls.Add(lblSourceTitle);

        var targetPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12),
            Margin = new Padding(8, 0, 0, 0)
        };

        var lblTargetTitle = new Label
        {
            Text = "Çeviri Sonucu",
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(37, 99, 235),
            Dock = DockStyle.Top,
            Height = 28
        };

        var alternativesPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 115,
            Padding = new Padding(0, 8, 0, 0)
        };

        var lblAltTitle = new Label
        {
            Text = "Sözlük Alternatifleri / Diğer Eşleşmeler",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(71, 85, 105),
            Dock = DockStyle.Top,
            Height = 24
        };

        lstAlternatives = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f),
            BorderStyle = BorderStyle.FixedSingle,
            IntegralHeight = false
        };

        alternativesPanel.Controls.Add(lstAlternatives);
        alternativesPanel.Controls.Add(lblAltTitle);

        txtTarget = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            BackColor = Color.FromArgb(248, 250, 252),
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 11.5f)
        };

        targetPanel.Controls.Add(txtTarget);
        targetPanel.Controls.Add(alternativesPanel);
        targetPanel.Controls.Add(lblTargetTitle);

        translationTable.Controls.Add(sourcePanel, 0, 0);
        translationTable.Controls.Add(targetPanel, 1, 0);

        var historyPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 165,
            BackColor = Color.White,
            Padding = new Padding(12),
            Margin = new Padding(0, 10, 0, 0)
        };

        var lblHistoryTitle = new Label
        {
            Text = "📜 Çeviri Geçmişi (Tekrar görüntülemek için listeden seçin)",
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Dock = DockStyle.Top,
            Height = 26
        };

        lstHistory = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f),
            BorderStyle = BorderStyle.FixedSingle,
            IntegralHeight = false
        };
        lstHistory.SelectedIndexChanged += LstHistory_SelectedIndexChanged;

        historyPanel.Controls.Add(lstHistory);
        historyPanel.Controls.Add(lblHistoryTitle);

        var spacerPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 12
        };

        mainContainer.Controls.Add(translationTable);
        mainContainer.Controls.Add(spacerPanel);
        mainContainer.Controls.Add(historyPanel);

        this.Controls.Add(mainContainer);
        this.Controls.Add(statusPanel);
        this.Controls.Add(toolbar);
        this.Controls.Add(headerPanel);
    }

    private Label CreateToolbarLabel(string text)
    {
        return new Label
        {
            Text = text,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            AutoSize = true,
            Margin = new Padding(0, 9, 2, 4)
        };
    }

    private Button CreateToolbarButton(string text, Color backColor, int minWidth)
    {
        var button = new Button
        {
            Text = text,
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            AutoSize = true,
            MinimumSize = new Size(minWidth, 34),
            Padding = new Padding(8, 2, 8, 2),
            Margin = new Padding(0, 2, 8, 2),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    private void LoadLanguages()
    {
        var languages = ceviriServisi.GetSupportedLanguages();
        foreach (var lang in languages)
        {
            cmbSourceLang.Items.Add(lang);
            cmbTargetLang.Items.Add(lang);
        }

        cmbSourceLang.SelectedIndex = 0;
        cmbTargetLang.SelectedIndex = 1;
    }

    private void BtnSwap_Click(object? sender, EventArgs e)
    {
        int sourceIdx = cmbSourceLang.SelectedIndex;
        cmbSourceLang.SelectedIndex = cmbTargetLang.SelectedIndex;
        cmbTargetLang.SelectedIndex = sourceIdx;

        if (!string.IsNullOrWhiteSpace(txtTarget.Text))
        {
            string temp = txtSource.Text;
            txtSource.Text = txtTarget.Text;
            txtTarget.Text = temp;
        }
    }

    private async void BtnTranslate_Click(object? sender, EventArgs e)
    {
        if (cmbSourceLang.SelectedItem is not LanguageItem sourceLang ||
            cmbTargetLang.SelectedItem is not LanguageItem targetLang)
            return;

        btnTranslate.Enabled = false;
        btnTranslate.Text = "⏳ Çevriliyor...";
        lblStatus.ForeColor = Color.FromArgb(37, 99, 235);
        lblStatus.Text = $"MyMemory API'ye asenkron istek gönderiliyor ({sourceLang.Code} -> {targetLang.Code})...";

        try
        {
            TranslationEntry entry = await ceviriServisi.TranslateAsync(txtSource.Text, sourceLang, targetLang);

            txtTarget.Text = entry.TranslatedText;
            FillAlternativesList(entry.AlternativeMatches);

            translationHistory.Insert(0, entry);
            lstHistory.Items.Insert(0, entry);
            lstHistory.SelectedIndex = 0;

            lblStatus.ForeColor = Color.FromArgb(5, 150, 105);
            lblStatus.Text = $"✅ Çeviri tamamlandı ({entry.SourceLang} -> {entry.TargetLang}) | [{entry.TranslatedAt:HH:mm:ss}]";
        }
        catch (Exception ex)
        {
            lblStatus.ForeColor = Color.FromArgb(220, 38, 38);
            lblStatus.Text = $"❌ Hata: {ex.Message}";
            MessageBox.Show(ex.Message, "Çeviri / Ağ Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            btnTranslate.Enabled = true;
            btnTranslate.Text = "🚀 Çevir";
        }
    }

    private void FillAlternativesList(List<string> alternatives)
    {
        lstAlternatives.Items.Clear();
        if (alternatives.Count == 0)
        {
            lstAlternatives.Items.Add("Alternatif sözlük eşleşmesi bulunamadı.");
            return;
        }

        foreach (string alt in alternatives)
        {
            lstAlternatives.Items.Add($"• {alt}");
        }
    }

    private void BtnSpeak_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTarget.Text))
        {
            MessageBox.Show("Sesli okutulacak bir çeviri metni bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string culture = (cmbTargetLang.SelectedItem as LanguageItem)?.SpeechCulturePrefix ?? "en";
        bool started = ceviriServisi.SpeakText(txtTarget.Text, culture);

        if (started)
        {
            lblStatus.ForeColor = Color.FromArgb(16, 185, 129);
            lblStatus.Text = $"🔊 Çeviri sesli okunuyor ({culture.ToUpperInvariant()})...";
        }
        else
        {
            MessageBox.Show("Ses sentezleyici başlatılamadı.", "Ses Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnSaveHistory_Click(object? sender, EventArgs e)
    {
        if (translationHistory.Count == 0)
        {
            MessageBox.Show("Kaydedilecek henüz bir çeviri geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Title = "Çeviri Geçmişini Dosyaya Kaydet",
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"ceviri_gecmisi_{DateTime.Now:yyyyMMdd_HHmm}.txt"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                ceviriServisi.SaveHistoryToFile(translationHistory, sfd.FileName);
                lblStatus.ForeColor = Color.FromArgb(5, 150, 105);
                lblStatus.Text = $"💾 Geçmiş dosyaya kaydedildi: {Path.GetFileName(sfd.FileName)}";
                MessageBox.Show("Çeviri geçmişi başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya kaydedilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        txtSource.Clear();
        txtTarget.Clear();
        lstAlternatives.Items.Clear();
        lblStatus.ForeColor = Color.FromArgb(30, 41, 59);
        lblStatus.Text = "Durum: Alanlar temizlendi.";
        txtSource.Focus();
    }

    private void LstHistory_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstHistory.SelectedItem is TranslationEntry entry)
        {
            txtSource.Text = entry.SourceText;
            txtTarget.Text = entry.TranslatedText;
            FillAlternativesList(entry.AlternativeMatches);
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        ceviriServisi.Dispose();
        base.OnFormClosed(e);
    }
}
