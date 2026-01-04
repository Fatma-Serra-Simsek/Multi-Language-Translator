using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MultiLanguageTranslator
{
    public partial class Form1 : Form
    {
        private Dictionary<string, Dictionary<string, string>> translations = new Dictionary<string, Dictionary<string, string>>();
        private string currentLanguage = "tr";

        public Form1()
        {
            InitializeTranslations();
            InitializeComponent();
            cmbSourceLanguage.SelectedIndex = 0;
            cmbTargetLanguage.SelectedIndex = 1;
            cmbAppLanguage.SelectedIndex = 0;
            ApplyLanguage();
        }

        private void InitializeTranslations()
        {
            translations = new Dictionary<string, Dictionary<string, string>>
            {
                ["tr"] = new Dictionary<string, string>
                {
                    ["title"] = "Çoklu Dil Çevirisi Uygulaması",
                    ["sourceLanguage"] = "Kaynak Dil:",
                    ["targetLanguage"] = "Hedef Dil:",
                    ["sourceText"] = "Çevrilecek Metin:",
                    ["translatedText"] = "Çevrilmiş Metin:",
                    ["translate"] = "Çevir",
                    ["clear"] = "Temizle",
                    ["swap"] = "⇄ Dilleri Değiştir",
                    ["appLanguage"] = "Uygulama Dili:",
                    ["turkish"] = "Türkçe",
                    ["english"] = "İngilizce",
                    ["german"] = "Almanca",
                    ["french"] = "Fransızca",
                    ["spanish"] = "İspanyolca",
                    ["placeholder"] = "Çevirmek istediğiniz metni buraya yazın..."
                },
                ["en"] = new Dictionary<string, string>
                {
                    ["title"] = "Multi-Language Translation App",
                    ["sourceLanguage"] = "Source Language:",
                    ["targetLanguage"] = "Target Language:",
                    ["sourceText"] = "Text to Translate:",
                    ["translatedText"] = "Translated Text:",
                    ["translate"] = "Translate",
                    ["clear"] = "Clear",
                    ["swap"] = "⇄ Swap Languages",
                    ["appLanguage"] = "App Language:",
                    ["turkish"] = "Turkish",
                    ["english"] = "English",
                    ["german"] = "German",
                    ["french"] = "French",
                    ["spanish"] = "Spanish",
                    ["placeholder"] = "Enter text to translate here..."
                },
                ["de"] = new Dictionary<string, string>
                {
                    ["title"] = "Mehrsprachige Übersetzungs-App",
                    ["sourceLanguage"] = "Ausgangssprache:",
                    ["targetLanguage"] = "Zielsprache:",
                    ["sourceText"] = "Zu übersetzender Text:",
                    ["translatedText"] = "Übersetzter Text:",
                    ["translate"] = "Übersetzen",
                    ["clear"] = "Löschen",
                    ["swap"] = "⇄ Sprachen tauschen",
                    ["appLanguage"] = "App-Sprache:",
                    ["turkish"] = "Türkisch",
                    ["english"] = "Englisch",
                    ["german"] = "Deutsch",
                    ["french"] = "Französisch",
                    ["spanish"] = "Spanisch",
                    ["placeholder"] = "Geben Sie hier den zu übersetzenden Text ein..."
                }
            };
        }

        private void ApplyLanguage()
        {
            if (!translations.ContainsKey(currentLanguage))
                currentLanguage = "tr";

            var lang = translations[currentLanguage];

            this.Text = lang["title"];
            lblSourceLanguage.Text = lang["sourceLanguage"];
            lblTargetLanguage.Text = lang["targetLanguage"];
            lblSourceText.Text = lang["sourceText"];
            lblTranslatedText.Text = lang["translatedText"];
            btnTranslate.Text = lang["translate"];
            btnClear.Text = lang["clear"];
            btnSwap.Text = lang["swap"];
            lblAppLanguage.Text = lang["appLanguage"];

            txtSource.Text = lang["placeholder"];
            txtSource.ForeColor = Color.Gray;
        }

        private void btnTranslate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSource.Text) || txtSource.ForeColor == Color.Gray)
            {
                MessageBox.Show("Lütfen çevrilecek metni girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sourceLang = cmbSourceLanguage.SelectedItem?.ToString() ?? "Türkçe";
            string targetLang = cmbTargetLanguage.SelectedItem?.ToString() ?? "İngilizce";

            if (sourceLang == targetLang)
            {
                MessageBox.Show("Kaynak ve hedef dil aynı olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Basit çeviri simülasyonu (gerçek bir API entegrasyonu için bu kısım değiştirilmelidir)
            txtTranslated.Text = SimulateTranslation(txtSource.Text, sourceLang, targetLang);
        }

        private string SimulateTranslation(string text, string sourceLang, string targetLang)
        {
            // Bu basit bir simülasyon. Gerçek uygulamada Google Translate API, DeepL API vb. kullanılabilir
            var sampleTranslations = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Merhaba"] = new Dictionary<string, string>
                {
                    ["İngilizce"] = "Hello",
                    ["Almanca"] = "Hallo",
                    ["Fransızca"] = "Bonjour",
                    ["İspanyolca"] = "Hola"
                },
                ["Nasılsın"] = new Dictionary<string, string>
                {
                    ["İngilizce"] = "How are you",
                    ["Almanca"] = "Wie geht es dir",
                    ["Fransızca"] = "Comment allez-vous",
                    ["İspanyolca"] = "Cómo estás"
                },
                ["Hello"] = new Dictionary<string, string>
                {
                    ["Türkçe"] = "Merhaba",
                    ["Almanca"] = "Hallo",
                    ["Fransızca"] = "Bonjour",
                    ["İspanyolca"] = "Hola"
                },
                ["Teşekkürler"] = new Dictionary<string, string>
                {
                    ["İngilizce"] = "Thank you",
                    ["Almanca"] = "Danke",
                    ["Fransızca"] = "Merci",
                    ["İspanyolca"] = "Gracias"
                },
                ["Thank you"] = new Dictionary<string, string>
                {
                    ["Türkçe"] = "Teşekkürler",
                    ["Almanca"] = "Danke",
                    ["Fransızca"] = "Merci",
                    ["İspanyolca"] = "Gracias"
                },
                ["Günaydın"] = new Dictionary<string, string>
                {
                    ["İngilizce"] = "Good morning",
                    ["Almanca"] = "Guten Morgen",
                    ["Fransızca"] = "Bonjour",
                    ["İspanyolca"] = "Buenos días"
                },
                ["Good morning"] = new Dictionary<string, string>
                {
                    ["Türkçe"] = "Günaydın",
                    ["Almanca"] = "Guten Morgen",
                    ["Fransızca"] = "Bonjour",
                    ["İspanyolca"] = "Buenos días"
                },
                ["İyi geceler"] = new Dictionary<string, string>
                {
                    ["İngilizce"] = "Good night",
                    ["Almanca"] = "Gute Nacht",
                    ["Fransızca"] = "Bonne nuit",
                    ["İspanyolca"] = "Buenas noches"
                },
                ["Good night"] = new Dictionary<string, string>
                {
                    ["Türkçe"] = "İyi geceler",
                    ["Almanca"] = "Gute Nacht",
                    ["Fransızca"] = "Bonne nuit",
                    ["İspanyolca"] = "Buenas noches"
                },
                ["Hoşça kal"] = new Dictionary<string, string>
                {
                    ["İngilizce"] = "Goodbye",
                    ["Almanca"] = "Auf Wiedersehen",
                    ["Fransızca"] = "Au revoir",
                    ["İspanyolca"] = "Adiós"
                },
                ["Goodbye"] = new Dictionary<string, string>
                {
                    ["Türkçe"] = "Hoşça kal",
                    ["Almanca"] = "Auf Wiedersehen",
                    ["Fransızca"] = "Au revoir",
                    ["İspanyolca"] = "Adiós"
                },
                ["Evet"] = new Dictionary<string, string>
                {
                    ["İngilizce"] = "Yes",
                    ["Almanca"] = "Ja",
                    ["Fransızca"] = "Oui",
                    ["İspanyolca"] = "Sí"
                },
                ["Yes"] = new Dictionary<string, string>
                {
                    ["Türkçe"] = "Evet",
                    ["Almanca"] = "Ja",
                    ["Fransızca"] = "Oui",
                    ["İspanyolca"] = "Sí"
                },
                ["Hayır"] = new Dictionary<string, string>
                {
                    ["İngilizce"] = "No",
                    ["Almanca"] = "Nein",
                    ["Fransızca"] = "Non",
                    ["İspanyolca"] = "No"
                },
                ["No"] = new Dictionary<string, string>
                {
                    ["Türkçe"] = "Hayır",
                    ["Almanca"] = "Nein",
                    ["Fransızca"] = "Non",
                    ["İspanyolca"] = "No"
                },
                ["Lütfen"] = new Dictionary<string, string>
                {
                    ["İngilizce"] = "Please",
                    ["Almanca"] = "Bitte",
                    ["Fransızca"] = "S'il vous plaît",
                    ["İspanyolca"] = "Por favor"
                },
                ["Please"] = new Dictionary<string, string>
                {
                    ["Türkçe"] = "Lütfen",
                    ["Almanca"] = "Bitte",
                    ["Fransızca"] = "S'il vous plaît",
                    ["İspanyolca"] = "Por favor"
                }
            };

            // Büyük/küçük harf duyarsız arama
            if (sampleTranslations.ContainsKey(text) && sampleTranslations[text].ContainsKey(targetLang))
            {
                return sampleTranslations[text][targetLang];
            }

            return $"[Çeviri: {text} → {targetLang}]";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSource.Clear();
            txtTranslated.Clear();
            txtSource.Text = translations[currentLanguage]["placeholder"];
            txtSource.ForeColor = Color.Gray;
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            var temp = cmbSourceLanguage.SelectedIndex;
            cmbSourceLanguage.SelectedIndex = cmbTargetLanguage.SelectedIndex;
            cmbTargetLanguage.SelectedIndex = temp;

            var tempText = txtSource.Text;
            txtSource.Text = txtTranslated.Text;
            txtTranslated.Text = tempText;
        }

        private void cmbAppLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbAppLanguage.SelectedIndex)
            {
                case 0: currentLanguage = "tr"; break;
                case 1: currentLanguage = "en"; break;
                case 2: currentLanguage = "de"; break;
            }
            ApplyLanguage();
        }

        private void txtSource_Enter(object sender, EventArgs e)
        {
            if (txtSource.ForeColor == Color.Gray)
            {
                txtSource.Text = "";
                txtSource.ForeColor = Color.FromArgb(240, 240, 240);
            }
        }

        private void txtSource_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSource.Text))
            {
                txtSource.Text = translations[currentLanguage]["placeholder"];
                txtSource.ForeColor = Color.Gray;
            }
        }
    }
}
