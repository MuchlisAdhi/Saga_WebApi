using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace SidoAgung.WebApi.Hubs
{
    public class GpsHub : Hub
    {
        // Kirim hanya ke pengirim (Caller)
        public async Task SendToCaller(string message)
        {
            await Clients.Caller.SendAsync("ReceiveMessage", $"[You]: {message}");
        }

        // Kirim ke semua client kecuali pengirim (Others)
        public async Task SendToOthers(string message)
        {
            await Clients.Others.SendAsync("ReceiveMessage", $"[Orang Lain]: {message}");
        }

        // Kirim ke client berdasarkan connection ID tertentu
        public async Task SendToConnection(string connectionId, string message)
        {
            await Clients.Client(connectionId).SendAsync("ReceiveMessage", $"[Khusus ConnectionId]: {message}");
        }

        // Kirim ke user tertentu berdasarkan user ID (User.Identity.Name)
        public async Task SendToUser(string userId, string message)
        {
            await Clients.User(userId).SendAsync("ReceiveMessage", $"[Untuk User {userId}]: {message}");
        }

        // Kirim ke semua anggota grup tertentu
        public async Task SendToGroup(string groupName, string message)
        {
            await Clients.Group(groupName).SendAsync("ReceiveMessage", $"[Group {groupName}]: {message}");
        }

        // Tambahkan koneksi saat ini ke grup
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            await Clients.Caller.SendAsync("ReceiveMessage", $"[Info] Anda bergabung dengan grup {groupName}");
        }

        // Hapus koneksi dari grup
        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            await Clients.Caller.SendAsync("ReceiveMessage", $"[Info] Anda keluar dari grup {groupName}");
        }

        // Contoh utama: Kirim lokasi ke semua client
        public async Task SendLocation(Guid EmployeeKey, double latitude, double longitude, float accuracy, DateTime waktu)
        {
            // Kirim data lokasi ke semua client yang terhubung
            await Clients.All.SendAsync("ReceiveLocation", EmployeeKey, latitude, longitude, accuracy, waktu);
            Console.WriteLine($"Lokasi diterima: {EmployeeKey} => Latitude: {latitude}, Longitude: {longitude}, Accuracy: {accuracy} meter, Waktu: {waktu:yyyy-MM-dd HH:mm:ss}");
        }
    }
}
