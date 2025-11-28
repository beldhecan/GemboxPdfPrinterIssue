using GemBox.Pdf;

ComponentInfo.SetLicense("LICENSE-KEY");

var printer = "Microsoft Print to PDF";

using var document = PdfDocument.Load("/file.pdf", new PdfLoadOptions { ReadOnly = true });

document.Print(printer, new PrintOptions
{
    CopyCount = 1
});

document.Save("/saved.pdf");