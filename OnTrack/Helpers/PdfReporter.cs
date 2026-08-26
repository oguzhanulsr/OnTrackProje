using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace OnTrack.Helpers
{
    public static class PdfReporter
    {
        private static readonly string LogoPath = @"C:\Users\oguzh\OneDrive\Masaüstü\Staj\ondesk-only-logo.png";

        public static void ExportGridToPdf(DataGridView dgv, string reportTitle, string defaultFileName)
        {
            try
            {
                if (dgv == null || dgv.Rows.Count == 0)
                {
                    MessageBox.Show("Dışa aktarılacak veri bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF Dosyası|*.pdf", FileName = defaultFileName })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                        BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

                        Font headerFont = new Font(bf, 8.5f, Font.BOLD, BaseColor.WHITE);
                        Font cellFont = new Font(bf, 8f, Font.NORMAL, new BaseColor(51, 65, 85));
                        Font summaryFont = new Font(bf, 8.5f, Font.NORMAL, new BaseColor(100, 116, 139));

                        Document pdfDoc = new Document(PageSize.A4.Rotate(), 25f, 25f, 35f, 40f);

                        using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                        {
                            PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
                            string currentUserName = !string.IsNullOrEmpty(UserSession.CurrentFullName) ? UserSession.CurrentFullName : "Sistem Kullanıcısı";
                            writer.PageEvent = new GlobalPdfPageEvent(bf, reportTitle, currentUserName, LogoPath);

                            pdfDoc.Open();
                            pdfDoc.Add(new Paragraph(" ") { SpacingAfter = 12f });

                            int totalRows = dgv.Rows.Count - (dgv.AllowUserToAddRows ? 1 : 0);
                            pdfDoc.Add(new Paragraph($"Toplam Kayıt Sayısı: {totalRows} adet kayıt listelenmiştir.", summaryFont) { SpacingAfter = 10f });

                            List<DataGridViewColumn> visibleCols = new List<DataGridViewColumn>();
                            foreach (DataGridViewColumn col in dgv.Columns)
                            {
                                if (col.Visible) visibleCols.Add(col);
                            }

                            PdfPTable pdfTable = new PdfPTable(visibleCols.Count) { WidthPercentage = 100 };

                            float[] widths = new float[visibleCols.Count];
                            for (int i = 0; i < visibleCols.Count; i++)
                            {
                                string header = visibleCols[i].HeaderText.ToLower();
                                if (header.Contains("açıklama") || header.Contains("not") || header.Contains("detay") || header.Contains("içerik")) widths[i] = 28f;
                                else if (header.Contains("başlık") || header.Contains("konu")) widths[i] = 18f;
                                else if (header.Contains("tarih")) widths[i] = 14f;
                                else widths[i] = 10f;
                            }
                            pdfTable.SetWidths(widths);

                            BaseColor headerBg = new BaseColor(30, 41, 59);
                            foreach (var col in visibleCols)
                            {
                                PdfPCell cell = new PdfPCell(new Phrase(col.HeaderText, headerFont))
                                {
                                    BackgroundColor = headerBg,
                                    Border = Rectangle.BOX,
                                    BorderColor = new BaseColor(15, 23, 42),
                                    HorizontalAlignment = Element.ALIGN_CENTER,
                                    VerticalAlignment = Element.ALIGN_MIDDLE,
                                    PaddingTop = 7f,
                                    PaddingBottom = 7f
                                };
                                pdfTable.AddCell(cell);
                            }

                            BaseColor lineBorderColor = new BaseColor(226, 232, 240);
                            BaseColor altBg = new BaseColor(248, 250, 252);

                            int rowIndex = 0;
                            foreach (DataGridViewRow row in dgv.Rows)
                            {
                                if (!row.IsNewRow)
                                {
                                    BaseColor currentBg = (rowIndex % 2 == 0) ? BaseColor.WHITE : altBg;

                                    foreach (var col in visibleCols)
                                    {
                                        string cellValue = row.Cells[col.Index].Value?.ToString() ?? "";
                                        string colHeader = col.HeaderText.ToLower();

                                        PdfPCell cell = new PdfPCell(new Phrase(cellValue, cellFont))
                                        {
                                            BackgroundColor = currentBg,
                                            Border = Rectangle.BOTTOM_BORDER,
                                            BorderColorBottom = lineBorderColor,
                                            BorderWidthBottom = 0.5f,
                                            PaddingTop = 6f,
                                            PaddingBottom = 6f,
                                            PaddingLeft = 5f,
                                            PaddingRight = 5f,
                                            VerticalAlignment = Element.ALIGN_MIDDLE
                                        };

                                        if (colHeader.Contains("tür") || colHeader.Contains("durum") || colHeader.Contains("tarih") || colHeader.Contains("id") || colHeader.Contains("kategori"))
                                        {
                                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                                        }

                                        pdfTable.AddCell(cell);
                                    }
                                    rowIndex++;
                                }
                            }

                            pdfDoc.Add(pdfTable);
                            pdfDoc.Close();
                            stream.Close();
                        }

                        MessageBox.Show("PDF raporu başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF oluşturulurken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void ExportSingleRecordToPdf(
            DataGridView dgv,
            string connectionString,
            string reportTitle,
            string idColumnName,
            string imageTableName = null,
            string imageFkColumnName = null)
        {
            if (dgv.CurrentRow == null || dgv.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen önce tablodan bir kayıt seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgv.CurrentRow;
            int recordId = 0;
            if (dgv.Columns.Contains(idColumnName) && row.Cells[idColumnName].Value != null)
            {
                int.TryParse(row.Cells[idColumnName].Value.ToString(), out recordId);
            }

            string safeFileName = reportTitle.Replace(" ", "_") + $"_{recordId}_Detay.pdf";

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF Dosyası|*.pdf", FileName = safeFileName })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                    BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

                    Font boldFont = new Font(bf, 9, Font.BOLD, BaseColor.BLACK);
                    Font cellFont = new Font(bf, 9, Font.NORMAL, BaseColor.BLACK);
                    Font sectionTitleFont = new Font(bf, 11, Font.BOLD, new BaseColor(30, 41, 59));

                    Document pdfDoc = new Document(PageSize.A4, 25f, 25f, 45f, 40f);

                    using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                    {
                        PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
                        string currentUserName = !string.IsNullOrEmpty(UserSession.CurrentFullName) ? UserSession.CurrentFullName : "Sistem Kullanıcısı";
                        writer.PageEvent = new GlobalPdfPageEvent(bf, $"{reportTitle.ToUpper()} DETAY RAPORU (ID: {recordId})", currentUserName, LogoPath);

                        pdfDoc.Open();
                        pdfDoc.Add(new Paragraph(" ") { SpacingAfter = 15f });

                        // --- DETAY TABLOSU ---
                        PdfPTable pdfTable = new PdfPTable(2) { WidthPercentage = 100 };
                        pdfTable.SetWidths(new float[] { 30f, 70f });

                        foreach (DataGridViewColumn col in dgv.Columns)
                        {
                            if (col.Visible)
                            {
                                PdfPCell cellHeader = new PdfPCell(new Phrase(col.HeaderText, boldFont))
                                {
                                    BackgroundColor = new BaseColor(241, 245, 249),
                                    Padding = 6
                                };
                                pdfTable.AddCell(cellHeader);

                                string val = row.Cells[col.Index].Value?.ToString() ?? "";
                                PdfPCell cellVal = new PdfPCell(new Phrase(val, cellFont))
                                {
                                    Padding = 6
                                };
                                pdfTable.AddCell(cellVal);
                            }
                        }

                        pdfDoc.Add(pdfTable);

                        // --- GÖRSELLER BÖLÜMÜ (Izgara Düzeni ve Bağlı Başlık Yapısı) ---
                        if (!string.IsNullOrEmpty(imageTableName) && !string.IsNullOrEmpty(imageFkColumnName))
                        {
                            List<byte[]> imageList = GetImagesFromDatabase(recordId, imageTableName, imageFkColumnName, connectionString);
                            if (imageList.Count > 0)
                            {
                                // Görsel Tablosu: Başlık ve resimleri tek bir yapıda topluyoruz ki başlık kopmasın
                                PdfPTable imgGrid = new PdfPTable(2) { WidthPercentage = 100, SpacingBefore = 15f };
                                imgGrid.SetWidths(new float[] { 50f, 50f });

                                // Bölüm Başlığı (Izgaranın ilk satırına 2 sütun kaplayacak şekilde ekleniyor)
                                PdfPCell headerCell = new PdfPCell(new Phrase("EKLENEN GÖRSELLER", sectionTitleFont))
                                {
                                    Colspan = 2,
                                    Border = Rectangle.NO_BORDER,
                                    PaddingBottom = 10f,
                                    PaddingLeft = 0f
                                };
                                imgGrid.AddCell(headerCell);

                                foreach (byte[] imgBytes in imageList)
                                {
                                    try
                                    {
                                        Image pdfImg = Image.GetInstance(imgBytes);

                                        // Kibar ve orantılı boyutlandırma
                                        pdfImg.ScaleToFit(240f, 130f);
                                        pdfImg.Alignment = Element.ALIGN_CENTER;

                                        // Resim Alanı: İnce modern gri çerçeve ve iç boşluk
                                        PdfPCell imgCell = new PdfPCell(pdfImg)
                                        {
                                            Border = Rectangle.BOX,
                                            BorderColor = new BaseColor(226, 232, 240),
                                            BorderWidth = 1f,
                                            HorizontalAlignment = Element.ALIGN_CENTER,
                                            VerticalAlignment = Element.ALIGN_MIDDLE,
                                            Padding = 6f
                                        };

                                        imgGrid.AddCell(imgCell);
                                    }
                                    catch { }
                                }

                                // Görsel sayısı tek ise düzeni bozmamak için boş hücre ile tamamlıyoruz
                                if (imageList.Count % 2 != 0)
                                {
                                    PdfPCell emptyCell = new PdfPCell(new Phrase("")) { Border = Rectangle.NO_BORDER };
                                    imgGrid.AddCell(emptyCell);
                                }

                                pdfDoc.Add(imgGrid);
                            }
                        }

                        pdfDoc.Close();
                        stream.Close();
                    }

                    MessageBox.Show("PDF olarak başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private static List<byte[]> GetImagesFromDatabase(int recordID, string imageTableName, string imageFkColumnName, string connectionString)
        {
            List<byte[]> bytesList = new List<byte[]>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = $"SELECT ImageData FROM {imageTableName} WHERE {imageFkColumnName} = @RecordID ORDER BY ImageID ASC";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@RecordID", recordID);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            if (dr["ImageData"] != DBNull.Value)
                            {
                                bytesList.Add((byte[])dr["ImageData"]);
                            }
                        }
                    }
                }
                catch { }
            }
            return bytesList;
        }
    }

    internal class GlobalPdfPageEvent : PdfPageEventHelper
    {
        private readonly BaseFont _bf;
        private readonly string _reportTitle;
        private readonly string _createdBy;
        private readonly string _logoPath;

        public GlobalPdfPageEvent(BaseFont bf, string reportTitle, string createdBy, string logoPath)
        {
            _bf = bf;
            _reportTitle = reportTitle;
            _createdBy = createdBy;
            _logoPath = logoPath;
        }

        public override void OnEndPage(PdfWriter writer, Document document)
        {
            base.OnEndPage(writer, document);
            PdfContentByte cb = writer.DirectContent;

            if (writer.PageNumber == 1)
            {
                float topY = document.PageSize.Height - 30;
                float currentLeft = document.Left;

                if (File.Exists(_logoPath))
                {
                    Image logo = Image.GetInstance(_logoPath);
                    logo.ScaleToFit(20f, 20f);
                    logo.SetAbsolutePosition(currentLeft, topY - 5);
                    cb.AddImage(logo);
                    currentLeft += 26;
                }

                cb.BeginText();
                cb.SetFontAndSize(_bf, 13);
                cb.SetColorFill(new BaseColor(15, 23, 42));
                cb.ShowTextAligned(Element.ALIGN_LEFT, "OnTrack", currentLeft, topY - 3, 0);

                cb.SetFontAndSize(_bf, 11);
                cb.SetColorFill(new BaseColor(30, 41, 59));
                cb.ShowTextAligned(Element.ALIGN_RIGHT, _reportTitle, document.Right, topY + 5, 0);

                cb.SetFontAndSize(_bf, 8f);
                cb.SetColorFill(new BaseColor(100, 116, 139));
                cb.ShowTextAligned(Element.ALIGN_RIGHT, $"Raporu Oluşturan: {_createdBy}", document.Right, topY - 6, 0);

                cb.ShowTextAligned(Element.ALIGN_RIGHT, $"{DateTime.Now:dd.MM.yyyy - HH:mm:ss}", document.Right, topY - 17, 0);
                cb.EndText();

                cb.SetLineWidth(0.8f);
                cb.SetColorStroke(new BaseColor(226, 232, 240));
                cb.MoveTo(document.Left, topY - 23);
                cb.LineTo(document.Right, topY - 23);
                cb.Stroke();
            }

            float bottomY = 22;

            cb.SetLineWidth(0.5f);
            cb.SetColorStroke(new BaseColor(226, 232, 240));
            cb.MoveTo(document.Left, bottomY + 12);
            cb.LineTo(document.Right, bottomY + 12);
            cb.Stroke();

            cb.BeginText();
            cb.SetFontAndSize(_bf, 8.5f);
            cb.SetColorFill(new BaseColor(148, 163, 184));
            cb.ShowTextAligned(Element.ALIGN_LEFT, "OnTrack Raporlama Sistemi", document.Left, bottomY, 0);
            cb.ShowTextAligned(Element.ALIGN_RIGHT, $"Sayfa {writer.PageNumber}", document.Right, bottomY, 0);
            cb.EndText();
        }
    }
}