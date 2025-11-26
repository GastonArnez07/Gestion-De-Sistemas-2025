namespace WebAPI_.Models.Common
{
    // Sexo de la persona
    public enum Gender
    {
        Male = 1,   // Masculino
        Female = 2, // Femenino
        Other = 3   // Otro
    }

    // Estado lógico del registro (para auditoría)
    public enum RecordStatus
    {
        Active = 1,    // Activo
        Inactive = 2,  // Inactivo
        Deleted = 3    // Eliminado lógicamente
    }
}
