using System;

namespace TecnicoApp
{
    internal static class ImporteEnLetras
    {
        private static readonly string[] Unidades =
        {
            "CERO", "UN", "DOS", "TRES", "CUATRO", "CINCO", "SEIS", "SIETE", "OCHO", "NUEVE",
            "DIEZ", "ONCE", "DOCE", "TRECE", "CATORCE", "QUINCE", "DIECISÉIS", "DIECISIETE",
            "DIECIOCHO", "DIECINUEVE", "VEINTE", "VEINTIÚN", "VEINTIDÓS", "VEINTITRÉS",
            "VEINTICUATRO", "VEINTICINCO", "VEINTISÉIS", "VEINTISIETE", "VEINTIOCHO", "VEINTINUEVE"
        };
        private static readonly string[] Decenas =
            { "", "", "", "TREINTA", "CUARENTA", "CINCUENTA", "SESENTA", "SETENTA", "OCHENTA", "NOVENTA" };
        private static readonly string[] Centenas =
            { "", "CIENTO", "DOSCIENTOS", "TRESCIENTOS", "CUATROCIENTOS", "QUINIENTOS", "SEISCIENTOS", "SETECIENTOS", "OCHOCIENTOS", "NOVECIENTOS" };

        public static string Soles(decimal importe)
        {
            decimal redondeado = Math.Abs(decimal.Round(importe, 2, MidpointRounding.AwayFromZero));
            long entero = (long)redondeado;
            int centimos = (int)((redondeado - entero) * 100);
            string unidad = entero == 1 ? " SOL" : entero > 0 && entero % 1000000 == 0 ? " DE SOLES" : " SOLES";
            return (importe < 0 && redondeado != 0 ? "MENOS " : "") + Numero(entero) + unidad + " CON " + centimos.ToString("00") + "/100";
        }

        private static string Numero(long n)
        {
            if (n < 30) return Unidades[(int)n];
            if (n < 100) return Decenas[(int)(n / 10)] + (n % 10 == 0 ? "" : " Y " + Numero(n % 10));
            if (n == 100) return "CIEN";
            if (n < 1000) return Centenas[(int)(n / 100)] + Resto(n, 100);
            if (n < 1000000)
                return (n < 2000 ? "MIL" : Numero(n / 1000) + " MIL") + Resto(n, 1000);
            if (n < 1000000000000L)
                return (n < 2000000 ? "UN MILLÓN" : Numero(n / 1000000) + " MILLONES") + Resto(n, 1000000);
            return (n < 2000000000000L ? "UN BILLÓN" : Numero(n / 1000000000000L) + " BILLONES") + Resto(n, 1000000000000L);
        }

        private static string Resto(long n, long divisor)
        {
            return n % divisor == 0 ? "" : " " + Numero(n % divisor);
        }
    }
}
