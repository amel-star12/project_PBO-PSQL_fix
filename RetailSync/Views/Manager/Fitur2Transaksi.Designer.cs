namespace RetailSync.Views.Manager
{
    partial class Fitur2Transaksi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            groupBox1 = new GroupBox();
            button1 = new Button();
            button2 = new Button();
            dataGridView1 = new DataGridView();
            ColIdProduk = new DataGridViewTextBoxColumn();
            ColProduk = new DataGridViewTextBoxColumn();
            ColHargaSatuan = new DataGridViewTextBoxColumn();
            ColQty = new DataGridViewTextBoxColumn();
            ColSub = new DataGridViewTextBoxColumn();
            groupBox2 = new GroupBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            numericUpDown1 = new NumericUpDown();
            button3 = new Button();
            label5 = new Label();
            label6 = new Label();
            comboBox1 = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 22);
            label1.Name = "label1";
            label1.Size = new Size(353, 25);
            label1.TabIndex = 0;
            label1.Text = "\U0001f6d2 Tambah Transaksi Penjualan - RetailSync";
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(23, 77);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(144, 31);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Informasi Sesi";
            // 
            // button1
            // 
            button1.BackColor = Color.LimeGreen;
            button1.FlatStyle = FlatStyle.Popup;
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(645, 487);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 2;
            button1.Text = "Simpan";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnSimpan_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.FlatStyle = FlatStyle.Popup;
            button2.ForeColor = SystemColors.ButtonHighlight;
            button2.Location = new Point(518, 487);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 3;
            button2.Text = "Batal";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ColIdProduk, ColProduk, ColHargaSatuan, ColQty, ColSub });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(4, 232);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(770, 146);
            dataGridView1.TabIndex = 4;
            // 
            // ColIdProduk
            // 
            ColIdProduk.HeaderText = "ID Produk";
            ColIdProduk.MinimumWidth = 8;
            ColIdProduk.Name = "ColIdProduk";
            ColIdProduk.Width = 150;
            // 
            // ColProduk
            // 
            ColProduk.HeaderText = "Nama Produk";
            ColProduk.MinimumWidth = 8;
            ColProduk.Name = "ColProduk";
            ColProduk.Width = 150;
            // 
            // ColHargaSatuan
            // 
            ColHargaSatuan.HeaderText = "Harga Satuan";
            ColHargaSatuan.MinimumWidth = 8;
            ColHargaSatuan.Name = "ColHargaSatuan";
            ColHargaSatuan.Width = 150;
            // 
            // ColQty
            // 
            ColQty.HeaderText = "Qty";
            ColQty.MinimumWidth = 8;
            ColQty.Name = "ColQty";
            ColQty.Width = 150;
            // 
            // ColSub
            // 
            ColSub.HeaderText = "Subtotal";
            ColSub.MinimumWidth = 8;
            ColSub.Name = "ColSub";
            ColSub.Width = 150;
            // 
            // groupBox2
            // 
            groupBox2.Location = new Point(24, 133);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(143, 31);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Input Produk...";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(547, 162);
            label2.Name = "label2";
            label2.Size = new Size(210, 25);
            label2.TabIndex = 6;
            label2.Text = "➕ Tambah ke Keranjang";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(547, 74);
            label3.Name = "label3";
            label3.Size = new Size(115, 25);
            label3.TabIndex = 7;
            label3.Text = "Jumlah (Qty):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 190);
            label4.Name = "label4";
            label4.Size = new Size(238, 25);
            label4.TabIndex = 8;
            label4.Text = "\U0001f6d2 Daftar Keranjang Belanja:";
            label4.UseMnemonic = false;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(547, 102);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(180, 31);
            numericUpDown1.TabIndex = 9;
            // 
            // button3
            // 
            button3.BackColor = Color.DarkSeaGreen;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Location = new Point(645, 190);
            button3.Name = "button3";
            button3.Size = new Size(112, 34);
            button3.TabIndex = 10;
            button3.Text = "+ Tambah";
            button3.UseVisualStyleBackColor = false;
            button3.Click += btnTambahKeranjang_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(591, 407);
            label5.Name = "label5";
            label5.Size = new Size(166, 25);
            label5.TabIndex = 11;
            label5.Text = "💳 GRAND TOTAL :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(668, 444);
            label6.Name = "label6";
            label6.Size = new Size(59, 25);
            label6.TabIndex = 12;
            label6.Text = "label6";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(22, 131);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(182, 33);
            comboBox1.TabIndex = 13;
            comboBox1.Click += cmdProduk;
            // 
            // Fitur2Transaksi
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(778, 544);
            Controls.Add(groupBox2);
            Controls.Add(comboBox1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(button3);
            Controls.Add(numericUpDown1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "Fitur2Transaksi";
            Text = "Fitur2Transaksi";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Button button1;
        private Button button2;
        private DataGridView dataGridView1;
        private GroupBox groupBox2;
        private Label label2;
        private Label label3;
        private Label label4;
        private NumericUpDown numericUpDown1;
        private DataGridViewTextBoxColumn ColIdProduk;
        private DataGridViewTextBoxColumn ColProduk;
        private DataGridViewTextBoxColumn ColHargaSatuan;
        private DataGridViewTextBoxColumn ColQty;
        private DataGridViewTextBoxColumn ColSub;
        private Button button3;
        private Label label5;
        private Label label6;
        private ComboBox comboBox1;
    }
}