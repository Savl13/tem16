using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;

namespace pr1_1.Communication
{
    public class PipeChatService
    {
        public async Task SendMessageAsync(string message)
        {
            using (NamedPipeClientStream client =
                   new NamedPipeClientStream(
                       ".", "chatpipe",
                       PipeDirection.Out))
            {
                await client.ConnectAsync();

                using (StreamWriter writer =
                       new StreamWriter(client))
                {
                    await writer.WriteLineAsync(message);
                    await writer.FlushAsync();
                }
            }
        }

        public async Task<string> ReceiveMessageAsync()
        {
            using (NamedPipeServerStream server =
                   new NamedPipeServerStream(
                       "chatpipe",
                       PipeDirection.In))
            {
                await server.WaitForConnectionAsync();

                using (StreamReader reader =
                       new StreamReader(server))
                {
                    return await reader.ReadLineAsync();
                }
            }
        }
    }
}