using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GimnasioRoblesForm
{

    public partial class Form2 : Form
    {

        public Form2()
        {

            InitializeComponent();
        }
        //Declaracion de variables goblales
        private int id = 0;
        private int sl = 0;
        private int str = 0;
        private int gn = 0;
        private int resultados = 0;
        private string nomb = "";
        private string Mensualidades = "";
        private string Estratos = "";
        private string generos = "";

        //BOTON PARA CALCULAR RESPECTIVA MENSUALIDAD Y DESCUENTOS 
        private void button2_Click(object sender, EventArgs e)
        {
            Verificar();
            if (radioButton1.Checked == false && radioButton2.Checked == false)
            {
                MessageBox.Show("FALTA ELEGIR GENERO");
            }
            else
            {
                //INSTANCIA PARA LA OPERACION DE DATOS
                Calcular();
            }          
        }
        
        //BOTON PARA REGISTRAR DATOS EN FORMULARIO APARTE Y MOSTRAR RESULTADO 
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                //INSTANCIA del metodo para verificar datos sin completar
                Verificar();
                if (radioButton1.Checked == false && radioButton2.Checked == false)
                {
                    MessageBox.Show("FALTA ELEGIR GENERO");
                }
                else
                {
                    //INSTANCIA PARA REGISTRAR LOS DATOS INGRESADOS
                    REGISTRO();
                }
            }
            //condicional para capturar excepciones
            catch (Exception ex){ 
                MessageBox.Show("ADVERTENCIA"+ex.Message);
            }
        }
        //BOTON PARA TERMINAR LA EJECUCION DE LA APLICACION 
        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }


//---------------------------   METODOS   ----------------------------------------------------------------------------------------<<<<

        //METODO PARA VALIDAR LA EXISTENCIA DE DATOS SIN COMPLETAR
        public void Verificar(){
            if (textBox1.Text == "")
            {
                MessageBox.Show("FALTAN ID");
            }
            if (textBox2.Text == "")
            {
                MessageBox.Show("FALTAN NOMBRE");
                textBox2.Focus();
            }
            if (textBox3.Text == "")
            {
                MessageBox.Show("SUELDO EN 0");
                textBox2.Focus();
            }
            if (comboBox1.Text == "") {
                MessageBox.Show("ESTRATO EN 0");
                textBox2.Focus();
            };
        }

        //METODO PARA CALCULAR LOS DATOS INGRESADOS
        public void Calcular() {
            try
            {
                Verificar();

                //variables para convertir en valores numericos los datos ingresados en textBox
                id = int.Parse(textBox1.Text);
                sl = int.Parse(textBox3.Text);
                nomb = textBox2.Text.ToString();
                str = comboBox1.SelectedIndex;

                //variable y condicion para dar valor, depende a la eleccion del genero 1 masculino y 0 femenino
                gn = 0;
                if (radioButton1.Checked)
                {
                    gn = 1;
                }
                if (radioButton2.Checked)
                {
                    gn = 0;
                }

                //instancia del constructor 
                Gimnasio gmn = new Gimnasio(id, nomb, sl, str, gn);

                //Mensualidad a pagar dependiendo al salario
                Mensualidades = Convert.ToString(gmn.Mensualidad(sl));
                label9.Text = "$ " + Mensualidades;

                //descuentos  estrato 
                Estratos = Convert.ToString(gmn.Estrato(str));
                label8.Text = "$  " + Estratos;

                //descuentos  5% genero femenino 
                if (radioButton2.Checked)
                {
                    generos = Convert.ToString(gmn.DesctoGenero(1));
                    label10.Text = "$:  " + generos;
                }
                if (radioButton1.Checked)
                {
                    label10.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("TEXTO" + ex.Message);
            }
        }

        //METODO PARA REGISTRAR Y MOSTRAR LOS DATOS
        public void REGISTRO() {
            //variables para convertir a numericos los datos operables ingresados
            id = int.Parse(textBox1.Text);
            sl = int.Parse(textBox3.Text);
            str = comboBox1.SelectedIndex;

            //variable y condicion para dar valor depende a la eleccion del genero 1 masculino y 0 femenino
            int gen = 0;
            if (radioButton1.Checked)
            {
                gen = 1;
            }
            if (radioButton2.Checked)
            {
                gen = 0;
            }
            //instancia del constructor 
            Gimnasio gmn = new Gimnasio(id, textBox2.Text, sl, str, gen);

            //Operacion de resta de descuentos al valor de la mensualidad obtenido
            resultados = gmn.mensual - gmn.DesctoGenero(gen) - gmn.Estrato(str);

            //Instancia del formulario REPORTES donde se mostrara la informacion registrara
            Reporte rpt = new Reporte();
            
            //Todos los datos son provenientes del respectivo registro en le constructor y no del formulario
            rpt.label2.Text = "$:  " + resultados;
            rpt.label8.Text = gmn.ID.ToString();
            rpt.label9.Text = gmn.Nomb.ToString();
            rpt.label10.Text = gmn.sldo.ToString();
            rpt.label11.Text = comboBox1.Items[gmn.strato].ToString();
            rpt.label12.Text = gmn.genero;
           
            //Abre el formulario de reporte y esocnde el de registro
            rpt.Show();
            this.Hide();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }

}
