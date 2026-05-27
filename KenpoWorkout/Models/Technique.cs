namespace KenpoWorkout.Models;

public class Technique
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public BeltLevel Belt { get; set; }

    public string BeltLabel => Belt switch
    {
        BeltLevel.Yellow => "YELLOW BELT",
        BeltLevel.Orange => "ORANGE BELT",
        BeltLevel.Purple => "PURPLE BELT",
        _ => string.Empty
    };

    public Color BeltColor => Belt switch
    {
        BeltLevel.Yellow => Color.FromArgb("#E8C300"),
        BeltLevel.Orange => Color.FromArgb("#E07000"),
        BeltLevel.Purple => Color.FromArgb("#9340D6"),
        _ => Colors.Gray
    };

    public string BeltBackgroundHex => Belt switch
    {
        BeltLevel.Yellow => "#1A1200",
        BeltLevel.Orange => "#1A0D00",
        BeltLevel.Purple => "#130020",
        _ => "#111111"
    };

    public string BeltDotHex => Belt switch
    {
        BeltLevel.Yellow => "#E8C300",
        BeltLevel.Orange => "#E07000",
        BeltLevel.Purple => "#9340D6",
        _ => "#888888"
    };
}

public enum BeltLevel
{
    Yellow,
    Orange,
    Purple
}
