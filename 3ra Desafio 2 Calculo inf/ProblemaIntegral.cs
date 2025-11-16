using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AngouriMath;

namespace _3ra_Desafio_2_Calculo_inf
{
    public class ProblemaIntegral
    {
        public Entity Funcion1 { get; }
        public Entity Funcion2 { get; }
        public double LimiteInferior { get; }
        public double LimiteSuperior { get; }
        public TipoCalculo Tipo { get; }

        public bool TieneSegundaFuncion => Funcion2 != null;

        // Constructor para área bajo una curva
        public ProblemaIntegral(Entity funcion1, double limiteInferior, double limiteSuperior)
        {
            Funcion1 = funcion1;
            LimiteInferior = limiteInferior;
            LimiteSuperior = limiteSuperior;
            Tipo = TipoCalculo.AreaBajoCurva;
        }

        // Constructor para área entre dos curvas
        public ProblemaIntegral(Entity funcion1, Entity funcion2,
                                double limiteInferior, double limiteSuperior)
        {
            Funcion1 = funcion1;
            Funcion2 = funcion2;
            LimiteInferior = limiteInferior;
            LimiteSuperior = limiteSuperior;
            Tipo = TipoCalculo.AreaEntreCurvas;
        }
    }
}
