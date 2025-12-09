using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace SistemaDeGestionDeCalidadRanchito
{
    public partial class FrmSecondPage : DevExpress.XtraEditors.XtraForm
    {
        public int P1, P2, P3, P4;
        private readonly string comentariosFolder;
        private readonly string comentariosFile;

        public FrmSecondPage(int p1, int p2, int p3, int p4)
        {
            InitializeComponent();
            P1 = p1;
            P2 = p2;
            P3 = p3;
            P4 = p4;

            comentariosFolder = Path.Combine(Application.StartupPath, "Comentarios");
            comentariosFile = Path.Combine(comentariosFolder, "comentarios.json");

            this.Load += FrmSecondPage_Load;
        }

        private void iniciarSesiónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            
        }

        private void FrmSecondPage_Load(object sender, EventArgs e)
        {
            AsignarValoresRadioGroup(radioGroup5);
            AsignarValoresRadioGroup(radioGroup6);
            AsignarValoresRadioGroup(radioGroup7);
           
        }

        



        private void AsignarValoresRadioGroup(DevExpress.XtraEditors.RadioGroup rg)
        {
            for (int i = 0; i < rg.Properties.Items.Count; i++)
            {
                rg.Properties.Items[i].Value = i + 1;
            }
        }

        private int ObtenerValorRadioGroup(RadioGroup grupo)
        {
            if (grupo.SelectedIndex == -1)
                return 0;

            return grupo.SelectedIndex + 1;
        }


        private void panelControl1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
      
                // 1. Validar que las preguntas 5, 6 y 7 estén contestadas
                if (radioGroup5.SelectedIndex == -1 ||
                    radioGroup6.SelectedIndex == -1 ||
                    radioGroup7.SelectedIndex == -1)
                {
                    XtraMessageBox.Show(
                        "Debe seleccionar una opción en todas las preguntas antes de continuar.",
                        "Campos incompletos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
                Encuesta encuesta = new Encuesta()
                {
                    P1 = P1,
                    P2 = P2,
                    P3 = P3,
                    P4 = P4,
                    P5 = ObtenerValorRadioGroup(radioGroup5),
                    P6 = ObtenerValorRadioGroup(radioGroup6),
                    P7 = ObtenerValorRadioGroup(radioGroup7)
                };

                GuardarRespuesta(encuesta);
                GuardarComentario(txtComentario.Text);
                this.Close();
            
        }
        private void GuardarComentario(string textoComentario)
        {
            if (string.IsNullOrWhiteSpace(textoComentario))
                return; // No guardamos comentarios vacíos

            // Asegurar carpeta
            Directory.CreateDirectory(comentariosFolder);

            List<ComentarioItem> listaComentarios;

            // Leer archivo si existe
            if (File.Exists(comentariosFile))
            {
                string json = File.ReadAllText(comentariosFile);
                listaComentarios = JsonSerializer.Deserialize<List<ComentarioItem>>(json)
                                  ?? new List<ComentarioItem>();
            }
            else
            {
                listaComentarios = new List<ComentarioItem>();
            }

            // Agregar al final 
            listaComentarios.Add(new ComentarioItem
            {
                Comentario = textoComentario
            });

            // Guardar de nuevo
            string nuevoJson = JsonSerializer.Serialize(
                listaComentarios,
                new JsonSerializerOptions { WriteIndented = true }
            );

            File.WriteAllText(comentariosFile, nuevoJson);
        }




        private void GuardarRespuesta(Encuesta enc)
               {
                    if (ObtenerValorRadioGroup(radioGroup5) == 0 ||
                        ObtenerValorRadioGroup(radioGroup6) == 0 ||
                        ObtenerValorRadioGroup(radioGroup7) == 0 )
                        
                    {
                         XtraMessageBox.Show("Debe seleccionar una opción en todas las preguntas antes de continuar.",
                                    "Campos incompletos",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                         return; // Detiene el avance
                    }

                       string path = "respuestas.json";
                    List<Encuesta> lista;

                    if (File.Exists(path))
                    {
                     string json = File.ReadAllText(path);
                        lista = JsonSerializer.Deserialize<List<Encuesta>>(json);
                    }
                    else
                    {
                        lista = new List<Encuesta>();
                    }


                    lista.Add(enc);
                     GuardarComentario(txtComentario.Text);

                    string nuevoJson = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(path, nuevoJson);
               }



        private void radioGroup1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void groupControl1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupControl6_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
