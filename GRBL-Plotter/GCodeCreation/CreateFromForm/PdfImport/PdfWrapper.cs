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
 * 2026-05-31 First version - PDF rasterizing via PdfiumViewer (native pdfium).
 *            Single seam for all PDF access; a future vector extractor sits next to this.
*/

using PdfiumViewer;
using System;
using System.Drawing;
using System.IO;

namespace GrblPlotter
{
    /// <summary>
    /// Thin isolation layer over PdfiumViewer / native pdfium.
    /// Nothing outside this class should reference PdfiumViewer directly, so that the
    /// rendering backend (or a future vector-extraction path) can be swapped without churn.
    /// </summary>
    internal static class PdfWrapper
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();

        public const int DefaultRenderDpi = 200;

        /// <summary>Number of pages in the PDF, or 0 on error.</summary>
        public static int GetPageCount(string file)
        {
            if (string.IsNullOrEmpty(file) || !File.Exists(file)) return 0;
            try
            {
                using (PdfDocument document = PdfDocument.Load(file))
                    return document.PageCount;
            }
            catch (Exception err)
            {
                Logger.Error(err, "PdfWrapper.GetPageCount '{0}'", file);
                return 0;
            }
        }

        /// <summary>
        /// Render a single page (0-based index) to a Bitmap at the given DPI.
        /// Returns null on error.
        /// </summary>
        public static Bitmap RenderPage(string file, int pageIndex, int dpi = DefaultRenderDpi)
        {
            if (string.IsNullOrEmpty(file) || !File.Exists(file)) return null;
            if (dpi < 10) dpi = DefaultRenderDpi;
            try
            {
                using (PdfDocument document = PdfDocument.Load(file))
                {
                    if ((pageIndex < 0) || (pageIndex >= document.PageCount))
                    {
                        Logger.Error("PdfWrapper.RenderPage page {0} out of range (0..{1})", pageIndex, document.PageCount - 1);
                        return null;
                    }
                    Logger.Info("### PdfWrapper.RenderPage file:'{0}' page:{1} dpi:{2}", file, pageIndex, dpi);
                    using (Image image = document.Render(pageIndex, dpi, dpi, false))
                        return new Bitmap(image);   // copy so the document can be disposed
                }
            }
            catch (Exception err)
            {
                Logger.Error(err, "PdfWrapper.RenderPage '{0}' page {1}", file, pageIndex);
                return null;
            }
        }
    }
}
