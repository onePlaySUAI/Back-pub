using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using OnePlay.Domain.Models;
using OnePlay.Domain.Models.Auth;
using OnePlay.Infrastructure.Option;

namespace OnePlay.Infrastructure.Persistence
{
    public class DataBaseContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<YoutubeSong> YoutubeSongs { get; set; }
        public DbSet<PlaylistSong> PlaylistSongs { get; set; }
        public DbSet<PlayList> Playlists { get; set; }
        public DataBaseContext(DbContextOptions<DataBaseContext> options) : base(options)
        {
            // Создание базы данных и применение миграций при необходимости
            try
            {

                // Этот метод проверяет, существует ли база данных, и если ее нет, создает базу и всю схему, определенную в модели (то есть все таблицы будут созданы). Если база существует, метод ничего не делает. Главное, что этот метод не использует миграции и не ведет историю миграций, поэтому его применяют для простых сценариев (например, для тестовых или демо-проектов), когда не планируется дальнейшее развитие схемы через EF Core миграции.
                //!!!!!! НЕ ИСПОЛЬЗУЕМ В НАШЕМ ПРОЕКТЕ, ИНАЧЕ ТЕРЯЕТСЯ ВОЗМОЖНОСТЬ МИГРАЦИЙ ИЗМЕНЕНИЙ В СУЩЕСТВУЮЩИЕ ТАБЛИЦЫ!!!!!!!!!!
                //Database.EnsureCreated();

// Этот метод выполняет миграции: если база данных не существует, она создается и применяются все миграции, создающие таблицы.
// Если же база уже существует и миграции применены, то никаких изменений не происходит. 
// Однако, если база существует, но по каким - то причинам в ней отсутствует служебная таблица миграций(__EFMigrationsHistory) 
// или схема БД не соответствует миграциям, то при попытке запуска миграций могут возникнуть конфликты(например, ошибка, что таблица уже существует).
                Database.Migrate(); // Проверяем, нужна ли миграция, и применяем ее (если БД отсутствует, создается автоматически)
            }
            catch (Exception ex)
            {
                // Логируем ошибку, но не останавливаем выполнение
                Console.WriteLine($"Ошибка миграции базы данных: {ex.Message}");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
            .HasIndex(u => u.PublicId)
            .IsUnique();

            modelBuilder.Entity<User>()
                .Property(u => u.PublicId)
                .HasColumnType("uuid");

            modelBuilder.Entity<PlayList>()
                .Property(u => u.PublicId)
                .HasColumnType("uuid");

            modelBuilder.Entity<PlaylistSong>()
                .HasKey(ps => ps.localId);

            modelBuilder.Entity<PlaylistSong>()
                .Property(u => u.localId)
                .HasColumnType("uuid");

            modelBuilder.Entity<YoutubeSong>()
                .HasKey(s => s.YouTubeId);

            modelBuilder.Entity<YoutubeSong>()
                .OwnsOne(s => s.ImageSet, imageSet =>
                {
                    imageSet.Property(i => i.SmallImage).HasColumnType("bytea");
                    imageSet.Property(i => i.MediumImage).HasColumnType("bytea");
                    imageSet.Property(i => i.LargeImage).HasColumnType("bytea");
                    imageSet.Property(i => i.ExtraLargeImage).HasColumnType("bytea");
                    imageSet.Property(i => i.MegaImage).HasColumnType("bytea");
                });
        }
    }
}
