using Microsoft.AspNetCore.SignalR;

namespace SidoAgung.WebApi.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
            Console.WriteLine($"{user}: {message}");
        }


        private static Dictionary<Guid, string> _employeeConnections = new();

        public override async Task OnConnectedAsync()
        {
            var httpContext = Context.GetHttpContext();

            // Ambil branch dan employeeKey dari query string
            var branch = httpContext.Request.Query["branch"];
            var employeeKey = Guid.Parse(httpContext.Request.Query["employeeKey"]);

            // Tambahkan koneksi ke grup berdasarkan cabang
            await Groups.AddToGroupAsync(Context.ConnectionId, branch);

            // Simpan koneksi berdasarkan EmployeeKey
            _employeeConnections[employeeKey] = Context.ConnectionId;

            Console.WriteLine($"Client {Context.ConnectionId} ({employeeKey}) tergabung ke cabang {branch}");

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            // Hapus koneksi yang terputus
            var item = _employeeConnections.FirstOrDefault(x => x.Value == Context.ConnectionId);
            if (!item.Equals(default(KeyValuePair<Guid, string>)))
            {
                _employeeConnections.Remove(item.Key);
            }

            await base.OnDisconnectedAsync(exception);
        }


        public async Task SendChatToBranch(string branchName, Guid senderKey, string message)
        {
            await Clients.Group(branchName).SendAsync("ReceiveBranchChat", senderKey, message, DateTime.UtcNow);
            Console.WriteLine($"[Cabang:{branchName}] {senderKey} => {message}");
        }

        public async Task SendPrivateChat(Guid senderKey, Guid recipientKey, string message)
        {
            if (_employeeConnections.TryGetValue(recipientKey, out var connectionId))
            {
                await Clients.Client(connectionId).SendAsync("ReceivePrivateChat", senderKey, message, DateTime.UtcNow);
                Console.WriteLine($"[Private] {senderKey} => {recipientKey} : {message}");
            }
            else
            {
                Console.WriteLine($"Gagal kirim ke {recipientKey}, tidak terhubung.");
            }
        }

    }
}
