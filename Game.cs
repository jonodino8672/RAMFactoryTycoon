namespace RAMFactoryTycoon;

public class Game
{
    public DateTime CurrentDate { get; private set; } = new DateTime(2004, 1, 1);

    public void AdvanceMonth()
    {
        CurrentDate = CurrentDate.AddMonths(1);
    }
}