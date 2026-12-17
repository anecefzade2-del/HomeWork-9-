using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace AnbarIdareetmeSistemi
{
    public partial class Form1 : Form
    {
        // Qlobal dəyişənlər
        int say = 0;                // cədvəldəki məhsul sayı
        decimal cem = 0m;           // anbarın ümumi dəyəri
        int kritikSay = 0;          // kritik və ya bitmiş məhsul sayı
        long umumiMiqdar = 0;       // bütün məhsulların miqdar cəmi
        int duzeldilen = -1;        // düzəliş edilən sətrin indeksi (-1 = yoxdur)

        // Formanın komponentlərini yaradır.
        public Form1()
        {
            InitializeComponent();
        }

        // A) Form açılarkən kateqoriyaları, tarixi, seçimləri, köməkçi mətnləri və göstəriciləri hazırlayır.
        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;

            // Axtarış filtrinə "Hamısı" və kateqoriyaları əlavə edirik
            comboBox2.Items.Clear();
            comboBox2.Items.Add("Hamısı");
            comboBox2.Items.Add("Qida");
            comboBox2.Items.Add("İçki");
            comboBox2.Items.Add("Məişət");
            comboBox2.Items.Add("Elektronika");
            comboBox2.Items.Add("Geyim");
            comboBox2.SelectedIndex = 0;

            dateTimePicker1.Value = DateTime.Today;
            radioButton1.Checked = true;
            timer1.Start();

            // Bildiriş nişanı üçün ikon və görünmə vəziyyəti
            notifyIcon1.Icon = SystemIcons.Information;
            notifyIcon1.Visible = true;

            // Əsas xanalar üçün köməkçi mətnlər
            toolTip1.SetToolTip(textBox1, "Məhsulun adı (məs. Süd 1L)");
            toolTip1.SetToolTip(maskedTextBox1, "Məhsul kodu: 3 hərf, tire və 4 rəqəm (məs. SUT-1024)");
            toolTip1.SetToolTip(comboBox1, "Məhsulun kateqoriyasını seçin");
            toolTip1.SetToolTip(numericUpDown1, "Miqdar: 1-10000 ədəd");
            toolTip1.SetToolTip(textBox2, "Alış qiyməti (AZN), məs. 1.50");
            toolTip1.SetToolTip(textBox3, "Satış qiyməti (AZN), məs. 2.00");
            toolTip1.SetToolTip(dateTimePicker1, "Məhsulun anbara daxil olma tarixi");
            toolTip1.SetToolTip(numericUpDown2, "Bu həddən az qalıqda status Kritik olur");
            toolTip1.SetToolTip(radioButton1, "Mədaxil: seçilmiş məhsulun miqdarını artırır");
            toolTip1.SetToolTip(radioButton2, "Məxaric: seçilmiş məhsulun miqdarını azaldır");
            toolTip1.SetToolTip(richTextBox1, "Qeyd və mədaxil/məxaric hərəkət jurnalı");
            toolTip1.SetToolTip(textBox4, "Məhsulun adına və ya koduna görə axtarış");
            toolTip1.SetToolTip(comboBox2, "Kateqoriya üzrə filtr");
            toolTip1.SetToolTip(button5, "Axtarışı və filtri tətbiq edir");
            toolTip1.SetToolTip(dataGridView1, "Anbardakı məhsulların cədvəli");
            toolTip1.SetToolTip(button1, "Məhsulu cədvələ əlavə edir (Enter)");
            toolTip1.SetToolTip(button2, "Bütün giriş xanalarını təmizləyir (Escape)");
            toolTip1.SetToolTip(button3, "Seçilmiş sətri silir (Delete)");
            toolTip1.SetToolTip(button6, "Seçilmiş məhsula mədaxil və ya məxaric tətbiq edir");
            toolTip1.SetToolTip(button7, "Seçilmiş sətri sol xanalardakı məlumatlarla yeniləyir");
            toolTip1.SetToolTip(button4, "Proqramdan çıxır");
            toolTip1.SetToolTip(progressBar1, "Anbarın doluluğu: 5000 ədəd tutum");

            label3.Text = DateTime.Now.ToString("HH:mm:ss");
            Yenile();
        }

        // B) Sayğac hər saniyə işləyib cari saatı label3-də göstərir.
        private void timer1_Tick(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        // C) Bütün girişləri yoxlayır: boş xanalar, kod maskası, qiymətlər, satış qiyməti və təkrar kod.
        // Səhv varsa errorProvider ilə işarə qoyur, MessageBox göstərir və false qaytarır.
        private bool Yoxla()
        {
            errorProvider1.Clear();

            // Boş xanaları || ilə birlikdə yoxlayırıq
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    errorProvider1.SetError(textBox1, "Məhsulun adını yazın");
                }
                if (string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    errorProvider1.SetError(textBox2, "Alış qiymətini yazın");
                }
                if (string.IsNullOrWhiteSpace(textBox3.Text))
                {
                    errorProvider1.SetError(textBox3, "Satış qiymətini yazın");
                }

                MessageBox.Show("Zəhmət olmasa boş xanaları doldurun.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Kod maskası tam doldurulmalıdır
            if (!maskedTextBox1.MaskCompleted)
            {
                errorProvider1.SetError(maskedTextBox1, "Kodu tam yazın (məs. SUT-1024)");
                MessageBox.Show("Məhsul kodu tam deyil.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Alış qiyməti decimal.TryParse ilə oxunur və 0-dan böyük olmalıdır
            decimal alis;
            if (!decimal.TryParse(textBox2.Text.Trim(), out alis) || alis <= 0m)
            {
                errorProvider1.SetError(textBox2, "Alış qiyməti 0-dan böyük ədəd olmalıdır");
                MessageBox.Show("Alış qiyməti düzgün deyil.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Satış qiyməti decimal.TryParse ilə oxunur və 0-dan böyük olmalıdır
            decimal satis;
            if (!decimal.TryParse(textBox3.Text.Trim(), out satis) || satis <= 0m)
            {
                errorProvider1.SetError(textBox3, "Satış qiyməti 0-dan böyük ədəd olmalıdır");
                MessageBox.Show("Satış qiyməti düzgün deyil.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Satış qiyməti alış qiymətindən kiçikdirsə xəbərdarlıq edirik
            if (satis < alis)
            {
                errorProvider1.SetError(textBox3, "Satış qiyməti alış qiymətindən kiçikdir");
                MessageBox.Show("Satış qiyməti alış qiymətindən kiçikdir.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Eyni kodla məhsul artıq varsa xəta veririk (düzəlişdə öz sətri istisnadır)
            if (KodVar(maskedTextBox1.Text.Trim(), duzeldilen))
            {
                errorProvider1.SetError(maskedTextBox1, "Bu kodla məhsul artıq var");
                MessageBox.Show("Bu kodla məhsul artıq cədvəldə var.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        // D) Miqdara və minimum həddə baxaraq status mətnini if / else if zənciri ilə qaytarır.
        private string StatusTap(int miqdar, int hed)
        {
            if (miqdar == 0)
            {
                return "Bitib";
            }
            else if (miqdar <= hed)
            {
                return "Kritik";
            }
            else if (miqdar <= hed * 3)
            {
                return "Az qalıb";
            }
            else
            {
                return "Normal";
            }
        }

        // E) Yeni məhsulu əvvəlcə yoxlayır, sonra cədvələ əlavə edir, göstəriciləri yeniləyir və xanaları sıfırlayır.
        private void button1_Click(object sender, EventArgs e)
        {
            duzeldilen = -1; // Yeni əlavədə bütün sətirlər təkrar kod yoxlamasına daxildir

            if (!Yoxla())
            {
                return;
            }

            int miqdar = (int)numericUpDown1.Value;
            int hed = (int)numericUpDown2.Value;

            decimal alis;
            decimal satis;
            if (!decimal.TryParse(textBox2.Text.Trim(), out alis) || !decimal.TryParse(textBox3.Text.Trim(), out satis))
            {
                return;
            }

            decimal umumi = miqdar * alis;
            string kod = maskedTextBox1.Text.Trim().ToUpper();
            string ad = textBox1.Text.Trim();
            string status = StatusTap(miqdar, hed);

            // Dəyərlərin sırası sütunların sırası ilə eynidir
            dataGridView1.Rows.Add(
                kod,
                ad,
                comboBox1.Text,
                miqdar,
                alis.ToString("F2"),
                satis.ToString("F2"),
                dateTimePicker1.Value.ToString("dd.MM.yyyy"),
                umumi.ToString("F2"),
                status);

            Yenile();
            Bildir("Anbar sistemi", "Yeni məhsul əlavə edildi: " + ad, ToolTipIcon.Info);
            button2_Click(null, null);
        }

        // F) Bütün giriş xanalarını, seçimləri və xəta işarələrini ilkin vəziyyətə qaytarır.
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            maskedTextBox1.Text = "";
            comboBox1.SelectedIndex = 0;
            numericUpDown1.Value = 1;
            numericUpDown2.Value = 10;
            radioButton1.Checked = true;
            richTextBox1.Clear();
            dateTimePicker1.Value = DateTime.Today;
            errorProvider1.Clear();
            duzeldilen = -1;
        }

        // G) Seçilmiş məhsula mədaxil və ya məxaric tətbiq edir; miqdarı, dəyəri, statusu və jurnalı yeniləyir.
        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Visible == false)
            {
                MessageBox.Show("Əməliyyat üçün əvvəlcə cədvəldən məhsul seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow setir = dataGridView1.CurrentRow;
            int movcud;
            if (!int.TryParse(setir.Cells[3].Value.ToString(), out movcud))
            {
                MessageBox.Show("Məhsulun miqdarı oxuna bilmədi.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal alis;
            if (!decimal.TryParse(setir.Cells[4].Value.ToString(), out alis))
            {
                MessageBox.Show("Alış qiyməti oxuna bilmədi.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string kod = setir.Cells[0].Value.ToString();
            string ad = setir.Cells[1].Value.ToString();
            int emel = (int)numericUpDown1.Value;
            int hed = (int)numericUpDown2.Value;
            string isare = "";
            int yeni = 0;

            if (radioButton1.Checked)
            {
                yeni = movcud + emel;
                isare = "+";
            }
            else if (radioButton2.Checked)
            {
                // Mövcud qalıqdan çox məxaric etmək olmaz
                if (emel > movcud)
                {
                    MessageBox.Show("Anbarda kifayət qədər məhsul yoxdur.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                yeni = movcud - emel;
                isare = "-";
            }
            else
            {
                MessageBox.Show("Əməliyyat növünü seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string status = StatusTap(yeni, hed);
            setir.Cells[3].Value = yeni;
            setir.Cells[7].Value = (yeni * alis).ToString("F2");
            setir.Cells[8].Value = status;

            // Hərəkət jurnalı: tarix | kod | + / - miqdar
            if (richTextBox1.Text.Length > 0 && !richTextBox1.Text.EndsWith("\n"))
            {
                richTextBox1.AppendText(Environment.NewLine);
            }
            richTextBox1.AppendText(DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + " | " + kod + " | " + isare + " " + emel + Environment.NewLine);

            Yenile();

            // Məxaricdən sonra qalıq kritik və ya bitmiş olarsa xəbərdarlıq göstəririk
            if (radioButton2.Checked && (status == "Kritik" || status == "Bitib"))
            {
                Bildir("Qalıq xəbərdarlığı", ad + " (" + kod + "): " + status + ", qalıq " + yeni + " ədəd.", ToolTipIcon.Warning);
            }
        }

        // H) Cədvəldə sətrə klik edildikdə onun məlumatlarını sol xanalara yükləyir.
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow setir = dataGridView1.Rows[e.RowIndex];
            duzeldilen = e.RowIndex;

            textBox1.Text = setir.Cells[1].Value.ToString();
            maskedTextBox1.Text = setir.Cells[0].Value.ToString();
            comboBox1.Text = setir.Cells[2].Value.ToString();

            int miqdar;
            if (int.TryParse(setir.Cells[3].Value.ToString(), out miqdar))
            {
                // NumericUpDown dəyəri öz sərhədləri daxilində olmalıdır
                if (miqdar < numericUpDown1.Minimum)
                {
                    miqdar = (int)numericUpDown1.Minimum;
                }
                if (miqdar > numericUpDown1.Maximum)
                {
                    miqdar = (int)numericUpDown1.Maximum;
                }
                numericUpDown1.Value = miqdar;
            }

            textBox2.Text = setir.Cells[4].Value.ToString();
            textBox3.Text = setir.Cells[5].Value.ToString();

            DateTime tarix;
            if (DateTime.TryParseExact(setir.Cells[6].Value.ToString(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out tarix))
            {
                if (tarix >= dateTimePicker1.MinDate && tarix <= dateTimePicker1.MaxDate)
                {
                    dateTimePicker1.Value = tarix;
                }
            }

            errorProvider1.Clear();
        }

        // H) Sol xanalardakı dəyişiklikləri yoxlayır və seçilmiş sətri yeni məlumatlarla əvəz edir.
        private void button7_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Visible == false)
            {
                MessageBox.Show("Düzəliş üçün əvvəlcə cədvəldən sətir seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow setir = dataGridView1.CurrentRow;
            duzeldilen = setir.Index;

            if (!Yoxla())
            {
                return;
            }

            int miqdar = (int)numericUpDown1.Value;
            int hed = (int)numericUpDown2.Value;

            decimal alis;
            decimal satis;
            if (!decimal.TryParse(textBox2.Text.Trim(), out alis) || !decimal.TryParse(textBox3.Text.Trim(), out satis))
            {
                return;
            }

            decimal umumi = miqdar * alis;
            setir.Cells[0].Value = maskedTextBox1.Text.Trim().ToUpper();
            setir.Cells[1].Value = textBox1.Text.Trim();
            setir.Cells[2].Value = comboBox1.Text;
            setir.Cells[3].Value = miqdar;
            setir.Cells[4].Value = alis.ToString("F2");
            setir.Cells[5].Value = satis.ToString("F2");
            setir.Cells[6].Value = dateTimePicker1.Value.ToString("dd.MM.yyyy");
            setir.Cells[7].Value = umumi.ToString("F2");
            setir.Cells[8].Value = StatusTap(miqdar, hed);

            duzeldilen = -1;
            Yenile();
            Bildir("Anbar sistemi", "Məhsul yeniləndi: " + textBox1.Text.Trim(), ToolTipIcon.Info);
        }

        // I) Seçilmiş sətri təsdiqdən sonra cədvəldən silir və göstəriciləri yeniləyir.
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Visible == false)
            {
                MessageBox.Show("Silmək üçün əvvəlcə cədvəldən sətir seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ad = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            DialogResult d = MessageBox.Show(ad + " silinsinmi?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d != DialogResult.Yes)
            {
                return;
            }

            dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            duzeldilen = -1;
            errorProvider1.Clear();
            Yenile();
        }

        // J) Ad/koda və kateqoriya filtrinə uyğun sətirləri göstərir, uyğun olmayanları gizlədir.
        private void button5_Click(object sender, EventArgs e)
        {
            string axtarish = textBox4.Text.Trim().ToLower();
            string kateqoriya = comboBox2.Text;

            // Visible = false etməzdən əvvəl CurrentCell null olmalıdır
            dataGridView1.CurrentCell = null;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                string ad = dataGridView1.Rows[i].Cells[1].Value.ToString().ToLower();
                string kod = dataGridView1.Rows[i].Cells[0].Value.ToString().ToLower();
                string kat = dataGridView1.Rows[i].Cells[2].Value.ToString();
                bool uygun = true;

                if (axtarish != "" && !ad.Contains(axtarish) && !kod.Contains(axtarish))
                {
                    uygun = false;
                }

                if (kateqoriya != "Hamısı" && kat != kateqoriya)
                {
                    uygun = false;
                }

                dataGridView1.Rows[i].Visible = uygun;
            }
        }

        // K) Bütün sətirləri gəzib məhsul sayını, ümumi dəyəri, kritik sayını, statusları, rəngləri və progressBar-ı yeniləyir.
        private void Yenile()
        {
            say = 0;
            cem = 0m;
            kritikSay = 0;
            umumiMiqdar = 0;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                DataGridViewRow setir = dataGridView1.Rows[i];

                int miqdar = 0;
                int.TryParse(setir.Cells[3].Value.ToString(), out miqdar);

                decimal deyer = 0m;
                decimal.TryParse(setir.Cells[7].Value.ToString(), out deyer);

                string status = StatusTap(miqdar, (int)numericUpDown2.Value);
                setir.Cells[8].Value = status;

                say++;
                umumiMiqdar += miqdar;
                cem += deyer;

                if (status == "Kritik" || status == "Bitib")
                {
                    kritikSay++;
                    setir.DefaultCellStyle.BackColor = Color.Tomato;
                }
                else if (status == "Az qalıb")
                {
                    setir.DefaultCellStyle.BackColor = Color.Gold;
                }
                else
                {
                    setir.DefaultCellStyle.BackColor = Color.White;
                }
            }

            label1.Text = "Ümumi məhsul sayı: " + say;
            label2.Text = "Anbarın ümumi dəyəri: " + cem.ToString("F2") + " AZN";
            label4.Text = "Kritik qalıqlı məhsul sayı: " + kritikSay;

            long faiz = umumiMiqdar * 100 / 5000;
            if (faiz > 100)
            {
                faiz = 100;
            }
            if (faiz < 0)
            {
                faiz = 0;
            }
            progressBar1.Value = (int)faiz;
        }

        // L) Statusu "Kritik" və ya "Bitib" olan məhsulların adlarını və miqdarlarını siyahı kimi göstərir.
        private void kritikQaliqlarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string metn = "";
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                DataGridViewRow setir = dataGridView1.Rows[i];
                string status = setir.Cells[8].Value.ToString();
                if (status == "Kritik" || status == "Bitib")
                {
                    metn += setir.Cells[1].Value.ToString() + " (" + setir.Cells[0].Value.ToString() + ") - " + setir.Cells[3].Value.ToString() + " ədəd - " + status + Environment.NewLine;
                }
            }

            if (metn == "")
            {
                metn = "Kritik qalıqlı məhsul yoxdur.";
            }

            MessageBox.Show(metn, "Kritik qalıqlar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // L) Satış qiyməti ən böyük olan məhsulu maksimum axtarış dövrü ilə tapıb göstərir.
        private void enBahaliMehsulToolStripMenuItem_Click(object sender, EventArgs e)
        {
            decimal enBahali = -1m;
            int indeks = -1;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                decimal qiymet;
                if (decimal.TryParse(dataGridView1.Rows[i].Cells[5].Value.ToString(), out qiymet) && qiymet > enBahali)
                {
                    enBahali = qiymet;
                    indeks = i;
                }
            }

            if (indeks == -1)
            {
                MessageBox.Show("Cədvəldə məhsul yoxdur.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow setir = dataGridView1.Rows[indeks];
            MessageBox.Show(
                "Ən bahalı məhsul: " + setir.Cells[1].Value.ToString() + Environment.NewLine +
                "Satış qiyməti: " + enBahali.ToString("F2") + " AZN" + Environment.NewLine +
                "Miqdar: " + setir.Cells[3].Value.ToString() + " ədəd",
                "Ən bahalı məhsul",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // L) Hər kateqoriyada neçə məhsul olduğunu if / else if zənciri ilə sayıb göstərir.
        private void kateqoriyaUzreSayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int qida = 0;
            int icki = 0;
            int meiset = 0;
            int elektronika = 0;
            int geyim = 0;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                string kat = dataGridView1.Rows[i].Cells[2].Value.ToString();
                if (kat == "Qida")
                {
                    qida++;
                }
                else if (kat == "İçki")
                {
                    icki++;
                }
                else if (kat == "Məişət")
                {
                    meiset++;
                }
                else if (kat == "Elektronika")
                {
                    elektronika++;
                }
                else if (kat == "Geyim")
                {
                    geyim++;
                }
            }

            string metn =
                "Qida: " + qida + Environment.NewLine +
                "İçki: " + icki + Environment.NewLine +
                "Məişət: " + meiset + Environment.NewLine +
                "Elektronika: " + elektronika + Environment.NewLine +
                "Geyim: " + geyim;

            MessageBox.Show(metn, "Kateqoriya üzrə say", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // M) Bütün cədvəl sətirlərini ";" ayırıcısı ilə seçilmiş .txt faylına yazır.
        private void yaddaSaxlaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt";
            saveFileDialog.Title = "Məhsulları yadda saxla";
            saveFileDialog.DefaultExt = "txt";

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            FayliYaz(saveFileDialog.FileName);
        }

        // Bütün cədvəl sətirlərini verilən fayl yoluna ";" ayırıcısı ilə yazır.
        private void FayliYaz(string faylYolu)
        {
            try
            {
                string metn = "";
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    metn += SetirYarat(dataGridView1.Rows[i]) + Environment.NewLine;
                }

                File.WriteAllText(faylYolu, metn);
                Bildir("Anbar sistemi", "Məhsullar fayla yadda saxlanıldı.", ToolTipIcon.Info);
            }
            catch (Exception xeta)
            {
                MessageBox.Show("Fayl yazıla bilmədi: " + xeta.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // M) Fayl seçmə pəncərəsini açır və seçilən faylı yükləmə metoduna ötürür.
        private void fayldanAcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text Files (*.txt)|*.txt";
            openFileDialog.Title = "Məhsul faylını aç";

            if (openFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            FayliYukle(openFileDialog.FileName);
        }

        // M) Faylı oxuyur, düzgün sətirləri cədvələ bərpa edir, səhv formatlı sətirləri keçir.
        private void FayliYukle(string faylYolu)
        {
            string[] setirler;
            try
            {
                setirler = File.ReadAllLines(faylYolu);
            }
            catch (Exception xeta)
            {
                MessageBox.Show("Fayl oxuna bilmədi: " + xeta.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Köhnə cədvəli və axtarış filtrini təmizləyirik
            dataGridView1.CurrentCell = null;
            dataGridView1.Rows.Clear();
            textBox4.Clear();
            comboBox2.SelectedIndex = 0;
            errorProvider1.Clear();
            duzeldilen = -1;

            int buraxilan = 0;

            for (int i = 0; i < setirler.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(setirler[i]))
                {
                    continue;
                }

                string[] h = setirler[i].Split(';');
                if (h.Length != 9)
                {
                    buraxilan++;
                    continue;
                }

                string kod = h[0].Trim().ToUpper();
                string ad = h[1].Trim();
                string kat = h[2].Trim();
                string status = h[8].Trim();
                int miqdar;
                decimal alis;
                decimal satis;
                decimal umumi;
                DateTime tarix;

                if (!KodDuzgundur(kod) || !KateqoriyaDuzgundur(kat) || string.IsNullOrWhiteSpace(ad) || !StatusDuzgundur(status))
                {
                    buraxilan++;
                    continue;
                }

                if (!int.TryParse(h[3].Trim(), out miqdar) || miqdar < 0)
                {
                    buraxilan++;
                    continue;
                }

                if (!decimal.TryParse(h[4].Trim(), out alis) || alis <= 0m)
                {
                    buraxilan++;
                    continue;
                }

                if (!decimal.TryParse(h[5].Trim(), out satis) || satis <= 0m || satis < alis)
                {
                    buraxilan++;
                    continue;
                }

                if (!DateTime.TryParseExact(h[6].Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out tarix))
                {
                    buraxilan++;
                    continue;
                }

                if (tarix < dateTimePicker1.MinDate || tarix > dateTimePicker1.MaxDate)
                {
                    buraxilan++;
                    continue;
                }

                if (!decimal.TryParse(h[7].Trim(), out umumi) || umumi < 0m)
                {
                    buraxilan++;
                    continue;
                }

                if (KodVar(kod, -1))
                {
                    buraxilan++;
                    continue;
                }

                dataGridView1.Rows.Add(
                    kod,
                    ad,
                    kat,
                    miqdar,
                    alis.ToString("F2"),
                    satis.ToString("F2"),
                    tarix.ToString("dd.MM.yyyy"),
                    umumi.ToString("F2"),
                    StatusTap(miqdar, (int)numericUpDown2.Value));
            }

            Yenile();

            if (buraxilan > 0)
            {
                MessageBox.Show(buraxilan + " sətir səhv formatlı olduğu üçün buraxıldı.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Bildir("Anbar sistemi", "Fayl açıldı. Yüklənən məhsul sayı: " + dataGridView1.Rows.Count, ToolTipIcon.Info);
        }

        // M) Seçilmiş cədvəl sətrini mövcud və ya yeni .txt faylına əlavə edir.
        private void faylaElaveEtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Visible == false)
            {
                MessageBox.Show("Fayla əlavə etmək üçün əvvəlcə cədvəldən sətir seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt";
            saveFileDialog.Title = "Fayla əlavə et";
            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.OverwritePrompt = false;

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            FaylaElave(saveFileDialog.FileName);
        }

        // Seçilmiş cədvəl sətrini verilən faylın sonuna əlavə edir.
        private void FaylaElave(string faylYolu)
        {
            try
            {
                string setir = SetirYarat(dataGridView1.CurrentRow) + Environment.NewLine;

                // Mövcud fayl sətir sonu ilə bitmirsə, yeni sətri növbəti sətirdən yazırıq
                if (File.Exists(faylYolu))
                {
                    string movcud = File.ReadAllText(faylYolu);
                    if (movcud.Length > 0 && !movcud.EndsWith("\n"))
                    {
                        setir = Environment.NewLine + setir;
                    }
                }

                File.AppendAllText(faylYolu, setir);
                Bildir("Anbar sistemi", "Seçilmiş sətir fayla əlavə edildi.", ToolTipIcon.Info);
            }
            catch (Exception xeta)
            {
                MessageBox.Show("Fayla əlavə edilə bilmədi: " + xeta.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Bir cədvəl sətrinin xanalarını ";" ilə birləşdirib mətn kimi qaytarır.
        private string SetirYarat(DataGridViewRow setir)
        {
            string netice = "";
            for (int i = 0; i < setir.Cells.Count; i++)
            {
                if (i > 0)
                {
                    netice += ";";
                }
                if (setir.Cells[i].Value != null)
                {
                    netice += setir.Cells[i].Value.ToString();
                }
            }
            return netice;
        }

        // Göstərilən kodun cədvəldə olub-olmadığını yoxlayır; istisna sətri nəzərə almır.
        private bool KodVar(string kod, int istisna)
        {
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (i == istisna)
                {
                    continue;
                }

                if (dataGridView1.Rows[i].Cells[0].Value != null && dataGridView1.Rows[i].Cells[0].Value.ToString().ToUpper() == kod.ToUpper())
                {
                    return true;
                }
            }
            return false;
        }

        // Fayldan oxunan kodun LLL-0000 maskasına uyğun olub-olmadığını yoxlayır.
        private bool KodDuzgundur(string kod)
        {
            if (kod.Length != 8)
            {
                return false;
            }

            string boyuk = kod.ToUpper();
            for (int i = 0; i < 3; i++)
            {
                if (boyuk[i] < 'A' || boyuk[i] > 'Z')
                {
                    return false;
                }
            }

            if (boyuk[3] != '-')
            {
                return false;
            }

            for (int i = 4; i < 8; i++)
            {
                if (boyuk[i] < '0' || boyuk[i] > '9')
                {
                    return false;
                }
            }

            return true;
        }

        // Kateqoriyanın siyahıdakı beş kateqoriyadan biri olduğunu if / else if ilə yoxlayır.
        private bool KateqoriyaDuzgundur(string kat)
        {
            if (kat == "Qida")
            {
                return true;
            }
            else if (kat == "İçki")
            {
                return true;
            }
            else if (kat == "Məişət")
            {
                return true;
            }
            else if (kat == "Elektronika")
            {
                return true;
            }
            else if (kat == "Geyim")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        // Status mətninin dörd mümkün statusdan biri olduğunu yoxlayır.
        private bool StatusDuzgundur(string status)
        {
            if (status == "Bitib" || status == "Kritik" || status == "Az qalıb" || status == "Normal")
            {
                return true;
            }
            return false;
        }

        // N) Rəng seçmə pəncərəsini açır və seçilən rəngi menyunun fonuna tətbiq edir.
        private void rengiDeyisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            colorDialog.FullOpen = true;

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                menuStrip1.BackColor = colorDialog.Color;
            }
        }

        // O) Çap dialoqunu açır, OK olarsa anbar hesabatını çap edir.
        private void capEtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Yenile();
                printDialog1.Document = printDocument1;

                if (printDialog1.ShowDialog() == DialogResult.OK)
                {
                    printDocument1.Print();
                }
            }
            catch (Exception xeta)
            {
                MessageBox.Show("Çap edilə bilmədi: " + xeta.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // O) Çap səhifəsində məhsul sayını, ümumi dəyəri və kritik qalıqlı məhsulları yazır.
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font basliqFont = new Font("Segoe UI", 18F, FontStyle.Bold);
            Font adiFont = new Font("Segoe UI", 11F);
            Font cemFont = new Font("Segoe UI", 12F, FontStyle.Bold);

            int x = e.MarginBounds.Left;
            int y = e.MarginBounds.Top;

            e.Graphics.DrawString("ANBAR HESABATI", basliqFont, Brushes.Black, x, y);
            y += 50;
            e.Graphics.DrawString("Çap tarixi: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"), adiFont, Brushes.Black, x, y);
            y += 30;
            e.Graphics.DrawString("Məhsul sayı: " + say, adiFont, Brushes.Black, x, y);
            y += 26;
            e.Graphics.DrawString("Ümumi dəyər: " + cem.ToString("F2") + " AZN", adiFont, Brushes.Black, x, y);
            y += 26;
            e.Graphics.DrawString("Kritik/bitmiş məhsul sayı: " + kritikSay, adiFont, Brushes.Black, x, y);
            y += 40;
            e.Graphics.DrawString("Kritik qalıqlı məhsullar:", cemFont, Brushes.Black, x, y);
            y += 30;

            bool kritikVar = false;
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                DataGridViewRow setir = dataGridView1.Rows[i];
                string status = setir.Cells[8].Value.ToString();
                if (status == "Kritik" || status == "Bitib")
                {
                    kritikVar = true;

                    // Səhifənin aşağı hissəsindən çıxmamaq üçün yoxlayırıq
                    if (y + 24 > e.MarginBounds.Bottom - 20)
                    {
                        e.Graphics.DrawString("... siyahı davam edir", adiFont, Brushes.Black, x, y);
                        break;
                    }

                    string setirMetni = "- " + setir.Cells[1].Value.ToString() + " (" + setir.Cells[0].Value.ToString() + "): " + setir.Cells[3].Value.ToString() + " ədəd - " + status;
                    e.Graphics.DrawString(setirMetni, adiFont, Brushes.Black, x, y);
                    y += 24;
                }
            }

            if (!kritikVar)
            {
                e.Graphics.DrawString("Kritik qalıqlı məhsul yoxdur.", adiFont, Brushes.Black, x, y);
            }

            basliqFont.Dispose();
            adiFont.Dispose();
            cemFont.Dispose();
        }

        // P) Klaviaturadan Enter - əlavə et, Escape - sıfırla, Delete - seçilmişi sil əmrlərini işlədir.
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                button1_Click(null, null);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                button2_Click(null, null);
            }
            else if (e.KeyCode == Keys.Delete)
            {
                e.Handled = true;
                button3_Click(null, null);
            }
        }

        // R) Layihənin adı və müəllifi haqqında məlumatı göstərir.
        private void haqqindaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Layihə: Anbar İdarəetmə Sistemi" + Environment.NewLine + "Müəllif: BEU tələbəsi",
                "Haqqında",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // S) Çıxış düyməsi müəllimin şablonu ilə təsdiq alır və formu bağlayır.
        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult d = MessageBox.Show("Çıxış edilsinmi?", "Sual", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d == DialogResult.Yes)
            {
                Close();
            }
        }

        // S) Menyudakı "Çıxış" da müəllimin şablonu ilə təsdiq alır və formu bağlayır.
        private void cixisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult d = MessageBox.Show("Çıxış edilsinmi?", "Sual", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d == DialogResult.Yes)
            {
                Close();
            }
        }

        // notifyIcon1 vasitəsilə başlıq, mətn və ikon növü ilə qısa bildiriş göstərir.
        private void Bildir(string basliq, string metn, ToolTipIcon icon)
        {
            notifyIcon1.BalloonTipTitle = basliq;
            notifyIcon1.BalloonTipText = metn;
            notifyIcon1.BalloonTipIcon = icon;
            notifyIcon1.ShowBalloonTip(3000);
        }
    }
}
