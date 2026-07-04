using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaOnlineBackend.Config
{
    public class EncryptionSettings_
    {
        public required string Key { get; set; }
        public required string InitializationVector { get; set; }
    }
}
