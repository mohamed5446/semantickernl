using semantickernl.Models;
using UglyToad.PdfPig;

namespace semantickernl.Loader
{
    public static class dealWithPdf
    {
        public static Document PdfLoader(this Document document, string filename)
        {
            var file = PdfDocument.Open("./storage/" + filename);
            string content = string.Empty;
            foreach (var page in file.GetPages())
            {
                var text = page.Text;
                content += text;
            }
            document.FileName = filename;
            document.Content=content.Replace("\r", " ").Replace("\n", " ").Replace("\r", " ").Trim();
            document.Metadata = file.Information.ToString();
            return document;
                }
        public static void downloadpdf(this IFormFile file)
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "storage");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var filePath = Path.Combine(folderPath, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            stream.Close();
            }

        }



    }
    //public class Document
    //{
    //    public string FileName { get; set; }
    //    public string Content { get; set; }
    //    public string Metadata { get; set; }
    //}
}
