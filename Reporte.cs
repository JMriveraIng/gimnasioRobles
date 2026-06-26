using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GimnasioRoblesForm
{
    public partial class Reporte : Form
    {
        public Reporte()
        {
            InitializeComponent();
        }

            //BOTON PARA VOLVER A REGISTRAR OTRO CLIENTE
        private void button1_Click(object sender, EventArgs e)
        {
            //INSTANCIA DEL FORMULARIO 2 Y OCULTAR REPORTE
            Form2 frm2 = new Form2();
            frm2.Show();
            this.Hide();

        }
    }
}
