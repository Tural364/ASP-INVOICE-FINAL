using System.IO;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using WordDoc = DocumentFormat.OpenXml.Wordprocessing.Document;
using DocumentFormat.OpenXml.Wordprocessing;
using InvoiceManager.Models;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using static System.Net.Mime.MediaTypeNames;

namespace InvoiceManager.Services;

public class InvoicePdfService
{
    public byte[] GeneratePdf(Invoice invoice)
    {
        var document = QuestPDF.Fluent.Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);

                page.Header()
                    .Text($"Invoice #{invoice.Id}")
                    .FontSize(25)
                    .Bold();

                page.Content().Column(column =>
                {
                    column.Spacing(10);

                    column.Item().Text($"Start Date: {invoice.StartDate}");
                    column.Item().Text($"End Date: {invoice.EndDate}");
                    column.Item().Text($"Status: {invoice.Status}");
                    column.Item().Text($"Comment: {invoice.Comment}");

                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("Service").Bold();
                            header.Cell().Text("Quantity").Bold();
                            header.Cell().Text("Rate").Bold();
                            header.Cell().Text("Sum").Bold();
                        });

                        foreach (var row in invoice.Rows)
                        {
                            table.Cell().Text(row.Service);
                            table.Cell().Text(row.Quantity.ToString());
                            table.Cell().Text(row.Rate.ToString());
                            table.Cell().Text(row.Sum.ToString());
                        }
                    });

                    column.Item().Text($"Total: {invoice.TotalSum}")
                        .Bold()
                        .FontSize(16);
                });
            });
        });

        return document.GeneratePdf();
    }

    public byte[] GenerateDocx(Invoice invoice)
    {
        using var ms = new MemoryStream();
        using (var doc = WordprocessingDocument.Create(ms, WordprocessingDocumentType.Document, true))
        {
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new WordDoc();
            var body = mainPart.Document.AppendChild(new Body());

            body.AppendChild(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text($"Invoice #{invoice.Id}"))));
            body.AppendChild(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text($"Start Date: {invoice.StartDate}"))));
            body.AppendChild(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text($"End Date: {invoice.EndDate}"))));
            body.AppendChild(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text($"Status: {invoice.Status}"))));
            body.AppendChild(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text($"Comment: {invoice.Comment}"))));
            body.AppendChild(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text($"")))); 

            var table = new DocumentFormat.OpenXml.InkML.Table();
            var tableProps = new TableProperties(new TableBorders(
                new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 }
            ));
            table.AppendChild(tableProps);

            var headerRow = new TableRow();
            headerRow.Append(
                new TableCell(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text("Service")))),
                new TableCell(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text("Quantity")))),
                new TableCell(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text("Rate")))),
                new TableCell(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text("Sum"))))
            );
            table.AppendChild(headerRow);

            foreach (var row in invoice.Rows)
            {
                var tr = new TableRow();
                tr.Append(
                    new TableCell(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text(row.Service)))),
                    new TableCell(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text(row.Quantity.ToString())))),
                    new TableCell(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text(row.Rate.ToString())))),
                    new TableCell(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text(row.Sum.ToString()))))
                );
                table.AppendChild(tr);
            }

            var totalRow = new TableRow();
            totalRow.Append(
                new TableCell(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text("Total")))),
                new TableCell(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text("")))),
                new TableCell(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text("")))),
                new TableCell(new Paragraph(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text(invoice.TotalSum.ToString()))))
            );
            table.AppendChild(totalRow);

            body.AppendChild(table);
        }

        return ms.ToArray();
    }
}