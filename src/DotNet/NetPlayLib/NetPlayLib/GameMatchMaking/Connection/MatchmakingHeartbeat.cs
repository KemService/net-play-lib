using System.Buffers.Binary;
using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Connection;

internal sealed partial class MatchmakingConnection
{
    private async Task HeartbeatAsync()
    {
        using var timer = new PeriodicTimer(options.HeartbeatInterval);
        var payload = new byte[8];
        try
        {
            while (await timer.WaitForNextTickAsync(lifetime.Token).ConfigureAwait(false))
            {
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
}
