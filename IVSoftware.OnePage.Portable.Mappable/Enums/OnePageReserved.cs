using IVSoftware.OnePage.Portable.Mappable.Attributes;

namespace IVSoftware.OnePage.Portable.Mappable.Enums
{
    public enum OnePageReserved
    {
        [OnePageIgnore]
        DefaultId = -1,

        /// <summary>
        /// Signals that a OnePage component is present in the declarative model but is 
        /// deliberately deferring self-discovery and automatic promotion.
        /// 
        /// This is typically used in aggregate controls—like composite decks or stacks—
        /// where child components must be provisioned in a coordinated order before any 
        /// of them triggers full instantiation or UI promotion.
        /// 
        /// Unlike <see cref="DefaultId"/>, this is not an unspecified or fallback value. 
        /// It explicitly conveys: “this component is waiting for controlled initialization.”
        /// </summary>

        [OnePageIgnore]
        Uninitialized = -2,
    }
}
