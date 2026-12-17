using Mod10Web.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Modul10.Tests.Helpers;

internal class DummyScanService : IScanService
{
    private bool configuredIntegrity;

    public DummyScanService(bool configuredIntegrity)
    {
        this.configuredIntegrity = configuredIntegrity;
    }

    public bool CheckIntegrity()
    {
        return configuredIntegrity;
    }
}
