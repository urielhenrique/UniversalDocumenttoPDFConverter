using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssUniversalDocumenttoPDFConverter {

	public interface IssUniversalDocumenttoPDFConverter {

		/// <summary>
		/// Converts a Base64-encoded document into a PDF with automatic format detection (DOCX, XLSX, TXT, Images, or PDF).
		/// </summary>
		/// <param name="ssBase64String">Base64 encoded string representing the file.
		/// The string may contain data URI prefixes and line breaks — they will be automatically sanitized.</param>
		/// <param name="ssFileBinary">Output file binary ready for download or storage.</param>
		/// <param name="ssMimeType">Detected MIME type of the file (e.g. application/pdf, image/png).</param>
		/// <param name="ssFileExtension">Suggested file extension based on detected file format (.pdf, .png, .jpg, .gif).</param>
		void MssConvertBase64ToPdf(string ssBase64String, out byte[] ssFileBinary, out string ssMimeType, out string ssFileExtension);

		/// <summary>
		/// Converts a binary file into a PDF with automatic format detection (DOCX, XLSX, TXT, Images, or PDF).
		/// </summary>
		/// <param name="ssBinaryData"></param>
		/// <param name="ssFileExtension"></param>
		/// <param name="ssMimeType"></param>
		/// <param name="ssFileBinary"></param>
		void MssConvertBinaryToPdf(byte[] ssBinaryData, out string ssFileExtension, out string ssMimeType, out byte[] ssFileBinary);

	} // IssUniversalDocumenttoPDFConverter

} // OutSystems.NssUniversalDocumenttoPDFConverter
