using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OnePlay.Application.Auth.Comands;
using OnePlay.Application.Common.Interfaces;
using OnePlay.Application.Playlist.Commands;
using OnePlay.Application.Spotify.Commands;
using OnePlay.Application.YoutubeDL.Comands;
using OnePlay.Domain.Stores;
using OnePlay.Infrastructure.Auth;
using OnePlay.Infrastructure.Configurators;
using OnePlay.Infrastructure.Option;
using OnePlay.Infrastructure.Persistence;
using OnePlay.Infrastructure.Persistence.LastFm;
using OnePlay.Infrastructure.Persistence.Service;
using OnePlay.Infrastructure.Persistence.Services;
using OnePlay.Infrastructure.Persistence.Spotify;
using OnePlay.Infrastructure.Persistence.Stores;
using OnePlay.Infrastructure.Persistence.Youtube;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. настройки из appsettings.json
builder.Services.Configure<AuthOptions>(
    builder.Configuration.GetSection(AuthOptions.SectionName));
// 2. Регистрируем конфигуратор для JwtBearerOptions
builder.Services.AddSingleton<IConfigureOptions<JwtBearerOptions>, JwtBearerOptionsConfigurator>();
// 3. Добавляем авторизацию и аутентификацию
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddAuthorization();

string connectionString;

#if DEBUG
connectionString = builder.Configuration.GetConnectionString("DebugConnection");
#else
connectionString = builder.Configuration.GetConnectionString("ReleaseConnection");
#endif
// 4. Контекст подключения к бд
builder.Services.AddDbContext<DataBaseContext>(options =>
{
    options.UseNpgsql(
        connectionString,
        npgsqlOptions => npgsqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorCodesToAdd: null
        )
    );
});

builder.Services.AddHttpClient();

// 5. Контекст Youtube
builder.Services.Configure<YouTubeDIOptions>(
    builder.Configuration.GetSection("YoutubeDISettings"));

builder.Services.Configure<LastFMOptions>(
    builder.Configuration.GetSection("LastFMOptions"));

builder.Services.Configure<SpotifyOptions>(
    builder.Configuration.GetSection("SpotifyOptions"));

// 6. Инфраструктурные сервисы
builder.Services.AddSingleton<JwtCookieService>();
builder.Services.AddSingleton<YoutubeDLService>();
builder.Services.AddSingleton<YouTubeSearchService>();
builder.Services.AddSingleton<LastFMService>();
builder.Services.AddSingleton<ISpotifyService,SpotifyService>();
builder.Services.AddSingleton<UriService>();
builder.Services.AddScoped<IYouTubeService, LocalYouTubeService>();
builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<ImageDownloadService>();
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ISongRepository, SongRepository>();
builder.Services.AddScoped<IPlayListRepository, PlaylistRepository>();

// 7. Подключаем MediatR (ищет хэндлеры в сборке)
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(LoginUserHandler).Assembly));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(RegisterUserHandler).Assembly));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(RefreshTokenHandler).Assembly));

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetYouTubeSongHandler).Assembly));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetYouTubeAlbumHandler).Assembly));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetYouTubeListOfSongsHandler).Assembly));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetStreamByYoutubeIdHandler).Assembly));

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(AddSongsToPlaylistHandler).Assembly));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreatePlaylistHandler).Assembly));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(DeletePlaylistHandler).Assembly));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetPlaylistByIdHandler).Assembly));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(RemoveSongsFromPlaylistHandler).Assembly));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(UpdatePlaylistNameHandler).Assembly));


builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetAuthorizeUrlHandler).Assembly));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetSpotifyAuthStatusHandler).Assembly));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetSpotifyCallbackHandler).Assembly));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetSpotifyRefreshTokenHandler).Assembly));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetSpotifyTokenHandler).Assembly));

var app = builder.Build();




// Configure the HTTP request pipeline.
    app.UseSwagger();
    app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCookiePolicy(new CookiePolicyOptions
{
    MinimumSameSitePolicy = SameSiteMode.Strict,
    HttpOnly = HttpOnlyPolicy.Always,
    Secure = CookieSecurePolicy.Always
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
