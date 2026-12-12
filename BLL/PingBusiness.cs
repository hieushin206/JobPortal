using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DAL;
using Model;

namespace BLL;

public class PingBusiness : IPingBusiness
{
    private readonly IPingRepository _repo;

    public PingBusiness(IPingRepository repo)
    {
        _repo = repo;   // DI tự truyền vào
    }

    public PingResponse Ping()
    {
        return new PingResponse
        {
            Message = "JobPortal đang chạy",
            ServerTimeUtc = DateTime.UtcNow,
            Layers = new List<string> { _repo.Hello(), "BLL" }
        };
    }
}
