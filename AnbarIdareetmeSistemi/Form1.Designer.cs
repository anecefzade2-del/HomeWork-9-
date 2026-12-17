using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace AnbarIdareetmeSistemi
{
    partial class Form1
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            menuStrip1 = new MenuStrip();
            faylToolStripMenuItem = new ToolStripMenuItem();
            yaddaSaxlaToolStripMenuItem = new ToolStripMenuItem();
            fayldanAcToolStripMenuItem = new ToolStripMenuItem();
            faylaElaveEtToolStripMenuItem = new ToolStripMenuItem();
            capEtToolStripMenuItem = new ToolStripMenuItem();
            cixisToolStripMenuItem = new ToolStripMenuItem();
            hesabatToolStripMenuItem = new ToolStripMenuItem();
            kritikQaliqlarToolStripMenuItem = new ToolStripMenuItem();
            enBahaliMehsulToolStripMenuItem = new ToolStripMenuItem();
            kateqoriyaUzreSayToolStripMenuItem = new ToolStripMenuItem();
            gorunusToolStripMenuItem = new ToolStripMenuItem();
            rengiDeyisToolStripMenuItem = new ToolStripMenuItem();
            haqqindaToolStripMenuItem = new ToolStripMenuItem();
            groupBox1 = new GroupBox();
            label5 = new Label();
            textBox1 = new TextBox();
            label6 = new Label();
            maskedTextBox1 = new MaskedTextBox();
            label7 = new Label();
            comboBox1 = new ComboBox();
            label8 = new Label();
            numericUpDown1 = new NumericUpDown();
            label9 = new Label();
            textBox2 = new TextBox();
            label10 = new Label();
            textBox3 = new TextBox();
            label11 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label12 = new Label();
            numericUpDown2 = new NumericUpDown();
            groupBox2 = new GroupBox();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            label13 = new Label();
            richTextBox1 = new RichTextBox();
            panel1 = new Panel();
            label14 = new Label();
            textBox4 = new TextBox();
            label15 = new Label();
            comboBox2 = new ComboBox();
            button5 = new Button();
            dataGridView1 = new DataGridView();
            colKod = new DataGridViewTextBoxColumn();
            colAd = new DataGridViewTextBoxColumn();
            colKateqoriya = new DataGridViewTextBoxColumn();
            colMiqdar = new DataGridViewTextBoxColumn();
            colAlis = new DataGridViewTextBoxColumn();
            colSatis = new DataGridViewTextBoxColumn();
            colTarix = new DataGridViewTextBoxColumn();
            colUmumi = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            button1 = new Button();
            button7 = new Button();
            button6 = new Button();
            button3 = new Button();
            button2 = new Button();
            button4 = new Button();
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            label3 = new Label();
            label16 = new Label();
            progressBar1 = new ProgressBar();
            errorProvider1 = new ErrorProvider(components);
            toolTip1 = new ToolTip(components);
            notifyIcon1 = new NotifyIcon(components);
            timer1 = new Timer(components);
            printDialog1 = new PrintDialog();
            printDocument1 = new PrintDocument();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((ISupportInitialize)(numericUpDown1)).BeginInit();
            ((ISupportInitialize)(numericUpDown2)).BeginInit();
            groupBox2.SuspendLayout();
            panel1.SuspendLayout();
            ((ISupportInitialize)(dataGridView1)).BeginInit();
            ((ISupportInitialize)(errorProvider1)).BeginInit();
            SuspendLayout();

            // menuStrip1
            menuStrip1.BackColor = Color.White;
            menuStrip1.Font = new Font("Segoe UI", 10F);
            menuStrip1.Items.AddRange(new ToolStripItem[]
            {
                faylToolStripMenuItem,
                hesabatToolStripMenuItem,
                gorunusToolStripMenuItem,
                haqqindaToolStripMenuItem
            });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 2, 0, 2);
            menuStrip1.Size = new Size(1320, 29);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";

            // faylToolStripMenuItem
            faylToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                yaddaSaxlaToolStripMenuItem,
                fayldanAcToolStripMenuItem,
                faylaElaveEtToolStripMenuItem,
                capEtToolStripMenuItem,
                cixisToolStripMenuItem
            });
            faylToolStripMenuItem.Name = "faylToolStripMenuItem";
            faylToolStripMenuItem.Size = new Size(45, 25);
            faylToolStripMenuItem.Text = "Fayl";

            // yaddaSaxlaToolStripMenuItem
            yaddaSaxlaToolStripMenuItem.Name = "yaddaSaxlaToolStripMenuItem";
            yaddaSaxlaToolStripMenuItem.Size = new Size(170, 26);
            yaddaSaxlaToolStripMenuItem.Text = "Yadda saxla";
            yaddaSaxlaToolStripMenuItem.Click += yaddaSaxlaToolStripMenuItem_Click;

            // fayldanAcToolStripMenuItem
            fayldanAcToolStripMenuItem.Name = "fayldanAcToolStripMenuItem";
            fayldanAcToolStripMenuItem.Size = new Size(170, 26);
            fayldanAcToolStripMenuItem.Text = "Fayldan aç";
            fayldanAcToolStripMenuItem.Click += fayldanAcToolStripMenuItem_Click;

            // faylaElaveEtToolStripMenuItem
            faylaElaveEtToolStripMenuItem.Name = "faylaElaveEtToolStripMenuItem";
            faylaElaveEtToolStripMenuItem.Size = new Size(170, 26);
            faylaElaveEtToolStripMenuItem.Text = "Fayla əlavə et";
            faylaElaveEtToolStripMenuItem.Click += faylaElaveEtToolStripMenuItem_Click;

            // capEtToolStripMenuItem
            capEtToolStripMenuItem.Name = "capEtToolStripMenuItem";
            capEtToolStripMenuItem.Size = new Size(170, 26);
            capEtToolStripMenuItem.Text = "Çap et";
            capEtToolStripMenuItem.Click += capEtToolStripMenuItem_Click;

            // cixisToolStripMenuItem
            cixisToolStripMenuItem.Name = "cixisToolStripMenuItem";
            cixisToolStripMenuItem.Size = new Size(170, 26);
            cixisToolStripMenuItem.Text = "Çıxış";
            cixisToolStripMenuItem.Click += cixisToolStripMenuItem_Click;

            // hesabatToolStripMenuItem
            hesabatToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                kritikQaliqlarToolStripMenuItem,
                enBahaliMehsulToolStripMenuItem,
                kateqoriyaUzreSayToolStripMenuItem
            });
            hesabatToolStripMenuItem.Name = "hesabatToolStripMenuItem";
            hesabatToolStripMenuItem.Size = new Size(68, 25);
            hesabatToolStripMenuItem.Text = "Hesabat";

            // kritikQaliqlarToolStripMenuItem
            kritikQaliqlarToolStripMenuItem.Name = "kritikQaliqlarToolStripMenuItem";
            kritikQaliqlarToolStripMenuItem.Size = new Size(205, 26);
            kritikQaliqlarToolStripMenuItem.Text = "Kritik qalıqlar";
            kritikQaliqlarToolStripMenuItem.Click += kritikQaliqlarToolStripMenuItem_Click;

            // enBahaliMehsulToolStripMenuItem
            enBahaliMehsulToolStripMenuItem.Name = "enBahaliMehsulToolStripMenuItem";
            enBahaliMehsulToolStripMenuItem.Size = new Size(205, 26);
            enBahaliMehsulToolStripMenuItem.Text = "Ən bahalı məhsul";
            enBahaliMehsulToolStripMenuItem.Click += enBahaliMehsulToolStripMenuItem_Click;

            // kateqoriyaUzreSayToolStripMenuItem
            kateqoriyaUzreSayToolStripMenuItem.Name = "kateqoriyaUzreSayToolStripMenuItem";
            kateqoriyaUzreSayToolStripMenuItem.Size = new Size(205, 26);
            kateqoriyaUzreSayToolStripMenuItem.Text = "Kateqoriya üzrə say";
            kateqoriyaUzreSayToolStripMenuItem.Click += kateqoriyaUzreSayToolStripMenuItem_Click;

            // gorunusToolStripMenuItem
            gorunusToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                rengiDeyisToolStripMenuItem
            });
            gorunusToolStripMenuItem.Name = "gorunusToolStripMenuItem";
            gorunusToolStripMenuItem.Size = new Size(71, 25);
            gorunusToolStripMenuItem.Text = "Görünüş";

            // rengiDeyisToolStripMenuItem
            rengiDeyisToolStripMenuItem.Name = "rengiDeyisToolStripMenuItem";
            rengiDeyisToolStripMenuItem.Size = new Size(160, 26);
            rengiDeyisToolStripMenuItem.Text = "Rəngi dəyiş";
            rengiDeyisToolStripMenuItem.Click += rengiDeyisToolStripMenuItem_Click;

            // haqqindaToolStripMenuItem
            haqqindaToolStripMenuItem.Name = "haqqindaToolStripMenuItem";
            haqqindaToolStripMenuItem.Size = new Size(83, 25);
            haqqindaToolStripMenuItem.Text = "Haqqında";
            haqqindaToolStripMenuItem.Click += haqqindaToolStripMenuItem_Click;

            // groupBox1
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(maskedTextBox1);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(numericUpDown1);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(numericUpDown2);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(richTextBox1);
            groupBox1.Location = new Point(12, 38);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(426, 642);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Məhsul məlumatları";

            // label5
            label5.AutoSize = true;
            label5.Location = new Point(16, 34);
            label5.Name = "label5";
            label5.Size = new Size(99, 20);
            label5.TabIndex = 10;
            label5.Text = "Məhsulun adı:";

            // textBox1
            textBox1.Location = new Point(170, 30);
            textBox1.MaxLength = 100;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(234, 27);
            textBox1.TabIndex = 0;

            // label6
            label6.AutoSize = true;
            label6.Location = new Point(16, 72);
            label6.Name = "label6";
            label6.Size = new Size(105, 20);
            label6.TabIndex = 11;
            label6.Text = "Məhsul kodu:";

            // maskedTextBox1
            maskedTextBox1.Location = new Point(170, 68);
            maskedTextBox1.Mask = "LLL-0000";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(120, 27);
            maskedTextBox1.TabIndex = 1;
            maskedTextBox1.TextAlign = HorizontalAlignment.Center;

            // label7
            label7.AutoSize = true;
            label7.Location = new Point(16, 110);
            label7.Name = "label7";
            label7.Size = new Size(79, 20);
            label7.TabIndex = 12;
            label7.Text = "Kateqoriya:";

            // comboBox1
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[]
            {
                "Qida",
                "İçki",
                "Məişət",
                "Elektronika",
                "Geyim"
            });
            comboBox1.Location = new Point(170, 106);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(234, 28);
            comboBox1.TabIndex = 2;

            // label8
            label8.AutoSize = true;
            label8.Location = new Point(16, 148);
            label8.Name = "label8";
            label8.Size = new Size(96, 20);
            label8.TabIndex = 13;
            label8.Text = "Miqdar (ədəd):";

            // numericUpDown1
            numericUpDown1.Location = new Point(170, 144);
            numericUpDown1.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(90, 27);
            numericUpDown1.TabIndex = 3;
            numericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // label9
            label9.AutoSize = true;
            label9.Location = new Point(16, 186);
            label9.Name = "label9";
            label9.Size = new Size(145, 20);
            label9.TabIndex = 14;
            label9.Text = "Alış qiyməti (AZN):";

            // textBox2
            textBox2.Location = new Point(170, 182);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(120, 27);
            textBox2.TabIndex = 4;

            // label10
            label10.AutoSize = true;
            label10.Location = new Point(16, 224);
            label10.Name = "label10";
            label10.Size = new Size(151, 20);
            label10.TabIndex = 15;
            label10.Text = "Satış qiyməti (AZN):";

            // textBox3
            textBox3.Location = new Point(170, 220);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(120, 27);
            textBox3.TabIndex = 5;

            // label11
            label11.AutoSize = true;
            label11.Location = new Point(16, 262);
            label11.Name = "label11";
            label11.Size = new Size(122, 20);
            label11.TabIndex = 16;
            label11.Text = "Daxil olma tarixi:";

            // dateTimePicker1
            dateTimePicker1.CustomFormat = "dd.MM.yyyy";
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(170, 258);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(170, 27);
            dateTimePicker1.TabIndex = 6;

            // label12
            label12.AutoSize = true;
            label12.Location = new Point(16, 300);
            label12.Name = "label12";
            label12.Size = new Size(138, 20);
            label12.TabIndex = 17;
            label12.Text = "Minimum qalıq həddi:";

            // numericUpDown2
            numericUpDown2.Location = new Point(170, 296);
            numericUpDown2.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(90, 27);
            numericUpDown2.TabIndex = 7;
            numericUpDown2.Value = new decimal(new int[] { 10, 0, 0, 0 });

            // groupBox2
            groupBox2.Controls.Add(radioButton1);
            groupBox2.Controls.Add(radioButton2);
            groupBox2.Location = new Point(16, 338);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(392, 86);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Əməliyyat növü";

            // radioButton1
            radioButton1.AutoSize = true;
            radioButton1.Checked = true;
            radioButton1.Location = new Point(14, 24);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(186, 24);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "Mədaxil (anbara daxil)";
            radioButton1.UseVisualStyleBackColor = true;

            // radioButton2
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(14, 52);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(190, 24);
            radioButton2.TabIndex = 1;
            radioButton2.Text = "Məxaric (anbardan çıxış)";
            radioButton2.UseVisualStyleBackColor = true;

            // label13
            label13.AutoSize = true;
            label13.Location = new Point(16, 438);
            label13.Name = "label13";
            label13.Size = new Size(180, 20);
            label13.TabIndex = 18;
            label13.Text = "Qeyd / hərəkət jurnalı:";

            // richTextBox1
            richTextBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            richTextBox1.Location = new Point(16, 460);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(392, 165);
            richTextBox1.TabIndex = 9;
            richTextBox1.Text = "";

            // panel1
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label14);
            panel1.Controls.Add(textBox4);
            panel1.Controls.Add(label15);
            panel1.Controls.Add(comboBox2);
            panel1.Controls.Add(button5);
            panel1.Location = new Point(450, 38);
            panel1.Name = "panel1";
            panel1.Size = new Size(858, 48);
            panel1.TabIndex = 2;

            // label14
            label14.AutoSize = true;
            label14.Location = new Point(12, 14);
            label14.Name = "label14";
            label14.Size = new Size(116, 20);
            label14.TabIndex = 0;
            label14.Text = "Axtar (ad / kod):";

            // textBox4
            textBox4.Location = new Point(134, 10);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(205, 27);
            textBox4.TabIndex = 1;

            // label15
            label15.AutoSize = true;
            label15.Location = new Point(356, 14);
            label15.Name = "label15";
            label15.Size = new Size(79, 20);
            label15.TabIndex = 2;
            label15.Text = "Kateqoriya:";

            // comboBox2
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(448, 9);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(140, 28);
            comboBox2.TabIndex = 3;

            // button5
            button5.BackColor = Color.FromArgb(41, 128, 185);
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button5.ForeColor = Color.White;
            button5.Location = new Point(606, 7);
            button5.Name = "button5";
            button5.Size = new Size(95, 32);
            button5.TabIndex = 4;
            button5.Text = "Axtar";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;

            // dataGridView1
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.FixedSingle;
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 73, 94);
            dataGridView1.ColumnHeadersHeight = 34;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[]
            {
                colKod,
                colAd,
                colKateqoriya,
                colMiqdar,
                colAlis,
                colSatis,
                colTarix,
                colUmumi,
                colStatus
            });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(450, 92);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 28;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(858, 378);
            dataGridView1.TabIndex = 3;
            dataGridView1.CellClick += dataGridView1_CellClick;

            // colKod
            colKod.FillWeight = 85F;
            colKod.HeaderText = "Kod";
            colKod.Name = "colKod";
            colKod.ReadOnly = true;
            colKod.SortMode = DataGridViewColumnSortMode.NotSortable;

            // colAd
            colAd.FillWeight = 150F;
            colAd.HeaderText = "Ad";
            colAd.Name = "colAd";
            colAd.ReadOnly = true;
            colAd.SortMode = DataGridViewColumnSortMode.NotSortable;

            // colKateqoriya
            colKateqoriya.FillWeight = 95F;
            colKateqoriya.HeaderText = "Kateqoriya";
            colKateqoriya.Name = "colKateqoriya";
            colKateqoriya.ReadOnly = true;
            colKateqoriya.SortMode = DataGridViewColumnSortMode.NotSortable;

            // colMiqdar
            colMiqdar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colMiqdar.FillWeight = 60F;
            colMiqdar.HeaderText = "Miqdar";
            colMiqdar.Name = "colMiqdar";
            colMiqdar.ReadOnly = true;
            colMiqdar.SortMode = DataGridViewColumnSortMode.NotSortable;

            // colAlis
            colAlis.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAlis.FillWeight = 80F;
            colAlis.HeaderText = "Alış qiyməti";
            colAlis.Name = "colAlis";
            colAlis.ReadOnly = true;
            colAlis.SortMode = DataGridViewColumnSortMode.NotSortable;

            // colSatis
            colSatis.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSatis.FillWeight = 80F;
            colSatis.HeaderText = "Satış qiyməti";
            colSatis.Name = "colSatis";
            colSatis.ReadOnly = true;
            colSatis.SortMode = DataGridViewColumnSortMode.NotSortable;

            // colTarix
            colTarix.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTarix.FillWeight = 80F;
            colTarix.HeaderText = "Tarix";
            colTarix.Name = "colTarix";
            colTarix.ReadOnly = true;
            colTarix.SortMode = DataGridViewColumnSortMode.NotSortable;

            // colUmumi
            colUmumi.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colUmumi.FillWeight = 95F;
            colUmumi.HeaderText = "Ümumi dəyər";
            colUmumi.Name = "colUmumi";
            colUmumi.ReadOnly = true;
            colUmumi.SortMode = DataGridViewColumnSortMode.NotSortable;

            // colStatus
            colStatus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colStatus.FillWeight = 75F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;

            // button1
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button1.BackColor = Color.FromArgb(39, 174, 96);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(450, 478);
            button1.Name = "button1";
            button1.Size = new Size(95, 40);
            button1.TabIndex = 4;
            button1.Text = "Əlavə et";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;

            // button7
            button7.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button7.BackColor = Color.FromArgb(41, 128, 185);
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button7.ForeColor = Color.White;
            button7.Location = new Point(564, 478);
            button7.Name = "button7";
            button7.Size = new Size(135, 40);
            button7.TabIndex = 5;
            button7.Text = "Yenilə (düzəliş)";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;

            // button6
            button6.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button6.BackColor = Color.FromArgb(142, 68, 173);
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button6.ForeColor = Color.White;
            button6.Location = new Point(718, 478);
            button6.Name = "button6";
            button6.Size = new Size(185, 40);
            button6.TabIndex = 6;
            button6.Text = "Mədaxil/Məxaric tətbiq et";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;

            // button3
            button3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button3.BackColor = Color.FromArgb(192, 57, 43);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(922, 478);
            button3.Name = "button3";
            button3.Size = new Size(115, 40);
            button3.TabIndex = 7;
            button3.Text = "Seçilmişi sil";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;

            // button2
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button2.BackColor = Color.FromArgb(52, 73, 94);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(1056, 478);
            button2.Name = "button2";
            button2.Size = new Size(125, 40);
            button2.TabIndex = 8;
            button2.Text = "Xanaları sıfırla";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;

            // button4
            button4.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button4.BackColor = Color.FromArgb(108, 117, 125);
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(1202, 478);
            button4.Name = "button4";
            button4.Size = new Size(106, 40);
            button4.TabIndex = 9;
            button4.Text = "Çıxış";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;

            // label1
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(41, 128, 185);
            label1.Location = new Point(450, 526);
            label1.Name = "label1";
            label1.Size = new Size(153, 23);
            label1.TabIndex = 10;
            label1.Text = "Ümumi məhsul sayı: 0";

            // label2
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(39, 174, 96);
            label2.Location = new Point(450, 552);
            label2.Name = "label2";
            label2.Size = new Size(263, 23);
            label2.TabIndex = 11;
            label2.Text = "Anbarın ümumi dəyəri: 0.00 AZN";

            // label4
            label4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(192, 57, 43);
            label4.Location = new Point(450, 578);
            label4.Name = "label4";
            label4.Size = new Size(221, 23);
            label4.TabIndex = 12;
            label4.Text = "Kritik qalıqlı məhsul sayı: 0";

            // label3
            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label3.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(52, 73, 94);
            label3.Location = new Point(1070, 524);
            label3.Name = "label3";
            label3.Size = new Size(238, 36);
            label3.TabIndex = 13;
            label3.Text = "00:00:00";
            label3.TextAlign = ContentAlignment.MiddleRight;

            // label16
            label16.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label16.AutoSize = true;
            label16.Location = new Point(450, 610);
            label16.Name = "label16";
            label16.Size = new Size(258, 20);
            label16.TabIndex = 14;
            label16.Text = "Anbarın doluluğu (tutum: 5000 ədəd):";

            // progressBar1
            progressBar1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBar1.Location = new Point(450, 634);
            progressBar1.Maximum = 100;
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(858, 24);
            progressBar1.Style = ProgressBarStyle.Continuous;
            progressBar1.TabIndex = 15;

            // errorProvider1
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider1.ContainerControl = this;

            // toolTip1
            toolTip1.AutoPopDelay = 8000;
            toolTip1.InitialDelay = 400;
            toolTip1.ReshowDelay = 100;

            // notifyIcon1
            notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
            notifyIcon1.BalloonTipText = "Əməliyyat uğurla yerinə yetirildi.";
            notifyIcon1.BalloonTipTitle = "Anbar İdarəetmə Sistemi";
            notifyIcon1.Text = "Anbar İdarəetmə Sistemi";

            // timer1
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;

            // printDialog1
            printDialog1.UseEXDialog = true;

            // printDocument1
            printDocument1.PrintPage += printDocument1_PrintPage;

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            ClientSize = new Size(1320, 700);
            Controls.Add(menuStrip1);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button4);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label16);
            Controls.Add(progressBar1);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(33, 37, 41);
            KeyPreview = true;
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(1340, 720);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Anbar İdarəetmə Sistemi";
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;

            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((ISupportInitialize)(numericUpDown1)).EndInit();
            ((ISupportInitialize)(numericUpDown2)).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((ISupportInitialize)(dataGridView1)).EndInit();
            ((ISupportInitialize)(errorProvider1)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuStrip1;
        private ToolStripMenuItem faylToolStripMenuItem;
        private ToolStripMenuItem yaddaSaxlaToolStripMenuItem;
        private ToolStripMenuItem fayldanAcToolStripMenuItem;
        private ToolStripMenuItem faylaElaveEtToolStripMenuItem;
        private ToolStripMenuItem capEtToolStripMenuItem;
        private ToolStripMenuItem cixisToolStripMenuItem;
        private ToolStripMenuItem hesabatToolStripMenuItem;
        private ToolStripMenuItem kritikQaliqlarToolStripMenuItem;
        private ToolStripMenuItem enBahaliMehsulToolStripMenuItem;
        private ToolStripMenuItem kateqoriyaUzreSayToolStripMenuItem;
        private ToolStripMenuItem gorunusToolStripMenuItem;
        private ToolStripMenuItem rengiDeyisToolStripMenuItem;
        private ToolStripMenuItem haqqindaToolStripMenuItem;
        private GroupBox groupBox1;
        private Label label5;
        private TextBox textBox1;
        private Label label6;
        private MaskedTextBox maskedTextBox1;
        private Label label7;
        private ComboBox comboBox1;
        private Label label8;
        private NumericUpDown numericUpDown1;
        private Label label9;
        private TextBox textBox2;
        private Label label10;
        private TextBox textBox3;
        private Label label11;
        private DateTimePicker dateTimePicker1;
        private Label label12;
        private NumericUpDown numericUpDown2;
        private GroupBox groupBox2;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private Label label13;
        private RichTextBox richTextBox1;
        private Panel panel1;
        private Label label14;
        private TextBox textBox4;
        private Label label15;
        private ComboBox comboBox2;
        private Button button5;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn colKod;
        private DataGridViewTextBoxColumn colAd;
        private DataGridViewTextBoxColumn colKateqoriya;
        private DataGridViewTextBoxColumn colMiqdar;
        private DataGridViewTextBoxColumn colAlis;
        private DataGridViewTextBoxColumn colSatis;
        private DataGridViewTextBoxColumn colTarix;
        private DataGridViewTextBoxColumn colUmumi;
        private DataGridViewTextBoxColumn colStatus;
        private Button button1;
        private Button button7;
        private Button button6;
        private Button button3;
        private Button button2;
        private Button button4;
        private Label label1;
        private Label label2;
        private Label label4;
        private Label label3;
        private Label label16;
        private ProgressBar progressBar1;
        private ErrorProvider errorProvider1;
        private ToolTip toolTip1;
        private NotifyIcon notifyIcon1;
        private Timer timer1;
        private PrintDialog printDialog1;
        private PrintDocument printDocument1;
    }
}
