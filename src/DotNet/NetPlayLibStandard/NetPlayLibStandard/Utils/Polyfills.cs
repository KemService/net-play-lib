// What netstandard2.1 lacks compared with the net10.0 libraries. Shared by both Standard projects.
global using NetPlayLib.Utils;

using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit;

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field |
        AttributeTargets.Property, Inherited = false)]
    internal sealed class RequiredMemberAttribute : Attribute;

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
    internal sealed class CompilerFeatureRequiredAttribute : Attribute
    {
        #region Constructors

        public CompilerFeatureRequiredAttribute(string featureName)
        {
        }

        #endregion
    }
}

namespace System.Diagnostics.CodeAnalysis
{
    [AttributeUsage(AttributeTargets.Constructor)]
    internal sealed class SetsRequiredMembersAttribute : Attribute;
}

namespace NetPlayLib.Utils
{
    internal static class Polyfills
    {
        #region Tasks

        internal static async Task WaitAsync(this Task task, CancellationToken cancellationToken)
        {
            await WaitForAsync(task, cancellationToken).ConfigureAwait(false);
            await task.ConfigureAwait(false);
        }

        internal static async Task<T> WaitAsync<T>(this Task<T> task, CancellationToken cancellationToken)
        {
            await WaitForAsync(task, cancellationToken).ConfigureAwait(false);
            return await task.ConfigureAwait(false);
        }

        private static async Task WaitForAsync(Task task, CancellationToken cancellationToken)
        {
            if (task.IsCompleted || !cancellationToken.CanBeCanceled)
                return;

            var canceled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            using (cancellationToken.Register(() => canceled.TrySetResult(true)))
            {
                if (await Task.WhenAny(task, canceled.Task).ConfigureAwait(false) == task)
                    return;
            }

            // Nothing else awaits the abandoned task, so its failure is observed here.
            _ = task.ContinueWith(abandoned => abandoned.Exception, TaskContinuationOptions.OnlyOnFaulted);
            throw new OperationCanceledException(cancellationToken);
        }

        #endregion

        #region Sockets

        internal static Task ConnectAsync(this Socket socket, string host, int port,
            CancellationToken cancellationToken) =>
            ConnectAsync(socket, () => socket.ConnectAsync(host, port), cancellationToken);

        internal static Task ConnectAsync(this Socket socket, IPAddress address, int port,
            CancellationToken cancellationToken) =>
            ConnectAsync(socket, () => socket.ConnectAsync(address, port), cancellationToken);

        // Disposing the socket is the only way to cancel a connect.
        private static async Task ConnectAsync(Socket socket, Func<Task> connect,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            using (cancellationToken.Register(socket.Dispose))
            {
                try
                {
                    await connect().ConfigureAwait(false);
                }
                catch (Exception) when (cancellationToken.IsCancellationRequested)
                {
                    throw new OperationCanceledException(cancellationToken);
                }
            }

            cancellationToken.ThrowIfCancellationRequested();
        }

        #endregion

        #region Streams

        /// <summary>Fills the buffer. The result is smaller than the buffer only when the stream ended.</summary>
        internal static async Task<int> ReadFullAsync(this Stream stream, byte[] buffer,
            CancellationToken cancellationToken)
        {
            var total = 0;
            while (total < buffer.Length)
            {
                var read = await stream.ReadAsync(buffer, total, buffer.Length - total, cancellationToken)
                    .ConfigureAwait(false);
                if (read == 0)
                    break;
                total += read;
            }

            return total;
        }

        #endregion

        #region Time

        /// <summary>The time since a <see cref="Stopwatch.GetTimestamp"/> value.</summary>
        internal static TimeSpan ElapsedSince(long started) =>
            TimeSpan.FromSeconds((Stopwatch.GetTimestamp() - started) / (double)Stopwatch.Frequency);

        #endregion
    }
}
