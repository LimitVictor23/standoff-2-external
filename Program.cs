using System;
using System.Collections.Generic;
using System.Linq;

namespace standoff2external;

public static class BuildInfo
{
    public const string Version = "cs54-0366aa";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// h2d5-b60f
# d5xzcn
