using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CsBackend.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CompanyInfo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Symbol = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Sector = table.Column<string>(type: "text", nullable: true),
                    Industry = table.Column<string>(type: "text", nullable: true),
                    Website = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    AssetType = table.Column<string>(type: "text", nullable: true),
                    MarketCap = table.Column<decimal>(type: "numeric", nullable: false),
                    IPODate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PERatio = table.Column<decimal>(type: "numeric", nullable: true),
                    EPS = table.Column<decimal>(type: "numeric", nullable: true),
                    Revenue = table.Column<decimal>(type: "numeric", nullable: true),
                    DividendYield = table.Column<decimal>(type: "numeric", nullable: true),
                    DebtToEquity = table.Column<decimal>(type: "numeric", nullable: true),
                    Country = table.Column<string>(type: "text", nullable: true),
                    Employees = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyInfo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IngestionState",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Source = table.Column<string>(type: "text", nullable: false),
                    Symbol = table.Column<string>(type: "text", nullable: false),
                    LastIngestionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RecordCount = table.Column<int>(type: "integer", nullable: false),
                    LastErrorDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastError = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IngestionState", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ScreeningCriteria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    MinPrice = table.Column<decimal>(type: "numeric", nullable: true),
                    MaxPrice = table.Column<decimal>(type: "numeric", nullable: true),
                    MinVolume = table.Column<long>(type: "bigint", nullable: true),
                    MaxVolume = table.Column<long>(type: "bigint", nullable: true),
                    MinRSI = table.Column<decimal>(type: "numeric", nullable: true),
                    MaxRSI = table.Column<decimal>(type: "numeric", nullable: true),
                    MACDPositive = table.Column<bool>(type: "boolean", nullable: true),
                    PriceAboveSMA200 = table.Column<bool>(type: "boolean", nullable: true),
                    MinPERatio = table.Column<decimal>(type: "numeric", nullable: true),
                    MaxPERatio = table.Column<decimal>(type: "numeric", nullable: true),
                    MinDividendYield = table.Column<decimal>(type: "numeric", nullable: true),
                    Sectors = table.Column<string>(type: "text", nullable: true),
                    Industries = table.Column<string>(type: "text", nullable: true),
                    MinMarketCap = table.Column<long>(type: "bigint", nullable: true),
                    MaxMarketCap = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScreeningCriteria", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Stocks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Symbol = table.Column<string>(type: "text", nullable: false),
                    CompanyName = table.Column<string>(type: "text", nullable: false),
                    Sector = table.Column<string>(type: "text", nullable: true),
                    Industry = table.Column<string>(type: "text", nullable: true),
                    MarketCap = table.Column<decimal>(type: "numeric", nullable: false),
                    DividendYield = table.Column<decimal>(type: "numeric", nullable: true),
                    DividendDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stocks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TechnicalData",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Symbol = table.Column<string>(type: "text", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Open = table.Column<decimal>(type: "numeric", nullable: false),
                    High = table.Column<decimal>(type: "numeric", nullable: false),
                    Low = table.Column<decimal>(type: "numeric", nullable: false),
                    Close = table.Column<decimal>(type: "numeric", nullable: false),
                    Volume = table.Column<long>(type: "bigint", nullable: false),
                    Dividend = table.Column<decimal>(type: "numeric", nullable: false),
                    Split = table.Column<decimal>(type: "numeric", nullable: false),
                    Source = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechnicalData", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TechnicalIndicators",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Symbol = table.Column<string>(type: "text", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    MACD = table.Column<decimal>(type: "numeric", nullable: true),
                    ATR = table.Column<decimal>(type: "numeric", nullable: true),
                    RSI = table.Column<decimal>(type: "numeric", nullable: true),
                    SMA50 = table.Column<decimal>(type: "numeric", nullable: true),
                    SMA200 = table.Column<decimal>(type: "numeric", nullable: true),
                    EMA12 = table.Column<decimal>(type: "numeric", nullable: true),
                    EMA26 = table.Column<decimal>(type: "numeric", nullable: true),
                    SMA20 = table.Column<decimal>(type: "numeric", nullable: true),
                    Volume = table.Column<long>(type: "bigint", nullable: true),
                    VWAP = table.Column<decimal>(type: "numeric", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechnicalIndicators", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Username = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Surname = table.Column<string>(type: "text", nullable: false),
                    AccessPlan = table.Column<string>(type: "text", nullable: false),
                    ApiLimitPerDay = table.Column<int>(type: "integer", nullable: false),
                    ApiLimitPerMinute = table.Column<int>(type: "integer", nullable: false),
                    EmailVerified = table.Column<bool>(type: "boolean", nullable: false),
                    EmailVerificationToken = table.Column<string>(type: "text", nullable: true),
                    EmailVerificationTokenExpiry = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EmailVerifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Discriminator = table.Column<string>(type: "character varying(21)", maxLength: 21, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompanyInfo_Industry",
                table: "CompanyInfo",
                column: "Industry");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyInfo_Sector",
                table: "CompanyInfo",
                column: "Sector");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyInfo_Symbol",
                table: "CompanyInfo",
                column: "Symbol",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScreeningCriteria_UserId",
                table: "ScreeningCriteria",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalData_Date",
                table: "TechnicalData",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalData_Symbol",
                table: "TechnicalData",
                column: "Symbol");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalData_Symbol_Date",
                table: "TechnicalData",
                columns: new[] { "Symbol", "Date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalIndicators_Symbol",
                table: "TechnicalIndicators",
                column: "Symbol");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalIndicators_Symbol_Date",
                table: "TechnicalIndicators",
                columns: new[] { "Symbol", "Date" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompanyInfo");

            migrationBuilder.DropTable(
                name: "IngestionState");

            migrationBuilder.DropTable(
                name: "ScreeningCriteria");

            migrationBuilder.DropTable(
                name: "Stocks");

            migrationBuilder.DropTable(
                name: "TechnicalData");

            migrationBuilder.DropTable(
                name: "TechnicalIndicators");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
