namespace WebAPI_.Models.Common
{
    // Atributos de auditoría comunes para todas las entidades
    public abstract class AuditableEntity
    {
        // Fecha de creación (UTC)
        public DateTime CreatedAt { get; set; }

        // Usuario que creó el registro (Id de Identity)
        public string? CreatedBy { get; set; }

        // Fecha de última actualización (UTC)
        public DateTime UpdatedAt { get; set; }

        // Usuario que realizó la última actualización (Id de Identity)
        public string? UpdatedBy { get; set; }

        // Estado lógico del registro (Activo, Inactivo, Eliminado, etc.)
        public RecordStatus Status { get; set; }
    }
}
