namespace DataCore
{
    /// <summary>
    /// Representa la entidad fundamental de datos dentro del sistema DataCore.
    /// </summary>
    public class RegistroDatos
    {
        /// <summary>
        /// Obtiene o establece la clave primaria única del registro.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre o descripción asociada al registro.
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// Obtiene o establece el valor numérico o métrica del registro.
        /// </summary>
        public double Valor { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="RegistroDatos"/>.
        /// </summary>
        /// <param name="id">Identificador único.</param>
        /// <param name="nombre">Nombre o etiqueta.</param>
        /// <param name="valor">Valor numérico asociado.</param>
        public RegistroDatos(int id, string nombre, double valor)
        {
            Id = id;
            Nombre = nombre;
            Valor = valor;
        }

        /// <summary>
        /// Devuelve una representación en formato texto del registro.
        /// </summary>
        public override string ToString()
        {
            return $"[ID: {Id} | Nombre: {Nombre} | Valor: {Valor:C}]";
        }
    }
}
