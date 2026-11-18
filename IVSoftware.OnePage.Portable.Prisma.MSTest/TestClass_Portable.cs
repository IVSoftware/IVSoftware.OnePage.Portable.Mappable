using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Enums;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.MSTest
{
    namespace StdUnary
    {
        enum StdUnaryId { Create = 0 }

        [TestClass]
        public sealed class TestClass_Portable
        {
            [TestMethod]
            public void Test_GenXOP()
            {
                string actual, expected;
                XElement xop;
                uint autoId = 0x10000000;
                subtestNotNullDfltName();
                subtestNotNullExplicitName();

                #region S U B T E S T S
                void subtestNotNullDfltName()
                {
                    xop =
                        default(XElement)
                        .NotNull()
                        .WithBoundOPID(StdUnaryId.Create.Auto(testValue: autoId++));

                    actual = xop.ToString();
                    expected = @" 
    <tbd opid=""[StdUnaryId.268435456]"" />";

                    Assert.AreEqual(
                        expected.NormalizeResult(),
                        actual.NormalizeResult(),
                        "Expecting XOP is TBD"
                    );
                }

                void subtestNotNullExplicitName()
                {

                    xop =
                        default(XElement)
                        .NotNull(StdOnePageXElementName.view)
                        .WithBoundOPID(StdUnaryId.Create.Auto(testValue: autoId++));
                    { }

                    actual = xop.ToString();
                    expected = @" 
<view opid=""[StdUnaryId.268435457]"" />";

                    Assert.AreEqual(
                        expected.NormalizeResult(),
                        actual.NormalizeResult(),
                        "Expecting XOP is View and is Auto-Incremented"
                    );
                }
                #endregion S U B T E S T S
            }
        }
    }
}
