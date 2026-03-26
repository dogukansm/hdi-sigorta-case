using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HDI.Frameworks.Repository.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AGREEMENTS",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TENANT_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DESCRIPTION = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    START_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    END_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RISK_THRESHOLD = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    STATUS = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATED_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AGREEMENTS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PARTNERS",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TENANT_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CODE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    API_KEY = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CONTACT_EMAIL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STATUS = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATED_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PARTNERS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TENANTS",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CODE = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DOMAIN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DESCRIPTION = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STATUS = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATED_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TENANTS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "FINANCIAL_STATEMENT",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TENANT_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AGREEMENT_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PERIOD_START = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PERIOD_END = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TOTAL_RISK = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TOTAL_REVENUE = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NET_PROFIT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    STATUS = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATED_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FINANCIAL_STATEMENT", x => x.ID);
                    table.ForeignKey(
                        name: "FK_FINANCIAL_STATEMENT_AGREEMENTS_AGREEMENT_ID",
                        column: x => x.AGREEMENT_ID,
                        principalTable: "AGREEMENTS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KEYWORDS",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WORD = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WEIGHT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AGREEMENT_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STATUS = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATED_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KEYWORDS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_KEYWORDS_AGREEMENTS_AGREEMENT_ID",
                        column: x => x.AGREEMENT_ID,
                        principalTable: "AGREEMENTS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AGREEMENT_PARTNERS",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AGREEMENT_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PARTNER_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    STATUS = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATED_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AGREEMENT_PARTNERS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_AGREEMENT_PARTNERS_AGREEMENTS_AGREEMENT_ID",
                        column: x => x.AGREEMENT_ID,
                        principalTable: "AGREEMENTS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AGREEMENT_PARTNERS_PARTNERS_PARTNER_ID",
                        column: x => x.PARTNER_ID,
                        principalTable: "PARTNERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BUSINESS_TOPICS",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TENANT_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TITLE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CONTENT = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PARTNER_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AGREEMENT_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CALCULATED_RISK = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IS_PROCESSED = table.Column<bool>(type: "bit", nullable: false),
                    STATUS = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATED_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BUSINESS_TOPICS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BUSINESS_TOPICS_AGREEMENTS_AGREEMENT_ID",
                        column: x => x.AGREEMENT_ID,
                        principalTable: "AGREEMENTS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BUSINESS_TOPICS_PARTNERS_PARTNER_ID",
                        column: x => x.PARTNER_ID,
                        principalTable: "PARTNERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "APP_ROLES",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TENANT_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DESCRIPTION = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NORMALIZED_NAME = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CONCURRENCY_STAMP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STATUS = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATED_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_ROLES", x => x.ID);
                    table.ForeignKey(
                        name: "FK_APP_ROLES_TENANTS_TENANT_ID",
                        column: x => x.TENANT_ID,
                        principalTable: "TENANTS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "APP_USERS",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TENANT_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FIRSTNAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    USERNAME = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    LASTNAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NORMALIZED_USERNAME = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EMAIL = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NORMALIZED_EMAIL = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EMAIL_CONFIRMED = table.Column<bool>(type: "bit", nullable: false),
                    PASSWORD_HASH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SECURITY_STAMP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CONCURRENCY_STAMP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PHONENUMBER = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PHONENUMBER_CONFIRMED = table.Column<bool>(type: "bit", nullable: false),
                    TWO_FACTOR_ENABLED = table.Column<bool>(type: "bit", nullable: false),
                    LOCKOUT_END = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LOCKOUT_ENABLED = table.Column<bool>(type: "bit", nullable: false),
                    ACCESS_FAILED_COUNT = table.Column<int>(type: "int", nullable: false),
                    STATUS = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATED_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_USERS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_APP_USERS_TENANTS_TENANT_ID",
                        column: x => x.TENANT_ID,
                        principalTable: "TENANTS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FORECAST",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FINANCIAL_STATEMENT_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FORECAST_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PREDICTED_RISK = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PREDICTED_REVENUE = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FORECAST_STATUS = table.Column<int>(type: "int", nullable: false),
                    STATUS = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATED_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FORECAST", x => x.ID);
                    table.ForeignKey(
                        name: "FK_FORECAST_FINANCIAL_STATEMENT_FINANCIAL_STATEMENT_ID",
                        column: x => x.FINANCIAL_STATEMENT_ID,
                        principalTable: "FINANCIAL_STATEMENT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KEYWORD_MATCHES",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BUSINESS_TOPIC_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    KEYWORD_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OCCURRENCE_COUNT = table.Column<int>(type: "int", nullable: false),
                    STATUS = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATED_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KEYWORD_MATCHES", x => x.ID);
                    table.ForeignKey(
                        name: "FK_KEYWORD_MATCHES_BUSINESS_TOPICS_BUSINESS_TOPIC_ID",
                        column: x => x.BUSINESS_TOPIC_ID,
                        principalTable: "BUSINESS_TOPICS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KEYWORD_MATCHES_KEYWORDS_KEYWORD_ID",
                        column: x => x.KEYWORD_ID,
                        principalTable: "KEYWORDS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RISK_ANALYSES",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BUSINESS_TOPIC_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AGREEMENT_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RISK_SCORE = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RISK_LEVEL = table.Column<int>(type: "int", nullable: false),
                    NOTES = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STATUS = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATED_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RISK_ANALYSES", x => x.ID);
                    table.ForeignKey(
                        name: "FK_RISK_ANALYSES_AGREEMENTS_AGREEMENT_ID",
                        column: x => x.AGREEMENT_ID,
                        principalTable: "AGREEMENTS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RISK_ANALYSES_BUSINESS_TOPICS_BUSINESS_TOPIC_ID",
                        column: x => x.BUSINESS_TOPIC_ID,
                        principalTable: "BUSINESS_TOPICS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ROLE_CLAIMS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ROLE_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CLAIM_TYPE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CLAIM_VALUE = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ROLE_CLAIMS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ROLE_CLAIMS_APP_ROLES_ROLE_ID",
                        column: x => x.ROLE_ID,
                        principalTable: "APP_ROLES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "REFRESH_TOKENS",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    APP_USER_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TOKEN = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EXPIRES_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IS_REVOKED = table.Column<bool>(type: "bit", nullable: false),
                    STATUS = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATED_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_REFRESH_TOKENS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_REFRESH_TOKENS_APP_USERS_APP_USER_ID",
                        column: x => x.APP_USER_ID,
                        principalTable: "APP_USERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "USER_CLAIMS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    USER_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CLAIM_TYPE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CLAIM_VALUE = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USER_CLAIMS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_USER_CLAIMS_APP_USERS_USER_ID",
                        column: x => x.USER_ID,
                        principalTable: "APP_USERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "USER_LOGINS",
                columns: table => new
                {
                    USER_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PROVIDER_KEY = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PROVIDER_DISPLAY_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LOGIN_PROVIDER = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USER_LOGINS", x => new { x.LOGIN_PROVIDER, x.PROVIDER_KEY });
                    table.ForeignKey(
                        name: "FK_USER_LOGINS_APP_USERS_USER_ID",
                        column: x => x.USER_ID,
                        principalTable: "APP_USERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "USER_ROLES",
                columns: table => new
                {
                    USER_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ROLE_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USER_ROLES", x => new { x.USER_ID, x.ROLE_ID });
                    table.ForeignKey(
                        name: "FK_USER_ROLES_APP_ROLES_ROLE_ID",
                        column: x => x.ROLE_ID,
                        principalTable: "APP_ROLES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_USER_ROLES_APP_USERS_USER_ID",
                        column: x => x.USER_ID,
                        principalTable: "APP_USERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "USER_TOKENS",
                columns: table => new
                {
                    USER_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LOGIN_PROVIDER = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    VALUE = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USER_TOKENS", x => new { x.USER_ID, x.LOGIN_PROVIDER, x.NAME });
                    table.ForeignKey(
                        name: "FK_USER_TOKENS_APP_USERS_USER_ID",
                        column: x => x.USER_ID,
                        principalTable: "APP_USERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FORECAST_AUDIT",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FORECAST_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ACTUAL_RISK = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ACTUAL_REVENUE = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DEVIATION_PERCENT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AUDIT_NOTES = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STATUS = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UPDATED_AT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FORECAST_AUDIT", x => x.ID);
                    table.ForeignKey(
                        name: "FK_FORECAST_AUDIT_FORECAST_FORECAST_ID",
                        column: x => x.FORECAST_ID,
                        principalTable: "FORECAST",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AGREEMENT_PARTNERS_AGREEMENT_ID",
                table: "AGREEMENT_PARTNERS",
                column: "AGREEMENT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_AGREEMENT_PARTNERS_PARTNER_ID_AGREEMENT_ID",
                table: "AGREEMENT_PARTNERS",
                columns: new[] { "PARTNER_ID", "AGREEMENT_ID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_APP_ROLES_TENANT_ID",
                table: "APP_ROLES",
                column: "TENANT_ID");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "APP_ROLES",
                column: "NORMALIZED_NAME",
                unique: true,
                filter: "[NORMALIZED_NAME] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "APP_USERS",
                column: "NORMALIZED_EMAIL");

            migrationBuilder.CreateIndex(
                name: "IX_APP_USERS_TENANT_ID",
                table: "APP_USERS",
                column: "TENANT_ID");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "APP_USERS",
                column: "NORMALIZED_USERNAME",
                unique: true,
                filter: "[NORMALIZED_USERNAME] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESS_TOPICS_AGREEMENT_ID",
                table: "BUSINESS_TOPICS",
                column: "AGREEMENT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_BUSINESS_TOPICS_PARTNER_ID",
                table: "BUSINESS_TOPICS",
                column: "PARTNER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_FINANCIAL_STATEMENT_AGREEMENT_ID",
                table: "FINANCIAL_STATEMENT",
                column: "AGREEMENT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_FORECAST_FINANCIAL_STATEMENT_ID",
                table: "FORECAST",
                column: "FINANCIAL_STATEMENT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_FORECAST_AUDIT_FORECAST_ID",
                table: "FORECAST_AUDIT",
                column: "FORECAST_ID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KEYWORD_MATCHES_BUSINESS_TOPIC_ID",
                table: "KEYWORD_MATCHES",
                column: "BUSINESS_TOPIC_ID");

            migrationBuilder.CreateIndex(
                name: "IX_KEYWORD_MATCHES_KEYWORD_ID",
                table: "KEYWORD_MATCHES",
                column: "KEYWORD_ID");

            migrationBuilder.CreateIndex(
                name: "IX_KEYWORDS_AGREEMENT_ID",
                table: "KEYWORDS",
                column: "AGREEMENT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_REFRESH_TOKENS_APP_USER_ID",
                table: "REFRESH_TOKENS",
                column: "APP_USER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_RISK_ANALYSES_AGREEMENT_ID",
                table: "RISK_ANALYSES",
                column: "AGREEMENT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_RISK_ANALYSES_BUSINESS_TOPIC_ID",
                table: "RISK_ANALYSES",
                column: "BUSINESS_TOPIC_ID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ROLE_CLAIMS_ROLE_ID",
                table: "ROLE_CLAIMS",
                column: "ROLE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_TENANTS_CODE",
                table: "TENANTS",
                column: "CODE",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_USER_CLAIMS_USER_ID",
                table: "USER_CLAIMS",
                column: "USER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_USER_LOGINS_USER_ID",
                table: "USER_LOGINS",
                column: "USER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_USER_ROLES_ROLE_ID",
                table: "USER_ROLES",
                column: "ROLE_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AGREEMENT_PARTNERS");

            migrationBuilder.DropTable(
                name: "FORECAST_AUDIT");

            migrationBuilder.DropTable(
                name: "KEYWORD_MATCHES");

            migrationBuilder.DropTable(
                name: "REFRESH_TOKENS");

            migrationBuilder.DropTable(
                name: "RISK_ANALYSES");

            migrationBuilder.DropTable(
                name: "ROLE_CLAIMS");

            migrationBuilder.DropTable(
                name: "USER_CLAIMS");

            migrationBuilder.DropTable(
                name: "USER_LOGINS");

            migrationBuilder.DropTable(
                name: "USER_ROLES");

            migrationBuilder.DropTable(
                name: "USER_TOKENS");

            migrationBuilder.DropTable(
                name: "FORECAST");

            migrationBuilder.DropTable(
                name: "KEYWORDS");

            migrationBuilder.DropTable(
                name: "BUSINESS_TOPICS");

            migrationBuilder.DropTable(
                name: "APP_ROLES");

            migrationBuilder.DropTable(
                name: "APP_USERS");

            migrationBuilder.DropTable(
                name: "FINANCIAL_STATEMENT");

            migrationBuilder.DropTable(
                name: "PARTNERS");

            migrationBuilder.DropTable(
                name: "TENANTS");

            migrationBuilder.DropTable(
                name: "AGREEMENTS");
        }
    }
}
