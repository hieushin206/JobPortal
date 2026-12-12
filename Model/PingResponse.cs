using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model;

public class PingResponse
{
    public string Message { get; set; }
    public DateTime ServerTimeUtc { get; set; }
    public List<string> Layers { get; set; } = new();
    public DatabaseInfo Database { get; set; }
}
