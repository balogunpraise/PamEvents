
namespace PamEvents.Services;
public class MenuItem
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string IconName { get; set; }
    public string Link { get; set; }

}

public static class MenuProvider
{
    public static List<MenuItem> MenuItems = new List<MenuItem>()
    {
        new MenuItem{Id=1, Name="Dashboard", IconName="layout-grid", Link="/"},
        new MenuItem{Id=2, Name="Explore Events", IconName="compass", Link="/explore"},
        new MenuItem{Id=3, Name="My Tickets", IconName="ticket", Link="/my-tickets"},
        new MenuItem{Id=4, Name="Saved", IconName="heart", Link="/saved"},
        new MenuItem{Id=5, Name="Calendar", IconName="calendar", Link="/calenar"},
    };
}