using System.IO.MemoryMappedFiles;
using System.Text;

namespace pr1_1.Communication
{
    public class NotificationService
    {
        public void SendNotification(string text)
        {
            using (MemoryMappedFile mmf =
                   MemoryMappedFile.CreateOrOpen(
                       "notifications",
                       1024))
            {
                using (MemoryMappedViewAccessor accessor =
                       mmf.CreateViewAccessor())
                {
                    byte[] bytes =
                        Encoding.UTF8.GetBytes(text);

                    accessor.WriteArray(
                        0,
                        bytes,
                        0,
                        bytes.Length);
                }
            }
        }

        public string ReadNotification()
        {
            using (MemoryMappedFile mmf =
                   MemoryMappedFile.OpenExisting(
                       "notifications"))
            {
                using (MemoryMappedViewAccessor accessor =
                       mmf.CreateViewAccessor())
                {
                    byte[] buffer = new byte[1024];

                    accessor.ReadArray(
                        0,
                        buffer,
                        0,
                        buffer.Length);

                    return Encoding.UTF8
                        .GetString(buffer)
                        .TrimEnd('\0');
                }
            }
        }
    }
}