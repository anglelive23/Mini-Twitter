using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mini_Twitter.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261130215326_InitialSqlServer : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "security");

        migrationBuilder.CreateTable(
            name: "Modules",
            schema: "security",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Modules", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Roles",
            schema: "security",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Roles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            schema: "security",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                FirstName = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                LastName = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                Bio = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                FollowersCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                FollowingCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                AccessFailedCount = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "RoleAccessModules",
            schema: "security",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ModuleId = table.Column<int>(type: "int", nullable: false),
                CanRead = table.Column<bool>(type: "bit", nullable: false),
                CanWrite = table.Column<bool>(type: "bit", nullable: false),
                CanUpdate = table.Column<bool>(type: "bit", nullable: false),
                CanDelete = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RoleAccessModules", x => x.Id);
                table.ForeignKey(
                    name: "FK_RoleAccessModules_Modules_ModuleId",
                    column: x => x.ModuleId,
                    principalSchema: "security",
                    principalTable: "Modules",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RoleAccessModules_Roles_RoleId",
                    column: x => x.RoleId,
                    principalSchema: "security",
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RoleClaims",
            schema: "security",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_RoleClaims_Roles_RoleId",
                    column: x => x.RoleId,
                    principalSchema: "security",
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RefreshTokens",
            schema: "security",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ExpiresOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                RevokedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                table.ForeignKey(
                    name: "FK_RefreshTokens_Users_ApplicationUserId",
                    column: x => x.ApplicationUserId,
                    principalSchema: "security",
                    principalTable: "Users",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Tweets",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Context = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                LikesCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                RetweetCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValue: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tweets", x => x.Id);
                table.ForeignKey(
                    name: "FK_Tweets_Users_UserId",
                    column: x => x.UserId,
                    principalSchema: "security",
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserClaims",
            schema: "security",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserClaims_Users_UserId",
                    column: x => x.UserId,
                    principalSchema: "security",
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserFollowers",
            columns: table => new
            {
                FolloweeId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                FollowerId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserFollowers", x => new { x.FollowerId, x.FolloweeId });
                table.ForeignKey(
                    name: "FK_UserFollowers_Users_FolloweeId",
                    column: x => x.FolloweeId,
                    principalSchema: "security",
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_UserFollowers_Users_FollowerId",
                    column: x => x.FollowerId,
                    principalSchema: "security",
                    principalTable: "Users",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "UserLogins",
            schema: "security",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_UserLogins_Users_UserId",
                    column: x => x.UserId,
                    principalSchema: "security",
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserRoles",
            schema: "security",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_UserRoles_Roles_RoleId",
                    column: x => x.RoleId,
                    principalSchema: "security",
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_UserRoles_Users_UserId",
                    column: x => x.UserId,
                    principalSchema: "security",
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserTokens",
            schema: "security",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_UserTokens_Users_UserId",
                    column: x => x.UserId,
                    principalSchema: "security",
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Retweets",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                TweetId = table.Column<int>(type: "int", nullable: false),
                CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValue: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Retweets", x => x.Id);
                table.ForeignKey(
                    name: "FK_Retweets_Tweets_TweetId",
                    column: x => x.TweetId,
                    principalTable: "Tweets",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Retweets_Users_UserId",
                    column: x => x.UserId,
                    principalSchema: "security",
                    principalTable: "Users",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Replies",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Context = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                TweetId = table.Column<int>(type: "int", nullable: true),
                RetweetId = table.Column<int>(type: "int", nullable: true),
                CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValue: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Replies", x => x.Id);
                table.ForeignKey(
                    name: "FK_Replies_Retweets_RetweetId",
                    column: x => x.RetweetId,
                    principalTable: "Retweets",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Replies_Tweets_TweetId",
                    column: x => x.TweetId,
                    principalTable: "Tweets",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Replies_Users_UserId",
                    column: x => x.UserId,
                    principalSchema: "security",
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_RefreshTokens_ApplicationUserId",
            schema: "security",
            table: "RefreshTokens",
            column: "ApplicationUserId");

        migrationBuilder.CreateIndex(
            name: "IX_Replies_RetweetId",
            table: "Replies",
            column: "RetweetId");

        migrationBuilder.CreateIndex(
            name: "IX_Replies_TweetId",
            table: "Replies",
            column: "TweetId");

        migrationBuilder.CreateIndex(
            name: "IX_Replies_UserId",
            table: "Replies",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Retweets_TweetId",
            table: "Retweets",
            column: "TweetId");

        migrationBuilder.CreateIndex(
            name: "IX_Retweets_UserId",
            table: "Retweets",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_RoleAccessModules_ModuleId",
            schema: "security",
            table: "RoleAccessModules",
            column: "ModuleId");

        migrationBuilder.CreateIndex(
            name: "IX_RoleAccessModules_RoleId",
            schema: "security",
            table: "RoleAccessModules",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "IX_RoleClaims_RoleId",
            schema: "security",
            table: "RoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            schema: "security",
            table: "Roles",
            column: "NormalizedName",
            unique: true,
            filter: "[NormalizedName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Tweets_UserId",
            table: "Tweets",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_UserClaims_UserId",
            schema: "security",
            table: "UserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_UserFollowers_FolloweeId",
            table: "UserFollowers",
            column: "FolloweeId");

        migrationBuilder.CreateIndex(
            name: "IX_UserLogins_UserId",
            schema: "security",
            table: "UserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_UserRoles_RoleId",
            schema: "security",
            table: "UserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            schema: "security",
            table: "Users",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            schema: "security",
            table: "Users",
            column: "NormalizedUserName",
            unique: true,
            filter: "[NormalizedUserName] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "RefreshTokens",
            schema: "security");

        migrationBuilder.DropTable(
            name: "Replies");

        migrationBuilder.DropTable(
            name: "RoleAccessModules",
            schema: "security");

        migrationBuilder.DropTable(
            name: "RoleClaims",
            schema: "security");

        migrationBuilder.DropTable(
            name: "UserClaims",
            schema: "security");

        migrationBuilder.DropTable(
            name: "UserFollowers");

        migrationBuilder.DropTable(
            name: "UserLogins",
            schema: "security");

        migrationBuilder.DropTable(
            name: "UserRoles",
            schema: "security");

        migrationBuilder.DropTable(
            name: "UserTokens",
            schema: "security");

        migrationBuilder.DropTable(
            name: "Retweets");

        migrationBuilder.DropTable(
            name: "Modules",
            schema: "security");

        migrationBuilder.DropTable(
            name: "Roles",
            schema: "security");

        migrationBuilder.DropTable(
            name: "Tweets");

        migrationBuilder.DropTable(
            name: "Users",
            schema: "security");
    }
}
