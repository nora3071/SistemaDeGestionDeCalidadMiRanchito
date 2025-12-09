using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Windows.Forms.DataVisualization.Charting;
using iTextSharp.text;
using iTextSharp.text.pdf;



namespace SistemaDeGestionDeCalidadRanchito
{
    public partial class Form3 : DevExpress.XtraEditors.XtraForm
    {
        private readonly string comentariosFolder;
        private readonly string comentariosFile;

        private string rutaJson = "respuestas.json";
        public Form3()
        {
            InitializeComponent();
            comentariosFolder = Path.Combine(Application.StartupPath, "Comentarios");
            comentariosFile = Path.Combine(comentariosFolder, "comentarios.json");
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            // 1. Verificar que exista el archivo
            if (!File.Exists(rutaJson))
            {
                MessageBox.Show("No se encontró respuestas.json", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Leer el contenido del JSON
            string json = File.ReadAllText(rutaJson);

            if (string.IsNullOrWhiteSpace(json) || json.Trim() == "[]")
            {
                MessageBox.Show("No hay respuestas registradas en el archivo JSON.",
                                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 3. Deserializar a una lista de Encuesta
            List<Encuesta> encuestas;
            try
            {
                encuestas = JsonSerializer.Deserialize<List<Encuesta>>(json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer el JSON: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (encuestas == null || encuestas.Count == 0)
            {
                MessageBox.Show("No hay respuestas registradas.", "Información",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // ========================================================
            // 4. CONTAR FRECUENCIAS POR VALOR (1–5) PARA CADA PREGUNTA
            // ========================================================
            int numPreguntas = 7;
            int numValores = 5; // valores posibles: 1, 2, 3, 4, 5

            // conteo[pregunta, valor-1] -> cuántas veces se marcó ese valor en esa pregunta
            int[,] conteo = new int[numPreguntas, numValores];

            foreach (var e1 in encuestas)
            {
                int[] vals = { e1.P1, e1.P2, e1.P3, e1.P4, e1.P5, e1.P6, e1.P7 };

                for (int i = 0; i < numPreguntas; i++)
                {
                    int v = vals[i];

                    // ignoramos ceros (0 = sin respuesta)
                    if (v >= 1 && v <= 5)
                    {
                        conteo[i, v - 1]++;
                    }
                }
            }

            //  Crear Gráfico
            chartResultados.Series.Clear();
            chartResultados.ChartAreas.Clear();
            chartResultados.Titles.Clear();

            ChartArea area = new ChartArea("Area1");
            area.AxisX.Title = "Preguntas";
            area.AxisY.Title = "Cantidad de respuestas";
            area.AxisY.Minimum = 0;
            area.AxisY.Interval = 1; // para que se vean bien los pasos enteros
            chartResultados.ChartAreas.Add(area);

            string[] labelsPreguntas = { "P1", "P2", "P3", "P4", "P5", "P6", "P7" };

            // Creamos 5 series: una para cada valor de respuesta (1–5)
            for (int valor = 1; valor <= numValores; valor++)
            {
                Series serie = new Series($"Valor {valor}");
                serie.ChartType = SeriesChartType.Column;
                serie.IsValueShownAsLabel = true; // muestra el número arriba de la barra

                for (int preg = 0; preg < numPreguntas; preg++)
                {
                    int cantidad = conteo[preg, valor - 1];
                    serie.Points.AddXY(labelsPreguntas[preg], cantidad);
                }

                chartResultados.Series.Add(serie);
            }

            // 6. Título con la fecha del día
            chartResultados.Titles.Add($"Reporte generado el {DateTime.Now:dd/MM/yyyy}");

        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            string ruta = "respuestas.json";

            // 1. Si el archivo existe, lo sobreescribimos con una lista vacía
            if (File.Exists(ruta))
            {
                File.WriteAllText(ruta, "[]");
            }
        }

        private void chartResultados_Click(object sender, EventArgs e)
        {

        }

        private void btnVerComentarios_Click(object sender, EventArgs e)
        {
            

            if (!File.Exists(comentariosFile))
            {
                MessageBox.Show("Todavía no hay comentarios guardados (no existe el archivo).");
                return;
            }

            string json = File.ReadAllText(comentariosFile);
            var lista = JsonSerializer.Deserialize<List<ComentarioItem>>(json)
                        ?? new List<ComentarioItem>();

            if (lista.Count == 0)
            {
                MessageBox.Show("El archivo existe, pero la lista está vacía.");
                return;
            }

            Form frm = new Form();
            frm.Text = "Comentarios";
            frm.Width = 500;
            frm.Height = 400;

            ListBox lst = new ListBox();
            lst.Dock = DockStyle.Fill;

            foreach (var item in lista)
            {
                lst.Items.Add(item.Comentario);
            }

            frm.Controls.Add(lst);
            frm.ShowDialog();
        }

        
        private void btnExportarPdf_Click(object sender, EventArgs e)
        {
            // 1. Elegir dónde guardar el PDF
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF files (*.pdf)|*.pdf";
                sfd.Title = "Guardar reporte en PDF";
                sfd.FileName = "ReporteEncuesta.pdf";

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                string pdfPath = sfd.FileName;

                try
                {
                    // 2. Cargar comentarios desde el JSON
                    List<ComentarioItem> comentarios = new List<ComentarioItem>();

                    if (File.Exists(comentariosFile))
                    {
                        string json = File.ReadAllText(comentariosFile);
                        comentarios = JsonSerializer.Deserialize<List<ComentarioItem>>(json)
                                      ?? new List<ComentarioItem>();
                    }

                    // 3. Crear el documento PDF
                    using (FileStream fs = new FileStream(pdfPath, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        Document doc = new Document(PageSize.A4, 40, 40, 40, 40); // márgenes
                        PdfWriter writer = PdfWriter.GetInstance(doc, fs);
                        doc.Open();

                        // 4. Título
                        var titulo = new Paragraph("Reporte de Encuestas\n\n",
                            FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18));
                        titulo.Alignment = Element.ALIGN_CENTER;
                        doc.Add(titulo);

                        // 5. Exportar el gráfico del Chart como imagen y meterlo al PDF
                        using (MemoryStream ms = new MemoryStream())
                        {
                            // 👉 Asegúrate que el nombre del control es chart1 (sino cambia aquí)
                            chartResultados.SaveImage(ms, ChartImageFormat.Png);
                            iTextSharp.text.Image chartImage = iTextSharp.text.Image.GetInstance(ms.ToArray());
                            chartImage.Alignment = Element.ALIGN_CENTER;

                            // Ajustar tamaño si está muy grande
                            chartImage.ScaleToFit(500f, 300f);

                            doc.Add(chartImage);
                        }

                        doc.Add(new Paragraph("\n")); // espacio

                        // 6. Agregar sección de comentarios
                        var subtitulo = new Paragraph("Comentarios de los participantes\n\n",
                            FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14));
                        doc.Add(subtitulo);

                        if (comentarios.Count == 0)
                        {
                            doc.Add(new Paragraph("No hay comentarios registrados.\n"));
                        }
                        else
                        {
                            foreach (var c in comentarios)
                            {
                                // cada comentario como un bullet
                                Paragraph p = new Paragraph("• " + c.Comentario + "\n",
                                    FontFactory.GetFont(FontFactory.HELVETICA, 11));
                                doc.Add(p);
                            }
                        }

                        doc.Close();
                        writer.Close();
                    }

                    MessageBox.Show("PDF generado correctamente en:\n" + pdfPath,
                                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al generar el PDF:\n" + ex.Message,
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }

}
