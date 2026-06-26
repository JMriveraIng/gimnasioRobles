namespace GimnasioRoblesForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //BOTON  PARA VALIDAR CONTRASEÑA E INGRESO
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                //Instancia del formulairo a ejecutar y gestionar
                Form2 frm = new Form2();

                //validacion de que la clave sea la correcta 
                if (textBox1.Text == "123")
                {
                    //oculta esta ventana incial y abre el formulario de registro
                    this.Hide();
                    frm.Show();
                    frm.StartPosition = FormStartPosition.CenterParent;
                }
                else
                {
                    MessageBox.Show("CLAVE INCORRECTA");
                }
            }
            catch (Exception ex) {
                MessageBox.Show("no hay datos validos ");
            }
        }
    }
}