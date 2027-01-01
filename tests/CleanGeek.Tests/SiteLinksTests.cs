using CleanGeek.Core.Services;
using TechyGeeksHome.Common;

namespace CleanGeek.Tests;

public static class SiteLinksTests
{
    public static void Run()
    {
        Check.Section("Website links and the what's new notice");

        const string label = "utm_source=app&utm_medium=referral&utm_campaign=cleangeek&utm_content=guides";
        Check.Equal("our page gets the label", "https://techygeekshome.info/a/?" + label,
            SiteLinks.Label("https://techygeekshome.info/a/", "CleanGeek", "guides"));
        Check.Equal("the bare site gets it too", "https://techygeekshome.info/?" + label,
            SiteLinks.Label("https://techygeekshome.info", "CleanGeek", "Guides"));
        Check.Equal("before the # and after a ?", "https://techygeekshome.info/a/?x=1&" + label + "#new",
            SiteLinks.Label("https://techygeekshome.info/a/?x=1#new", "CleanGeek", "guides"));
        foreach (var other in new[] { "https://github.com/techygeekshome/CleanGeek", "https://ko-fi.com/techygeekshome",
                     "https://nottechygeekshome.info/", "https://techygeekshome.info/?utm_source=x", "not a link" })
            Check.Equal("left alone: " + other, other, SiteLinks.Label(other, "CleanGeek", "guides"));

        Check.That("a new user is not told what's new", !VersionNotice.JustUpdated(false, null, "1.1.0"));
        Check.That("an update from before 1.1.0 is", VersionNotice.JustUpdated(true, null, "1.1.0"));
        Check.That("a later update is", VersionNotice.JustUpdated(true, "1.1.0", "1.2.0"));
        Check.That("only once", !VersionNotice.JustUpdated(true, "1.1.0", "1.1.0"));
    }
}
