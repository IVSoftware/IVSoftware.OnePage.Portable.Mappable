using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.OnePage.Portable.Prisma.Nemesis.Fixtures;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests;

/// <summary>
/// Verifies complete portable XML vocabulary and sorting that preserves live bindings and canonical nodes.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// </remarks>
[TestClass]
public sealed class Nemesis_VocabularyTests
{
    /// <summary>
    /// Keeps the original shared vocabulary and the appended component element names available from one owner.
    /// </summary>
    [TestMethod]
    public void PortableVocabularyRetainsTheEstablishedNamesAndOrdering()
    {
        string[] expectedElements =
        [
            "root", "node", "opm", "opid", "opl", "opc", "opv", "command", "config", "deck",
            "impl", "menuitem", "model", "nav", "result", "type", "component", "components",
            "modal", "action", "cache", "tbd", "unary", "opinput", "invalid", "view", "xop", "mgr",
        ];
        string[] expectedAttributes =
        [
            "type", "dualkeylookup", "opid", "opcid", "placeholder", "opview", "opclickable",
            "opcs", "opcommand", "opclickablesink", "opcontext", "opimpl", "oproot",
        ];

        CollectionAssert.AreEqual(expectedElements, Enum.GetNames<StdOnePageXElementName>());
        CollectionAssert.AreEqual(expectedAttributes, Enum.GetNames<StdOnePageXAttributeName>());
        Assert.AreSame(typeof(Framework).Assembly, typeof(StdOnePageXElementName).Assembly);
        Assert.AreSame(typeof(Framework).Assembly, typeof(StdOnePageXAttributeName).Assembly);
    }

    /// <summary>
    /// Sorts a composed portable model recursively without replacing its runtime objects, lookup or XML nodes.
    /// </summary>
    [TestMethod]
    public void ComposedModelSortingRetainsBoundAttributesObjectsAndLookupTargets()
    {
        var lookup = new DualKeyLookup();
        var retainedView = new object();
        var retainedCommand = new object();
        var retainedContext = new object();
        var deck = new XElement(StdOnePageXElementName.deck.ToString());
        foreach (var name in Enum.GetValues<StdOnePageXAttributeName>().Reverse())
        {
            object value = name switch
            {
                StdOnePageXAttributeName.type => typeof(NemesisRoot),
                StdOnePageXAttributeName.dualkeylookup => lookup,
                StdOnePageXAttributeName.opid => NemesisIdentity.Home,
                StdOnePageXAttributeName.opview => retainedView,
                StdOnePageXAttributeName.opcommand => retainedCommand,
                StdOnePageXAttributeName.opcontext => retainedContext,
                _ => new object(),
            };
            deck.SetBoundAttributeValue(value, name, $"[{name}]");
        }
        var view = new XElement(StdOnePageXElementName.view.ToString());
        view.SetBoundAttributeValue(retainedView, StdOnePageXAttributeName.opview, "[destination]");
        view.SetBoundAttributeValue(NemesisIdentity.Other, StdOnePageXAttributeName.opid, "[Other]");
        var command = new XElement(StdOnePageXElementName.command.ToString());
        command.SetBoundAttributeValue(retainedContext, StdOnePageXAttributeName.opcontext, "[business]");
        command.SetBoundAttributeValue(retainedCommand, StdOnePageXAttributeName.opcommand, "[operation]");
        deck.Add(view, command,
            new XElement(StdOnePageXElementName.modal.ToString(),
                new XElement(StdOnePageXElementName.action.ToString(),
                    new XElement(StdOnePageXElementName.result.ToString(), "pending"))));
        var model = new XElement(StdOnePageXElementName.model.ToString(),
            new XElement(StdOnePageXElementName.components.ToString(),
                new XElement(StdOnePageXElementName.component.ToString(), deck)));
        lookup[NemesisIdentity.Home] = deck;
        lookup[NemesisIdentity.Other] = view;
        var originalNodes = model.DescendantsAndSelf().ToArray();
        var originalBindings = originalNodes.SelectMany(node => node.Attributes().OfType<XBoundAttribute>())
            .Select(attribute => (Attribute: attribute, Parent: attribute.Parent!, Object: attribute.Tag)).ToArray();

        string actual = model.ToString();
        string expected = @"
<model>
  <components>
    <component>
      <deck oproot=""[oproot]"" opimpl=""[opimpl]"" opcontext=""[opcontext]"" opclickablesink=""[opclickablesink]"" opcommand=""[opcommand]"" opcs=""[opcs]"" opclickable=""[opclickable]"" opview=""[opview]"" placeholder=""[placeholder]"" opcid=""[opcid]"" opid=""[opid]"" dualkeylookup=""[dualkeylookup]"" type=""[type]"">
        <view opview=""[destination]"" opid=""[Other]"" />
        <command opcontext=""[business]"" opcommand=""[operation]"" />
        <modal>
          <action>
            <result>pending</result>
          </action>
        </modal>
      </deck>
    </component>
  </components>
</model>";
        Assert.AreEqual(XElement.Parse(expected).ToString(), actual);

        var sorted = model.SortAttributes<StdOnePageXAttributeName>();

        actual = model.ToString();
        expected = @"
<model>
  <components>
    <component>
      <deck type=""[type]"" dualkeylookup=""[dualkeylookup]"" opid=""[opid]"" opcid=""[opcid]"" placeholder=""[placeholder]"" opview=""[opview]"" opclickable=""[opclickable]"" opcs=""[opcs]"" opcommand=""[opcommand]"" opclickablesink=""[opclickablesink]"" opcontext=""[opcontext]"" opimpl=""[opimpl]"" oproot=""[oproot]"">
        <view opid=""[Other]"" opview=""[destination]"" />
        <command opcommand=""[operation]"" opcontext=""[business]"" />
        <modal>
          <action>
            <result>pending</result>
          </action>
        </modal>
      </deck>
    </component>
  </components>
</model>";
        Assert.AreEqual(XElement.Parse(expected).ToString(), actual);
        Assert.AreSame(model, sorted);
        var sortedNodes = model.DescendantsAndSelf().ToArray();
        Assert.AreEqual(originalNodes.Length, sortedNodes.Length);
        for (var index = 0; index < originalNodes.Length; index++)
        {
            Assert.AreSame(originalNodes[index], sortedNodes[index]);
        }
        foreach (var binding in originalBindings)
        {
            Assert.AreSame(binding.Attribute, binding.Parent.Attribute(binding.Attribute.Name));
            Assert.AreSame(binding.Object, ((XBoundAttribute)binding.Parent.Attribute(binding.Attribute.Name)!).Tag);
        }
        Assert.AreSame(lookup, deck.To<DualKeyLookup>());
        Assert.AreSame(deck, lookup[NemesisIdentity.Home]);
        Assert.AreSame(view, lookup[NemesisIdentity.Other]);
        Assert.AreEqual(NemesisIdentity.Home, lookup[deck]);
        Assert.AreEqual(NemesisIdentity.Other, lookup[view]);
        Assert.AreEqual(NemesisIdentity.Home, deck.ToOPID());
        Assert.AreEqual(NemesisIdentity.Other, view.ToOPID());
        Assert.AreSame(retainedView, ((XBoundAttribute)deck.Attribute("opview")!).Tag);
        Assert.AreSame(retainedCommand, ((XBoundAttribute)command.Attribute("opcommand")!).Tag);
        Assert.AreSame(retainedContext, ((XBoundAttribute)command.Attribute("opcontext")!).Tag);
    }
}
