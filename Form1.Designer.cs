namespace _534030_responsi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Title = new Label();
            label2 = new Label();
            label3 = new Label();
            label1 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            insert_data = new Button();
            update_data = new Button();
            delete_data = new Button();
            nama_developer = new TextBox();
            pilih_proyek = new TextBox();
            status_kontrak = new TextBox();
            fitur_selesai = new TextBox();
            jumlah_bug = new TextBox();
            label9 = new Label();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Font = new Font("Segoe UI Symbol", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Title.Location = new Point(22, 38);
            Title.Name = "Title";
            Title.Size = new Size(450, 32);
            Title.TabIndex = 0;
            Title.Text = "Developer Team Performance Tracker";
            Title.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(49, 131);
            label2.Name = "label2";
            label2.Size = new Size(95, 15);
            label2.TabIndex = 1;
            label2.Text = "Nama Developer";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(49, 106);
            label3.Name = "label3";
            label3.Size = new Size(105, 15);
            label3.TabIndex = 2;
            label3.Text = "DATA DEVELOPER";
            label3.Click += label3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(49, 161);
            label1.Name = "label1";
            label1.Size = new Size(69, 15);
            label1.TabIndex = 3;
            label1.Text = "Pilih Proyek";
            label1.Click += label1_Click_1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(49, 189);
            label4.Name = "label4";
            label4.Size = new Size(83, 15);
            label4.TabIndex = 4;
            label4.Text = "Status Kontrak";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(49, 315);
            label5.Name = "label5";
            label5.Size = new Size(0, 15);
            label5.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(49, 290);
            label6.Name = "label6";
            label6.Size = new Size(69, 15);
            label6.TabIndex = 7;
            label6.Text = "Jumlah Bug";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(49, 238);
            label7.Name = "label7";
            label7.Size = new Size(88, 15);
            label7.TabIndex = 6;
            label7.Text = "DATA KINERJA";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(49, 263);
            label8.Name = "label8";
            label8.Size = new Size(69, 15);
            label8.TabIndex = 5;
            label8.Text = "Fitur Selesai";
            // 
            // insert_data
            // 
            insert_data.Location = new Point(49, 335);
            insert_data.Name = "insert_data";
            insert_data.Size = new Size(95, 23);
            insert_data.TabIndex = 9;
            insert_data.Text = "INSERT";
            insert_data.UseVisualStyleBackColor = true;
            insert_data.Click += button1_Click;
            // 
            // update_data
            // 
            update_data.Location = new Point(193, 335);
            update_data.Name = "update_data";
            update_data.Size = new Size(95, 23);
            update_data.TabIndex = 10;
            update_data.Text = "UPDATE";
            update_data.UseVisualStyleBackColor = true;
            update_data.Click += button2_Click;
            // 
            // delete_data
            // 
            delete_data.Location = new Point(346, 335);
            delete_data.Name = "delete_data";
            delete_data.Size = new Size(95, 23);
            delete_data.TabIndex = 11;
            delete_data.Text = "DELETE";
            delete_data.UseVisualStyleBackColor = true;
            // 
            // nama_developer
            // 
            nama_developer.Location = new Point(150, 128);
            nama_developer.Name = "nama_developer";
            nama_developer.Size = new Size(234, 23);
            nama_developer.TabIndex = 12;
            // 
            // pilih_proyek
            // 
            pilih_proyek.Location = new Point(150, 158);
            pilih_proyek.Name = "pilih_proyek";
            pilih_proyek.Size = new Size(234, 23);
            pilih_proyek.TabIndex = 13;
            // 
            // status_kontrak
            // 
            status_kontrak.Location = new Point(150, 187);
            status_kontrak.Name = "status_kontrak";
            status_kontrak.Size = new Size(234, 23);
            status_kontrak.TabIndex = 14;
            // 
            // fitur_selesai
            // 
            fitur_selesai.Location = new Point(150, 260);
            fitur_selesai.Name = "fitur_selesai";
            fitur_selesai.Size = new Size(234, 23);
            fitur_selesai.TabIndex = 15;
            // 
            // jumlah_bug
            // 
            jumlah_bug.Location = new Point(150, 290);
            jumlah_bug.Name = "jumlah_bug";
            jumlah_bug.Size = new Size(234, 23);
            jumlah_bug.TabIndex = 16;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(49, 383);
            label9.Name = "label9";
            label9.Size = new Size(128, 15);
            label9.TabIndex = 17;
            label9.Text = "DATA PERFORMA TIM";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(43, 410);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(399, 111);
            dataGridView1.TabIndex = 18;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 561);
            Controls.Add(dataGridView1);
            Controls.Add(label9);
            Controls.Add(jumlah_bug);
            Controls.Add(fitur_selesai);
            Controls.Add(status_kontrak);
            Controls.Add(pilih_proyek);
            Controls.Add(nama_developer);
            Controls.Add(delete_data);
            Controls.Add(update_data);
            Controls.Add(insert_data);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Title);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private Label label2;
        private Label label3;
        private Label label1;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Button insert_data;
        private Button update_data;
        private Button delete_data;
        private TextBox nama_developer;
        private TextBox pilih_proyek;
        private TextBox status_kontrak;
        private TextBox fitur_selesai;
        private TextBox jumlah_bug;
        private Label label9;
        private DataGridView dataGridView1;
    }
}
