namespace Gül_mağazası_ff
{
    public partial class Form1 : Form
    {
        // məhsulların adları və qiymətləri
        string[] ad = { "Qırmızı Güllər", "Ağ Güllər", "Mavi Güllər", "Kombin Buket" };
        int[] qiymet = { 25, 20, 22, 28 };

        // səbətdə hər məhsuldan neçə dənə var
        int[] say = { 0, 0, 0, 0 };
        int toplam = 0;

        // məhsul panelləri (3, 4, 5, 6)
        Panel[] kart;

        // səbətdəki məhsulların siyahısı (kodla yaradılır)
        ListBox listBox1 = new ListBox();

        public Form1()
        {
            InitializeComponent();
            kart = new Panel[] { panel3, panel4, panel5, panel6 };

            // listBox1-i səbət panelinin (panel7) içinə qoyuruq
            listBox1.Location = new Point(10, 85);
            listBox1.Size = new Size(228, 230);
            listBox1.BorderStyle = BorderStyle.None;
            listBox1.Font = new Font("Arial", 10);
            listBox1.Visible = false;
            panel7.Controls.Add(listBox1);
            listBox1.BringToFront();

            // səbətə əlavə et düymələri
            button1.Click += (s, e) => Elave(0);
            button2.Click += (s, e) => Elave(1);
            button3.Click += (s, e) => Elave(2);
            button4.Click += (s, e) => Elave(3);

            // axtarış və digər düymələr
            textBox1.TextChanged += textBox1_TextChanged;
            button5.Click += button5_Click;
            button6.Click += button6_Click;
            button8.Click += button8_Click;
            button9.Click += button9_Click;
            button10.Click += button10_Click;
            button11.Click += button11_Click;
        }

        // səbətə əlavə et
        void Elave(int n)
        {
            say[n]++;
            SebetiYenile();
        }

        // səbət siyahısını və ümumi məbləği yenilə
        void SebetiYenile()
        {
            listBox1.Items.Clear();
            toplam = 0;

            for (int i = 0; i < 4; i++)
            {
                if (say[i] > 0)
                {
                    int mebleg = say[i] * qiymet[i];
                    listBox1.Items.Add(ad[i] + "  x" + say[i] + "  =  " + mebleg + " AZN");
                    toplam += mebleg;
                }
            }

            // səbət boşdursa yazı və şəkil görünsün, doludursa siyahı
            if (toplam == 0)
            {
                listBox1.Visible = false;
                label17.Visible = true;
                label18.Visible = true;
            }
            else
            {
                listBox1.Visible = true;
                label17.Visible = false;
                label18.Visible = false;
            }

            label21.Text = toplam + " AZN";
        }

        // axtarış: tapılan məhsulların sayını qaytarır
        int Axtar()
        {
            string soz = textBox1.Text.Trim().ToLower();
            int x = 250;
            int tapilan = 0;

            for (int i = 0; i < 4; i++)
            {
                if (ad[i].ToLower().Contains(soz))
                {
                    kart[i].Visible = true;
                    kart[i].Location = new Point(x, 218);
                    x += 191;
                    tapilan++;
                }
                else
                {
                    kart[i].Visible = false;
                }
            }
            return tapilan;
        }

        private void textBox1_TextChanged(object? sender, EventArgs e)
        {
            Axtar();
        }

        private void button5_Click(object? sender, EventArgs e)
        {
            if (Axtar() == 0)
            {
                MessageBox.Show("Belə gül tapılmadı", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        // sifarişi təsdiqlə
        private void button6_Click(object? sender, EventArgs e)
        {
            if (toplam == 0)
            {
                MessageBox.Show("Səbət boşdur", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            else
            {
                MessageBox.Show("Sifarişiniz qəbul olundu. Ümumi məbləğ: " + toplam + " AZN");

                // səbəti təmizlə
                for (int i = 0; i < 4; i++)
                {
                    say[i] = 0;
                }
                SebetiYenile();
            }
        }

        // əsas səhifə
        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            Axtar();
        }

        // məhsullar
        private void button8_Click(object? sender, EventArgs e)
        {
            textBox1.Clear();
            Axtar();
        }

        // səbət
        private void button9_Click(object? sender, EventArgs e)
        {
            if (toplam == 0)
            {
                MessageBox.Show("Səbət boşdur ...");
            }
            else
            {
                MessageBox.Show("Ümumi məbləğ: " + toplam + " AZN");
            }
        }

        // haqqımızda
        private void button10_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Sera - hər gün təzə gül və buketlər təqdim edən gül mağazasıdır.", "Haqqımızda");
        }

        // əlaqə
        private void button11_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Telefon: +994 70 624 70 72", "Əlaqə");
        }

        // designer-in tələb etdiyi boş metodlar
        private void Form1_Load(object sender, EventArgs e)
        {
            SebetiYenile();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}
