namespace IVSoftware.OnePage.Portable.Common
{
    /// <summary>
    /// End User Developer contract violations.
    /// </summary>
    public class EUDContractException : InvalidOperationException
    {
        public EUDContractException(string message)
            : base(message) { }
    }
}
