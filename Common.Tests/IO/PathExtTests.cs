/*
 * Copyright 2025 Inglobor
 */
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WW.Common.IO;
using System;
using System.Collections.Generic;
using System.Text;

namespace WW.Common.Tests.IO
{
    [TestClass]
    public class PathExtTests
    {
        [TestMethod]
        public void CanonicalizePhysicalPathTest()
        {
            string t1 = @"c:\\a\b\..\c\.\e\.";
            string r1 = @"c:\a\c\e";

            string t2 = @"c:\\a\b\..\c\.\e\..";
            string r2 = @"c:\a\c";

            Assert.AreEqual(PathExt.CanonicalizePhysicalPath(t1), r1, false);
            Assert.AreEqual(PathExt.CanonicalizePhysicalPath(t2), r2, false);
        }

        [TestMethod]
        public void ValidatePhysicalPathTest()
        {
            string t1 = @"c:\\a\b\..\c\.\e\.";
            string r1 = @"c:\a\c\e";
            string t2 = @"c:\\a\b\..\c\.\e\..";

            Assert.IsFalse(PathExt.ValidatePhysicalPath(t1));
            Assert.IsFalse(PathExt.ValidatePhysicalPath(t2));
            Assert.IsTrue(PathExt.ValidatePhysicalPath(r1));
        }
    }
}