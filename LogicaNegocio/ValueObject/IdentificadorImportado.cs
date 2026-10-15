using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.ValueObject
{
    public enum TipoIdentificador { Ci, Telefono, Desconocido }

    public static class IdentificadorImportado
    {
        public static (TipoIdentificador Tipo, string Valor) Clasificar(string? raw)
        {
            var digitos = new string((raw ?? "").Where(char.IsDigit).ToArray());

            if (digitos.Length is 7 or 8 && EsCedulaValida(digitos))
                return (TipoIdentificador.Ci, digitos);

            if (digitos.Length >= 8)
                return (TipoIdentificador.Telefono, digitos);

            return (TipoIdentificador.Desconocido, digitos);
        }

        private static bool EsCedulaValida(string digitos)
        {
            if (digitos.Length == 7) digitos = "0" + digitos;

            int[] coef = { 2, 9, 8, 7, 6, 3, 4 };
            int suma = 0;
            for (int i = 0; i < 7; i++)
                suma += (digitos[i] - '0') * coef[i];

            return (10 - suma % 10) % 10 == digitos[7] - '0';
        }
    }
}
