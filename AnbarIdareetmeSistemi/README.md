# Anbar İdarəetmə Sistemi (C# Windows Forms, .NET)

BEU, Kompüter mühəndisliyi — 3-cü kurs, FF layihəsi  
Müəllif: BEU tələbəsi

Layihə tək `Form1` üzərində qurulub. Əlavə sinif, LINQ, lambda, `async/await`, verilənlər bazası, Entity Framework və xarici NuGet paketi istifadə olunmayıb.

## Layihə strukturu

```
AnbarIdareetmeSistemi.sln
AnbarIdareetmeSistemi/
  AnbarIdareetmeSistemi.csproj   (.NET 10, Windows Forms)
  Program.cs                     (Main)
  Form1.cs                       (A–S funksiyaları, köməkçi metodlar, şərhlər)
  Form1.Designer.cs              (bütün kontrollar, sütunlar və hadisələr)
  README.md
```

İşə salmaq:

```
dotnet run --project AnbarIdareetmeSistemi
```

və ya `AnbarIdareetmeSistemi.sln` faylını Visual Studio-da açıb `F5` basmaq.

## Control adları cədvəli

### Forma və menyu

| Ad | Tip | Nə üçün / əsas xassələr |
|---|---|---|
| `Form1` | Form | Əsas pəncərə. `Text = "Anbar İdarəetmə Sistemi"`, `ClientSize = 1320x700`, `KeyPreview = true`, `Load`, `KeyDown` hadisələri bağlanıb. |
| `menuStrip1` | MenuStrip | Yuxarı menyu (`Fayl`, `Hesabat`, `Görünüş`, `Haqqında`), `MainMenuStrip`. |
| `faylToolStripMenuItem` | ToolStripMenuItem | "Fayl" menyusu. |
| `yaddaSaxlaToolStripMenuItem` | ToolStripMenuItem | Fayl → Yadda saxla. |
| `fayldanAcToolStripMenuItem` | ToolStripMenuItem | Fayl → Fayldan aç. |
| `faylaElaveEtToolStripMenuItem` | ToolStripMenuItem | Fayl → Fayla əlavə et. |
| `capEtToolStripMenuItem` | ToolStripMenuItem | Fayl → Çap et. |
| `cixisToolStripMenuItem` | ToolStripMenuItem | Fayl → Çıxış. |
| `hesabatToolStripMenuItem` | ToolStripMenuItem | "Hesabat" menyusu. |
| `kritikQaliqlarToolStripMenuItem` | ToolStripMenuItem | Hesabat → Kritik qalıqlar. |
| `enBahaliMehsulToolStripMenuItem` | ToolStripMenuItem | Hesabat → Ən bahalı məhsul. |
| `kateqoriyaUzreSayToolStripMenuItem` | ToolStripMenuItem | Hesabat → Kateqoriya üzrə say. |
| `gorunusToolStripMenuItem` | ToolStripMenuItem | "Görünüş" menyusu. |
| `rengiDeyisToolStripMenuItem` | ToolStripMenuItem | Görünüş → Rəngi dəyiş. |
| `haqqindaToolStripMenuItem` | ToolStripMenuItem | "Haqqında" (birbaşa kliklənir). |

### Sol tərəf — `groupBox1` ("Məhsul məlumatları")

| Ad | Tip | Nə üçün / əsas xassələr |
|---|---|---|
| `groupBox1` | GroupBox | Məhsul məlumatları sahəsi. |
| `label5` | Label | "Məhsulun adı:" yazısı. |
| `textBox1` | TextBox | Məhsul adı (`MaxLength = 100`). |
| `label6` | Label | "Məhsul kodu:" yazısı. |
| `maskedTextBox1` | MaskedTextBox | Məhsul kodu; `Mask = "LLL-0000"` (məs. `SUT-1024`). |
| `label7` | Label | "Kateqoriya:" yazısı. |
| `comboBox1` | ComboBox | Kateqoriya: Qida, İçki, Məişət, Elektronika, Geyim; `DropDownStyle = DropDownList`. |
| `label8` | Label | "Miqdar (ədəd):" yazısı. |
| `numericUpDown1` | NumericUpDown | Miqdar; `Minimum = 1`, `Maximum = 10000`, `Value = 1`. Mədaxil/məxaricdə əməliyyat miqdarı kimi də işlədilir. |
| `label9` | Label | "Alış qiyməti (AZN):" yazısı. |
| `textBox2` | TextBox | Alış qiyməti (AZN). |
| `label10` | Label | "Satış qiyməti (AZN):" yazısı. |
| `textBox3` | TextBox | Satış qiyməti (AZN). |
| `label11` | Label | "Daxil olma tarixi:" yazısı. |
| `dateTimePicker1` | DateTimePicker | Daxil olma tarixi; `Format = Custom`, `CustomFormat = "dd.MM.yyyy"`. |
| `label12` | Label | "Minimum qalıq həddi:" yazısı. |
| `numericUpDown2` | NumericUpDown | Minimum qalıq həddi; `Minimum = 0`, `Maximum = 10000`, `Value = 10`. Status hesablananda istifadə olunur. |
| `groupBox2` | GroupBox | "Əməliyyat növü" qrupu. |
| `radioButton1` | RadioButton | "Mədaxil (anbara daxil)"; `Checked = true`. |
| `radioButton2` | RadioButton | "Məxaric (anbardan çıxış)". |
| `label13` | Label | "Qeyd / hərəkət jurnalı:" yazısı. |
| `richTextBox1` | RichTextBox | Qeyd və mədaxil/məxaric hərəkət jurnalı. `F` əmri ilə təmizlənir. |

### Axtarış paneli — `panel1`

| Ad | Tip | Nə üçün / əsas xassələr |
|---|---|---|
| `panel1` | Panel | Üst axtarış paneli. |
| `label14` | Label | "Axtar (ad / kod):" yazısı. |
| `textBox4` | TextBox | Ad və ya koda görə axtarış mətni. |
| `label15` | Label | "Kateqoriya:" yazısı. |
| `comboBox2` | ComboBox | Kateqoriya filtri; `DropDownStyle = DropDownList`. Elementlər (`Hamısı` + 5 kateqoriya) `Form1_Load`-da əlavə olunur. |
| `button5` | Button | "Axtar" düyməsi. |

### Cədvəl — `dataGridView1`

| Ad | Tip | Nə üçün |
|---|---|---|
| `dataGridView1` | DataGridView | Məhsullar cədvəli. `AllowUserToAddRows = false`, `AllowUserToDeleteRows = false`, `ReadOnly = true`, `SelectionMode = FullRowSelect`, `MultiSelect = false`, `RowHeadersVisible = false`. `DataSource` yoxdur; sətirlər `Rows.Add(...)` ilə əlavə olunur. |
| `colKod` | DataGridViewTextBoxColumn | "Kod" sütunu (0). |
| `colAd` | DataGridViewTextBoxColumn | "Ad" sütunu (1). |
| `colKateqoriya` | DataGridViewTextBoxColumn | "Kateqoriya" sütunu (2). |
| `colMiqdar` | DataGridViewTextBoxColumn | "Miqdar" sütunu (3). |
| `colAlis` | DataGridViewTextBoxColumn | "Alış qiyməti" sütunu (4). |
| `colSatis` | DataGridViewTextBoxColumn | "Satış qiyməti" sütunu (5). |
| `colTarix` | DataGridViewTextBoxColumn | "Tarix" sütunu (6). |
| `colUmumi` | DataGridViewTextBoxColumn | "Ümumi dəyər" sütunu (7). |
| `colStatus` | DataGridViewTextBoxColumn | "Status" sütunu (8). |

Bütün sütunlarda `ReadOnly = true`, `SortMode = NotSortable`; sütun enləri `AutoSizeColumnsMode = Fill` ilə paylanır.

### Alt hissə

| Ad | Tip | Nə üçün / mətn |
|---|---|---|
| `button1` | Button | "Əlavə et" — yeni məhsul əlavə edir (`Enter`). |
| `button2` | Button | "Xanaları sıfırla" — giriş xanalarını təmizləyir (`Escape`). |
| `button3` | Button | "Seçilmişi sil" — seçilmiş sətri silir (`Delete`). |
| `button4` | Button | "Çıxış" — təsdiqlə formu bağlayır. |
| `button6` | Button | "Mədaxil/Məxaric tətbiq et" — seçilmiş məhsula əməliyyat tətbiq edir. |
| `button7` | Button | "Yenilə (düzəliş)" — seçilmiş sətri sol xanalardakı məlumatlarla əvəz edir. |
| `label1` | Label | Ümumi məhsul sayı (cədvəldəki sətir/məhsul növü sayı). |
| `label2` | Label | Anbarın ümumi dəyəri (AZN, `decimal`). |
| `label3` | Label | Cari saat (`HH:mm:ss`). |
| `label4` | Label | Kritik və ya bitmiş (`Kritik` / `Bitib`) məhsul sayı. |
| `label16` | Label | "Anbarın doluluğu (tutum: 5000 ədəd):" izahı. |
| `progressBar1` | ProgressBar | Anbarın doluluq faizi; `Minimum = 0`, `Maximum = 100`. |

### Komponentlər

| Ad | Tip | Nə üçün |
|---|---|---|
| `errorProvider1` | ErrorProvider | Səhv xanaların yanında qırmızı işarə; `BlinkStyle = NeverBlink`. |
| `toolTip1` | ToolTip | Əsas xanalar üçün köməkçi mətnlər (`SetToolTip`). |
| `notifyIcon1` | NotifyIcon | Bildiriş nişanı və `ShowBalloonTip(3000)` mesajları; `BalloonTipText` boş ola bilməz. |
| `timer1` | Timer | `Interval = 1000`; `label3`-də saatı yeniləyir. |
| `printDialog1` | PrintDialog | Çap dialoqu (`UseEXDialog = true`). |
| `printDocument1` | PrintDocument | Anbar hesabatının çapı (`PrintPage` hadisəsi). |

`OpenFileDialog`, `SaveFileDialog` və `ColorDialog` tələbə uyğun olaraq **kodda** yaradılır.

## Metodlar (A–S)

| Hissə | Metod(lar) | Qısa izah |
|---|---|---|
| A | `Form1_Load` | `comboBox1.SelectedIndex = 0`; `comboBox2`-yə "Hamısı" və kateqoriyaları əlavə edib `SelectedIndex = 0`; tarix bu gün; `radioButton1.Checked = true`; `timer1.Start()`; `notifyIcon1` ikonu/görünməsi; bütün əsas xanalara `SetToolTip`; `Yenile()`. |
| B | `timer1_Tick` | `label3.Text = DateTime.Now.ToString("HH:mm:ss")`. |
| C | `Yoxla` | `errorProvider1.Clear()`; boş xanaları `string.IsNullOrWhiteSpace` və `||` ilə yoxlayır, `SetError` qoyur; `MaskCompleted`; qiymətləri `decimal.TryParse` ilə oxuyur və `> 0` yoxlayır; `satış < alış` olduqda `Warning`; eyni kod varsa `Error`. Səhv varsa `MessageBox` göstərib `false` qaytarır. |
| C | `KodVar` | Kodun cədvəldə olub-olmadığını `for` ilə yoxlayır; düzəlişdə `duzeldilen` indeksli sətri istisna edir. |
| D | `StatusTap` | `0` → "Bitib"; `<= hed` → "Kritik"; `<= hed * 3` → "Az qalıb"; əks halda "Normal" (`if / else if`). |
| E | `button1_Click` | Əvvəlcə `duzeldilen = -1`, sonra `Yoxla()`; qiymətləri `TryParse` ilə oxuyur; `ümumi = miqdar * alış`; `Rows.Add(...)` sütun sırası ilə; `Yenile()`; `Bildir(...)`; `button2_Click(null, null)`. |
| F | `button2_Click` | `textBox1`–`textBox3` təmizlənir, `maskedTextBox1.Text = ""`, `comboBox1.SelectedIndex = 0`, `numericUpDown1.Value = 1`, `numericUpDown2.Value = 10`, `radioButton1.Checked = true`, `richTextBox1.Clear()`, tarix bu gün, `errorProvider1.Clear()`, `duzeldilen = -1`. |
| G | `button6_Click` | `CurrentRow == null` və ya gizlidirsə `Warning`; miqdar və alış qiyməti `TryParse`; `radioButton1` → miqdar artır, `radioButton2` → azaldır, mövcuddan çox olarsa "Anbarda kifayət qədər məhsul yoxdur" xətası və heç nə dəyişmir; Miqdar, Ümumi dəyər, Status yenilənir; `richTextBox1`-ə `tarix | kod | + / - miqdar` sətri əlavə olunur; `Yenile()`; məxaricdən sonra status `Kritik`/`Bitib` olarsa `Bildir(..., Warning)`. |
| H | `dataGridView1_CellClick` | Sətrə klikdə ad, kod, kateqoriya, miqdar (NumericUpDown sərhədlərinə sıxılaraq), qiymətlər və tarix sol xanalara yüklənir; `duzeldilen = e.RowIndex`; `errorProvider1.Clear()`. |
| H | `button7_Click` | `CurrentRow` yoxlanır; `duzeldilen = CurrentRow.Index`; `Yoxla()` (öz sətri istisna); sətrin 9 xanası yeni dəyərlərlə əvəz olunur; `Yenile()`; bildiriş. |
| I | `button3_Click` | `CurrentRow == null`/gizlidirsə `Warning`; `YesNo` təsdiqi; `Rows.Remove(CurrentRow)`; `duzeldilen = -1`; `errorProvider1.Clear()`; `Yenile()`. |
| J | `button5_Click` | `textBox4` mətni (kiçik hərflə) və `comboBox2` filtri; əvvəlcə `CurrentCell = null`; `for` ilə hər sətir yoxlanılır, uyğun olmayanlara `Visible = false`, uyğunlara `true`; boş mətn + "Hamısı" hamısını göstərir. |
| K | `Yenile` | Bütün sətirləri `for` ilə gəzir: `say++`, `umumiMiqdar += miqdar`, `cem += deyer`, `StatusTap` ilə status yenilənir, `Kritik`/`Bitib` → `Color.Tomato`, `Az qalıb` → `Color.Gold`, əks halda `Color.White`; `label1`–`label4` və `progressBar1` yenilənir. |
| L | `kritikQaliqlarToolStripMenuItem_Click` | Statusu `Kritik`/`Bitib` olan məhsulların ad, kod, miqdar və statusunu siyahı kimi `MessageBox` ilə göstərir. |
| L | `enBahaliMehsulToolStripMenuItem_Click` | Satış qiymətlərini `decimal.TryParse` ilə oxuyub maksimum axtarış dövrü ilə ən bahalı məhsulu tapır. |
| L | `kateqoriyaUzreSayToolStripMenuItem_Click` | Hər kateqoriyada məhsul sayını `if / else if` zənciri ilə sayıb göstərir. |
| M | `yaddaSaxlaToolStripMenuItem_Click`, `FayliYaz` | `SaveFileDialog` (`Text Files (*.txt)|*.txt`); Cancel → heç nə; OK → bütün sətirlər `SetirYarat` ilə `;` ayırıcısı ilə yazılır (`File.WriteAllText`), uğurda `Bildir`. |
| M | `fayldanAcToolStripMenuItem_Click`, `FayliYukle` | `OpenFileDialog`; Cancel → heç nə; OK → `File.ReadAllLines`; `Split(';')`; hər sətir yoxlanılır, səhv formatlılar sayılıb keçilir; cədvəl bərpa olunur, `Yenile()` çağırılır; oxuma xətasında köhnə cədvəl qalır. |
| M | `faylaElaveEtToolStripMenuItem_Click`, `FaylaElave` | Seçilmiş sətir yoxlanılır; `SaveFileDialog` (`OverwritePrompt = false`); Cancel → heç nə; OK → `File.AppendAllText`; mövcud fayl sətir sonu ilə bitmirsə əvvəl `Environment.NewLine` əlavə olunur. |
| M | `SetirYarat` | Bir sətrin xanalarını `;` ilə birləşdirir. |
| M | `KodDuzgundur`, `KateqoriyaDuzgundur`, `StatusDuzgundur` | Fayldan oxunan kodun `LLL-0000` maskasına, kateqoriyanın 5 kateqoriyaya, statusun 4 statusa uyğunluğunu yoxlayır. |
| N | `rengiDeyisToolStripMenuItem_Click` | `ColorDialog` (`FullOpen = true`); OK → `menuStrip1.BackColor = colorDialog.Color`. |
| O | `capEtToolStripMenuItem_Click` | `Yenile()`; `printDialog1.Document = printDocument1`; OK → `printDocument1.Print()`; xəta `try/catch` ilə tutulur. |
| O | `printDocument1_PrintPage` | `e.Graphics.DrawString` ilə başlıq, çap tarixi, məhsul sayı, ümumi dəyər, kritik say və kritik məhsulların siyahısını çap edir. |
| P | `Form1_KeyDown` | `Enter` → `button1_Click`; `Escape` → `button2_Click`; `Delete` → `button3_Click` (`e.KeyCode`). |
| R | `haqqindaToolStripMenuItem_Click` | Layihə adı və "Müəllif: BEU tələbəsi" məlumatını `MessageBox` ilə göstərir. |
| S | `button4_Click`, `cixisToolStripMenuItem_Click` | Hər ikisi müəllim şablonu ilə `"Çıxış edilsinmi?"` sualını verir, `Yes` olduqda `Close()` çağırır. |
| köməkçi | `Bildir` | `notifyIcon1`-in başlıq, mətn və ikon növünü təyin edib `ShowBalloonTip(3000)` çağırır. |

## Hesablama və status qaydaları

- Status: `miqdar == 0` → `Bitib`; `miqdar <= hed` → `Kritik`; `miqdar <= hed * 3` → `Az qalıb`; əks halda `Normal`. Burada `hed = (int)numericUpDown2.Value`.
- Rənglər: `Kritik`/`Bitib` → `Color.Tomato`; `Az qalıb` → `Color.Gold`; `Normal` → `Color.White`.
- `Ümumi dəyər = miqdar * alış qiyməti` (`decimal`, ekranda `F2`).
- `label1` cədvəldəki məhsul növlərinin (sətirlərin) sayıdır; `label4` `Kritik` və `Bitib` statuslu sətirlərin sayıdır.
- `progressBar1.Value = (ümumi miqdar * 100) / 5000`; nəticə 100-dən çox olarsa 100 qoyulur. `ümumi miqdar` bütün sətirlərin miqdarlarının cəmidir (`long`).
- `numericUpDown2` cədvəldə sütun kimi saxlanılmır; status `Yenile()` çağırılanda cari hədlə yenidən hesablanır. Fayl açıldıqda da statuslar cari hədlə yenidən qurulur.
- `satış qiyməti < alış qiyməti` olduqda `Warning` göstərilir və məhsul əlavə/düzəliş edilmir.
- Eyni kodun müqayisəsi böyük/kiçik hərfdən asılı deyil (`.ToUpper()`). Düzəliş zamanı `duzeldilen` indeksli sətrin özü istisnadır.

## Axtarış və cədvəl qeydləri

- Cədvəl `DataSource`-suz işləyir; sətirlər `Rows.Add(...)` ilə əlavə olunur.
- `Visible = false` etməzdən əvvəl `dataGridView1.CurrentCell = null` edilir; bu, gizli sətir cari xana olduqda yaranan xətanı (CurrencyManager problemi) aradan qaldırır.
- Axtarış yalnız görünməni dəyişir: gizli sətirlər `Yenile()`, təkrar kod yoxlaması və hesabatlarda nəzərə alınır.
- Axtarışdan sonra heç bir görünən sətir seçilməyibsə, silmə/mədaxil/məxaric/düzəliş `Warning` verir və heç nəyi dəyişmir.
- Filtrleri sıfırlamaq üçün `textBox4`-ü boşaltmaq, `comboBox2`-də "Hamısı" seçmək və "Axtar"a basmaq kifayətdir.

## Fayl formatı

Hər sətir 9 xana, `;` ilə ayrılmış:

```
Kod;Ad;Kateqoriya;Miqdar;Alış qiyməti;Satış qiyməti;Tarix;Ümumi dəyər;Status
SUT-1024;Süd 1L;Qida;40;1.50;2.20;15.12.2026;60.00;Normal
```

- Fayl `File.WriteAllText` ilə yazılır; hər sətir `Environment.NewLine` ilə bitir; bütün sətirlər (gizli olanlar da) yazılır.
- Qiymətlər `ToString("F2")` ilə cari mədəniyyətin onluq ayırıcısı ilə yazılır və oxuyarkən eyni mədəniyyətlə `decimal.TryParse` olunur.
- Fayldan oxuyarkən boş sətirlər sadəcə keçilir. Aşağıdakı şərtlərdən biri pozulan sətir "səhv formatlı" sayılır, `buraxilan` sayğacı artır və sətir cədvələ əlavə edilmir:
  - xanaların sayı 9 deyil;
  - kod `LLL-0000` maskasına uyğun deyil və ya kod təkrarıdır;
  - ad boşdur, kateqoriya 5 kateqoriyadan biri deyil, status 4 statusdan biri deyil;
  - miqdar `int.TryParse` ilə oxunmur və ya mənfidir;
  - alış/satış qiyməti `decimal.TryParse` ilə oxunmur, `<= 0`-dır və ya `satış < alış`-dır;
  - tarix `dd.MM.yyyy` formatında deyil və ya `DateTimePicker` sərhədlərindən kənardır;
  - ümumi dəyər `decimal.TryParse` ilə oxunmur və ya mənfidir.
- Düzgün sətirlər üçün status `StatusTap` ilə cari hədlə yenidən hesablanır; ümumi dəyər fayldakı dəyərdən götürülür.
- Oxuma zamanı `IOException` və s. xəta olarsa köhnə cədvəl toxunulmaz qalır və `Error` göstərilir.
- Səhv sətir varsa sonda `Warning` ilə sayı bildirilir; oxuma uğurlu olduqda `notifyIcon1` bildirişi göstərilir.
- `Fayla əlavə et` mövcud faylın sonuna seçilmiş sətri əlavə edir; fayl yoxdursa yaradır. Sətir sonu yoxdursa, yeni sətirdən yazılır.

## Klaviatura

- `Enter` — "Əlavə et" (`button1`).
- `Escape` — "Xanaları sıfırla" (`button2`).
- `Delete` — "Seçilmişi sil" (`button3`; təsdiq `YesNo`).

## Yekun yoxlama nəticələri

- `dotnet build AnbarIdareetmeSistemi.sln -c Debug` — **0 xəta, 0 xəbərdarlıq**.
- `dotnet build AnbarIdareetmeSistemi.sln -c Release` — **0 xəta, 0 xəbərdarlıq**.
- Üslub yoxlaması: `switch`, LINQ (`System.Linq`, `.Select`, `.Where` və s.), lambda (`=>`), `async/await`, `int.Parse`/`decimal.Parse`, əlavə sinif, baza, NuGet yoxdur; bütün mətn→ədəd çevirmələri `TryParse` ilədir.
- Avtomatik UI ssenariləri (17 test): **17 keçdi, 0 uğursuz**. Yoxlananlar:
  - `Form1_Load`, başlanğıc vəziyyət, kontrol xassələri, tooltip-lər, menyular;
  - boş xanalar, natamam maska, yanlış/boş qiymətlər, `satış < alış`, sıfırlama;
  - boş cədvəldə silmə, mədaxil/məxaric, düzəliş;
  - `StatusTap` sərhəd halları (`0`, `hed`, `hed*3`, `hed*3+1`);
  - məhsul əlavə etmə, status/rəng, göstəricilər, progress, təkrar kod (böyük/kiçik hərf daxil);
  - mədaxil, stokdan çox məxaric, mənfi qalığın qarşısının alınması, `Bitib`/`Kritik` və jurnal;
  - `CellClick` ilə yükləmə, düzəliş, düzəlişdə başqa sətrin kodu ilə təkrar kod xətası, sıfır miqdarlı sətrin yüklənməsi;
  - kritik qalıqlar, ən bahalı məhsul, kateqoriya üzrə say (boş və dolu cədvəldə);
  - axtarış, kateqoriya filtri, nəticəsiz axtarış, axtarışdan sonra seçimsiz əməliyyatlar və seçilmiş sətrin silinməsi (Xeyr/Bəli);
  - fayla yazma, fayla əlavə (mövcud/yeni/sətir sonu olmayan), səhv yol, qarışıq fayl (3 düzgün + 15 səhv sətir), boş fayl, olmayan fayl;
  - çap səhifəsinin boş və dolu cədvəldə işləməsi, klaviatura (`Enter`, `Escape`, `Delete`), sayğac, `Haqqında`, hər iki çıxış yolu.

## 6 test ssenarisi

1. **Boş xana və kod yoxlaması.** Xanaları boş saxlayıb "Əlavə et"-ə basın: `Error` və üç boş xanada `errorProvider` işarəsi görünməlidir. Ad və qiymətləri doldurub kodu yarımçıq (`SUT-10`) yazın: "Məhsul kodu tam deyil." xətası çıxmalıdır. Tam kodla alış qiymətinə `abc`, sonra satış qiymətinə `5` (alış `10` ikən) yazın: uyğun xəta/xəbərdarlıq göstərilməli, cədvələ sətir əlavə olunmamalıdır.
2. **Məhsul əlavə etmə, status və rəng.** `SUT-1024`, `Süd 1L`, `Qida`, miqdar `40`, alış `1.50`, satış `2.20`, hədd `10` ilə əlavə edin: sətir `Normal`, ağ rəng, ümumi `60.00`; `label1 = 1`, `label2 = 60.00 AZN`, `label4 = 0`. Sonra `CRE-0001`, `Çörək`, `15` ədəd (`0.50`/`0.80`) əlavə edin: `Az qalıb`, `Gold`. `KAB-1234`, `Kabel`, `5` ədəd (`2.00`/`3.00`) əlavə edin: `Kritik`, `Tomato`, `label4 = 1`. Yenidən `SUT-1024` kodu ilə əlavə etməyə çalışın: "artıq cədvəldə var" xətası çıxmalıdır.
3. **Mədaxil/məxaric və mənfi qalıq.** `SUT-1024` sətrini seçin, `Mədaxil`, miqdar `5`, "Mədaxil/Məxaric tətbiq et": miqdar `45`, ümumi `67.50`, jurnalda `... | SUT-1024 | + 5` olmalıdır. `Kabel` sətrini seçib `Məxaric`, miqdar `10` edin: "Anbarda kifayət qədər məhsul yoxdur." xətası çıxmalı, miqdar `5` qalmalıdır. `SUT-1024` sətrinə `Məxaric 45` tətbiq edin: miqdar `0`, status `Bitib`, ümumi `0.00`, jurnalda `- 45`; sonra `Məxaric 1` cəhdi yenə xəta verməli, miqdar mənfi olmamalıdır.
4. **Düzəliş və `CellClick`.** `Çörək` sətrinə klikləyin: sol xanalar onun məlumatları ilə dolmalıdır. Adı `Çörək 500q`, miqdarı `25`, alışı `0.60`, satışı `1.00` edib "Yenilə (düzəliş)": sətir yenilənməli, status `Az qalıb`, ümumi `15.00` olmalıdır. Sonra kodunu `KAB-1234` kimi dəyişib yeniləməyə çalışın: təkrar kod xətası çıxmalı, sətir dəyişməməlidir. "Xanaları sıfırla" ilə formu təmizləyin.
5. **Axtarış, filtr və axtarışdan sonra silmə.** `textBox4`-ə `süd` yazıb "Axtar": yalnız `Süd 1L` görünməlidir. Heç bir sətir seçmədən "Seçilmişi sil" və "Mədaxil/Məxaric tətbiq et"ə basın: `Warning` çıxmalı, cədvəl dəyişməməlidir. `yoxdur` yazıb "Axtar": bütün sətirlər gizlənməlidir; `label1`/`label2` yenə bütün məhsulları göstərməlidir. Sonra `textBox4`-ü boşaldıb `Hamısı` ilə "Axtar": hamısı görünməlidir. `comboBox2`-də `Elektronika` seçib "Axtar": yalnız `Kabel` qalmalıdır; onu seçib "Seçilmişi sil" → `Xeyr` (sətir qalır), sonra yenidən → `Bəli` (sətir silinir). Filtrleri təmizləyin.
6. **Fayl, hesabat və çıxış.** "Fayl → Yadda saxla" ilə `.txt` faylı yazın, sonra "Fayldan aç" ilə həmin faylı bərpa edin. `qarisiq.txt` adlı fayla bir neçə düzgün və səhv sətir yazıb açın: səhv sətirlərin sayı barədə `Warning` çıxmalı, düzgünlər yüklənməlidir. Sətir seçib "Fayla əlavə et" edin və faylın sonunda yeni sətir yoxlayın. "Hesabat" menyusundakı üç hesabatı və "Çap et" dialoqunu yoxlayın. "Çıxış"da əvvəlcə `Xeyr` (proqram bağlanmır), sonra `Bəli` (bağlanır) seçin.

## İmtahanda soruşula biləcək 10 sual-cavab

1. **Niyə `DataSource` deyil, `Rows.Add` istifadə etdiniz?**  
   Çünki sətirləri gizlətməklə axtarış etmək lazımdır. `DataSource` olanda `Visible` və cari sətirlə bağlı `CurrencyManager` xətası yarana bilər. `Rows.Add` ilə işlədikdə və `Visible = false` etməzdən əvvəl `CurrentCell = null` etdikdə bu problem olmur.

2. **`MaskCompleted` nə üçün lazımdır, niyə sadəcə `maskedTextBox1.Text == ""` yoxlamırıq?**  
   `MaskCompleted` maskanın bütün məcburi simvollarının doldurulduğunu yoxlayır. Boş `MaskedTextBox`-da `Text` bəzən prompt və literal simvolları (`"   -"`) qaytara bilər; ona görə kodun tam olub-olmadığını `MaskCompleted` ilə yoxlayırıq.

3. **Niyə `Parse` yox, `TryParse`?**  
   `Parse` yanlış mətn verildikdə istisna (`FormatException`) atır və proqram çökə bilər. `TryParse` isə `bool` qaytarır: uğurlu olduqda dəyəri `out` parametrinə yazır, uğursuz olduqda proqramı çökdürmür. Ona görə bütün çevirmələrdə `int.TryParse` / `decimal.TryParse` işlədirik.

4. **Pul üçün niyə `decimal`, miqdar üçün niyə `int`?**  
   Pul kəsr hissəli ola bilər və dəqiq hesab tələb edir; `decimal` ondalık yuvarlaqlaşdırma xətalarını azaldır. Miqdar isə ədəddir (1, 40, 5000), ona görə `int` (cəm üçün `long`) uyğundur.

5. **Düzəliş zamanı eyni kod niyə təkrar kod xətası vermir?**  
   `button7_Click` cari sətrin indeksini `duzeldilen` dəyişəninə yazır, `KodVar(kod, duzeldilen)` isə həmin indeksli sətri yoxlamadan keçir. Yeni əlavədə `button1_Click` əvvəlcə `duzeldilen = -1` edir, ona görə bütün sətirlər yoxlanılır.

6. **`StatusTap` necə işləyir?**  
   `miqdar == 0` → `Bitib`; `miqdar <= hed` → `Kritik`; `miqdar <= hed * 3` → `Az qalıb`; əks halda `Normal`. `if / else if` zəncirindən istifadə olunub (`switch` yox). `hed` cari `numericUpDown2.Value`-dir.

7. **`Yenile()` metodu nə edir?**  
   Bütün sətirləri `for` ilə gəzir: miqdarları və ümumi dəyərləri `TryParse` ilə oxuyur, statusu yeniləyir, sətir sayını, ümumi dəyəri, kritik sayını, ümumi miqdarı hesablayır, rəngləri (`Tomato`, `Gold`, `White`) qoyur və `label1`–`label4`, `progressBar1`-i yeniləyir.

8. **Axtarışda niyə əvvəlcə `CurrentCell = null` edirik?**  
   Çünki cari xana gizlədiləcək sətirdə yerləşirsə, `Visible = false` vermək xəta verir. `CurrentCell = null` edib cari seçimi sıfırlayırıq, sonra sətirlərin `Visible` xassəsini dəyişirik. Axtarış yalnız görünüşü dəyişir; cəm və sayğaclar bütün sətirləri əhatə edir.

9. **Fayldan oxuyarkən səhv sətirlərlə nə edirsiniz?**  
   Fayl `File.ReadAllLines` ilə oxunur, hər sətir `Split(';')` ilə 9 xanaya ayrılır. Kod, kateqoriya, status, ədədlər, tarix, təkrar kod və s. yoxlanılır. Şərtlərə uyğun olmayan sətir cədvələ əlavə edilmir və `buraxilan` sayğacı artırılır; sonda istifadəçiyə `Warning` ilə neçə sətrin buraxıldığı bildirilir. Fayl ümumiyyətlə oxunmursa (`try/catch`) köhnə cədvəl qalır və `Error` göstərilir.

10. **`ErrorProvider`, `MessageBox` və `NotifyIcon` rolları nədir?**  
    `ErrorProvider` konkret xananın yanında qırmızı işarə qoyur (yoxlamanın əvvəlində `Clear()` olunur). `MessageBox` yekun xəta/xəbərdarlıq/təsdiq pəncərəsidir (`Error`, `Warning`, `Information`, `Question`). `NotifyIcon` isə oyadıcı saat nişanıdır; `Bildir` metodu `BalloonTipTitle`, `BalloonTipText`, `BalloonTipIcon` təyin edib `ShowBalloonTip(3000)` çağırır. `BalloonTipText` boş olsa bildiriş xəta verə bilər, ona görə həmişə mətn verilir.
