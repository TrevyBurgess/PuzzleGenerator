using Microsoft.UI.Dispatching;

namespace GuiTestApp.Utilities
{
    /// <summary>
    /// Lets a UI-thread test yield until pending dispatcher work (Loaded handlers,
    /// navigations, bindings) has completed.
    /// </summary>
    public static class DispatcherQueueExtensions
    {
        /// <summary>
        /// Completes after all work queued above <see cref="DispatcherQueuePriority.Low"/>
        /// has been processed. Call it once per stage of queued UI work to flush.
        /// </summary>
        public static Task FlushAsync(this DispatcherQueue dispatcherQueue)
        {
            var completion = new TaskCompletionSource<object?>();
            dispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, () => completion.SetResult(null));
            return completion.Task;
        }
    }
}
