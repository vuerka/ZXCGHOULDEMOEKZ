namespace demoekz
{
    partial class CaptchaForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CaptchaForm));
            this.panelCaptcha = new System.Windows.Forms.TableLayoutPanel();
            this.Caprcha2 = new System.Windows.Forms.PictureBox();
            this.Caprcha4 = new System.Windows.Forms.PictureBox();
            this.Caprcha3 = new System.Windows.Forms.PictureBox();
            this.Caprcha1 = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.CorrCaptcha1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.CorrCaptcha3 = new System.Windows.Forms.PictureBox();
            this.CorrCaptcha4 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panelCaptcha.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Caprcha2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Caprcha4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Caprcha3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Caprcha1)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CorrCaptcha1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CorrCaptcha3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CorrCaptcha4)).BeginInit();
            this.SuspendLayout();
            // 
            // panelCaptcha
            // 
            this.panelCaptcha.ColumnCount = 2;
            this.panelCaptcha.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelCaptcha.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelCaptcha.Controls.Add(this.Caprcha2, 1, 0);
            this.panelCaptcha.Controls.Add(this.Caprcha4, 1, 1);
            this.panelCaptcha.Controls.Add(this.Caprcha3, 0, 1);
            this.panelCaptcha.Controls.Add(this.Caprcha1, 0, 0);
            this.panelCaptcha.Location = new System.Drawing.Point(23, 61);
            this.panelCaptcha.Name = "panelCaptcha";
            this.panelCaptcha.RowCount = 2;
            this.panelCaptcha.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelCaptcha.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelCaptcha.Size = new System.Drawing.Size(260, 252);
            this.panelCaptcha.TabIndex = 0;
            // 
            // Caprcha2
            // 
            this.Caprcha2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Caprcha2.Location = new System.Drawing.Point(133, 3);
            this.Caprcha2.Name = "Caprcha2";
            this.Caprcha2.Size = new System.Drawing.Size(124, 120);
            this.Caprcha2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Caprcha2.TabIndex = 0;
            this.Caprcha2.TabStop = false;
            this.Caprcha2.DragDrop += new System.Windows.Forms.DragEventHandler(this.PicCaptcha_DragDrop);
            this.Caprcha2.DragEnter += new System.Windows.Forms.DragEventHandler(this.PicCaptha_DrapEnter);
            // 
            // Caprcha4
            // 
            this.Caprcha4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Caprcha4.Location = new System.Drawing.Point(133, 129);
            this.Caprcha4.Name = "Caprcha4";
            this.Caprcha4.Size = new System.Drawing.Size(124, 120);
            this.Caprcha4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Caprcha4.TabIndex = 1;
            this.Caprcha4.TabStop = false;
            this.Caprcha4.DragDrop += new System.Windows.Forms.DragEventHandler(this.PicCaptcha_DragDrop);
            this.Caprcha4.DragEnter += new System.Windows.Forms.DragEventHandler(this.PicCaptha_DrapEnter);
            // 
            // Caprcha3
            // 
            this.Caprcha3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Caprcha3.Location = new System.Drawing.Point(3, 129);
            this.Caprcha3.Name = "Caprcha3";
            this.Caprcha3.Size = new System.Drawing.Size(124, 120);
            this.Caprcha3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Caprcha3.TabIndex = 2;
            this.Caprcha3.TabStop = false;
            this.Caprcha3.DragDrop += new System.Windows.Forms.DragEventHandler(this.PicCaptcha_DragDrop);
            this.Caprcha3.DragEnter += new System.Windows.Forms.DragEventHandler(this.PicCaptha_DrapEnter);
            // 
            // Caprcha1
            // 
            this.Caprcha1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Caprcha1.Location = new System.Drawing.Point(3, 3);
            this.Caprcha1.Name = "Caprcha1";
            this.Caprcha1.Size = new System.Drawing.Size(124, 120);
            this.Caprcha1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Caprcha1.TabIndex = 3;
            this.Caprcha1.TabStop = false;
            this.Caprcha1.DragDrop += new System.Windows.Forms.DragEventHandler(this.PicCaptcha_DragDrop);
            this.Caprcha1.DragEnter += new System.Windows.Forms.DragEventHandler(this.PicCaptha_DrapEnter);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.pictureBox2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.CorrCaptcha1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.CorrCaptcha3, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.CorrCaptcha4, 0, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(370, 61);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(263, 252);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // CorrCaptcha1
            // 
            this.CorrCaptcha1.Image = ((System.Drawing.Image)(resources.GetObject("CorrCaptcha1.Image")));
            this.CorrCaptcha1.Location = new System.Drawing.Point(3, 129);
            this.CorrCaptcha1.Name = "CorrCaptcha1";
            this.CorrCaptcha1.Size = new System.Drawing.Size(125, 120);
            this.CorrCaptcha1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.CorrCaptcha1.TabIndex = 0;
            this.CorrCaptcha1.TabStop = false;
            this.CorrCaptcha1.Tag = "1";
            this.CorrCaptcha1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PicSource_MouseDown);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(134, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(126, 120);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Tag = "2";
            this.pictureBox2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PicSource_MouseDown);
            // 
            // CorrCaptcha3
            // 
            this.CorrCaptcha3.Image = ((System.Drawing.Image)(resources.GetObject("CorrCaptcha3.Image")));
            this.CorrCaptcha3.Location = new System.Drawing.Point(134, 129);
            this.CorrCaptcha3.Name = "CorrCaptcha3";
            this.CorrCaptcha3.Size = new System.Drawing.Size(125, 120);
            this.CorrCaptcha3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.CorrCaptcha3.TabIndex = 2;
            this.CorrCaptcha3.TabStop = false;
            this.CorrCaptcha3.Tag = "3";
            this.CorrCaptcha3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PicSource_MouseDown);
            // 
            // CorrCaptcha4
            // 
            this.CorrCaptcha4.Image = ((System.Drawing.Image)(resources.GetObject("CorrCaptcha4.Image")));
            this.CorrCaptcha4.Location = new System.Drawing.Point(3, 3);
            this.CorrCaptcha4.Name = "CorrCaptcha4";
            this.CorrCaptcha4.Size = new System.Drawing.Size(125, 120);
            this.CorrCaptcha4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.CorrCaptcha4.TabIndex = 3;
            this.CorrCaptcha4.TabStop = false;
            this.CorrCaptcha4.Tag = "4";
            this.CorrCaptcha4.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PicSource_MouseDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(96, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(435, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Перетащите эллементы из правой колонки в левую составив правильную картинку";
            // 
            // CaptchaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(657, 330);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.panelCaptcha);
            this.Name = "CaptchaForm";
            this.Text = "CaptchaForm";
            this.panelCaptcha.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Caprcha2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Caprcha4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Caprcha3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Caprcha1)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.CorrCaptcha1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CorrCaptcha3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CorrCaptcha4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel panelCaptcha;
        private System.Windows.Forms.PictureBox Caprcha2;
        private System.Windows.Forms.PictureBox Caprcha4;
        private System.Windows.Forms.PictureBox Caprcha3;
        private System.Windows.Forms.PictureBox Caprcha1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.PictureBox CorrCaptcha1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox CorrCaptcha3;
        private System.Windows.Forms.PictureBox CorrCaptcha4;
        private System.Windows.Forms.Label label1;
    }
}