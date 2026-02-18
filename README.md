# Universal Document to PDF Converter for OutSystems

[![OutSystems](https://img.shields.io/badge/OutSystems-11.x-red)](https://www.outsystems.com/)
[![.NET](https://img.shields.io/badge/.NET-Framework%204.8-blue)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)
[![Version](https://img.shields.io/badge/version-1.0.0-blue)]

Convert multiple document formats to PDF using secure server-side processing in OutSystems.

---

## 🚀 Features

- 🔄 Dual Input Support (Binary or Base64)
- 🎯 Automatic format detection using magic bytes
- 🖼️ Image to PDF conversion (PNG, JPG, BMP, GIF, TIFF)
- 📄 DOCX to PDF conversion
- 📊 XLSX to PDF conversion
- 📝 TXT to PDF conversion
- 📄 PDF pass-through
- 🔒 Thread-safe execution
- ⏱ Timeout protection (120 seconds)
- 📦 File size limit (100MB)
- 💰 100% Open Source (MIT License)

---

## 📊 Supported Formats

| Format | Extension | Conversion |
|--------|-----------|------------|
| PDF | `.pdf` | Pass-through |
| DOCX | `.docx` | → PDF |
| XLSX | `.xlsx` | → PDF |
| TXT | `.txt` | → PDF |
| PNG | `.png` | → PDF |
| JPEG | `.jpg`, `.jpeg` | → PDF |
| BMP | `.bmp` | → PDF |
| GIF | `.gif` | → PDF |
| TIFF | `.tif`, `.tiff` | → PDF (multi-page supported) |

---

## 🎯 Quick Start

### Convert Binary to PDF

```csharp
ConvertBinaryToPdf(
    BinaryData: Upload.Content,
    FileBinary: PdfResult,
    MimeType: MimeType,
    FileExtension: Extension
)
Convert Base64 to PDF
ConvertBase64ToPdf(
    Base64String: InputString,
    FileBinary: PdfResult,
    MimeType: MimeType,
    FileExtension: Extension
)
🏗 Architecture
Processing Flow:

Input (Binary/Base64)
        ↓
Format Detection (Magic Bytes)
        ↓
Conversion Engine
        ↓
PDF Generation (iTextSharp)
        ↓
Binary Output
All processing occurs fully in memory.

No external APIs.
No temporary disk writes.
No outbound network calls.

🔧 Technical Details
Dependencies
Library	Purpose	License
iTextSharp	PDF generation	AGPL
ClosedXML	XLSX processing	MIT
OpenXML SDK	DOCX processing	MIT
System.Drawing	Image handling	Microsoft
⚠ Limitations
Does not support legacy .doc or .xls

Does not render advanced Office formatting

No password-protected file support

XLSX limited to 20 columns per sheet

Not designed for large batch conversion pipelines

🎯 Use Cases
Document upload standardization

File conversion workflows

Reporting systems

Archive preparation

Backoffice automation

📦 Project Structure
UniversalDocumentToPdf/
├── src/
│   ├── UniversalDocumentToPDFConverter.cs
│   ├── UniversalDocumentToPDFConverter.csproj
│   └── packages.config
├── docs/
│   ├── README_FORGE.md
│   ├── OUTSYSTEMS_API_DOCUMENTATION.md
│   └── QUICK_START_GUIDE.md
├── LICENSE
└── README.md
🤝 Contributing
Contributions are welcome.

Fork the repository

Create a feature branch

Commit your changes

Open a Pull Request

📄 License
MIT License

👤 Author
Uriel Gomes
**Version**: 1.0.0  
**Last Updated**: 2026

Made with ❤️ for the OutSystems community. 

