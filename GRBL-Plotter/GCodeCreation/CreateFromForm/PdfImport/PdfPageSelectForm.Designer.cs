namespace GrblPlotter
{
    partial class PdfPageSelectForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            if (disposing && (pictureBoxPreview != null) && (pictureBoxPreview.Image != null))
            {
                pictureBoxPreview.Image.Dispose();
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
            this.pictureBoxPreview = new System.Windows.Forms.PictureBox();
            this.labelPage = new System.Windows.Forms.Label();
            this.numPage = new System.Windows.Forms.NumericUpDown();
            this.labelPageCount = new System.Windows.Forms.Label();
            this.labelDpi = new System.Windows.Forms.Label();
            this.numDpi = new System.Windows.Forms.NumericUpDown();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDpi)).BeginInit();
            this.SuspendLayout();
            //
            // pictureBoxPreview
            //
            this.pictureBoxPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBoxPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxPreview.Location = new System.Drawing.Point(12, 12);
            this.pictureBoxPreview.Name = "pictureBoxPreview";
            this.pictureBoxPreview.Size = new System.Drawing.Size(320, 360);
            this.pictureBoxPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxPreview.TabIndex = 0;
            this.pictureBoxPreview.TabStop = false;
            //
            // labelPage
            //
            this.labelPage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPage.AutoSize = true;
            this.labelPage.Location = new System.Drawing.Point(350, 17);
            this.labelPage.Name = "labelPage";
            this.labelPage.Size = new System.Drawing.Size(34, 13);
            this.labelPage.TabIndex = 1;
            this.labelPage.Text = "Page:";
            //
            // numPage
            //
            this.numPage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numPage.Location = new System.Drawing.Point(353, 35);
            this.numPage.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPage.Name = "numPage";
            this.numPage.Size = new System.Drawing.Size(90, 20);
            this.numPage.TabIndex = 2;
            this.numPage.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPage.ValueChanged += new System.EventHandler(this.NumPage_ValueChanged);
            //
            // labelPageCount
            //
            this.labelPageCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPageCount.AutoSize = true;
            this.labelPageCount.Location = new System.Drawing.Point(449, 37);
            this.labelPageCount.Name = "labelPageCount";
            this.labelPageCount.Size = new System.Drawing.Size(30, 13);
            this.labelPageCount.TabIndex = 3;
            this.labelPageCount.Text = "of ?";
            //
            // labelDpi
            //
            this.labelDpi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelDpi.AutoSize = true;
            this.labelDpi.Location = new System.Drawing.Point(350, 80);
            this.labelDpi.Name = "labelDpi";
            this.labelDpi.Size = new System.Drawing.Size(87, 13);
            this.labelDpi.TabIndex = 4;
            this.labelDpi.Text = "Resolution (DPI):";
            //
            // numDpi
            //
            this.numDpi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numDpi.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.numDpi.Location = new System.Drawing.Point(353, 98);
            this.numDpi.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            this.numDpi.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
            this.numDpi.Name = "numDpi";
            this.numDpi.Size = new System.Drawing.Size(90, 20);
            this.numDpi.TabIndex = 5;
            this.numDpi.Value = new decimal(new int[] { 200, 0, 0, 0 });
            //
            // btnOk
            //
            this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOk.Location = new System.Drawing.Point(353, 337);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(90, 27);
            this.btnOk.TabIndex = 6;
            this.btnOk.Text = "Import page";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.BtnOk_Click);
            //
            // btnCancel
            //
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(353, 304);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 27);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            //
            // PdfPageSelectForm
            //
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(455, 384);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.numDpi);
            this.Controls.Add(this.labelDpi);
            this.Controls.Add(this.labelPageCount);
            this.Controls.Add(this.numPage);
            this.Controls.Add(this.labelPage);
            this.Controls.Add(this.pictureBoxPreview);
            this.MinimumSize = new System.Drawing.Size(471, 423);
            this.Name = "PdfPageSelectForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Select PDF page";
            this.Shown += new System.EventHandler(this.PdfPageSelectForm_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDpi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxPreview;
        private System.Windows.Forms.Label labelPage;
        private System.Windows.Forms.NumericUpDown numPage;
        private System.Windows.Forms.Label labelPageCount;
        private System.Windows.Forms.Label labelDpi;
        private System.Windows.Forms.NumericUpDown numDpi;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}
