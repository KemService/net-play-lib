namespace ExampleChat;

/// <summary>What it takes to get back into a running match.</summary>
public sealed record RejoinSeat(Uri Endpoint, int MaxPacketSizeBytes, string ReconnectToken)
{
    #region Methods

    // The reconnect token is a secret.
    public override string ToString() => nameof(RejoinSeat);

    #endregion
}
