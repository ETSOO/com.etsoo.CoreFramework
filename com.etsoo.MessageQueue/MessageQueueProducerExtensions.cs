using com.etsoo.Utils;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace com.etsoo.MessageQueue
{
    /// <summary>
    /// Message queue producer extensions
    /// 消息队列生产者扩展
    /// </summary>
    public static class MessageQueueProducerExtensions
    {
        /// <summary>
        /// Async send message model
        /// 异步发送信息模式
        /// </summary>
        /// <typeparam name="T">General model type</typeparam>
        /// <param name="producer">Producer</param>
        /// <param name="model">Message model</param>
        /// <param name="properties">Properties</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Message id</returns>
        [RequiresDynamicCode("SendJsonAsync 'T' may require dynamic access otherwise can break functionality when trimming application code")]
        [RequiresUnreferencedCode("SendJsonAsync 'T' may require dynamic access otherwise can break functionality when trimming application code")]
        public static async Task<string> SendJsonAsync<T>(this IMessageQueueProducer producer, T model, MessageProperties? properties = null, CancellationToken cancellationToken = default)
        {
            await using var stream = SharedUtils.GetStream();
            await JsonSerializer.SerializeAsync(stream, model, SharedUtils.JsonDefaultSerializerOptions, cancellationToken);
            stream.TryGetBuffer(out var buffer);
            return await producer.SendAsync(buffer.AsMemory(), properties, cancellationToken);
        }

        /// <summary>
        /// Async send message model
        /// 异步发送信息模式
        /// </summary>
        /// <typeparam name="T">General model type</typeparam>
        /// <param name="producer">Producer</param>
        /// <param name="model">Message model</param>
        /// <param name="typeInfo">Model json type info</param>
        /// <param name="properties">Properties</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Message id</returns>
        public static async Task<string> SendJsonAsync<T>(this IMessageQueueProducer producer, T model, JsonTypeInfo<T> typeInfo, MessageProperties? properties = null, CancellationToken cancellationToken = default)
        {
            // await using 会立即执行 stream.DisposeAsync()，将底层字节数组（byte[]）归还给内存池。此时返回的 ReadOnlyMemory<byte> 依然指向那块已被回收的内存。
            // 一旦高并发下其他线程从池中借走了同一块内存并写入新数据，你的消息队列发出去的就会是串改后的脏数据或乱码（且极难排查）
            // 所以在 stream disposed 之前，调用 SendAsync() 方法将数据发送出去，确保 ReadOnlyMemory<byte> 在使用期间不会被串改。
            await using var stream = SharedUtils.GetStream();
            await JsonSerializer.SerializeAsync(stream, model, typeInfo, cancellationToken);
            stream.TryGetBuffer(out var buffer);
            return await producer.SendAsync(buffer.AsMemory(), properties, cancellationToken);
        }

        /// <summary>
        /// Async send message model
        /// 异步发送信息模式
        /// </summary>
        /// <typeparam name="T">General model type</typeparam>
        /// <param name="producer">Producer</param>
        /// <param name="model">Message model</param>
        /// <param name="typeInfo">Model json type info</param>
        /// <param name="messageType">Message type</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Message id</returns>
        public static Task<string> SendJsonAsync<T>(this IMessageQueueProducer producer, T model, JsonTypeInfo<T> typeInfo, string messageType, CancellationToken cancellationToken = default)
        {
            return SendJsonAsync(producer, model, typeInfo, new MessageProperties { Type = messageType }, cancellationToken);
        }
    }
}
