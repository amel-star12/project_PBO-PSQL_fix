namespace RetailSync.Views.Manager
{
    partial class Fitur2TransaksiBundling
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
            comboBox1 = new ComboBox();
            label5 = new Label();
            button3 = new Button();
            numericUpDown1 = new NumericUpDown();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label6 = new Label();
            dataGridView1 = new DataGridView();
            button2 = new Button();
            button1 = new Button();
            groupBox1 = new GroupBox();
            label1 = new Label();
            CoIdNamaPaketBundling = new DataGridViewTextBoxColumn();
            ColHargaPaket = new DataGridViewTextBoxColumn();
            ColQty = new DataGridViewTextBoxColumn();
            ColSub = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(33, 98);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(182, 33);
            comboBox1.TabIndex = 26;
            comboBox1.Text = "Pilih Bundling";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(602, 361);
            label5.Name = "label5";
            label5.Size = new Size(166, 25);
            label5.TabIndex = 24;
            label5.Text = "💳 GRAND TOTAL :";
            // 
            // button3
            // 
            button3.BackColor = Color.DarkSeaGreen;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Location = new Point(656, 144);
            button3.Name = "button3";
            button3.Size = new Size(112, 34);
            button3.TabIndex = 23;
            button3.Text = "+ Tambah";
            button3.UseVisualStyleBackColor = false;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(558, 56);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(180, 31);
            numericUpDown1.TabIndex = 22;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 144);
            label4.Name = "label4";
            label4.Size = new Size(249, 25);
            label4.TabIndex = 21;
            label4.Text = "\U0001f6d2 Daftar Keranjang Bundling";
            label4.UseMnemonic = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(576, 22);
            label3.Name = "label3";
            label3.Size = new Size(162, 25);
            label3.TabIndex = 20;
            label3.Text = "Jumlah Paket (Qty):";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(558, 116);
            label2.Name = "label2";
            label2.Size = new Size(210, 25);
            label2.TabIndex = 19;
            label2.Text = "➕ Tambah ke Keranjang";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(679, 398);
            label6.Name = "label6";
            label6.Size = new Size(59, 25);
            label6.TabIndex = 25;
            label6.Text = "label6";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { CoIdNamaPaketBundling, ColHargaPaket, ColQty, ColSub });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(15, 186);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(770, 146);
            dataGridView1.TabIndex = 18;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.FlatStyle = FlatStyle.Popup;
            button2.ForeColor = SystemColors.ButtonHighlight;
            button2.Location = new Point(529, 441);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 17;
            button2.Text = "Batal";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.LimeGreen;
            button1.FlatStyle = FlatStyle.Popup;
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(656, 441);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 16;
            button1.Text = "Simpan";
            button1.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(34, 42);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(144, 31);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "KASIR";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, -24);
            label1.Name = "label1";
            label1.Size = new Size(353, 25);
            label1.TabIndex = 14;
            label1.Text = "\U0001f6d2 Tambah Transaksi Penjualan - RetailSync";
            // 
            // CoIdNamaPaketBundling
            // 
            CoIdNamaPaketBundling.HeaderText = "Nama Paket Bundling";
            CoIdNamaPaketBundling.MinimumWidth = 8;
            CoIdNamaPaketBundling.Name = "CoIdNamaPaketBundling";
            CoIdNamaPaketBundling.Width = 150;
            // 
            // ColHargaPaket
            // 
            ColHargaPaket.HeaderText = "HargaPaket";
            ColHargaPaket.MinimumWidth = 8;
            ColHargaPaket.Name = "ColHargaPaket";
            ColHargaPaket.Width = 150;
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
            // Fitur2TransaksiBundling
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(778, 544);
            Controls.Add(comboBox1);
            Controls.Add(label5);
            Controls.Add(button3);
            Controls.Add(numericUpDown1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label6);
            Controls.Add(dataGridView1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "Fitur2TransaksiBundling";
            Text = "Fitur2TransaksiBundling";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private Label label5;
        private Button button3;
        private NumericUpDown numericUpDown1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label6;
        private DataGridView dataGridView1;
        private Button button2;
        private Button button1;
        private GroupBox groupBox1;
        private Label label1;
        private DataGridViewTextBoxColumn CoIdNamaPaketBundling;
        private DataGridViewTextBoxColumn ColHargaPaket;
        private DataGridViewTextBoxColumn ColQty;
        private DataGridViewTextBoxColumn ColSub;
    }
}