namespace Tempest.Game.Debug;

public interface IHeadlessCampaignSessionStopRequest
{
    bool IsStopRequested { get; }
    void Poll();
}

public sealed class ConsoleHeadlessCampaignSessionStopRequest :
    IHeadlessCampaignSessionStopRequest
{
    private readonly TextWriter output;
    private readonly Func<bool> isKeyAvailable;
    private readonly Func<ConsoleKeyInfo> readKey;
    private bool inputAvailable = true;

    public ConsoleHeadlessCampaignSessionStopRequest(TextWriter output)
        : this(
            output,
            () => Console.KeyAvailable,
            () => Console.ReadKey(intercept: true))
    {
    }

    internal ConsoleHeadlessCampaignSessionStopRequest(
        TextWriter output,
        Func<bool> isKeyAvailable,
        Func<ConsoleKeyInfo> readKey)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(isKeyAvailable);
        ArgumentNullException.ThrowIfNull(readKey);
        this.output = output;
        this.isKeyAvailable = isKeyAvailable;
        this.readKey = readKey;
    }

    public bool IsStopRequested { get; private set; }

    public void Poll()
    {
        // The campaign thread samples console state; no background reader can outlive the process.
        if (IsStopRequested || !inputAvailable)
            return;

        try
        {
            while (isKeyAvailable())
            {
                ConsoleKeyInfo key = readKey();
                if (char.ToUpperInvariant(key.KeyChar) != 'Q')
                    continue;

                IsStopRequested = true;
                output.WriteLine(
                    "Q received; finishing the current campaign, persisting its results, then ending the session.");
                return;
            }
        }
        catch (Exception exception) when (
            exception is IOException or InvalidOperationException or
                PlatformNotSupportedException)
        {
            inputAvailable = false;
        }
    }
}

internal sealed class NoOpHeadlessCampaignSessionStopRequest :
    IHeadlessCampaignSessionStopRequest
{
    public bool IsStopRequested => false;

    public void Poll()
    {
    }
}
