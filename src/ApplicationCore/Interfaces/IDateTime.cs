using System;

namespace Microsoft.eShopWeb.ApplicationCore.Interfaces;

public interface IDateTime
{
    DateTimeOffset UtcNow();
}

public delegate DateTimeOffset UtcNow();
