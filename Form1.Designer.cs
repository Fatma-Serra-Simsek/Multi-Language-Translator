namespace MultiLanguageTranslator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblAppLanguage = new System.Windows.Forms.Label();
            this.cmbAppLanguage = new System.Windows.Forms.ComboBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelTranslation = new System.Windows.Forms.Panel();
            this.panelTarget = new System.Windows.Forms.Panel();
            this.txtTranslated = new System.Windows.Forms.TextBox();
            this.lblTranslatedText = new System.Windows.Forms.Label();
            this.lblTargetLanguage = new System.Windows.Forms.Label();
            this.cmbTargetLanguage = new System.Windows.Forms.ComboBox();
            this.panelSource = new System.Windows.Forms.Panel();
            this.txtSource = new System.Windows.Forms.TextBox();
            this.lblSourceText = new System.Windows.Forms.Label();
            this.lblSourceLanguage = new System.Windows.Forms.Label();
            this.cmbSourceLanguage = new System.Windows.Forms.ComboBox();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnSwap = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnTranslate = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelTranslation.SuspendLayout();
            this.panelTarget.SuspendLayout();
            this.panelSource.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.panelTop.Controls.Add(this.lblAppLanguage);
            this.panelTop.Controls.Add(this.cmbAppLanguage);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1000, 80);
            this.panelTop.TabIndex = 0;
            // 
            // lblAppLanguage
            // 
            this.lblAppLanguage.AutoSize = true;
            this.lblAppLanguage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblAppLanguage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.lblAppLanguage.Location = new System.Drawing.Point(750, 25);
            this.lblAppLanguage.Name = "lblAppLanguage";
            this.lblAppLanguage.Size = new System.Drawing.Size(90, 15);
            this.lblAppLanguage.TabIndex = 2;
            this.lblAppLanguage.Text = "Uygulama Dili:";
            // 
            // cmbAppLanguage
            // 
            this.cmbAppLanguage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.cmbAppLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAppLanguage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbAppLanguage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbAppLanguage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.cmbAppLanguage.FormattingEnabled = true;
            this.cmbAppLanguage.Items.AddRange(new object[] {
            "Türkçe",
            "English",
            "Deutsch"});
            this.cmbAppLanguage.Location = new System.Drawing.Point(750, 45);
            this.cmbAppLanguage.Name = "cmbAppLanguage";
            this.cmbAppLanguage.Size = new System.Drawing.Size(220, 23);
            this.cmbAppLanguage.TabIndex = 1;
            this.cmbAppLanguage.SelectedIndexChanged += new System.EventHandler(this.cmbAppLanguage_SelectedIndexChanged);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(180)))), ((int)(((byte)(250)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(402, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Çoklu Dil Çevirisi Uygulaması";
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(37)))));
            this.panelMain.Controls.Add(this.panelTranslation);
            this.panelMain.Controls.Add(this.panelButtons);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 80);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(30);
            this.panelMain.Size = new System.Drawing.Size(1000, 620);
            this.panelMain.TabIndex = 1;
            // 
            // panelTranslation
            // 
            this.panelTranslation.Controls.Add(this.panelTarget);
            this.panelTranslation.Controls.Add(this.panelSource);
            this.panelTranslation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTranslation.Location = new System.Drawing.Point(30, 30);
            this.panelTranslation.Name = "panelTranslation";
            this.panelTranslation.Size = new System.Drawing.Size(940, 490);
            this.panelTranslation.TabIndex = 1;
            // 
            // panelTarget
            // 
            this.panelTarget.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.panelTarget.Controls.Add(this.txtTranslated);
            this.panelTarget.Controls.Add(this.lblTranslatedText);
            this.panelTarget.Controls.Add(this.lblTargetLanguage);
            this.panelTarget.Controls.Add(this.cmbTargetLanguage);
            this.panelTarget.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTarget.Location = new System.Drawing.Point(480, 0);
            this.panelTarget.Name = "panelTarget";
            this.panelTarget.Padding = new System.Windows.Forms.Padding(20);
            this.panelTarget.Size = new System.Drawing.Size(460, 490);
            this.panelTarget.TabIndex = 1;
            // 
            // txtTranslated
            // 
            this.txtTranslated.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.txtTranslated.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTranslated.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTranslated.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtTranslated.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtTranslated.Location = new System.Drawing.Point(20, 110);
            this.txtTranslated.Multiline = true;
            this.txtTranslated.Name = "txtTranslated";
            this.txtTranslated.ReadOnly = true;
            this.txtTranslated.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTranslated.Size = new System.Drawing.Size(420, 360);
            this.txtTranslated.TabIndex = 3;
            // 
            // lblTranslatedText
            // 
            this.lblTranslatedText.AutoSize = true;
            this.lblTranslatedText.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTranslatedText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTranslatedText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.lblTranslatedText.Location = new System.Drawing.Point(20, 83);
            this.lblTranslatedText.Name = "lblTranslatedText";
            this.lblTranslatedText.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblTranslatedText.Size = new System.Drawing.Size(117, 27);
            this.lblTranslatedText.TabIndex = 2;
            this.lblTranslatedText.Text = "Çevrilmiş Metin:";
            // 
            // lblTargetLanguage
            // 
            this.lblTargetLanguage.AutoSize = true;
            this.lblTargetLanguage.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTargetLanguage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTargetLanguage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.lblTargetLanguage.Location = new System.Drawing.Point(20, 20);
            this.lblTargetLanguage.Name = "lblTargetLanguage";
            this.lblTargetLanguage.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblTargetLanguage.Size = new System.Drawing.Size(63, 23);
            this.lblTargetLanguage.TabIndex = 0;
            this.lblTargetLanguage.Text = "Hedef Dil:";
            // 
            // cmbTargetLanguage
            // 
            this.cmbTargetLanguage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.cmbTargetLanguage.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbTargetLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTargetLanguage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbTargetLanguage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbTargetLanguage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.cmbTargetLanguage.FormattingEnabled = true;
            this.cmbTargetLanguage.Items.AddRange(new object[] {
            "Türkçe",
            "İngilizce",
            "Almanca",
            "Fransızca",
            "İspanyolca"});
            this.cmbTargetLanguage.Location = new System.Drawing.Point(20, 43);
            this.cmbTargetLanguage.Name = "cmbTargetLanguage";
            this.cmbTargetLanguage.Size = new System.Drawing.Size(420, 25);
            this.cmbTargetLanguage.TabIndex = 1;
            // 
            // panelSource
            // 
            this.panelSource.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(46)))));
            this.panelSource.Controls.Add(this.txtSource);
            this.panelSource.Controls.Add(this.lblSourceText);
            this.panelSource.Controls.Add(this.lblSourceLanguage);
            this.panelSource.Controls.Add(this.cmbSourceLanguage);
            this.panelSource.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSource.Location = new System.Drawing.Point(0, 0);
            this.panelSource.Name = "panelSource";
            this.panelSource.Padding = new System.Windows.Forms.Padding(20);
            this.panelSource.Size = new System.Drawing.Size(460, 490);
            this.panelSource.TabIndex = 0;
            // 
            // txtSource
            // 
            this.txtSource.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.txtSource.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSource.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtSource.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtSource.Location = new System.Drawing.Point(20, 110);
            this.txtSource.Multiline = true;
            this.txtSource.Name = "txtSource";
            this.txtSource.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSource.Size = new System.Drawing.Size(420, 360);
            this.txtSource.TabIndex = 3;
            this.txtSource.Enter += new System.EventHandler(this.txtSource_Enter);
            this.txtSource.Leave += new System.EventHandler(this.txtSource_Leave);
            // 
            // lblSourceText
            // 
            this.lblSourceText.AutoSize = true;
            this.lblSourceText.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSourceText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSourceText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.lblSourceText.Location = new System.Drawing.Point(20, 83);
            this.lblSourceText.Name = "lblSourceText";
            this.lblSourceText.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblSourceText.Size = new System.Drawing.Size(121, 27);
            this.lblSourceText.TabIndex = 2;
            this.lblSourceText.Text = "Çevrilecek Metin:";
            // 
            // lblSourceLanguage
            // 
            this.lblSourceLanguage.AutoSize = true;
            this.lblSourceLanguage.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSourceLanguage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSourceLanguage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.lblSourceLanguage.Location = new System.Drawing.Point(20, 20);
            this.lblSourceLanguage.Name = "lblSourceLanguage";
            this.lblSourceLanguage.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblSourceLanguage.Size = new System.Drawing.Size(67, 23);
            this.lblSourceLanguage.TabIndex = 0;
            this.lblSourceLanguage.Text = "Kaynak Dil:";
            // 
            // cmbSourceLanguage
            // 
            this.cmbSourceLanguage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.cmbSourceLanguage.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbSourceLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSourceLanguage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSourceLanguage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbSourceLanguage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.cmbSourceLanguage.FormattingEnabled = true;
            this.cmbSourceLanguage.Items.AddRange(new object[] {
            "Türkçe",
            "İngilizce",
            "Almanca",
            "Fransızca",
            "İspanyolca"});
            this.cmbSourceLanguage.Location = new System.Drawing.Point(20, 43);
            this.cmbSourceLanguage.Name = "cmbSourceLanguage";
            this.cmbSourceLanguage.Size = new System.Drawing.Size(420, 25);
            this.cmbSourceLanguage.TabIndex = 1;
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnSwap);
            this.panelButtons.Controls.Add(this.btnClear);
            this.panelButtons.Controls.Add(this.btnTranslate);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(30, 520);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(940, 70);
            this.panelButtons.TabIndex = 0;
            // 
            // btnSwap
            // 
            this.btnSwap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(90)))));
            this.btnSwap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSwap.FlatAppearance.BorderSize = 0;
            this.btnSwap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSwap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSwap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnSwap.Location = new System.Drawing.Point(330, 10);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new System.Drawing.Size(280, 50);
            this.btnSwap.TabIndex = 2;
            this.btnSwap.Text = "⇄ Dilleri Değiştir";
            this.btnSwap.UseVisualStyleBackColor = false;
            this.btnSwap.Click += new System.EventHandler(this.btnSwap_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(640, 10);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(280, 50);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "Temizle";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnTranslate
            // 
            this.btnTranslate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(180)))), ((int)(((byte)(250)))));
            this.btnTranslate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTranslate.FlatAppearance.BorderSize = 0;
            this.btnTranslate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTranslate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnTranslate.ForeColor = System.Drawing.Color.White;
            this.btnTranslate.Location = new System.Drawing.Point(20, 10);
            this.btnTranslate.Name = "btnTranslate";
            this.btnTranslate.Size = new System.Drawing.Size(280, 50);
            this.btnTranslate.TabIndex = 0;
            this.btnTranslate.Text = "Çevir";
            this.btnTranslate.UseVisualStyleBackColor = false;
            this.btnTranslate.Click += new System.EventHandler(this.btnTranslate_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(37)))));
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelTop);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Çoklu Dil Çevirisi Uygulaması";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelTranslation.ResumeLayout(false);
            this.panelTarget.ResumeLayout(false);
            this.panelTarget.PerformLayout();
            this.panelSource.ResumeLayout(false);
            this.panelSource.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelTranslation;
        private System.Windows.Forms.Panel panelSource;
        private System.Windows.Forms.Label lblSourceLanguage;
        private System.Windows.Forms.ComboBox cmbSourceLanguage;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnTranslate;
        private System.Windows.Forms.Label lblSourceText;
        private System.Windows.Forms.TextBox txtSource;
        private System.Windows.Forms.Panel panelTarget;
        private System.Windows.Forms.TextBox txtTranslated;
        private System.Windows.Forms.Label lblTranslatedText;
        private System.Windows.Forms.Label lblTargetLanguage;
        private System.Windows.Forms.ComboBox cmbTargetLanguage;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Label lblAppLanguage;
        private System.Windows.Forms.ComboBox cmbAppLanguage;
    }
}
