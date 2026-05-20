using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ServiceCatalog.DAL;
using ServiceCatalog.DAL.Repositories;
using ServiceCatalog.Models.Entities;
using ServiceCatalog.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ISysAdminRepository, SysAdminRepository>();
builder.Services.AddScoped<IServisRepository, ServisRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IServisService, ServisService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
    });

builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    var adminRepo = scope.ServiceProvider.GetRequiredService<ISysAdminRepository>();
    if (!await adminRepo.AnyAsync())
    {
        await adminRepo.AddAsync(new SysAdmin
        {
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123")
        });
    }

    if (!db.KonteynerServisler.Any())
    {
        var mockServisler = new List<KonteynerServis>
        {
            new() {
                ServisAdi = "nginx-proxy",
                PortNumarasi = 80,
                ImajTipi = "Docker",
                Aciklama = "Ana reverse proxy. Tüm dış trafiği ilgili konteynerlere yönlendirir. Let's Encrypt SSL terminasyonu burada yapılır.",
                SanallaştırmaPlatformu = "Proxmox 8.2 (LXC üzerinde)",
                OlusturulmaTarihi = DateTime.Now.AddDays(-120)
            },
            new() {
                ServisAdi = "postgres-db",
                PortNumarasi = 5432,
                ImajTipi = "Docker",
                Aciklama = "Merkezi PostgreSQL 16 veritabanı. Gitea, Nextcloud ve diğer servislerin verilerini barındırır. Günlük yedek alınır.",
                SanallaştırmaPlatformu = "Proxmox 8.2 (LXC üzerinde)",
                OlusturulmaTarihi = DateTime.Now.AddDays(-118)
            },
            new() {
                ServisAdi = "jellyfin",
                PortNumarasi = 8096,
                ImajTipi = "Docker",
                Aciklama = "Medya sunucusu. Film, dizi ve müzik kütüphanesini yönetir. NFS mount üzerinden NAS'a erişir.",
                SanallaştırmaPlatformu = "Proxmox 8.2 (LXC üzerinde)",
                OlusturulmaTarihi = DateTime.Now.AddDays(-95)
            },
            new() {
                ServisAdi = "pihole",
                PortNumarasi = 53,
                ImajTipi = "Docker",
                Aciklama = "Ağ genelinde DNS tabanlı reklam engelleyici. DHCP sunucusu olarak da yapılandırılmıştır.",
                SanallaştırmaPlatformu = "Proxmox 8.2 (LXC üzerinde)",
                OlusturulmaTarihi = DateTime.Now.AddDays(-110)
            },
            new() {
                ServisAdi = "gitea",
                PortNumarasi = 3000,
                ImajTipi = "Docker",
                Aciklama = "Self-hosted Git servisi. Ekip içi kod depolarını, CI/CD pipeline'larını ve paket kayıt defterini yönetir.",
                SanallaştırmaPlatformu = "Proxmox 8.2 (LXC üzerinde)",
                OlusturulmaTarihi = DateTime.Now.AddDays(-105)
            },
            new() {
                ServisAdi = "home-assistant",
                PortNumarasi = 8123,
                ImajTipi = "Virtual Machine (KVM/QEMU)",
                Aciklama = "Ev otomasyon merkezi. Zigbee cihazları, enerji izleme ve sensörler bu servis üzerinden yönetilir.",
                SanallaştırmaPlatformu = "Proxmox 8.2",
                OlusturulmaTarihi = DateTime.Now.AddDays(-88)
            },
            new() {
                ServisAdi = "nextcloud",
                PortNumarasi = 443,
                ImajTipi = "LXC",
                Aciklama = "Kişisel bulut depolama ve ofis uygulamaları. CalDAV/CardDAV ile takvim ve rehber senkronizasyonu sağlar.",
                SanallaştırmaPlatformu = "Proxmox 8.2",
                OlusturulmaTarihi = DateTime.Now.AddDays(-77)
            },
            new() {
                ServisAdi = "proxmox-backup",
                PortNumarasi = 8007,
                ImajTipi = "Bare-metal",
                Aciklama = "Proxmox Backup Server. VM ve LXC snapshot'larını zamanlanmış görevlerle alır, deduplication ile disk kullanımını azaltır.",
                SanallaştırmaPlatformu = "Debian 12 (Bare-metal)",
                OlusturulmaTarihi = DateTime.Now.AddDays(-130)
            },
            new() {
                ServisAdi = "samba-share",
                PortNumarasi = 445,
                ImajTipi = "Systemd Service",
                Aciklama = "Yerel ağda dosya paylaşımı. Windows ve Linux istemcileri için SMB protokolü üzerinden NAS dizinlerini paylaşır.",
                SanallaştırmaPlatformu = "Debian 13 (Bare-metal)",
                OlusturulmaTarihi = DateTime.Now.AddDays(-60)
            },
            new() {
                ServisAdi = "grafana",
                PortNumarasi = 3001,
                ImajTipi = "Docker",
                Aciklama = "İzleme ve gözlemlenebilirlik paneli. Prometheus metrikleri ve sunucu kaynak kullanımını görselleştirir.",
                SanallaştırmaPlatformu = "Proxmox 8.2 (LXC üzerinde)",
                OlusturulmaTarihi = DateTime.Now.AddDays(-45)
            },
            new() {
                ServisAdi = "vaultwarden",
                PortNumarasi = 8080,
                ImajTipi = "Docker",
                Aciklama = "Self-hosted Bitwarden uyumlu şifre yöneticisi. Tüm cihazlarda şifreli senkronizasyon sağlar.",
                SanallaştırmaPlatformu = "Proxmox 8.2 (LXC üzerinde)",
                OlusturulmaTarihi = DateTime.Now.AddDays(-30)
            },
            new() {
                ServisAdi = "dev-vm",
                PortNumarasi = 22,
                ImajTipi = "Virtual Machine (KVM/QEMU)",
                Aciklama = "Geliştirme ortamı VM. Ubuntu 24.04 LTS, .NET 10 SDK ve Docker Engine kurulu. SSH ile erişilir.",
                SanallaştırmaPlatformu = "Proxmox 8.2",
                OlusturulmaTarihi = DateTime.Now.AddDays(-15)
            },
        };

        db.KonteynerServisler.AddRange(mockServisler);
        await db.SaveChangesAsync();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Servis}/{action=Index}/{id?}");

app.Run();
