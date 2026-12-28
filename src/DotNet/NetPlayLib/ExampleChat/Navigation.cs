namespace ExampleChat;

/// <summary>The page the player chose in the menu or through a link.</summary>
public enum AppPage
{
    SignIn,
    Register,
    Guest,
    Social,
    ForgotPassword,
    Solo,
    Team,
    Custom,
    Profile,
    Security,
    Sessions,
    GameData,
    Direct,
    Server
}

/// <summary>One line of the menu. A line without a page is a group heading.</summary>
public sealed record NavItem(AppPage? Page, string Title);

/// <summary>Which menu entries the player's state offers.</summary>
internal static class Navigation
{
    #region Menu

    public static List<NavItem> Menu(ClientState state)
    {
        var menu = new List<NavItem>();
        if (state.User is null && state.Matchmaking is null)
        {
            menu.Add(new NavItem(AppPage.SignIn, "Đăng nhập"));
            menu.Add(new NavItem(AppPage.Register, "Đăng ký"));
            menu.Add(new NavItem(AppPage.Guest, "Chơi guest"));
            menu.Add(new NavItem(AppPage.Social, "Social"));
        }
        else
        {
            // A team, room or queue is the only way to play until the player leaves it.
            AppPage? busy = state.Team is not null ? AppPage.Team
                : state.CustomRoom is not null ? AppPage.Custom
                : state.Queued is not null ? AppPage.Solo
                : null;
            menu.Add(new NavItem(null, "Chơi"));
            foreach (var item in new[]
                     {
                         new NavItem(AppPage.Solo, "Chơi đơn"),
                         new NavItem(AppPage.Team, "Đội"),
                         new NavItem(AppPage.Custom, "Phòng tự tạo")
                     })
                if (busy is null || item.Page == busy)
                    menu.Add(item);

            if (state.User is not null)
            {
                menu.Add(new NavItem(null, "Tài khoản"));
                menu.Add(new NavItem(AppPage.Profile, "Hồ sơ"));
                menu.Add(new NavItem(AppPage.Security, "Bảo mật"));
                menu.Add(new NavItem(AppPage.Sessions, "Phiên đăng nhập"));
                menu.Add(new NavItem(AppPage.GameData, "Game data"));
            }
        }

        menu.Add(new NavItem(null, "Khác"));
        menu.Add(new NavItem(AppPage.Direct, "Direct room"));
        menu.Add(new NavItem(AppPage.Server, "Cấu hình server"));
        return menu;
    }

    /// <summary>Keeps the chosen page while the menu still leads to it, else takes the first entry.</summary>
    public static AppPage Resolve(AppPage page, IReadOnlyList<NavItem> menu)
    {
        // Forgotten password has no menu entry: it is a link on the sign-in page.
        if (page == AppPage.ForgotPassword && menu.Any(item => item.Page == AppPage.SignIn))
            return page;
        return menu.Any(item => item.Page == page) ? page : menu.First(item => item.Page is not null).Page!.Value;
    }

    #endregion
}
