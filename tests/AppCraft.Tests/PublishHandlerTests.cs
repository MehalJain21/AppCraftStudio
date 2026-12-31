using AppCraft.Application.Code;
using AppCraft.Application.Pages;
using AppCraft.Application.Publishing;
using AppCraft.Application.Tables;
using AppCraft.Application.Testing;
using AppCraft.Domain;
using Xunit;

namespace AppCraft.Tests;

public class PublishHandlerTests
{
    [Fact]
    public async Task Failed_tests_block_publishing()
    {
        var fake = new Fakes { TestsPass = false };

        await Publish(fake);

        Assert.Equal(0, fake.SavedVersions);
        var failure = Assert.Single(fake.Failures);
        Assert.Contains("Save row", failure.Message);
    }

    [Fact]
    public async Task Passed_tests_save_a_version()
    {
        var fake = new Fakes { TestsPass = true };

        await Publish(fake);

        Assert.Equal(1, fake.SavedVersions);
        Assert.Empty(fake.Failures);
    }

    [Fact]
    public async Task Other_users_cannot_publish()
    {
        var fake = new Fakes { TestsPass = true, Allowed = false };

        await Publish(fake);

        Assert.Equal(0, fake.SavedVersions);
        Assert.Empty(fake.Failures);
    }

    private static async Task Publish(Fakes fake)
    {
        var handler = new PublishHandler(fake, fake, fake, fake, fake, fake, fake, fake);
        var command = new PublishCommand(Guid.NewGuid(), Guid.NewGuid(), _ => Task.CompletedTask);

        await handler.Handle(command, CancellationToken.None);
    }

    // one class that pretends to be all 8 parts
    private class Fakes : IPageWriter, IPageReader, ITableReader, IDesignReader,
        ICodeGenerator, ITestRunner, IVersionStore, IFailureStore
    {
        public bool Allowed = true;
        public bool TestsPass;
        public int SavedVersions;
        public List<PublishFailure> Failures = [];

        private readonly Guid pageId = Guid.NewGuid();

        public Task<bool> CanEdit(Guid projectId, Guid userId, CancellationToken ct) =>
            Task.FromResult(Allowed);

        public Task<IEnumerable<PageItem>> Pages(Guid projectId, Guid userId, CancellationToken ct) =>
            Task.FromResult<IEnumerable<PageItem>>([new(pageId, "Home")]);

        public Task<PageDetail?> Page(Guid projectId, Guid id, Guid userId, CancellationToken ct) =>
            Task.FromResult<PageDetail?>(new(id, "Home", "[]"));

        public Task<IEnumerable<TableItem>> Tables(Guid projectId, Guid userId, CancellationToken ct) =>
            Task.FromResult<IEnumerable<TableItem>>([]);

        public Task<List<TableDesign>> Read(Guid projectId, Guid userId, CancellationToken ct) =>
            Task.FromResult<List<TableDesign>>([new("Students", [new("Name", "Text", true, 100)])]);

        public List<CodeFile> Generate(List<TableDesign> tables) => [new("Student.cs", "")];

        public Task<TestReport> Run(List<CodeFile> files, CancellationToken ct) =>
            Task.FromResult(new TestReport(
                TestsPass,
                [new("Save row", TestsPass, TestsPass ? null : "Name is missing")],
                ""));

        public Task<int> Add(Guid projectId, string snapshot, CancellationToken ct) =>
            Task.FromResult(++SavedVersions);

        public Task Add(PublishFailure failure, CancellationToken ct)
        {
            Failures.Add(failure);
            return Task.CompletedTask;
        }

        // not used when publishing
        public Task Add(AppPage page, CancellationToken ct) => throw new NotImplementedException();
        public Task<bool> NameExists(Guid projectId, string name, CancellationToken ct) => throw new NotImplementedException();
        public Task<bool> SaveLayout(Guid projectId, Guid id, string layout, CancellationToken ct) => throw new NotImplementedException();
        public Task<bool> Delete(Guid projectId, Guid id, CancellationToken ct) => throw new NotImplementedException();
    }
}