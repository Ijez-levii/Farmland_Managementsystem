namespace Farmland_Managementsystem
{
    partial class frmland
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmland));
            this.dgvland = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.tbnamalahan = new System.Windows.Forms.TextBox();
            this.tbluaslahan = new System.Windows.Forms.TextBox();
            this.cbpetani = new System.Windows.Forms.ComboBox();
            this.cbtanaman = new System.Windows.Forms.ComboBox();
            this.dtptt = new System.Windows.Forms.DateTimePicker();
            this.dtptp = new System.Windows.Forms.DateTimePicker();
            this.rbclose = new System.Windows.Forms.RadioButton();
            this.rbopen = new System.Windows.Forms.RadioButton();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.btnadd = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnsave = new System.Windows.Forms.Button();
            this.btncancel = new System.Windows.Forms.Button();
            this.btnedit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvland)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvland
            // 
            this.dgvland.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvland.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvland.Location = new System.Drawing.Point(12, 282);
            this.dgvland.Name = "dgvland";
            this.dgvland.RowHeadersWidth = 51;
            this.dgvland.RowTemplate.Height = 24;
            this.dgvland.Size = new System.Drawing.Size(1104, 422);
            this.dgvland.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label2.Location = new System.Drawing.Point(15, 710);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "nama Lahan";
            this.label2.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label3.Location = new System.Drawing.Point(14, 738);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "Luas L:ahan";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label4.Location = new System.Drawing.Point(14, 771);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Petani";
            this.label4.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label5.Location = new System.Drawing.Point(12, 861);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 16);
            this.label5.TabIndex = 5;
            this.label5.Text = "Tanggal Panen";
            this.label5.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label6.Location = new System.Drawing.Point(12, 800);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 16);
            this.label6.TabIndex = 6;
            this.label6.Text = "Tanaman";
            this.label6.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label7.Location = new System.Drawing.Point(12, 828);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(104, 16);
            this.label7.TabIndex = 7;
            this.label7.Text = "Tanggal Tanam";
            this.label7.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label8.Location = new System.Drawing.Point(15, 895);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(84, 16);
            this.label8.TabIndex = 8;
            this.label8.Text = "Status Lahan";
            this.label8.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // tbnamalahan
            // 
            this.tbnamalahan.Location = new System.Drawing.Point(135, 710);
            this.tbnamalahan.Name = "tbnamalahan";
            this.tbnamalahan.Size = new System.Drawing.Size(189, 22);
            this.tbnamalahan.TabIndex = 9;
            // 
            // tbluaslahan
            // 
            this.tbluaslahan.Location = new System.Drawing.Point(135, 738);
            this.tbluaslahan.Name = "tbluaslahan";
            this.tbluaslahan.Size = new System.Drawing.Size(189, 22);
            this.tbluaslahan.TabIndex = 10;
            // 
            // cbpetani
            // 
            this.cbpetani.FormattingEnabled = true;
            this.cbpetani.Location = new System.Drawing.Point(135, 771);
            this.cbpetani.Name = "cbpetani";
            this.cbpetani.Size = new System.Drawing.Size(189, 24);
            this.cbpetani.TabIndex = 11;
            // 
            // cbtanaman
            // 
            this.cbtanaman.FormattingEnabled = true;
            this.cbtanaman.Location = new System.Drawing.Point(135, 800);
            this.cbtanaman.Name = "cbtanaman";
            this.cbtanaman.Size = new System.Drawing.Size(189, 24);
            this.cbtanaman.TabIndex = 12;
            // 
            // dtptt
            // 
            this.dtptt.Location = new System.Drawing.Point(135, 828);
            this.dtptt.Name = "dtptt";
            this.dtptt.Size = new System.Drawing.Size(200, 22);
            this.dtptt.TabIndex = 13;
            // 
            // dtptp
            // 
            this.dtptp.Location = new System.Drawing.Point(135, 861);
            this.dtptp.Name = "dtptp";
            this.dtptp.Size = new System.Drawing.Size(200, 22);
            this.dtptp.TabIndex = 14;
            // 
            // rbclose
            // 
            this.rbclose.AutoSize = true;
            this.rbclose.Location = new System.Drawing.Point(202, 895);
            this.rbclose.Name = "rbclose";
            this.rbclose.Size = new System.Drawing.Size(63, 20);
            this.rbclose.TabIndex = 15;
            this.rbclose.TabStop = true;
            this.rbclose.Text = "Close";
            this.rbclose.UseVisualStyleBackColor = true;
            // 
            // rbopen
            // 
            this.rbopen.AutoSize = true;
            this.rbopen.Location = new System.Drawing.Point(135, 895);
            this.rbopen.Name = "rbopen";
            this.rbopen.Size = new System.Drawing.Size(61, 20);
            this.rbopen.TabIndex = 16;
            this.rbopen.TabStop = true;
            this.rbopen.Text = "Open";
            this.rbopen.UseVisualStyleBackColor = true;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(135, 248);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(673, 22);
            this.textBox3.TabIndex = 17;
            // 
            // btnadd
            // 
            this.btnadd.Location = new System.Drawing.Point(830, 243);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(75, 33);
            this.btnadd.TabIndex = 18;
            this.btnadd.Text = "Search";
            this.btnadd.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(173, 171);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(406, 38);
            this.label1.TabIndex = 21;
            this.label1.Text = "Land Management System";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 128);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(108, 107);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 19;
            this.pictureBox1.TabStop = false;
            // 
            // btnsave
            // 
            this.btnsave.Location = new System.Drawing.Point(896, 711);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(75, 23);
            this.btnsave.TabIndex = 22;
            this.btnsave.Text = "save";
            this.btnsave.UseVisualStyleBackColor = true;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click_1);
            // 
            // btncancel
            // 
            this.btncancel.Location = new System.Drawing.Point(896, 740);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(75, 23);
            this.btncancel.TabIndex = 23;
            this.btncancel.Text = "cancel";
            this.btncancel.UseVisualStyleBackColor = true;
            this.btncancel.Click += new System.EventHandler(this.btncancel_Click_1);
            // 
            // btnedit
            // 
            this.btnedit.Location = new System.Drawing.Point(896, 772);
            this.btnedit.Name = "btnedit";
            this.btnedit.Size = new System.Drawing.Size(75, 23);
            this.btnedit.TabIndex = 24;
            this.btnedit.Text = "edit";
            this.btnedit.UseVisualStyleBackColor = true;
            this.btnedit.Click += new System.EventHandler(this.btnedit_Click);
            // 
            // frmland
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1053, 937);
            this.Controls.Add(this.btnedit);
            this.Controls.Add(this.btncancel);
            this.Controls.Add(this.btnsave);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnadd);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.rbopen);
            this.Controls.Add(this.rbclose);
            this.Controls.Add(this.dtptp);
            this.Controls.Add(this.dtptt);
            this.Controls.Add(this.cbtanaman);
            this.Controls.Add(this.cbpetani);
            this.Controls.Add(this.tbluaslahan);
            this.Controls.Add(this.tbnamalahan);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvland);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmland";
            this.Text = "frmland";
            ((System.ComponentModel.ISupportInitialize)(this.dgvland)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvland;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tbnamalahan;
        private System.Windows.Forms.TextBox tbluaslahan;
        private System.Windows.Forms.ComboBox cbpetani;
        private System.Windows.Forms.ComboBox cbtanaman;
        private System.Windows.Forms.DateTimePicker dtptt;
        private System.Windows.Forms.DateTimePicker dtptp;
        private System.Windows.Forms.RadioButton rbclose;
        private System.Windows.Forms.RadioButton rbopen;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.Button btncancel;
        private System.Windows.Forms.Button btnedit;
    }
}