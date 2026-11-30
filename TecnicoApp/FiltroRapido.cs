using System.Linq;
using System.Text;

namespace TecnicoApp
{
    internal static class FiltroRapido
    {
        internal static string Contiene(string texto, params string[] columnas)
        {
            texto = texto.Trim();
            if (texto.Length == 0) return "";

            var patron = new StringBuilder();
            foreach (char letra in texto)
            {
                switch (letra)
                {
                    case '\'': patron.Append("''"); break;
                    case '%': case '*': case '[': case ']':
                        patron.Append('[').Append(letra).Append(']');
                        break;
                    default: patron.Append(letra); break;
                }
            }

            return "(" + string.Join(" OR ", columnas.Select(columna =>
                "CONVERT([" + columna + "], 'System.String') LIKE '%" + patron + "%'")) + ")";
        }
    }
}
