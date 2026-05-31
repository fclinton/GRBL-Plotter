/*  GRBL-Plotter. Another GCode sender for GRBL.
    This file is part of the GRBL-Plotter application.

    Copyright (C) 2015-2025 Sven Hasemann contact: svenhb@web.de

    This program is free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program.  If not, see <http://www.gnu.org/licenses/>.
*/

/*
 * 2026-05-31 First version - pick a single page from a PDF before importing it as an image.
 *            Built to grow: a page-range / vector toggle for bulk jobs slots in here later.
*/

using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace GrblPlotter
{
    public partial class PdfPageSelectForm : Form
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();

        private const int PreviewDpi = 96;

        private readonly string pdfFile;
        private readonly int pageCount;

        /// <summary>0-based index of the page the user selected.</summary>
        public int SelectedPageIndex { get; private set; }
        /// <summary>Output render resolution chosen by the user.</summary>
        public int RenderDpi { get; private set; }

        public PdfPageSelectForm(string file)
        {
            InitializeComponent();
            pdfFile = file;
            pageCount = PdfWrapper.GetPageCount(file);

            Text = "Select PDF page - " + Path.GetFileName(file ?? "");
            numDpi.Value = PdfWrapper.DefaultRenderDpi;

            if (pageCount <= 0)
            {
                labelPageCount.Text = "no readable pages";
                numPage.Enabled = false;
                btnOk.Enabled = false;
                return;
            }

            numPage.Minimum = 1;
            numPage.Maximum = pageCount;
            numPage.Value = 1;
            labelPageCount.Text = string.Format("of {0}", pageCount);
        }

        private void PdfPageSelectForm_Shown(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void NumPage_ValueChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void UpdatePreview()
        {
            if (pageCount <= 0) return;
            int pageIndex = (int)numPage.Value - 1;
            try
            {
                Cursor = Cursors.WaitCursor;
                Bitmap old = pictureBoxPreview.Image as Bitmap;
                pictureBoxPreview.Image = PdfWrapper.RenderPage(pdfFile, pageIndex, PreviewDpi);
                if (old != null) old.Dispose();
            }
            catch (Exception err)
            {
                Logger.Error(err, "PdfPageSelectForm.UpdatePreview page {0}", pageIndex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            SelectedPageIndex = (int)numPage.Value - 1;
            RenderDpi = (int)numDpi.Value;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
