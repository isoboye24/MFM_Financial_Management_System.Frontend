namespace MFMFMSF.Core.Models.Scripture
{
    public class ScriptureDTO
    {
        public Guid Id { get; set; }
        public string ScriptureText { get; set; } = string.Empty;
        public string ScriptureReference { get; set; } = string.Empty;
    }
}
