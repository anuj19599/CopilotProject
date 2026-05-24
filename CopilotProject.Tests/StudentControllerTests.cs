using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using CopilotProject.Models;

namespace CopilotProject.Tests;

public class StudentControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public StudentControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAll_ReturnsSuccessAndInitialStudents()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/Student");

        response.EnsureSuccessStatusCode();
        var students = await response.Content.ReadFromJsonAsync<List<Student>>();
        Assert.IsNotNull(students);
        Assert.IsTrue(students.Count >= 2);
    }

    [Fact]
    public async Task Create_And_Get_ReturnsCreatedAndFound()
    {
        var client = _factory.CreateClient();
        var newStudent = new Student { Name = "Test User", Email = "test@example.com", Mobile = "1112223333", Course = "Test Course" };

        var createResponse = await client.PostAsJsonAsync("/Student", newStudent);
        Assert.AreEqual(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<Student>();
        Assert.IsNotNull(created);
        Assert.IsTrue(created.Id > 0);

        var getResponse = await client.GetAsync($"/Student/{created.Id}");
        getResponse.EnsureSuccessStatusCode();
        var fetched = await getResponse.Content.ReadFromJsonAsync<Student>();
        Assert.AreEqual(created.Id, fetched.Id);
        Assert.AreEqual(newStudent.Email, fetched.Email);
    }

    [Fact]
    public async Task Patch_UpdatesSingleField()
    {
        var client = _factory.CreateClient();

        // Create a student
        var newStudent = new Student { Name = "Patch User", Email = "patch@example.com", Mobile = "0001112222", Course = "PatchCourse" };
        var createResponse = await client.PostAsJsonAsync("/Student", newStudent);
        var created = await createResponse.Content.ReadFromJsonAsync<Student>();
        Assert.IsNotNull(created);

        // Prepare patch document to replace email
        // JsonPatch paths are case-sensitive and should match the JSON property names used by the API
        var patchDoc = new[] { new { op = "replace", path = "/Email", value = "patched@example.com" } };
        var patchResponse = await client.PatchAsJsonAsync($"/Student/{created.Id}", patchDoc);
        Assert.AreEqual(HttpStatusCode.NoContent, patchResponse.StatusCode);

        var getResponse = await client.GetAsync($"/Student/{created.Id}");
        var fetched = await getResponse.Content.ReadFromJsonAsync<Student>();
        Assert.AreEqual("patched@example.com", fetched.Email);
    }
}
