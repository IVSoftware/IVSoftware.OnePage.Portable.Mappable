using System.Collections.Immutable;
using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Mappable.Analyzers;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

[assembly: DoNotParallelize]

namespace IVSoftware.OnePage.Portable.Mappable.Analyzers.Tests;

[TestClass]
public sealed class InterfaceOnlyTests
{
    private const string Prelude = """
        #nullable enable
        using System;
        using System.Collections.Generic;
        using IVSoftware.OnePage.Portable.Interface.Mappable;
        using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
        using IVSoftware.OnePage.Portable.Mappable;
        public interface IProbe : IOnePageMappable { }
        public class Concrete : OPMappableImpl, IProbe { }
        public abstract class Abstract : Concrete { }
        public static class Api
        {
            public static T Echo<[InterfaceOnly] T>(T value) => value;
            public static T Plain<T>(T value) => value;
        }
        """;

    private static readonly ImmutableArray<MetadataReference> References = BuildReferences();

    private static ImmutableArray<MetadataReference> BuildReferences()
    {
        var paths = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
            .Concat(new[] { typeof(IOnePageMappable).Assembly.Location, typeof(OPMappableImpl).Assembly.Location })
            .Distinct(StringComparer.OrdinalIgnoreCase);
        return paths.Select(path => (MetadataReference)MetadataReference.CreateFromFile(path)).ToImmutableArray();
    }

    [DataTestMethod]
    [DataRow("class Calls { void Run(IProbe x) { Api.Echo<IProbe>(x); } }", 0)]
    [DataRow("class Calls { void Run(IProbe x) { Api.Echo(x); } }", 0)]
    [DataRow("class Calls { void Run(Concrete x) { Api.Echo<IProbe>(x); } }", 0)]
    [DataRow("class Calls { void Run(IProbe? x) { Api.Echo<IProbe?>(x); } }", 0)]
    [DataRow("class Calls { void Run(IEnumerable<int> x) { Api.Echo(x); } }", 0)]
    [DataRow("class Calls { void Run(Concrete x) { Api.Echo<Concrete>(x); } }", 1)]
    [DataRow("class Calls { void Run(Concrete x) { Api.Echo(x); } }", 1)]
    [DataRow("class Calls { IProbe Run(Concrete x) => (IProbe)Api.Echo(x); }", 1)]
    [DataRow("class Calls { void Run(Abstract x) { Api.Echo(x); } }", 1)]
    [DataRow("class Calls { void Run() { Api.Echo(1); } }", 1)]
    [DataRow("class Calls { void Run() { Api.Echo(DayOfWeek.Friday); } }", 1)]
    [DataRow("class Calls { void Run() { Api.Echo<Action>(() => { }); } }", 1)]
    [DataRow("class Calls { void Run() { Api.Echo(new int[0]); } }", 1)]
    [DataRow("class Calls { void Run() { Api.Echo<int?>(null); } }", 1)]
    [DataRow("class Calls { void Run() { Api.Echo<dynamic>(null!); } }", 1)]
    [DataRow("class Calls { T Run<[InterfaceOnly] T>(T x) => Api.Echo(x); }", 0)]
    [DataRow("class Calls { T Run<T>(T x) where T : IProbe => Api.Echo(x); }", 1)]
    [DataRow("class Calls { T Run<T>(T x) => Api.Echo(x); }", 1)]
    [DataRow("class Calls { void Run() { Func<Concrete, Concrete> f = Api.Echo<Concrete>; } }", 1)]
    [DataRow("class Calls { void Run() { Func<Concrete, Concrete> f = Api.Echo; } }", 1)]
    [DataRow("class Calls { void Run() { Func<IProbe, IProbe> f = Api.Echo; } }", 0)]
    [DataRow("class Calls { void Run(Concrete x) { Api.Plain(x); } }", 0)]
    [DataRow("class Calls { string Name => nameof(Api.Echo); }", 0)]
    [DataRow("class Box<[InterfaceOnly] T> { public T Run(T x) => Api.Echo(x); } class Calls { Box<Concrete>? box; }", 1)]
    [DataRow("class Box<[InterfaceOnly] T> { public T Run(T x) => Api.Echo(x); } class Calls { Box<IProbe>? box; }", 0)]
    [DataRow("class Box<[InterfaceOnly] T> { public static void Run() { } } class Calls { void Run() { Box<Concrete>.Run(); } }", 1)]
    [DataRow("class Calls { void Run(IProbe x) { x.AsTolerantPlatformContext(); x.AsInsistentPlatformContext(); } }", 0)]
    [DataRow("class Calls { void Run(Concrete x) { x.AsTolerantPlatformContext<IProbe>(); x.AsInsistentPlatformContext<IProbe>(); } }", 0)]
    [DataRow("class Calls { void Run(Concrete x) { x.AsTolerantPlatformContext(); x.AsInsistentPlatformContext(); } }", 2)]
    [DataRow("class Calls { void Run(Concrete x) { PortableFrameworkExtensions.AsTolerantPlatformContext(x); } }", 1)]
    [DataRow("class Calls { T Run<[InterfaceOnly] T>(T x) where T : IOnePageMappable => x.AsInsistentPlatformContext(); }", 0)]
    public async Task ChecksResolvedArgumentsAndForwarding(string source, int expected)
    {
        var compilation = Compile(Prelude + "\n" + source);
        AssertNoCompilerErrors(compilation);
        var diagnostics = await Analyze(compilation);
        Assert.AreEqual(expected, diagnostics.Length, string.Join("\n", diagnostics));
        foreach (var diagnostic in diagnostics)
        {
            Assert.AreEqual(InterfaceOnlyAnalyzer.DiagnosticId, diagnostic.Id);
            Assert.AreEqual(DiagnosticSeverity.Error, diagnostic.Severity);
            Assert.IsTrue(diagnostic.Location.IsInSource);
        }
    }

    [TestMethod]
    public async Task UnresolvedCompilerErrorDoesNotProduceDuplicateAnalyzerError()
    {
        var compilation = Compile(Prelude + "class Calls { void Run() { Api.Echo<Missing>(null!); } }");
        Assert.IsTrue(compilation.GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error));
        Assert.AreEqual(0, (await Analyze(compilation)).Length);
    }

    [TestMethod]
    public async Task AnotherAttributeWithSameShortNameIsNotRecognized()
    {
        var compilation = Compile(Prelude + """
            namespace Other { [AttributeUsage(AttributeTargets.GenericParameter)] public sealed class InterfaceOnlyAttribute : Attribute { } }
            class Calls { T Forward<[Other.InterfaceOnly] T>(T x) => Api.Echo(x); }
            """);
        AssertNoCompilerErrors(compilation);
        Assert.AreEqual(1, (await Analyze(compilation)).Length);
    }

    [TestMethod]
    public async Task GeneratedCallSitesPreserveTheContract()
    {
        var compilation = Compile(Prelude + "class Calls { void Run(Concrete x) { Api.Echo(x); } }", "Calls.g.cs");
        AssertNoCompilerErrors(compilation);
        Assert.AreEqual(1, (await Analyze(compilation)).Length);
    }

    [TestMethod]
    public async Task MarkerMustPropagateAcrossEveryForwardingBoundary()
    {
        var compilation = Compile(Prelude + """
            class Calls
            {
                T Inner<[InterfaceOnly] T>(T x) => Api.Echo(x);
                T Outer<T>(T x) where T : IProbe => Inner(x);
            }
            """);
        AssertNoCompilerErrors(compilation);
        Assert.AreEqual(1, (await Analyze(compilation)).Length);
    }

    [TestMethod]
    public void BothRealMethodsRetainMarkerInCompiledMetadata()
    {
        foreach (var name in new[] { "AsTolerantPlatformContext", "AsInsistentPlatformContext" })
        {
            var method = typeof(PortableFrameworkExtensions).GetMethod(name)!;
            var parameter = method.GetGenericArguments().Single();
            Assert.IsTrue(parameter.IsDefined(typeof(InterfaceOnlyAttribute), false), name);
        }
    }

    [TestMethod]
    public void PreferredPlatformAndAttachedPairPreserveIdentity()
    {
        var portable = new PortableEndpoint();
        var platform = new PlatformEndpoint { PortableContext = portable };
        portable.PlatformContext = platform;
        IOnePageMappable original = portable;
        var node = original.XOP;
        Assert.AreSame(platform, original.AsTolerantPlatformContext());
        Assert.AreSame(platform, original.AsInsistentPlatformContext());
        IOnePageMappable preferred = platform;
        Assert.AreSame(platform, preferred.AsTolerantPlatformContext());
        Assert.AreSame(platform, preferred.AsInsistentPlatformContext());
        Assert.AreSame(platform, portable.PlatformContext);
        Assert.AreSame(portable, platform.PortableContext);
        Assert.AreSame(node, portable.XOP);
    }

    [TestMethod]
    public void TolerantHeadlessEndpointIsReturnedWithoutCreatingAPeer()
    {
        IOnePageMappable endpoint = new PortableEndpoint();
        Assert.AreSame(endpoint, endpoint.AsTolerantPlatformContext());
        Assert.IsNull(endpoint.PlatformContext);
    }

    private static CSharpCompilation Compile(string source, string path = "Calls.cs") =>
        CSharpCompilation.Create("InterfaceOnlyWitness", new[] { CSharpSyntaxTree.ParseText(source, path: path) },
            References, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

    private static void AssertNoCompilerErrors(CSharpCompilation compilation)
    {
        var errors = compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
        Assert.AreEqual(0, errors.Length, string.Join("\n", (IEnumerable<Diagnostic>)errors));
    }

    private static async Task<ImmutableArray<Diagnostic>> Analyze(CSharpCompilation compilation) =>
        await compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new InterfaceOnlyAnalyzer()))
            .GetAnalyzerDiagnosticsAsync();

    private enum EndpointId { Fixture }

    private abstract class Endpoint : IOnePageMappable
    {
        public Enum OnePageId { get; set; } = EndpointId.Fixture;
        public XElement XOP { get; } = new("endpoint");
        public XElement PXOP { get; set; } = new("parent");
        public XBoundAttribute XBA => throw new InvalidOperationException("Resolution must not query XBA.");
        public IOnePageDualKeyLookup? DKL => null;
        public Type? DerivedOnePageInterface => null;
        public IOnePagePortableContext PortableContext { get; set; } = null!;
        public IOnePagePlatformContext? PlatformContext { get; set; }
        public event PropertyChangedEventHandler? PropertyChanged { add { } remove { } }
    }

    private sealed class PortableEndpoint : Endpoint, IOnePagePortableContext
    {
        public IOnePagePCIAuthorityDictionary PCIAuthorities => throw new InvalidOperationException("Resolution must not enter PCI.");
        public void RaiseEvent<T>(object? sender, T e) => throw new InvalidOperationException("Resolution must not raise events.");
    }

    private sealed class PlatformEndpoint : Endpoint, IOnePagePlatformContext
    {
        public event EventHandler? PlatformComponentCreated { add { } remove { } }
    }
}
