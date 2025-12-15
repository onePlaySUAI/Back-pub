using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace OnePlay.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSongs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
          

            migrationBuilder.CreateTable(
                name: "YoutubeSongs",
                columns: table => new
                {
                    YouTubeId = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    AuthorName = table.Column<string>(type: "text", nullable: false),
                    AlbumName = table.Column<string>(type: "text", nullable: false),
                    LastFMMbId = table.Column<string>(type: "text", nullable: false),
                    ImageSet_SmallImage = table.Column<byte[]>(type: "bytea", nullable: true),
                    ImageSet_MediumImage = table.Column<byte[]>(type: "bytea", nullable: true),
                    ImageSet_LargeImage = table.Column<byte[]>(type: "bytea", nullable: true),
                    ImageSet_ExtraLargeImage = table.Column<byte[]>(type: "bytea", nullable: true),
                    ImageSet_MegaImage = table.Column<byte[]>(type: "bytea", nullable: true),
                    ImageSet_ContentType = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YoutubeSongs", x => x.YouTubeId);
                });

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropTable(
                name: "YoutubeSongs");
        }
    }
}
