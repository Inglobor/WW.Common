/*
 * Copyright 2025 Inglobor
 */
using System;
using System.Collections.Generic;
using System.Text;

namespace WW.Common
{
    public partial class ReturnValue
    {
        public static ReturnValue Good => new ReturnValue() { Result = true };
        public static ReturnValue Default => new ReturnValue() { Result = false };
    }
}
