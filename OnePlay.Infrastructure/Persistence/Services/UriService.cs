using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Infrastructure.Persistence.Services
{
    public class UriService
    {
        public string TryDecodeUri(string uri)
        {
            try
            {
                return Uri.UnescapeDataString(uri);
            }
            catch
            {
                return uri; // Возвращаем оригинал, если декодирование не удалось
            }
        }
    }
}
