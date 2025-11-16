using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AngouriMath;

namespace _3ra_Desafio_2_Calculo_inf
{
    public class CalculadoraDeAreas
    {
        public double CalcularArea(ProblemaIntegral problema)
        {
            if (problema.Tipo == TipoCalculo.AreaBajoCurva)
            {
                return CalcularAreaBajoCurva(
                    problema.Funcion1,
                    problema.LimiteInferior,
                    problema.LimiteSuperior
                );
            }
            else // AreaEntreCurvas
            {
                return CalcularAreaEntreCurvas(
                    problema.Funcion1,
                    problema.Funcion2,
                    problema.LimiteInferior,
                    problema.LimiteSuperior
                );
            }
        }

        private double CalcularAreaBajoCurva(Entity f, double a, double b)
        {
            // Integral definida ∫ f(x) dx de a a b
            var integral = f.Integrate("x");
            var evaluadoB = integral.Substitute("x", b).EvalNumerical();
            var evaluadoA = integral.Substitute("x", a).EvalNumerical();

            return (double)(evaluadoB - evaluadoA).RealPart;
        }

        private double CalcularAreaEntreCurvas(Entity f, Entity g, double a, double b)
        {
            
            // área ≈ |∫(f(x) - g(x)) dx|
            var diferencia = f - g;
            var integral = diferencia.Integrate("x");
            var evaluadoB = integral.Substitute("x", b).EvalNumerical();
            var evaluadoA = integral.Substitute("x", a).EvalNumerical();

            return Math.Abs((double)(evaluadoB - evaluadoA).RealPart);
        }
    }
}
