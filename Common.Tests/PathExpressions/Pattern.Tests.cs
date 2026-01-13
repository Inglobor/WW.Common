/*
 * Copyright 2025 Inglobor
 */
using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using WW.Common.PathExpressions;

namespace WW.Common.Tests.PathExpressions
{
    [TestClass]
    public class PatternTests
    {
        [TestMethod]
        public void ParseTests()
        {
            {
                string sourcePattern = "/...";
                PxPatternBase? pattern = PxPatternBase.Parse(sourcePattern, '/', "...");

                Assert.IsNotNull(pattern);
                Assert.IsTrue(pattern!.Elements.Count == 1);
                Assert.IsTrue(pattern.Elements[0] is PxPatternAnythingElement);
            }

            {
                string sourcePattern = "/Build/...";
                PxPatternBase? pattern = PxPatternBase.Parse(sourcePattern, '/', "...");

                Assert.IsNotNull(pattern);
                Assert.IsTrue(pattern!.Elements.Count == 2);
                Assert.IsTrue(pattern.Elements[0] is PxPatternNameElement);
                Assert.IsTrue((pattern.Elements[0] as PxPatternNameElement)!.Name == "Build");
                Assert.IsTrue(pattern.Elements[1] is PxPatternAnythingElement);
            }

            {
                string sourcePattern = "Build/...";
                PxPatternBase? pattern = PxPatternBase.Parse(sourcePattern, '/', "...");

                Assert.IsNotNull(pattern);
                Assert.IsTrue(pattern!.Elements.Count == 2);
                Assert.IsTrue(pattern.Elements[0] is PxPatternNameElement);
                Assert.IsTrue((pattern.Elements[0] as PxPatternNameElement)!.Name == "Build");
                Assert.IsTrue(pattern.Elements[1] is PxPatternAnythingElement);
            }
        }
    }
}
