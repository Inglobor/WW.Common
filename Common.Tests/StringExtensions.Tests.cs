/*
 * Copyright 2025 Inglobor
 */
using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Unicode;

namespace WW.Common.Tests
{
    [TestClass]
    public class StringExtensionsTests
    {
        [TestMethod]
        public void SplitTests()
        {
            {
                List<string> ranges = new();
                bool result = StringExtensions.BalancedSplit("share ...", new[] { ' ' }, '"', null, null, ranges);

                Assert.IsTrue(result);
                Assert.IsTrue(ranges.Count == 2);
            }

            {

                List<string> ranges = new();
                bool result = StringExtensions.BalancedSplit("isolate DoNotMergeThis/ ...", new[] { ' ' }, '"', null, null, ranges);

                Assert.IsTrue(result);
                Assert.IsTrue(ranges.Count == 3);
            }
        }
    }
}