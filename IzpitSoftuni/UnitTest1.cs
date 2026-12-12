using System.Net;
using System.Text.Json;
using IzpitSoftuni;
using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;

namespace IzpitSoftuni
{
    [TestFixture]
    public class StorySpoilerTests
    {
        private RestClient client = null!;
        private static string createdStoryId = null!;
        private const string baseUrl = "http://144.91.123.158:100/api";

        [OneTimeSetUp]
        public void Setup()
        {
            string token = GetJwtToken("Chipppo", "Chipppo123!");
            var options = new RestClientOptions(baseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            };
            client = new RestClient(options);
        }

        [Test, Order(1)]
        public void CreateStory_WithRequiredFields_ShouldReturnCreated()
        {
            var story = new StoryDTO
            {
                Title = $"Test Story {Guid.NewGuid():N}",
                Description = "Test spoiler description"
            };
            var request = new RestRequest("/Story/Create", Method.Post);
            request.AddJsonBody(story);
            var response = client.Execute<ApiResponseDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.StoryId, Is.Not.Null.And.Not.Empty);
            Assert.That(response.Data.Msg, Is.EqualTo("Successfully created!"));
            createdStoryId = response.Data.StoryId!;
        }

        [Test, Order(2)]
        public void EditCreatedStory_ShouldReturnOk()
        {
            var updatedStory = new StoryDTO
            {
                Title = $"Edited Story {Guid.NewGuid():N}",
                Description = "Updated spoiler description",
                Url = ""
            };
            var request = new RestRequest($"/Story/Edit/{createdStoryId}", Method.Put);
            request.AddJsonBody(updatedStory);
            var response = client.Execute<ApiResponseDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Msg, Is.EqualTo("Successfully edited"));
        }

        [Test, Order(3)]
        public void GetAllStories_ShouldReturnNonEmptyList()
        {
            var request = new RestRequest("/Story/All", Method.Get);
            var response = client.Execute<List<StoryDTO>>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null.And.Not.Empty);
        }

        [Test, Order(4)]
        public void DeleteCreatedStory_ShouldReturnOk()
        {
            var request = new RestRequest($"/Story/Delete/{createdStoryId}", Method.Delete);
            var response = client.Execute<ApiResponseDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Msg, Is.EqualTo("Deleted successfully!"));
        }

        [Test, Order(5)]
        public void CreateStory_WithoutRequiredFields_ShouldReturnBadRequest()
        {
            var incompleteStory = new StoryDTO();
            var request = new RestRequest("/Story/Create", Method.Post);
            request.AddJsonBody(incompleteStory);
            var response = client.Execute<ApiResponseDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test, Order(6)]
        public void EditNonExistingStory_ShouldReturnNotFound()
        {
            string nonExistingId = "non-existing-id-12345";
            var story = new StoryDTO
            {
                Title = "Non Existing Title",
                Description = "Non Existing Description",
                Url = ""
            };
            var request = new RestRequest($"/Story/Edit/{nonExistingId}", Method.Put);
            request.AddJsonBody(story);
            var response = client.Execute<ApiResponseDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(response.Data?.Msg, Is.EqualTo("No spoilers..."));
        }

        [Test, Order(7)]
        public void DeleteNonExistingStory_ShouldReturnBadRequest()
        {
            string nonExistingId = "non-existing-id-12345";
            var request = new RestRequest($"/Story/Delete/{nonExistingId}", Method.Delete);
            var response = client.Execute<ApiResponseDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Data?.Msg, Is.EqualTo("Unable to delete this story spoiler!"));
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            client?.Dispose();
        }

        private string GetJwtToken(string username, string password)
        {
            var loginClient = new RestClient(baseUrl);
            var request = new RestRequest("/User/Authentication", Method.Post);
            request.AddJsonBody(new { userName = username, password });
            var response = loginClient.Execute(request);
            var json = JsonSerializer.Deserialize<JsonElement>(response.Content!);
            return json.GetProperty("accessToken").GetString() ?? string.Empty;
        }
    }
}