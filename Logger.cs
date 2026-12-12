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
// 25u5-3f09
# 5g6ajd
