using System;
using System.ComponentModel;

namespace RobotContro.Enum
{
    public enum HttpSourceEnum
    {
        [Description("CDMS")]
        CDMS = 1,
        [Description("SSO")]
        SSO = 2
    }
}
