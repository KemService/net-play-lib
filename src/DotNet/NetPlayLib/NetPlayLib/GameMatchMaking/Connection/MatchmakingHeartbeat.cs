using System.Buffers.Binary;
using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Connection;

internal sealed partial class MatchmakingConnection
{
    #region Fields

    private const int MaxUnansweredPings = 3;

    #endregion

    #region Heartbeat

    private async Task HeartbeatAsync()
    {
        using var timer = new PeriodicTimer(options.HeartbeatInterval);
        var payload = new byte[8];
        try
        {
            while (await timer.WaitForNextTickAsync(lifetime.Token).ConfigureAwait(false))
            {
                // Counting pings instead of elapsed time avoids a false drop after the process was suspended.
                if (Interlocked.Increment(ref unansweredPings) > MaxUnansweredPings)
                    throw new TimeoutException("The matchmaking server stopped responding.");

                BinaryPrimitives.WriteInt64BigEndian(payload, Environment.TickCount64);
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);
                timeout.CancelAfter(options.RequestTimeout);
                await SendAsync(MatchmakingFrameCodec.Frame(MatchmakingOpcode.Ping, payload), timeout.Token)
                    .ConfigureAwait(false);
            }
        }
        catch (Exception error)
        {
            Stop(error);
        }
    }

    #endregion
}
