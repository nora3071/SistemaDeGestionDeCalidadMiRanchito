    using DevExpress.AIIntegration.Generation.Internal;
    using DevExpress.XtraEditors;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;
    using System.IO;
    using System.Text.Json;

    namespace SistemaDeGestionDeCalidadRanchito
    {
        public partial class Form1 : DevExpress.XtraEditors.XtraForm
        {
            Form2 ventana = new Form2();
            public Form1()
            {
                InitializeComponent();
            
            }

            private void Form1_Load(object sender, EventArgs e)
            {
                AsignarValoresRadioGroup(radioGroup1);
                AsignarValoresRadioGroup(radioGroup2);
                AsignarValoresRadioGroup(radioGroup3);
                AsignarValoresRadioGroup(radioGroup4);
            }

            private void AsignarValoresRadioGroup(RadioGroup rg)
            {
                for (int i = 0; i < rg.Properties.Items.Count; i++)
                    rg.Properties.Items[i].Value = i + 1;
            }



            private int ObtenerValorRadioGroup(RadioGroup grupo)
            {
                if (grupo.SelectedIndex == -1)
                    return 0;                 // sin respuesta

                return grupo.SelectedIndex + 1; // 1..5
            }





            private void btnAbrir_Click(object sender, EventArgs e)
            {
                ventana.Visible = true;
            }

            private void metroLabel1_Click(object sender, EventArgs e)
            {

            }

            private void airButton1_Click(object sender, EventArgs e)
            {

            }

            private void tabPane1_Click(object sender, EventArgs e)
            {

            }

            private void pictureBox1_Click(object sender, EventArgs e)
            {

            }

            private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
            {

            }

        

            private void checkedListBox2_SelectedIndexChanged(object sender, EventArgs e)
            {

            }

            private void panelControl1_Paint(object sender, PaintEventArgs e)
            {

            }

            private void radioGroup1_SelectedIndexChanged(object sender, EventArgs e)
            {
            
            }

            private void iniciarSesiónToolStripMenuItem_Click(object sender, EventArgs e)
            {
                Form2 form2 = new Form2();
                form2.Show();
                
            }

            private void groupBox1_Enter(object sender, EventArgs e)
            {

            }


            private void btnSiguiente_Click(object sender, EventArgs e)
            {
                // 1. Validar que las 4 preguntas tengan algo seleccionado
                if (radioGroup1.SelectedIndex == -1 ||
                    radioGroup2.SelectedIndex == -1 ||
                    radioGroup3.SelectedIndex == -1 ||
                    radioGroup4.SelectedIndex == -1)
                {
                    XtraMessageBox.Show(
                        "Debe seleccionar una opción en todas las preguntas antes de continuar.",
                        "Campos incompletos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // 2. Obtener valores numéricos
                int p1 = ObtenerValorRadioGroup(radioGroup1);
                int p2 = ObtenerValorRadioGroup(radioGroup2);
                int p3 = ObtenerValorRadioGroup(radioGroup3);
                int p4 = ObtenerValorRadioGroup(radioGroup4);

                // 3. Crear FrmSecondPage ***PASANDO LOS VALORES***
                FrmSecondPage f2 = new FrmSecondPage(p1, p2, p3, p4);
                f2.Show();
                this.Hide();   
            }







            private void panelControl2_Paint(object sender, PaintEventArgs e)
            {

            }

            private void panelControl2_Paint_1(object sender, PaintEventArgs e)
            {
           
            }

            private void panelControl1_Paint_1(object sender, PaintEventArgs e)
            {

            }

            private void panel1_Paint(object sender, PaintEventArgs e)
            {

            }

            private void groupControl1_Paint(object sender, PaintEventArgs e)
            {

            }

            private void groupControl4_Paint(object sender, PaintEventArgs e)
            {

            }

            private void encuestaToolStripMenuItem_Click(object sender, EventArgs e)
            {

            }
        }
    }
