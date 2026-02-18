//#define INCLUDE_CAD_LIBRARIES // REMOVIDO - Não incluir suporte CAD
#define INCLUDE_OFFICE_CONVERSION

using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Drawing;
using System.Drawing.Imaging;

#if INCLUDE_OFFICE_CONVERSION
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using OpenXmlWord = DocumentFormat.OpenXml.Wordprocessing;
#endif

namespace OutSystems.NssUniversalDocumenttoPDFConverter
{
    public class CssUniversalDocumenttoPDFConverter : IssUniversalDocumenttoPDFConverter
    {
        private static readonly object _lock = new object();

        private const int MAX_FILE_MB = 100;
        private const int TIMEOUT_SECONDS = 120;

        public void MssConvertBinaryToPdf(byte[] ssBinaryData,
            out string ssFileExtension,
            out string ssMimeType,
            out byte[] ssFileBinary)
        {
            ssFileBinary = new byte[0];
            ssMimeType = "";
            ssFileExtension = "";

            if (ssBinaryData == null || ssBinaryData.Length == 0)
                throw new Exception("Binary data is empty.");

            if (ssBinaryData.Length > MAX_FILE_MB * 1024 * 1024)
                throw new Exception("File exceeds max allowed size.");

            lock (_lock)
            {
                var task = Task.Run(() => ProcessInternal(ssBinaryData));

                if (!task.Wait(TimeSpan.FromSeconds(TIMEOUT_SECONDS)))
                    throw new Exception("Conversion timeout exceeded.");

                var result = task.Result;

                ssFileBinary = result.File;
                ssMimeType = result.Mime;
                ssFileExtension = result.Extension;
            }
        }

        public void MssConvertBase64ToPdf(string ssBase64String,
            out byte[] ssFileBinary,
            out string ssMimeType,
            out string ssFileExtension)
        {
            if (string.IsNullOrWhiteSpace(ssBase64String))
                throw new Exception("Base64 string is empty.");

            ssBase64String = ssBase64String.Trim()
                                           .Replace("\n", "")
                                           .Replace("\r", "")
                                           .Replace(" ", "");

            int commaIndex = ssBase64String.IndexOf(",");
            if (commaIndex >= 0)
                ssBase64String = ssBase64String.Substring(commaIndex + 1);

            byte[] bytes = Convert.FromBase64String(ssBase64String);

            MssConvertBinaryToPdf(bytes, out ssFileExtension, out ssMimeType, out ssFileBinary);
        }

        private ConversionResult ProcessInternal(byte[] bytes)
        {
            try
            {
                if (IsPdf(bytes))
                    return Result(bytes);

                if (IsTiff(bytes) || IsPng(bytes) || IsJpeg(bytes) || IsBmp(bytes) || IsGif(bytes))
                {
                    try
                    {
                        return ConvertImage(bytes);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Failed to convert image: " + ex.Message);
                    }
                }

#if INCLUDE_OFFICE_CONVERSION
                if (IsXlsx(bytes))
                {
                    try
                    {
                        return ConvertXlsx(bytes);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Failed to convert XLSX: " + ex.Message);
                    }
                }

                if (IsDocx(bytes))
                {
                    try
                    {
                        return ConvertDocx(bytes);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Failed to convert DOCX: " + ex.Message);
                    }
                }

                if (IsTxt(bytes))
                {
                    try
                    {
                        return ConvertTxt(bytes);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Failed to convert TXT: " + ex.Message);
                    }
                }
#endif

                throw new Exception("Unsupported file format. Supported: PDF, DOCX, XLSX, TXT, PNG, JPG, BMP, GIF, TIFF");
            }
            catch (Exception ex)
            {
                throw new Exception("Conversion error: " + ex.Message, ex);
            }
        }

        private bool IsPdf(byte[] b)
        {
            return Encoding.ASCII.GetString(b.Take(4).ToArray()).StartsWith("%PDF");
        }

        private bool IsDocx(byte[] b)
        {
            if (b.Length < 4 || b[0] != 0x50 || b[1] != 0x4B)
                return false;

            try
            {
                string content = Encoding.ASCII.GetString(b.Take(Math.Min(1000, b.Length)).ToArray());
                return content.Contains("word/") || content.Contains("document.xml");
            }
            catch { return false; }
        }

        private bool IsXlsx(byte[] b)
        {
            if (b.Length < 4 || b[0] != 0x50 || b[1] != 0x4B)
                return false;

            try
            {
                string content = Encoding.ASCII.GetString(b.Take(Math.Min(1000, b.Length)).ToArray());
                return content.Contains("xl/") || content.Contains("workbook");
            }
            catch { return false; }
        }

        private bool IsTxt(byte[] bytes)
        {
            try
            {
                string text = Encoding.UTF8.GetString(bytes);
                int printable = text.Count(c => !char.IsControl(c) || c == '\n' || c == '\r');
                return (double)printable / text.Length > 0.9;
            }
            catch { return false; }
        }

        private bool IsTiff(byte[] b)
        {
            return b.Length > 2 && ((b[0] == 0x49 && b[1] == 0x49) || (b[0] == 0x4D && b[1] == 0x4D));
        }

        private bool IsPng(byte[] b)
        {
            return b.Length > 4 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47;
        }

        private bool IsJpeg(byte[] b)
        {
            return b.Length > 2 && b[0] == 0xFF && b[1] == 0xD8;
        }

        private bool IsBmp(byte[] b)
        {
            return b.Length > 2 && b[0] == 0x42 && b[1] == 0x4D;
        }

        private bool IsGif(byte[] b)
        {
            return b.Length > 3 && b[0] == 0x47 && b[1] == 0x49 && b[2] == 0x46;
        }

#if INCLUDE_OFFICE_CONVERSION

        private ConversionResult ConvertDocx(byte[] bytes)
        {
            using (MemoryStream output = new MemoryStream())
            using (MemoryStream input = new MemoryStream(bytes))
            using (WordprocessingDocument doc = WordprocessingDocument.Open(input, false))
            {
                Document pdf = new Document(PageSize.A4);
                PdfWriter.GetInstance(pdf, output);
                pdf.Open();

                foreach (var p in doc.MainDocumentPart.Document.Body.Elements<OpenXmlWord.Paragraph>())
                    pdf.Add(new Paragraph(p.InnerText));

                pdf.Close();
                return Result(output.ToArray());
            }
        }

        private ConversionResult ConvertXlsx(byte[] bytes)
        {
            using (MemoryStream output = new MemoryStream())
            using (MemoryStream input = new MemoryStream(bytes))
            using (XLWorkbook wb = new XLWorkbook(input))
            {
                Document pdf = new Document(PageSize.A4.Rotate());
                PdfWriter.GetInstance(pdf, output);
                pdf.Open();

                foreach (var ws in wb.Worksheets)
                {
                    pdf.Add(new Paragraph(ws.Name));
                    var range = ws.RangeUsed();
                    if (range == null) continue;

                    int cols = Math.Min(range.ColumnCount(), 20);
                    PdfPTable table = new PdfPTable(cols);

                    foreach (var row in range.Rows())
                        foreach (var cell in row.Cells(1, cols))
                            table.AddCell(new Phrase(cell.GetValue<string>()));

                    pdf.Add(table);
                    pdf.NewPage();
                }

                pdf.Close();
                return Result(output.ToArray());
            }
        }

        private ConversionResult ConvertTxt(byte[] bytes)
        {
            using (MemoryStream output = new MemoryStream())
            {
                Document pdf = new Document(PageSize.A4);
                PdfWriter.GetInstance(pdf, output);
                pdf.Open();

                using (StreamReader reader = new StreamReader(new MemoryStream(bytes), Encoding.UTF8))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                        pdf.Add(new Paragraph(line));
                }

                pdf.Close();
                return Result(output.ToArray());
            }
        }

#endif

        private ConversionResult ConvertImage(byte[] bytes)
        {
            using (MemoryStream output = new MemoryStream())
            using (MemoryStream input = new MemoryStream(bytes))
            using (System.Drawing.Image img = System.Drawing.Image.FromStream(input))
            {
                Document pdf = new Document(PageSize.A4);
                PdfWriter.GetInstance(pdf, output);
                pdf.Open();

                int frames = img.GetFrameCount(FrameDimension.Page);

                for (int i = 0; i < frames; i++)
                {
                    img.SelectActiveFrame(FrameDimension.Page, i);
                    using (MemoryStream tmp = new MemoryStream())
                    {
                        img.Save(tmp, ImageFormat.Png);
                        var pdfImg = iTextSharp.text.Image.GetInstance(tmp.ToArray());
                        pdfImg.ScaleToFit(PageSize.A4.Width, PageSize.A4.Height);
                        pdf.Add(pdfImg);
                    }
                    if (i < frames - 1)
                        pdf.NewPage();
                }

                pdf.Close();
                return Result(output.ToArray());
            }
        }

        private ConversionResult Result(byte[] file)
        {
            return new ConversionResult
            {
                File = file,
                Mime = "application/pdf",
                Extension = ".pdf"
            };
        }

        private class ConversionResult
        {
            public byte[] File { get; set; }
            public string Mime { get; set; }
            public string Extension { get; set; }
        }

    }
}
