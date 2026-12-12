using RestSharp;
using RestSharp.Authenticators;
using StorySpoilTests.DTO;
using System.Net;
using System.Text.Json;

namespace StorySpoilTests
{
    [TestFixture]
    public class StorySpoilerTests
    {
        private RestClient client;

        private static string token;
        private static string storyId;

        private const string BaseUrl = "http://144.91.123.158:100";

        [OneTimeSetUp]
        public void Setup()
        {
            var loginClient = new RestClient(BaseUrl);

            var request = new RestRequest("/api/User/Authentication", Method.Post);

            request.AddJsonBody(new
            {
                userName = "diyana6",
                password = "didi123"
            });

            var response = loginClient.Execute(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                "Authentication failed");

            var loginData =
                JsonSerializer.Deserialize<LoginResponseDTO>(response.Content);

            Assert.That(loginData,
                Is.Not.Null,
                "Login response data is null");

            Assert.That(loginData!.AccessToken,
                Is.Not.Null.And.Not.Empty,
                "Access token is missing");

            token = loginData.AccessToken;

            var options = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            };

            client = new RestClient(options);
        }

        [OneTimeTearDown]
        public void DisposeClient()
        {
            client?.Dispose();
        }

        [Test]
        [Order(1)]
        public void CreateStorySpoiler_ShouldCreateSuccessfully()
        {
            var story = new StoryDTO
            {
                Title = "Exam Story",
                Description = "Exam Description",
                Url = ""
            };

            var request = new RestRequest("/api/Story/Create", Method.Post);

            request.AddJsonBody(story);

            var response = client.Execute(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.Created));

            var responseData =
                JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(responseData, Is.Not.Null);

            Assert.That(responseData!.StoryId,
                Is.Not.Null.And.Not.Empty);

            Assert.That(responseData.Msg,
                Is.EqualTo("Successfully created!"));

            storyId = responseData.StoryId;
        }

        [Test]
        [Order(2)]
        public void EditStorySpoiler_ShouldEditSuccessfully()
        {
            var editedStory = new StoryDTO
            {
                Title = "Edited Story",
                Description = "Edited Description",
                Url = ""
            };

            var request =
                new RestRequest($"/api/Story/Edit/{storyId}", Method.Put);

            request.AddJsonBody(editedStory);

            var response = client.Execute(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            var responseData =
                JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(responseData, Is.Not.Null);

            Assert.That(responseData!.Msg,
                Is.EqualTo("Successfully edited"));
        }

        [Test]
        [Order(3)]
        public void GetAllStories_ShouldReturnStories()
        {
            var request = new RestRequest("/api/Story/All", Method.Get);

            var response = client.Execute(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            var stories = JsonDocument.Parse(response.Content);

            Assert.That(stories.RootElement.GetArrayLength(),
                Is.GreaterThan(0));
        }

        [Test]
        [Order(4)]
        public void DeleteStorySpoiler_ShouldDeleteSuccessfully()
        {
            var request =
                new RestRequest($"/api/Story/Delete/{storyId}", Method.Delete);

            var response = client.Execute(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            var responseData =
                JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(responseData, Is.Not.Null);

            Assert.That(responseData!.Msg,
                Is.EqualTo("Deleted successfully!"));
        }

        [Test]
        [Order(5)]
        public void CreateStoryWithoutRequiredFields_ShouldReturnBadRequest()
        {
            var request =
                new RestRequest("/api/Story/Create", Method.Post);

            request.AddJsonBody(new { });

            var response = client.Execute(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        [Order(6)]
        public void EditNonExistingStory_ShouldReturnNotFound()
        {
            var fakeId = "12345678-1234-1234-1234-123456789999";

            var story = new StoryDTO
            {
                Title = "Test",
                Description = "Test",
                Url = ""
            };

            var request =
                new RestRequest($"/api/Story/Edit/{fakeId}", Method.Put);

            request.AddJsonBody(story);

            var response = client.Execute(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.NotFound));

            Assert.That(response.Content,
                Does.Contain("No spoilers"));
        }

        [Test]
        [Order(7)]
        public void DeleteNonExistingStory_ShouldReturnBadRequest()
        {
            var fakeId = "12345678-1234-1234-1234-123456789999";

            var request =
                new RestRequest($"/api/Story/Delete/{fakeId}", Method.Delete);

            var response = client.Execute(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest));

            Assert.That(response.Content,
                Does.Contain("Unable to delete this story spoiler!"));
        }
    }
}