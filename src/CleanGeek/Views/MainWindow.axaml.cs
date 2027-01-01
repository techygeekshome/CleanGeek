using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using CleanGeek.ViewModels;
using TechyGeeksHome.Common;

namespace CleanGeek.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        // InitializeComponent, NOT AvaloniaXamlLoader.Load. They are not interchangeable:
        // Load puts the XAML on the window but leaves every x:Name field null, so the two
        // buttons below were null and wiring them threw before the window was ever shown.
        // It compiled cleanly because the fields exist - they are simply never assigned.
        // That is what stopped 1.0.1 opening at all.
        InitializeComponent();

        // Belt and braces: a null here should cost the About button, not the application.
        try
        {
            AboutButton.Click += (_, _) => ShowAbout();
            GuidesButton.Flyout = GuidesMenu();
            WhatsNewButton.Click += (_, _) => TechyGeeksHome.Common.AppInfo.OpenUrl(
                AppMetadata.Info.ProductUrl, "whats-new");
            CheckUpdatesButton.Click += async (_, _) => await CheckForUpdatesAsync();
        }
        catch (Exception ex)
        {
            CleanGeek.Services.Log.Write("Could not wire the About buttons: " + ex);
        }
    }

    /// <summary>The list is built in. Nothing is fetched, and a page only opens when it is clicked.</summary>
    private static MenuFlyout GuidesMenu()
    {
        var menu = new MenuFlyout { Placement = PlacementMode.RightEdgeAlignedBottom };
        foreach (var guide in AppMetadata.Info.Guides) Add(guide.Title, guide.Url);
        menu.Items.Add(new Separator());
        Add("More guides at techygeekshome.info", AppMetadata.Info.WebsiteUrl);
        return menu;

        void Add(string title, string url)
        {
            var item = new MenuItem { Header = title };
            item.Click += (_, _) => TechyGeeksHome.Common.AppInfo.OpenUrl(url, "guides");
            menu.Items.Add(item);
        }
    }

    private void ShowAbout()
    {
        try
        {
            new AboutWindow(AppMetadata.Info).ShowDialog(this);
        }
        catch (Exception ex)
        {
            Report("Could not open About: " + ex.Message);
        }
    }

    /// <summary>
    /// Asks GitHub whether there is a newer release. This is the only network call CleanGeek
    /// makes, and it only ever happens because someone pressed this button - which is why the
    /// sidebar says so rather than claiming nothing ever leaves the machine.
    /// </summary>
    private async Task CheckForUpdatesAsync()
    {
        CheckUpdatesButton.IsEnabled = false;
        Report("Checking for updates…");
        try
        {
            var result = await UpdateChecker.CheckAsync(AppMetadata.Info);
            Report(result.Message);

            if (result.Status == UpdateStatus.UpdateAvailable)
            {
                TechyGeeksHome.Common.AppInfo.OpenUrl(result.ReleaseUrl ?? AppMetadata.Info.ReleasesUrl);
            }
        }
        catch (Exception ex)
        {
            Report("Could not check for updates: " + ex.Message);
        }
        finally
        {
            CheckUpdatesButton.IsEnabled = true;
        }
    }

    private void Report(string message)
    {
        if (DataContext is ShellViewModel vm)
        {
            vm.SetStatus(message);
        }
    }
}
