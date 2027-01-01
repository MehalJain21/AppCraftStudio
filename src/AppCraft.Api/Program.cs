using System.Text;
using AppCraft.Application;
using AppCraft.Application.Auth;
using AppCraft.Application.Projects;
using AppCraft.Application.Teams;
using AppCraft.Infrastructure.Auth;
using AppCraft.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using AppCraft.Application.Tables;
using AppCraft.Application.Code;
using AppCraft.Application.Pages;
using AppCraft.Application.Testing;
using AppCraft.Api.Hubs;
using AppCraft.Application.Publishing;

var builder = WebApplication.CreateBuilder(args);

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is missing. Add it with user-secrets.");

builder.Services.AddControllers();

builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, context, ct) =>
{
    document.Components ??= new OpenApiComponents();
    document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
    document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    };
    document.Security ??= [];
    document.Security.Add(new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
    return Task.CompletedTask;
}));

builder.Services.AddDbContext<AppDbContext>(options => options
    .UseNpgsql(builder.Configuration.GetConnectionString("Default"))
    .UseSnakeCaseNamingConvention());

// repositories and services
builder.Services.AddScoped<IUserReader, UserReader>();
builder.Services.AddScoped<IUserWriter, UserWriter>();
builder.Services.AddScoped<IProjectReader, ProjectReader>();
builder.Services.AddScoped<IProjectWriter, ProjectWriter>();
builder.Services.AddScoped<ITeamReader, TeamReader>();
builder.Services.AddScoped<ITeamWriter, TeamWriter>();
builder.Services.AddSingleton<IPasswordService, PasswordService>();
builder.Services.AddSingleton<ITokenService, TokenService>();

// handlers
builder.Services.AddScoped<ICommandHandler<RegisterCommand, Result<AuthResponse>>, RegisterHandler>();
builder.Services.AddScoped<ICommandHandler<LoginCommand, Result<AuthResponse>>, LoginHandler>();
builder.Services.AddScoped<IQueryHandler<ListProjectsQuery, IEnumerable<ProjectItem>>, ListProjectsHandler>();
builder.Services.AddScoped<ICommandHandler<CreateProjectCommand, Result<Guid?>>, CreateProjectHandler>();
builder.Services.AddScoped<ICommandHandler<CopyProjectCommand, Result<Guid?>>, CopyProjectHandler>();
builder.Services.AddScoped<ICommandHandler<DeleteProjectCommand, bool>, DeleteProjectHandler>();
builder.Services.AddScoped<IQueryHandler<ListTeamsQuery, IEnumerable<TeamItem>>, ListTeamsHandler>();
builder.Services.AddScoped<IQueryHandler<ListMembersQuery, IEnumerable<MemberItem>>, ListMembersHandler>();
builder.Services.AddScoped<ICommandHandler<InviteMemberCommand, Result<string>>, InviteMemberHandler>();
builder.Services.AddScoped<ICommandHandler<AcceptInviteCommand, Result<bool>>, AcceptInviteHandler>();

builder.Services.AddScoped<ITableReader, TableReader>();
builder.Services.AddScoped<ITableWriter, TableWriter>();
builder.Services.AddScoped<ICommandHandler<CreateTableCommand, Result<Guid>>, CreateTableHandler>();
builder.Services.AddScoped<IQueryHandler<ListTablesQuery, IEnumerable<TableItem>>, ListTablesHandler>();

builder.Services.AddScoped<IFieldReader, FieldReader>();
builder.Services.AddScoped<IFieldWriter, FieldWriter>();
builder.Services.AddScoped<ICommandHandler<CreateFieldCommand, Result<Guid>>, CreateFieldHandler>();
builder.Services.AddScoped<IQueryHandler<ListFieldsQuery, IEnumerable<FieldItem>>, ListFieldsHandler>();

builder.Services.AddScoped<ILinkReader, LinkReader>();
builder.Services.AddScoped<ILinkWriter, LinkWriter>();
builder.Services.AddScoped<ICommandHandler<CreateLinkCommand, Result<Guid>>, CreateLinkHandler>();
builder.Services.AddScoped<IQueryHandler<ListLinksQuery, IEnumerable<LinkItem>>, ListLinksHandler>();


builder.Services.AddScoped<IDesignRemover, DesignRemover>();
builder.Services.AddScoped<ICommandHandler<DeleteDesignCommand, Result<bool>>, DeleteDesignHandler>();

builder.Services.AddScoped<IDesignReader, DesignReader>();
builder.Services.AddScoped<ICodeGenerator, CodeGenerator>();
builder.Services.AddScoped<IQueryHandler<GetCodeQuery, List<CodeFile>>, GetCodeHandler>();

builder.Services.AddScoped<IPageReader, PageReader>();
builder.Services.AddScoped<IPageWriter, PageWriter>();
builder.Services.AddScoped<ICommandHandler<CreatePageCommand, Result<Guid>>, CreatePageHandler>();
builder.Services.AddScoped<ICommandHandler<SaveLayoutCommand, Result<bool>>, SaveLayoutHandler>();
builder.Services.AddScoped<ICommandHandler<DeletePageCommand, Result<bool>>, DeletePageHandler>();
builder.Services.AddScoped<IQueryHandler<ListPagesQuery, IEnumerable<PageItem>>, ListPagesHandler>();
builder.Services.AddScoped<IQueryHandler<GetPageQuery, PageDetail?>, GetPageHandler>();

builder.Services.AddScoped<ITestRunner, TestRunner>();
builder.Services.AddScoped<ICommandHandler<RunTestsCommand, Result<TestReport>>, RunTestsHandler>();


builder.Services.AddSignalR();
builder.Services.AddScoped<IVersionStore, VersionStore>();
builder.Services.AddScoped<ICommandHandler<PublishCommand, Result<int>>, PublishHandler>();

builder.Services.AddScoped<IVersionReader, VersionReader>();
builder.Services.AddScoped<IQueryHandler<GetPublishedQuery, PublishedVersion?>, GetPublishedHandler>();

builder.Services.AddScoped<IActionStore, ActionStore>();
builder.Services.AddScoped<ICommandHandler<RecordActionCommand, Result<bool>>, RecordActionHandler>();

builder.Services.AddScoped<IQueryHandler<RehearsalQuery, Result<RehearsalReport>>, RehearsalHandler>();

builder.Services.AddScoped<IQueryHandler<HistoryQuery, Result<History>>, HistoryHandler>();
builder.Services.AddScoped<ICommandHandler<RestoreVersionCommand, Result<int>>, RestoreVersionHandler>();

builder.Services.AddHttpClient<AppCraft.Application.Interfaces.IAiService,
    AppCraft.Infrastructure.Services.GeminiService>();
builder.Services.AddScoped<AppCraft.Application.Handlers.SuggestDesignHandler>();

builder.Services.AddScoped<AppCraft.Application.Handlers.ExplainErrorHandler>();

builder.Services.AddScoped<AppCraft.Application.Publishing.IDashboardReader,
    AppCraft.Infrastructure.Data.DashboardReader>();
builder.Services.AddScoped<AppCraft.Application.Publishing.DashboardHandler>();

builder.Services.AddScoped<AppCraft.Application.Publishing.IFailureStore,
    AppCraft.Infrastructure.Data.FailureStore>();

    builder.Services.AddScoped<IRowStore, AppCraft.Infrastructure.Data.RowStore>();
builder.Services.AddScoped<ICommandHandler<SaveRowCommand, Result<bool>>, SaveRowHandler>();
builder.Services.AddScoped<IQueryHandler<ListRowsQuery, List<Dictionary<string, string>>>, ListRowsHandler>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = "AppCraft",
            ValidAudience = "AppCraft",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };

                options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Query["access_token"];

                if (!string.IsNullOrEmpty(token) && context.Request.Path.StartsWithSegments("/api/hubs"))
                    context.Token = token;

                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "AppCraft API"));
}

// serve the built React files
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapHub<PublishHub>("/api/hubs/publish");

// wrong API address gives 404, any other address opens React
app.MapFallback("/api/{**path}", () => Results.NotFound());
app.MapFallbackToFile("index.html");

app.Run();