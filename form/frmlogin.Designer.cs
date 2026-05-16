namespace Farmland_Managementsystem
{
    partial class frmlogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmlogin));
            this.button1 = new System.Windows.Forms.Button();
            this.tbusn = new System.Windows.Forms.TextBox();
            this.tbpw = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cbvp = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(287, 341);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(205, 31);
            this.button1.TabIndex = 0;
            this.button1.Text = "Log in";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // tbusn
            // 
            this.tbusn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbusn.ForeColor = System.Drawing.Color.DarkGray;
            this.tbusn.Location = new System.Drawing.Point(287, 262);
            this.tbusn.Name = "tbusn";
            this.tbusn.Size = new System.Drawing.Size(205, 27);
            this.tbusn.TabIndex = 1;
            this.tbusn.Text = "Username";
            this.tbusn.Enter += new System.EventHandler(this.tbusn_enter);
            this.tbusn.Leave += new System.EventHandler(this.tbusn_Leave);
            // 
            // tbpw
            // 
            this.tbpw.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbpw.ForeColor = System.Drawing.Color.DarkGray;
            this.tbpw.Location = new System.Drawing.Point(287, 301);
            this.tbpw.Name = "tbpw";
            this.tbpw.Size = new System.Drawing.Size(205, 27);
            this.tbpw.TabIndex = 2;
            this.tbpw.Text = "Password";
            this.tbpw.Enter += new System.EventHandler(this.tbpw_Enter);
            this.tbpw.Leave += new System.EventHandler(this.tbpw_Leave);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(265, -9);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(254, 265);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // cbvp
            // 
            this.cbvp.AutoSize = true;
            this.cbvp.Location = new System.Drawing.Point(498, 308);
            this.cbvp.Name = "cbvp";
            this.cbvp.Size = new System.Drawing.Size(120, 20);
            this.cbvp.TabIndex = 4;
            this.cbvp.Text = "View password";
            this.cbvp.UseVisualStyleBackColor = true;
            this.cbvp.CheckedChanged += new System.EventHandler(this.cbvp_CheckedChanged);
            // 
            // frmlogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cbvp);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.tbpw);
            this.Controls.Add(this.tbusn);
            this.Controls.Add(this.button1);
            this.Name = "frmlogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmlogin";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox tbusn;
        private System.Windows.Forms.TextBox tbpw;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.CheckBox cbvp;
    }
}