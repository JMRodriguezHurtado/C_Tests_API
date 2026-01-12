namespace GSUPAXRADARCatalogs.Core.Services
{
    /// <summary>
    /// Encryption Class
    /// </summary>
    public static class Encryption
    {
        /// <summary>
        /// Método de encriptación
        /// </summary>
        /// <param name="cadena"></param>
        /// <returns></returns>
        public static string Codificar(string cadena)
        {
            string resultado = string.Empty;
            byte[] codificada = System.Text.Encoding.Unicode.GetBytes(cadena);
            resultado = Convert.ToBase64String(codificada);
            return resultado;
        }

        /// <summary>
        /// Método de desencriptación
        /// </summary>
        /// <param name="cadena"></param>
        /// <returns></returns>
        public static string Decodificar(this string cadena)
        {
            string result = string.Empty;
            byte[] decodificada = Convert.FromBase64String(cadena);
            result = System.Text.Encoding.Unicode.GetString(decodificada);
            return result;
        }
    }
}
