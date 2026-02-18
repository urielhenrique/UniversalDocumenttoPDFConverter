# Universal Document to PDF Converter

A lightweight and open-source OutSystems extension to convert multiple document formats into PDF using secure server-side processing.

---

## 🚀 Supported Formats

| Input | Output |
|-------|--------|
| DOCX  | PDF |
| XLSX  | PDF |
| TXT   | PDF |
| PNG   | PDF |
| JPG   | PDF |
| BMP   | PDF |
| GIF   | PDF |
| TIFF  | PDF (multi-page supported) |
| PDF   | Pass-through |

---

## 🔧 Features

- Automatic file type detection (magic bytes)
- Base64 or Binary input support
- Thread-safe conversion
- 120-second timeout protection
- 100MB file size limit
- Fully server-side
- No external API calls
- MIT License

---

## 🏗 Architecture

Built using:

- .NET Framework 4.8
- iTextSharp (PDF generation)
- ClosedXML (Excel processing)
- OpenXML SDK (DOCX parsing)
- System.Drawing (image handling)

---

## 🧪 Usage

### Convert Binary

ConvertBinaryToPdf(
BinaryData: Upload.FileContent,
FileBinary: PdfBinary,
MimeType: Mime,
FileExtension: Extension
)

### Convert Base64

ConvertBase64ToPdf(
Base64String: InputString,
FileBinary: PdfBinary,
MimeType: Mime,
FileExtension: Extension
)


---

## ⚠ Limitations

- Does not support legacy .doc or .xls
- No advanced Office layout rendering
- No password-protected file support
- XLSX limited to 20 columns per sheet

---

## 📄 License

MIT License



