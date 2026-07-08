using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MonitoringSampahSmartCity.Models;

namespace MonitoringSampahSmartCity.Documents
{
    public class LaporanPengangkutanDocument : IDocument
    {
        private readonly List<RiwayatPengangkutan> _data;

        public LaporanPengangkutanDocument(List<RiwayatPengangkutan> data)
        {
            _data = data;
        }

        public DocumentMetadata GetMetadata()
            => DocumentMetadata.Default;

        [Obsolete]
        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);

                page.Margin(30);

                page.DefaultTextStyle(x =>
                    x.FontSize(11));

                page.Header().Element(ComposeHeader);

                page.Content().Column(col =>
                {
                    col.Item().PaddingTop(10);
                    col.Item().Element(ComposeSummary);

                    col.Item().PaddingTop(20);

                    col.Item().Element(ComposeContent);

                    col.Item().PaddingTop(40);

                    col.Item().AlignRight().Column(c =>
                    {
                        c.Item().Text("Mengetahui,");

                        c.Item().Text("Administrator Sistem");

                        c.Item().PaddingTop(45);

                        c.Item().LineHorizontal(1);

                        c.Item().AlignCenter()
                            .Text("(........................)");
                    });
                });

                page.Footer().Element(ComposeFooter);
            });
        }

        [Obsolete]
        private void ComposeHeader(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Column(col =>
{
    col.Item().AlignCenter()
        .Text("SMART CITY")
        .Bold()
        .FontSize(22);

    col.Item().AlignCenter()
        .Text("DINAS LINGKUNGAN HIDUP");

    col.Item().AlignCenter()
        .Text("SISTEM MONITORING SAMPAH");
});
            });
        }

        private void ComposeContent(IContainer container)
        {
            container.Column(column =>
            {

                column.Item().Text($"Tanggal Cetak : {DateTime.Now:dd MMMM yyyy HH:mm}");

                column.Item().PaddingBottom(15);

                column.Item().Table(table =>
                {

                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(30);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Text("No");
                        header.Cell().Element(CellStyle).Text("Tanggal");
                        header.Cell().Element(CellStyle).Text("Tempat Sampah");
                        header.Cell().Element(CellStyle).Text("Lokasi");
                        header.Cell().Element(CellStyle).Text("Petugas");
                        header.Cell().Element(CellStyle).Text("Volume");
                        header.Cell().Element(CellStyle).Text("Status");
                    });

                    int no = 1;

                    foreach (var item in _data)
                    {
                        table.Cell().Element(CellBody).Text(no++.ToString());

                        table.Cell().Element(CellBody)
                            .Text(item.TanggalAngkut.ToString("dd/MM/yyyy"));

                        table.Cell().Element(CellBody)
                            .Text(item.TempatSampah?.Nama);

                        table.Cell().Element(CellBody)
                            .Text(item.TempatSampah?.Lokasi);

                        table.Cell().Element(CellBody)
                            .Text(item.Petugas?.NamaPetugas);

                        table.Cell().Element(CellBody)
                            .Text(item.TempatSampah?.VolumeSaatIni + "%");

                        string status;

                        if (item.TempatSampah?.VolumeSaatIni >= 80)
                            status = "Prioritas";

                        else if (item.TempatSampah?.VolumeSaatIni >= 40)
                            status = "Sedang";

                        else
                            status = "Normal";
                        table.Cell().Element(CellBody)
                                            .Text(status);
                    }

                });

                column.Item().PaddingTop(20);

                column.Item().Text($"Total Pengangkutan : {_data.Count}")
                    .Bold();

            });
        }

        static IContainer CellStyle(IContainer container)
        {
            return container
                .Background(Colors.Blue.Medium)
                .Border(0)
                .Padding(5)
                .DefaultTextStyle(x => x.FontColor(Colors.White).Bold());
        }

        private IContainer CellBody(IContainer container)
        {
            return container
                .Border(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Padding(5);
        }

        private IContainer Card(IContainer container)
        {
            return container
                .Border(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Background(Colors.Grey.Lighten4)
                .Padding(15)
                .AlignCenter();
        }

        private void ComposeSummary(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Element(Card)
                    .Text($"Total Pengangkutan\n{_data.Count}");

                row.RelativeItem().Element(Card)
                    .Text($"Total Tempat Sampah\n{_data.Select(x => x.TempatSampahId).Distinct().Count()}");

                row.RelativeItem().Element(Card)
                    .Text($"Total Petugas\n{_data.Select(x => x.PetugasId).Distinct().Count()}");
            });
        }

        private IContainer HeaderCell(IContainer container)
        {
            return container
                .Background(Colors.Blue.Darken2)
                .Padding(6)
                .Border(1)
                .DefaultTextStyle(x => x
                    .FontColor(Colors.White)
                    .Bold());
        }

        private void ComposeFooter(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem()
                    .Text("Sistem Monitoring Sampah Smart City")
                    .FontSize(10);

                row.RelativeItem()
                    .AlignRight()
                    .Text(text =>
                    {
                        text.Span("Halaman ");

                        text.CurrentPageNumber();

                        text.Span(" / ");

                        text.TotalPages();
                    });
            });
        }
    }
}