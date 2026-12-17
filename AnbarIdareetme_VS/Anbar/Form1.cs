using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace Anbar
{
    public partial class Form1 : Form
    {
        // Bütün məhsulları və stok əməliyyatlarını saxlayan obyekt.
        private AnbarMelumati data = new AnbarMelumati();

        // Məlumatlar proqramın qovluğundan asılı olmadan Windows-da saxlanılır.
        private readonly string fayl = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AnbarStudio", "anbar.xml");

        private bool hazirdir = false;       // Form yüklənibmi?
        private bool yenilenir = false;      // Cədvəl proqram tərəfindən dəyişdirilirmi?
        private bool saxlanmayib = false;    // Saxlanılmamış dəyişiklik varmı?
        private bool saxlamaBloklanib = false; // Zədələnmiş faylın üzərinə yazma.
        private bool bildirisAcik = true;
        private bool tamEkran = false;
        private FormWindowState evvelkiVeziyyet;
        private Rectangle evvelkiOlcu;

        // Passiv elementlər:
        // lblCesid, lblUmumiSay, lblAzSay, lblDeyer — yuxarı statistika göstəriciləri.
        // lblQaliq, lblSonQaliq — hazırkı və əməliyyatdan sonrakı stok.
        // txtBildirisDetay — seçilmiş əməliyyatın ətraflı məlumatı.
        // pnl və lay — dizayn panelləri; col — cədvəllərin sütunları.

        // Formun dizaynını Designer faylından yükləyir.
        public Form1()
        {
            InitializeComponent();
        }

        // Proqram açılanda seçim siyahılarını və saxlanılan məlumatları yükləyir.
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbKateqoriya.SelectedIndex = 0;
            cmbKateqoriyaFiltr.SelectedIndex = 0;
            cmbStokFiltr.SelectedIndex = 0;
            cmbNov.SelectedIndex = 0;
            cmbNovFiltr.SelectedIndex = 0;
            dtpTarix.MaxDate = DateTime.Today;
            dtpTarix.Value = DateTime.Today;
            Yukle();
            hazirdir = true;
            HerSeyiYenile(0, 0);
            IlkinBildirisleriGoster();
            if (saxlanmayib) Saxla();
            Status(saxlamaBloklanib ? "Köhnə fayl oxunmadı. Saxlama bloklanıb." :
                saxlanmayib ? "Məlumatlar saxlanılmadı." : "Anbar hazırdır. F11 — tam ekran.");
        }

        // F11 və ESC ilə tam ekran rejiminə keçmək və geri qayıtmaq.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F11 || (tamEkran && keyData == Keys.Escape))
            {
                TamEkraniDeyis();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Tam ekran düyməsi — klaviaturadakı F11 ilə eyni funksiyanı yerinə yetirir.
        private void btnTamEkran_Click(object sender, EventArgs e)
        {
            TamEkraniDeyis();
        }

        // Pəncərənin əvvəlki vəziyyətini yadda saxlayaraq çərçivəni gizlədir.
        private void TamEkraniDeyis()
        {
            if (!tamEkran)
            {
                evvelkiVeziyyet = WindowState;
                evvelkiOlcu = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
                Rectangle ekran = Screen.FromControl(this).Bounds;
                WindowState = FormWindowState.Normal;
                FormBorderStyle = FormBorderStyle.None;
                Bounds = ekran;
                tamEkran = true;
                btnTamEkran.Text = "Tam ekrandan çıx";
            }
            else
            {
                FormBorderStyle = FormBorderStyle.Sizable;
                Bounds = evvelkiOlcu;
                WindowState = evvelkiVeziyyet;
                tamEkran = false;
                btnTamEkran.Text = "Tam ekran  F11";
            }
        }

        // TabControl — məhsullar və stok əməliyyatları arasında keçid.
        private void tabEsas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hazirdir && tabEsas.SelectedTab != null)
                Status(tabEsas.SelectedTab.Text + " bölməsi açıldı.");
        }

        // Məhsul kodu Label-i — kod sahəsinə fokuslanır.
        private void lblKod_Click(object sender, EventArgs e) { txtKod.Focus(); }

        // Kod TextBox-u — daxil olunan məhsul kodunu bildirir.
        private void txtKod_TextChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) Status("Məhsul kodu: " + txtKod.Text);
        }

        // Rəf Label-i — anbar yeri sahəsinə fokuslanır.
        private void lblRef_Click(object sender, EventArgs e) { txtRef.Focus(); }

        // Rəf TextBox-u — məhsulun anbar yerini daxil edir.
        private void txtRef_TextChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) Status("Anbar yeri: " + txtRef.Text);
        }

        // Məhsul adı Label-i — ad sahəsinə fokuslanır.
        private void lblAd_Click(object sender, EventArgs e) { txtAd.Focus(); }

        // Ad TextBox-u — məhsulun adını daxil edir.
        private void txtAd_TextChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) Status("Məhsul adı: " + txtAd.Text);
        }

        // Kateqoriya Label-i — seçim siyahısını açır.
        private void lblKateqoriya_Click(object sender, EventArgs e) { cmbKateqoriya.DroppedDown = true; }

        // Kateqoriya ComboBox-u — 6 kateqoriyadan birini seçir.
        private void cmbKateqoriya_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) Status("Kateqoriya: " + cmbKateqoriya.Text);
        }

        // Qiymət Label-i — vahid qiymət sahəsinə fokuslanır.
        private void lblQiymet_Click(object sender, EventArgs e) { nudQiymet.Focus(); }

        // Qiymət NumericUpDown-u — vahid qiyməti manatla daxil edir.
        private void nudQiymet_ValueChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) Status("Vahid qiymət: " + nudQiymet.Value.ToString("N2") + " AZN");
        }

        // Minimum stok Label-i — minimum stok sahəsinə fokuslanır.
        private void lblMinimum_Click(object sender, EventArgs e) { nudMinimum.Focus(); }

        // Minimum stok NumericUpDown-u — az stok xəbərdarlığının həddini təyin edir.
        private void nudMinimum_ValueChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) Status("Minimum stok: " + nudMinimum.Value);
        }

        // İlkin stok Label-i — yeni məhsulun ilkin miqdar sahəsinə fokuslanır.
        private void lblIlkin_Click(object sender, EventArgs e) { if (nudIlkin.Enabled) nudIlkin.Focus(); }

        // İlkin stok NumericUpDown-u — ilk mədaxilin miqdarını müəyyən edir.
        private void nudIlkin_ValueChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) Status("İlkin stok: " + nudIlkin.Value);
        }

        // Məhsul əlavə et düyməsi — yeni kod, məhsul və ilkin stok yaradır.
        private void btnElave_Click(object sender, EventArgs e)
        {
            if (SecilmisMehsul() != null) return;
            if (!MehsuluYoxla(0)) return;

            Mehsul m = new Mehsul();
            m.Id = data.NovbetiId++;
            m.Kod = txtKod.Text.Trim();
            m.Ad = txtAd.Text.Trim();
            m.Kateqoriya = cmbKateqoriya.Text;
            m.Ref = txtRef.Text.Trim();
            m.Qiymet = nudQiymet.Value;
            m.Minimum = (int)nudMinimum.Value;
            m.Stok = (int)nudIlkin.Value;
            data.Mehsullar.Add(m);

            // İlkin miqdar da giriş əməliyyatı kimi jurnalın içində qalır.
            if (m.Stok > 0)
            {
                Emeliyyat emel = YeniEmeliyyat(m, "Mədaxil", m.Stok, DateTime.Today, "", "İlkin stok");
                BildirisElaveEt(emel);
            }

            FiltrleriSifirla();
            HerSeyiYenile(m.Id, m.Id);
            DeyisikliyiSaxla(m.Ad + " əlavə edildi.");
        }

        // Yenilə düyməsi — stokdan başqa məhsul məlumatlarını dəyişir.
        private void btnYenile_Click(object sender, EventArgs e)
        {
            Mehsul m = SecilmisMehsul();
            if (m == null || !MehsuluYoxla(m.Id)) return;
            m.Kod = txtKod.Text.Trim();
            m.Ad = txtAd.Text.Trim();
            m.Ref = txtRef.Text.Trim();
            m.Kateqoriya = cmbKateqoriya.Text;
            m.Qiymet = nudQiymet.Value;
            m.Minimum = (int)nudMinimum.Value;
            // Stok yalnız giriş və çıxışla dəyişə bilər.
            HerSeyiYenile(m.Id, m.Id);
            DeyisikliyiSaxla("Məhsul məlumatları yeniləndi.");
        }

        // Sil düyməsi — yalnız stokda qalmayan məhsulu təsdiqlə silir.
        private void btnSil_Click(object sender, EventArgs e)
        {
            Mehsul m = SecilmisMehsul();
            if (m == null) return;
            if (m.Stok != 0)
            {
                Xeberdarliq("Məhsulun stoku sıfır deyil. Əvvəlcə çıxış əməliyyatı edin.");
                return;
            }
            if (MessageBox.Show(m.Ad + " silinsin? Əməliyyat tarixçəsi qalacaq.", "Təsdiq",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            data.Mehsullar.Remove(m);
            HerSeyiYenile(0, 0);
            DeyisikliyiSaxla("Məhsul silindi. Jurnal saxlanıldı.");
        }

        // Yeni məhsul düyməsi — seçimi ləğv edir və sahələri təmizləyir.
        private void btnYeni_Click(object sender, EventArgs e)
        {
            FormaniTemizle();
            txtKod.Focus();
            Status("Yeni məhsul üçün forma hazırdır.");
        }

        // Axtarış Label-i — axtarış TextBox-una fokuslanır.
        private void lblAxtar_Click(object sender, EventArgs e) { txtAxtar.Focus(); }

        // Axtarış TextBox-u — məhsulun koduna, adına və rəfinə görə axtarır.
        private void txtAxtar_TextChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) MehsullariGoster(0);
        }

        // Kateqoriya filtri Label-i — filtr siyahısını açır.
        private void lblKateqoriyaFiltr_Click(object sender, EventArgs e) { cmbKateqoriyaFiltr.DroppedDown = true; }

        // Kateqoriya filtri ComboBox-u — seçilən kateqoriyanı göstərir.
        private void cmbKateqoriyaFiltr_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) MehsullariGoster(0);
        }

        // Stok filtri Label-i — mövcud stok vəziyyətlərini açır.
        private void lblStokFiltr_Click(object sender, EventArgs e) { cmbStokFiltr.DroppedDown = true; }

        // Stok filtri ComboBox-u — az qalan, bitmiş və yetərli stoku ayırır.
        private void cmbStokFiltr_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) MehsullariGoster(0);
        }

        // Filtri təmizlə düyməsi — bütün məhsulları göstərir.
        private void btnFiltrTemizle_Click(object sender, EventArgs e)
        {
            FiltrleriSifirla();
            MehsullariGoster(0);
            Status("Məhsul filtrləri təmizləndi.");
        }

        // Məhsullar DataGridView-i — seçilən sətrin məlumatlarını sağ formaya yazır.
        private void dgvMehsullar_SelectionChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) SecileniGoster();
        }

        // Cədvəlin xanasına klik olunduqda eyni seçilmiş məhsulu göstərir.
        private void dgvMehsullar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !yenilenir) SecileniGoster();
        }

        // Məhsulun kodunu, adını və kateqoriyasını yoxlayır.
        private bool MehsuluYoxla(int id)
        {
            if (txtKod.Text.Trim() == "" || txtAd.Text.Trim() == "" || txtRef.Text.Trim() == "")
            {
                Xeberdarliq("Məhsul kodu, adı və rəfi mütləq daxil edilməlidir.");
                return false;
            }
            if (cmbKateqoriya.SelectedIndex < 0 || nudQiymet.Value <= 0)
            {
                Xeberdarliq("Kateqoriya seçin və sıfırdan böyük qiymət daxil edin.");
                return false;
            }
            foreach (Mehsul m in data.Mehsullar)
            {
                if (m.Id != id && string.Equals(m.Kod, txtKod.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    Xeberdarliq("Bu məhsul kodu artıq mövcuddur.");
                    return false;
                }
            }
            return true;
        }

        // Cədvəldə seçilmiş məhsulu qaytarır.
        private Mehsul SecilmisMehsul()
        {
            if (dgvMehsullar.SelectedRows.Count == 0) return null;
            return dgvMehsullar.SelectedRows[0].Tag as Mehsul;
        }

        // Seçilmiş məhsulu sağ tərəfdə göstərir və redaktə düymələrini aktiv edir.
        private void SecileniGoster()
        {
            Mehsul m = SecilmisMehsul();
            if (m == null)
            {
                FormaniTemizle();
                return;
            }
            yenilenir = true;
            lblSecim.Text = "Seçilmiş: " + m.Kod;
            txtKod.Text = m.Kod;
            txtAd.Text = m.Ad;
            txtRef.Text = m.Ref;
            cmbKateqoriya.SelectedItem = m.Kateqoriya;
            nudQiymet.Value = m.Qiymet;
            nudMinimum.Value = m.Minimum;
            nudIlkin.Value = 0;
            nudIlkin.Enabled = false;
            lblStokInfo.Text = "Mövcud stok: " + m.Stok + " ədəd";
            btnElave.Enabled = false;
            btnYenile.Enabled = true;
            btnSil.Enabled = true;
            yenilenir = false;
        }

        // Sağ məhsul formasını ilkin vəziyyətə qaytarır.
        private void FormaniTemizle()
        {
            yenilenir = true;
            dgvMehsullar.ClearSelection();
            txtKod.Clear();
            txtAd.Clear();
            txtRef.Clear();
            cmbKateqoriya.SelectedIndex = 0;
            nudQiymet.Value = 0;
            nudMinimum.Value = 5;
            nudIlkin.Enabled = true;
            nudIlkin.Value = 0;
            lblSecim.Text = "Yeni məhsul";
            lblStokInfo.Text = "Mövcud stok: —";
            btnElave.Enabled = true;
            btnYenile.Enabled = false;
            btnSil.Enabled = false;
            yenilenir = false;
        }

        // Məhsul axtarışını və hər iki filtri sıfırlayır.
        private void FiltrleriSifirla()
        {
            yenilenir = true;
            txtAxtar.Clear();
            cmbKateqoriyaFiltr.SelectedIndex = 0;
            cmbStokFiltr.SelectedIndex = 0;
            yenilenir = false;
        }

        // Stok miqdarından asılı olaraq məhsulun vəziyyətini müəyyən edir.
        private string StokVeziyyeti(Mehsul m)
        {
            if (m.Stok == 0) return "Bitib";
            if (m.Stok <= m.Minimum) return "Az qalıb";
            return "Yetərli";
        }

        // Mətn içində böyük-kiçik hərfə baxmadan axtarış aparır.
        private bool Var(string metn, string axtar)
        {
            return (metn ?? "").IndexOf(axtar, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        // Məhsul cədvəlini axtarışa və filtrlərə uyğun doldurur.
        private void MehsullariGoster(int secilmisId)
        {
            yenilenir = true;
            dgvMehsullar.Rows.Clear();
            int secilenSetir = -1;
            string axtar = txtAxtar.Text.Trim();
            foreach (Mehsul m in data.Mehsullar)
            {
                if (!Var(m.Kod + " " + m.Ad + " " + m.Ref, axtar)) continue;
                if (cmbKateqoriyaFiltr.SelectedIndex > 0 && m.Kateqoriya != cmbKateqoriyaFiltr.Text) continue;
                string veziyyet = StokVeziyyeti(m);
                if (cmbStokFiltr.SelectedIndex > 0 && veziyyet != cmbStokFiltr.Text) continue;

                int i = dgvMehsullar.Rows.Add(m.Kod, m.Ad, m.Kateqoriya, m.Ref,
                    m.Stok, m.Minimum, m.Qiymet.ToString("N2"), veziyyet);
                DataGridViewRow row = dgvMehsullar.Rows[i];
                row.Tag = m;
                // Stok göstəricilərini rənglə fərqləndiririk.
                row.Cells[7].Style.ForeColor = veziyyet == "Bitib" ? Color.Firebrick :
                    veziyyet == "Az qalıb" ? Color.DarkGoldenrod : Color.SeaGreen;
                if (m.Id == secilmisId) secilenSetir = i;
            }
            dgvMehsullar.ClearSelection();
            if (secilenSetir >= 0)
            {
                dgvMehsullar.CurrentCell = dgvMehsullar.Rows[secilenSetir].Cells[0];
                dgvMehsullar.Rows[secilenSetir].Selected = true;
            }
            yenilenir = false;
            lblGosterilen.Text = "Göstərilir: " + dgvMehsullar.Rows.Count + " məhsul";
            if (secilenSetir >= 0) SecileniGoster();
            else FormaniTemizle();
        }

        // Yuxarıdakı 4 göstəricini bütün anbar məlumatlarına əsasən hesablayır.
        private void StatistikaGoster()
        {
            int az = 0;
            long say = 0;
            decimal deyer = 0;
            foreach (Mehsul m in data.Mehsullar)
            {
                say += m.Stok;
                deyer += m.Qiymet * m.Stok;
                if (m.Stok <= m.Minimum) az++;
            }
            lblCesid.Text = data.Mehsullar.Count.ToString();
            lblUmumiSay.Text = say.ToString("N0") + " ədəd";
            lblAzSay.Text = az.ToString();
            lblDeyer.Text = deyer.ToString("N2") + " AZN";
        }

        // Məhsul seçimi Label-i — əməliyyat üçün ComboBox-u açır.
        private void lblEmeliyyatMehsul_Click(object sender, EventArgs e) { cmbMehsul.DroppedDown = true; }

        // Məhsul ComboBox-u — cari stok və əməliyyatdan sonrakı qalığı hesablayır.
        private void cmbMehsul_SelectedIndexChanged(object sender, EventArgs e)
        {
            QaliqiHesabla();
        }

        // Əməliyyat növü Label-i — giriş və çıxış siyahısını açır.
        private void lblNov_Click(object sender, EventArgs e) { cmbNov.DroppedDown = true; }

        // Növ ComboBox-u — mədaxil və ya məxaric seçildikdə qalığı hesablayır.
        private void cmbNov_SelectedIndexChanged(object sender, EventArgs e)
        {
            QaliqiHesabla();
        }

        // Miqdar Label-i — say xanasına fokuslanır.
        private void lblMiqdar_Click(object sender, EventArgs e) { nudMiqdar.Focus(); }

        // Miqdar NumericUpDown-u — əməliyyatdan sonrakı qalığı canlı hesablayır.
        private void nudMiqdar_ValueChanged(object sender, EventArgs e)
        {
            QaliqiHesabla();
        }

        // Tarix Label-i — sənəd tarixini seçən elementə fokuslanır.
        private void lblTarix_Click(object sender, EventArgs e) { dtpTarix.Focus(); }

        // DateTimePicker — əməliyyatın sənəd tarixini seçir.
        private void dtpTarix_ValueChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) Status("Sənəd tarixi: " + dtpTarix.Value.ToString("dd.MM.yyyy"));
        }

        // Sənəd Label-i — sənəd nömrəsi sahəsinə fokuslanır.
        private void lblSenet_Click(object sender, EventArgs e) { txtSenet.Focus(); }

        // Sənəd TextBox-u — əməliyyatın istinad nömrəsini daxil edir.
        private void txtSenet_TextChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) Status("Sənəd: " + txtSenet.Text);
        }

        // Qeyd Label-i — səbəb xanasına fokuslanır.
        private void lblQeyd_Click(object sender, EventArgs e) { txtQeyd.Focus(); }

        // Qeyd TextBox-u — giriş/çıxışın səbəbini daxil edir.
        private void txtQeyd_TextChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) Status("Əməliyyat qeydi daxil edilir.");
        }

        // Təsdiqlə düyməsi — girişdə stoku artırır, çıxışda azaldır.
        private void btnTesdiq_Click(object sender, EventArgs e)
        {
            Mehsul m = cmbMehsul.SelectedItem as Mehsul;
            if (m == null)
            {
                Xeberdarliq("Əvvəlcə məhsul seçin.");
                return;
            }

            int miqdar = (int)nudMiqdar.Value;
            bool giris = cmbNov.SelectedIndex == 0;
            int yeniStok = giris ? m.Stok + miqdar : m.Stok - miqdar;
            if (yeniStok < 0)
            {
                Xeberdarliq("Stokda kifayət qədər məhsul yoxdur.");
                return;
            }
            if (yeniStok > 1000000)
            {
                Xeberdarliq("Məhsulun stoku 1 000 000 ədəddən çox ola bilməz.");
                return;
            }

            m.Stok = yeniStok;
            Emeliyyat emel = YeniEmeliyyat(m, giris ? "Mədaxil" : "Məxaric",
                miqdar, dtpTarix.Value.Date, txtSenet.Text.Trim(), txtQeyd.Text.Trim());
            BildirisElaveEt(emel);
            int id = m.Id;
            HerSeyiYenile(id, id);
            txtSenet.Clear();
            txtQeyd.Clear();
            nudMiqdar.Value = 1;
            txtBildirisDetay.Text = EmeliyyatMetni(emel);
            DeyisikliyiSaxla(emel.Nov + " uğurlu: " + m.Ad + " / " + miqdar + " ədəd.");
        }

        // Əməliyyat formunu boşaldır, miqdarı 1-ə qaytarır.
        private void btnEmeliyyatTemizle_Click(object sender, EventArgs e)
        {
            cmbNov.SelectedIndex = 0;
            nudMiqdar.Value = 1;
            dtpTarix.Value = DateTime.Today;
            txtSenet.Clear();
            txtQeyd.Clear();
            QaliqiHesabla();
            Status("Əməliyyat forması təmizləndi.");
        }

        // Məhsul seçimi siyahısını yeniləyir, mümkün olduqda əvvəlki seçimi saxlayır.
        private void EmeliyyatMehsullari(int id)
        {
            yenilenir = true;
            cmbMehsul.Items.Clear();
            int secim = -1;
            foreach (Mehsul m in data.Mehsullar)
            {
                int i = cmbMehsul.Items.Add(m);
                if (m.Id == id) secim = i;
            }
            cmbMehsul.SelectedIndex = secim >= 0 ? secim : (cmbMehsul.Items.Count > 0 ? 0 : -1);
            yenilenir = false;
            QaliqiHesabla();
        }

        // Əməliyyat edilərsə stokun neçə olacağını hesablayır.
        private void QaliqiHesabla()
        {
            if (!hazirdir || yenilenir) return;
            Mehsul m = cmbMehsul.SelectedItem as Mehsul;
            btnTesdiq.Enabled = m != null;
            if (m == null)
            {
                lblQaliq.Text = "Qalıq: —";
                lblSonQaliq.Text = "Əməliyyatdan sonra: —";
                return;
            }

            lblQaliq.Text = "Qalıq: " + m.Stok + "  |  Min: " + m.Minimum;
            int yeni = m.Stok + (cmbNov.SelectedIndex == 0 ? (int)nudMiqdar.Value : -(int)nudMiqdar.Value);
            lblSonQaliq.ForeColor = yeni < 0 || yeni > 1000000 ? Color.Firebrick : Color.SeaGreen;
            lblSonQaliq.Text = yeni < 0 ? "Kifayət qədər stok yoxdur!" :
                yeni > 1000000 ? "Stok limiti aşıldı!" : "Əməliyyatdan sonra: " + yeni + " ədəd";
        }

        // Yeni jurnal qeydi yaradır; məhsulun həmin andakı kodu və adı qorunur.
        private Emeliyyat YeniEmeliyyat(Mehsul m, string nov, int miqdar,
            DateTime tarix, string senet, string qeyd)
        {
            Emeliyyat emel = new Emeliyyat();
            emel.Id = data.NovbetiEmeliyyatId++;
            emel.MehsulId = m.Id;
            emel.Kod = m.Kod;
            emel.Ad = m.Ad;
            emel.Nov = nov;
            emel.Miqdar = miqdar;
            emel.Qaliq = m.Stok;
            emel.Tarix = tarix;
            emel.YazilmaVaxti = DateTime.Now;
            emel.Senet = senet;
            emel.Qeyd = qeyd;
            data.Emeliyyatlar.Add(emel);
            return emel;
        }

        // Jurnal axtarış Label-i — axtarış xanasına fokuslanır.
        private void lblTarixceAxtar_Click(object sender, EventArgs e) { txtTarixceAxtar.Focus(); }

        // Jurnal axtarış TextBox-u — kod, məhsul və sənəd üzrə axtarır.
        private void txtTarixceAxtar_TextChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) TarixceniGoster();
        }

        // Jurnalın növ filtri Label-i — seçim siyahısını açır.
        private void lblNovFiltr_Click(object sender, EventArgs e) { cmbNovFiltr.DroppedDown = true; }

        // Jurnal növü ComboBox-u — giriş və çıxış qeydlərini ayırır.
        private void cmbNovFiltr_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) TarixceniGoster();
        }

        // Jurnal filtrlərini təmizləyən düymə.
        private void btnTarixceTemizle_Click(object sender, EventArgs e)
        {
            yenilenir = true;
            txtTarixceAxtar.Clear();
            cmbNovFiltr.SelectedIndex = 0;
            yenilenir = false;
            TarixceniGoster();
            Status("Jurnal filtrləri təmizləndi.");
        }

        // Jurnal DataGridView-i — seçilən əməliyyatın detalları sağda görünür.
        private void dgvTarixce_SelectionChanged(object sender, EventArgs e)
        {
            if (hazirdir && !yenilenir) TarixceDetayiniGoster();
        }

        // Jurnalın xanasına klik etdikdə həmin əməliyyatın detalını göstərir.
        private void dgvTarixce_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !yenilenir) TarixceDetayiniGoster();
        }

        // Jurnalın bütün qeydlərini ən son daxil ediləndən başlayaraq göstərir.
        private void TarixceniGoster()
        {
            yenilenir = true;
            dgvTarixce.Rows.Clear();
            string axtar = txtTarixceAxtar.Text.Trim();
            for (int i = data.Emeliyyatlar.Count - 1; i >= 0; i--)
            {
                Emeliyyat emel = data.Emeliyyatlar[i];
                if (!Var(emel.Kod + " " + emel.Ad + " " + emel.Senet, axtar)) continue;
                if (cmbNovFiltr.SelectedIndex > 0 && emel.Nov != cmbNovFiltr.Text) continue;
                int index = dgvTarixce.Rows.Add(emel.Tarix.ToString("dd.MM.yyyy"),
                    emel.Kod, emel.Ad, emel.Nov,
                    (emel.Nov == "Mədaxil" ? "+" : "-") + emel.Miqdar,
                    emel.Qaliq, emel.Senet);
                DataGridViewRow row = dgvTarixce.Rows[index];
                row.Tag = emel;
                row.Cells[4].Style.ForeColor = emel.Nov == "Mədaxil" ? Color.SeaGreen : Color.Firebrick;
            }
            dgvTarixce.ClearSelection();
            yenilenir = false;
            lblTarixceSay.Text = "Göstərilir: " + dgvTarixce.Rows.Count + " / " + data.Emeliyyatlar.Count;
            txtBildirisDetay.Text = "Tarixçədən əməliyyat seçin.";
        }

        // Seçilmiş jurnal sətrinin obyektini oxuyub detal bölməsinə yazır.
        private void TarixceDetayiniGoster()
        {
            if (dgvTarixce.SelectedRows.Count == 0) return;
            Emeliyyat emel = dgvTarixce.SelectedRows[0].Tag as Emeliyyat;
            if (emel != null) txtBildirisDetay.Text = EmeliyyatMetni(emel);
        }

        // Bildirişləri aç/bağla düyməsi — jurnalın yerini genişləndirir və daraldır.
        private void btnBildiris_Click(object sender, EventArgs e)
        {
            bildirisAcik = !bildirisAcik;
            pnlBildiris.Visible = bildirisAcik;
            layEmeliyyat.ColumnStyles[2].Width = bildirisAcik ? 268 : 0;
            btnBildiris.Text = bildirisAcik ? "Bildirişləri bağla" : "Bildirişləri aç";
        }

        // Bildiriş ListBox-u — seçilən bildirişin məzmununa baxır.
        private void lstBildiris_SelectedIndexChanged(object sender, EventArgs e)
        {
            Emeliyyat emel = lstBildiris.SelectedItem as Emeliyyat;
            if (emel != null) txtBildirisDetay.Text = EmeliyyatMetni(emel);
        }

        // Bildirişləri təmizlə düyməsi — jurnal məlumatlarına toxunmur.
        private void btnBildirisTemizle_Click(object sender, EventArgs e)
        {
            lstBildiris.Items.Clear();
            txtBildirisDetay.Text = "Bildirişlər təmizləndi. Jurnal qorunur.";
            Status("Bildiriş siyahısı təmizləndi.");
        }

        // Bildirişlərdə ən son 20 əməliyyat saxlanılır.
        private void BildirisElaveEt(Emeliyyat emel)
        {
            lstBildiris.Items.Insert(0, emel);
            if (lstBildiris.Items.Count > 20) lstBildiris.Items.RemoveAt(20);
        }

        // Proqram açılanda son əməliyyatları bildiriş siyahısında göstərir.
        private void IlkinBildirisleriGoster()
        {
            lstBildiris.Items.Clear();
            for (int i = Math.Max(0, data.Emeliyyatlar.Count - 20); i < data.Emeliyyatlar.Count; i++)
                BildirisElaveEt(data.Emeliyyatlar[i]);
        }

        // Əməliyyat məlumatlarını oxunaqlı mətnə çevirir.
        private string EmeliyyatMetni(Emeliyyat e)
        {
            return e.Nov + "  •  #" + e.Id + "\r\n" + e.Kod + " — " + e.Ad +
                "\r\nMiqdar: " + e.Miqdar + " ədəd\r\nQalıq: " + e.Qaliq + " ədəd" +
                "\r\nTarix: " + e.Tarix.ToString("dd.MM.yyyy") +
                "\r\nSənəd: " + (e.Senet == "" ? "—" : e.Senet) +
                "\r\nQeyd: " + (e.Qeyd == "" ? "—" : e.Qeyd);
        }

        // Məhsul, stok göstəriciləri və jurnalın görünüşünü yeniləyir.
        private void HerSeyiYenile(int secilmisId, int emeliyyatId)
        {
            MehsullariGoster(secilmisId);
            StatistikaGoster();
            EmeliyyatMehsullari(emeliyyatId);
            TarixceniGoster();
        }

        // Stok hesabatı düyməsi — CSV faylı üçün saxlama pəncərəsini açır.
        private void btnKataloqIxrac_Click(object sender, EventArgs e)
        {
            dlgKataloq.ShowDialog(this);
        }

        // SaveFileDialog — bütün məhsulları CSV faylında saxlayır.
        private void dlgKataloq_FileOk(object sender, CancelEventArgs e)
        {
            List<string> setirler = new List<string>();
            setirler.Add("Kod;Məhsul;Kateqoriya;Rəf;Stok;Minimum;Qiymət (AZN);Vəziyyət");
            foreach (Mehsul m in data.Mehsullar)
                setirler.Add(CsvXana(m.Kod) + ";" + CsvXana(m.Ad) + ";" + CsvXana(m.Kateqoriya) + ";" +
                    CsvXana(m.Ref) + ";" + m.Stok + ";" + m.Minimum + ";" + m.Qiymet.ToString("0.00") + ";" +
                    CsvXana(StokVeziyyeti(m)));
            HesabatiYaz(dlgKataloq.FileName, setirler, e);
        }

        // Jurnal ixracı düyməsi — CSV saxlama pəncərəsini açır.
        private void btnTarixceIxrac_Click(object sender, EventArgs e)
        {
            dlgTarixce.ShowDialog(this);
        }

        // SaveFileDialog — bütün giriş və çıxış qeydlərinin CSV hesabatını yaradır.
        private void dlgTarixce_FileOk(object sender, CancelEventArgs e)
        {
            List<string> setirler = new List<string>();
            setirler.Add("No;Məhsul ID;Sənəd tarixi;Yazılma vaxtı;Kod;Məhsul;Növ;Miqdar;Qalıq;Sənəd;Qeyd");
            foreach (Emeliyyat m in data.Emeliyyatlar)
                setirler.Add(m.Id + ";" + m.MehsulId + ";" + m.Tarix.ToString("dd.MM.yyyy") + ";" +
                    m.YazilmaVaxti.ToString("dd.MM.yyyy HH:mm:ss") + ";" + CsvXana(m.Kod) + ";" +
                    CsvXana(m.Ad) + ";" + CsvXana(m.Nov) + ";" + m.Miqdar + ";" + m.Qaliq + ";" +
                    CsvXana(m.Senet) + ";" + CsvXana(m.Qeyd));
            HesabatiYaz(dlgTarixce.FileName, setirler, e);
        }

        // CSV mətnində dırnaqları qoruyur və Excel formulu kimi oxunmasına mane olur.
        private string CsvXana(string metn)
        {
            if (metn == null) metn = "";
            string yoxla = metn.TrimStart();
            if (yoxla.Length > 0 && "=+-@".IndexOf(yoxla[0]) >= 0) metn = "'" + metn;
            return "\"" + metn.Replace("\"", "\"\"") + "\"";
        }

        // Hesabat faylını UTF-8 formatında yazır.
        private void HesabatiYaz(string yol, List<string> setirler, CancelEventArgs e)
        {
            try
            {
                File.WriteAllLines(yol, setirler, new UTF8Encoding(true));
                Status("CSV hesabatı saxlanıldı.");
            }
            catch (Exception xeta)
            {
                e.Cancel = true;
                Xeberdarliq("Hesabat saxlanılmadı: " + xeta.Message);
            }
        }

        // İlk açılışda nümunə məhsulları yaradır; sonrakı açılışlarda XML-i oxuyur.
        private void Yukle()
        {
            try
            {
                if (File.Exists(fayl))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(AnbarMelumati));
                    using (FileStream stream = File.OpenRead(fayl))
                        data = (AnbarMelumati)serializer.Deserialize(stream);
                    MelumatiYoxla();
                }
                else
                {
                    NumuneMelumatlar();
                    saxlanmayib = true;
                }
            }
            catch (Exception xeta)
            {
                data = new AnbarMelumati();
                saxlamaBloklanib = true;
                Xeberdarliq("Məlumat faylı oxunmadı. Köhnə fayl qorunacaq.\n" + xeta.Message);
            }
        }

        // XML-dəki məhsul dəyərlərinin tətbiqin qəbul etdiyi hədlərdə olduğunu yoxlayır.
        private void MelumatiYoxla()
        {
            if (data == null || data.Mehsullar == null || data.Emeliyyatlar == null)
                throw new InvalidDataException("Məlumat siyahısı düzgün deyil.");
            HashSet<int> idler = new HashSet<int>();
            HashSet<string> kodlar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int enBoyukId = 0, enBoyukEmel = 0;
            foreach (Mehsul m in data.Mehsullar)
            {
                if (m == null || m.Id <= 0 || string.IsNullOrWhiteSpace(m.Kod) ||
                    string.IsNullOrWhiteSpace(m.Ad) || string.IsNullOrWhiteSpace(m.Ref) || !idler.Add(m.Id) ||
                    !kodlar.Add(m.Kod) || m.Stok < 0 || m.Stok > 1000000 ||
                    m.Minimum < 0 || m.Minimum > 100000 || m.Qiymet <= 0 || m.Qiymet > 1000000 ||
                    !cmbKateqoriya.Items.Contains(m.Kateqoriya))
                    throw new InvalidDataException("Məhsul məlumatı düzgün deyil.");
                enBoyukId = Math.Max(enBoyukId, m.Id);
            }
            HashSet<int> emelIdler = new HashSet<int>();
            foreach (Emeliyyat e in data.Emeliyyatlar)
            {
                if (e == null || e.Id <= 0 || !emelIdler.Add(e.Id) || e.MehsulId <= 0 || e.Miqdar <= 0 ||
                    e.Qaliq < 0 || (e.Nov != "Mədaxil" && e.Nov != "Məxaric"))
                    throw new InvalidDataException("Jurnal məlumatı düzgün deyil.");
                enBoyukId = Math.Max(enBoyukId, e.MehsulId);
                enBoyukEmel = Math.Max(enBoyukEmel, e.Id);
            }
            data.NovbetiId = Math.Max(data.NovbetiId, enBoyukId + 1);
            data.NovbetiEmeliyyatId = Math.Max(data.NovbetiEmeliyyatId, enBoyukEmel + 1);
        }

        // Altı kateqoriyadan nümunə anbar məhsulları yaradır.
        private void NumuneMelumatlar()
        {
            NumuneElaveEt("AN-1001", "Simsiz klaviatura", "Elektronika", "A-01", 28, 8, 42.50m);
            NumuneElaveEt("AN-1002", "USB-C kabel", "Elektronika", "A-03", 7, 10, 12.90m);
            NumuneElaveEt("AN-1003", "Təmizlik dəsti", "Məişət", "B-02", 36, 10, 18.75m);
            NumuneElaveEt("AN-1004", "A4 ofis kağızı", "Ofis ləvazimatı", "C-01", 54, 15, 8.40m);
            NumuneElaveEt("AN-1005", "Boya fırçası", "Tikinti", "D-02", 0, 5, 6.20m);
            NumuneElaveEt("AN-1006", "Qəhvə (250 q)", "Qida", "E-01", 19, 5, 14.80m);
            NumuneElaveEt("AN-1007", "Saxlama qutusu", "Digər", "F-04", 12, 5, 9.50m);
        }

        // Nümunə məhsulu və onun ilkin giriş qeydini yaradır.
        private void NumuneElaveEt(string kod, string ad, string kateqoriya, string refYeri,
            int stok, int min, decimal qiymet)
        {
            Mehsul m = new Mehsul();
            m.Id = data.NovbetiId++;
            m.Kod = kod;
            m.Ad = ad;
            m.Kateqoriya = kateqoriya;
            m.Ref = refYeri;
            m.Stok = stok;
            m.Minimum = min;
            m.Qiymet = qiymet;
            data.Mehsullar.Add(m);
            if (stok > 0) YeniEmeliyyat(m, "Mədaxil", stok, DateTime.Today, "NÜMUNƏ", "İlkin stok");
        }

        // Dəyişiklik olduqda avtomatik XML faylına saxlayır.
        private void DeyisikliyiSaxla(string metn)
        {
            saxlanmayib = true;
            if (Saxla()) Status(metn + " Saxlanıldı.");
            else
            {
                Status(metn + " Diqqət: diskə saxlanılmadı!");
                Xeberdarliq("Məlumat yaddaşda qaldı, lakin fayla yazılmadı. Proqramı bağlamadan əvvəl ixrac edin.");
            }
        }

        // Əvvəlcə müvəqqəti fayla yazır, sonra köhnə faylı təhlükəsiz əvəz edir.
        private bool Saxla()
        {
            if (saxlamaBloklanib) return false;
            string temp = fayl + ".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(fayl));
                XmlSerializer serializer = new XmlSerializer(typeof(AnbarMelumati));
                using (FileStream stream = File.Create(temp))
                    serializer.Serialize(stream, data);
                if (File.Exists(fayl)) File.Replace(temp, fayl, fayl + ".bak");
                else File.Move(temp, fayl);
                saxlanmayib = false;
                return true;
            }
            catch
            {
                // Köhnə XML faylı saxlanılır; yaddaşdakı dəyişiklik itmir.
                try { if (File.Exists(temp)) File.Delete(temp); } catch { }
                return false;
            }
        }

        // FormClosing — saxlanmamış dəyişiklik varsa çıxışdan əvvəl yenidən saxlayır.
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!saxlanmayib || Saxla()) return;
            if (MessageBox.Show("Məlumatlar diskə saxlanılmadı. Yenə də çıxmaq istəyirsiniz?", "Diqqət",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                e.Cancel = true;
        }

        // StatusStrip — aşağı sətirdə son əməliyyatı göstərir.
        private void Status(string metn)
        {
            tslStatus.Text = (saxlamaBloklanib ? "SAXLAMA BLOKLANIB | " : saxlanmayib ? "SAXLANMAYIB | " : "") + metn;
        }

        // Xəbərdarlıq pəncərəsi — istifadəçiyə xətanın səbəbini izah edir.
        private void Xeberdarliq(string metn)
        {
            MessageBox.Show(metn, "Anbar — diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // Məhsul sinfi — anbardakı bir məhsulun xüsusiyyətləri.
    public class Mehsul
    {
        public int Id;
        public string Kod = "";
        public string Ad = "";
        public string Kateqoriya = "";
        public string Ref = "";
        public int Stok;
        public int Minimum;
        public decimal Qiymet;

        // ComboBox-da məhsul kodunu və adını göstərir.
        public override string ToString() { return Kod + " — " + Ad; }
    }

    // Əməliyyat sinfi — hər mədaxil və məxaricin ayrıca qeydi.
    public class Emeliyyat
    {
        public int Id;
        public int MehsulId;
        public string Kod = "";
        public string Ad = "";
        public string Nov = "";
        public int Miqdar;
        public int Qaliq;
        public DateTime Tarix;
        public DateTime YazilmaVaxti;
        public string Senet = "";
        public string Qeyd = "";

        // ListBox bildirişində əməliyyatın növünü, kodu və sayını göstərir.
        public override string ToString()
        {
            return (Nov == "Mədaxil" ? "+ " : "- ") + Miqdar + " | " + Kod + " | " + Ad;
        }
    }

    // XML vasitəsilə bütün anbar məlumatlarını saxlayan sinif.
    public class AnbarMelumati
    {
        public int NovbetiId = 1;
        public int NovbetiEmeliyyatId = 1;
        public List<Mehsul> Mehsullar = new List<Mehsul>();
        public List<Emeliyyat> Emeliyyatlar = new List<Emeliyyat>();
    }
}
