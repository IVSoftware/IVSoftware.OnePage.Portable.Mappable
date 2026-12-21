using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Mappable;

namespace IVSoftware.OnePage.SnippetVerification;

/// <summary>
/// Verifies generated canonical snippets through real portable construction and shared MAUI helpers.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; bounded expansion witness outside the unit-test suite.
/// - No native handler, window, physical input or application data is used.
/// </remarks>
internal static class Nemesis_SnippetChecks
{
    private enum Identity { Headless }

    public static void Main()
    {
        var portableFirst = new OPScaffoldProbeImpl();
        Require(portableFirst.PlatformContext is OPScaffoldProbe, "Portable-first discovery did not realize the public native candidate.");
        var platform = (OPScaffoldProbe)portableFirst.PlatformContext!;
        CheckPair(portableFirst, platform);
        Console.WriteLine("PASS portable-first: one retained pair and bound attribute.");

        var nativeFirst = new OPScaffoldProbe();
        CheckPair(nativeFirst.PortableContext, nativeFirst);
        Require(!ReferenceEquals(nativeFirst.PortableContext, portableFirst), "Independent constructions shared an owner.");
        Console.WriteLine("PASS native-first: independent portable owner.");

        var businessModel = new object();
        nativeFirst.BindingContext = businessModel;
        Require(ReferenceEquals(businessModel, nativeFirst.BindingContext), "Framework wiring replaced the application's BindingContext.");
        Console.WriteLine("PASS application BindingContext remains independent.");

        var headless = new OPHeadlessProbeImpl();
        Require(headless.PlatformContext is null, "Headless contract unexpectedly acquired a platform peer.");
        var node = headless.XOP;
        var binding = headless.ReverseLookupXBA();
        var parent = new XElement("scope");
        headless.OnePageId = Identity.Headless;
        headless.PXOP = parent;
        Require(ReferenceEquals(node, headless.XOP) && ReferenceEquals(node.Parent, parent), "Admission did not retain the original node.");
        Require(binding is not null && ReferenceEquals(binding, headless.ReverseLookupXBA()) && ReferenceEquals(binding.Tag, headless), "Headless binding identity was lost.");
        Require(ReferenceEquals(headless.PortableContext, headless), "Headless portable ownership changed.");
        Console.WriteLine("PASS headless: declared identity and original node/binding survive admission.");
    }

    private static void CheckPair(OPScaffoldProbeImpl portable, OPScaffoldProbe native)
    {
        Require(ReferenceEquals(portable, native.PortableContext), "Native peer did not retain the supplied portable instance.");
        Require(ReferenceEquals(native, portable.PlatformContext), "Reciprocal attachment did not retain the native endpoint.");
        Require(ReferenceEquals(portable.XOP, native.XOP), "Peers do not share the canonical XOP.");
        var binding = portable.ReverseLookupXBA();
        Require(binding is not null && ReferenceEquals(binding, native.ReverseLookupXBA()), "Peers do not expose the same XBA.");
        Require(ReferenceEquals(native, binding?.Tag), "Provisioning did not expose the platform peer through the retained XBA.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
