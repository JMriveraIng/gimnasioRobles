using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GimnasioRoblesForm
{
    internal class Gimnasio
    {
        //CREACION DE ATRIBROS
      
        public int ID = 0;
        public string Nomb = "";
        public int sldo = 0;
        public int strato=0;
        public int mensual = 0;
        public int genero1 = 0;
        public string genero = "";
        public int Dsctoestrato = 0;
        public int DsctoGenero = 0;

        //EL CONSTRUCTOR QUE OBTENDRA LOS DATOS REGISTRADOS
        public Gimnasio(int id, string nmb, int sl, int st,int gen1) {
            this.ID = id;
            this.Nomb = nmb;
            this.sldo = sl;
            this.strato = st;
            this.genero = DefinirGenero(gen1);
            this.genero1= gen1;
            this.mensual = Mensualidad(sldo);
            this.Dsctoestrato = Estrato(strato);
            this.DsctoGenero = DesctoGenero(gen1);
        }


        //FUNCION PARA CALCULAR EL VALOR A PAGAR DE MENSUALIDAD
        public int Mensualidad(int sla) {
            int mns = 0;
            if (sla < 1000000)
            {
                MessageBox.Show("SALARIO DEBE SER SUPERIOR O IGUAL A 1.000.000");
            }
            if (sla >= 1000000 && sla <= 1999999) {
                mns = 40000;
              
            }
            if (sla >= 2000000 && sla <= 5000000){ 
                mns = 60000;
            };
            if (sla > 5000000) {
                mns = 80000;
            };
            return mns;
        }
        //FUNCION PARA CALCULAR EL DESCUENTO POR ESTRATO
        public int Estrato(int es) {
            int est = 0;
           
            if (es==0 || es==1) {
              est=this.mensual * 20 / 100;
                
            }
            if (es == 2 || es== 3)
            {
                est = this.mensual * 15 / 100;
            }
            if (es == 4 || es==5)
            {
                est = this.mensual * 10 / 100;
            }
            return est;
        }
        //FUNCION PARA DEFINIR EN PALABRAS EL GENERO ELEGIDO
        public string DefinirGenero( int sx) {
             
            if (sx==1) {
              this.genero = "MASCULINO";
            }
            if (sx == 0)
            {
               this.genero = "FEMENINO";
            }
            return this.genero;
        }

        //FUNCION PARA CALCULAR EL RESPECTIVO DESCUENTO A MUJERES
        public int DesctoGenero(int gn) {
            int sx = 0;
            if (gn == 1) {
                sx = this.mensual * 5 / 100;
                
            }
            return sx;
        }
    }
}
