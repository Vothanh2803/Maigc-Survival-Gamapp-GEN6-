public enum UpgradeSource
{
    LevelUp,
    Treasure,
    Event,
    Debug
}

public struct UpgradeRequest
{
    public UpgradeSource source;

    public UpgradeRequest(UpgradeSource source)
    {
        this.source = source;
    }
}
