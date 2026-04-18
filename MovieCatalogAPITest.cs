using System;
using System.Net;
using System.Text.Json;
using RestSharp;
using RestSharp.Authenticators;

using MovieCatalog_BackendTestAutomation_Exam.Models;

namespace MovieCatalog_BackendTestAutomation_Exam
{
    [TestFixture]
    public class Tests
    {
        private RestClient client;
        private static string? lastMovieID;

        private const string baseURL = "http://144.91.123.158:5000/api";

        private const string loginEmail = "rz@mail.com";
        private const string loginPass = "myPassword";

        [OneTimeSetUp]
        public void Setup()
        {
            string jwtToken = GetJwtToken(loginEmail, loginPass);

            var options = new RestClientOptions(baseURL)
            {
                Authenticator = new JwtAuthenticator(jwtToken)
            };

            this.client = new RestClient(options);
        }

        private string GetJwtToken(string email, string password)
        {
            var tempClient = new RestClient(baseURL);
            var request = new RestRequest("/User/Authentication", Method.Post);
            request.AddJsonBody(new { email, password });

            var response = tempClient.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var content = JsonSerializer.Deserialize<JsonElement>(response.Content);
                string token = content.GetProperty("accessToken").ToString();

                if (string.IsNullOrWhiteSpace(token))
                {
                    throw new InvalidOperationException("Failed to retrieve token");
                }
                return token;
            }

            throw new InvalidOperationException($"Failed to authenticate. Status code: {response.StatusCode}, Response: {response.Content}");
        }

        [Order(1)]
        [Test]
        public void AddMovie_WithRequiredFields_Returns200OK()
        {
            var movieBody = new MovieDTO
            {
                Title = "My new Movie",
                Description = "Detailed Description...",
                IsWatched = false
            };

            var request = new RestRequest("/Movie/Create", Method.Post);
            request.AddJsonBody(movieBody);

            var response = this.client.Execute(request);
            var responseItem = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(responseItem, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Expect status code 200 OK");
                Assert.That(responseItem.Msg, Is.EqualTo("Movie created successfully!"));
            });

            Assert.That(responseItem.Movie, Is.Not.Null, "Expected a Movie object in the response");
            Assert.That(responseItem.Movie.Id, Is.Not.Null.And.Not.Empty, "Expected returned Movie.Id to not be null or empty");

            lastMovieID = responseItem.Movie.Id;
        }

        [Order(2)]
        [Test]
        public void EditMovie_UsingLastCreatedID_Returns200OK()
        {
            var editedMovieBody = new MovieDTO
            {
                Title = "My edited Movie",
                Description = "Edited Description..."
            };

            var request = new RestRequest("/Movie/Edit", Method.Put);
            request.AddQueryParameter("movieId", lastMovieID);
            request.AddJsonBody(editedMovieBody);

            var response = this.client.Execute(request);
            var responseItem = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(responseItem, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Expect status code 200 OK");
                Assert.That(responseItem.Msg, Is.EqualTo("Movie edited successfully!"));
            });
        }

        [Order(3)]
        [Test]
        public void ListAllMovies_Returns200OKNonEmptyArr()
        {
            var request = new RestRequest("/Catalog/All", Method.Get);

            var response = this.client.Execute(request);
            var responseItems = JsonSerializer.Deserialize<List<MovieDTO>>(response.Content);

            Assert.That(responseItems, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Expect status code 200 OK");
                Assert.That(responseItems, Is.Not.Null.And.Not.Empty);
            });
        }

        [Order(4)]
        [Test]
        public void DeleteLastMovie_Returns200OK()
        {
            var request = new RestRequest("/Movie/Delete", Method.Delete);
            request.AddQueryParameter("movieId", lastMovieID);

            var response = this.client.Execute(request);
            var responseItem = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(responseItem, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Expect status code 200 OK");
                Assert.That(responseItem.Msg, Is.EqualTo("Movie deleted successfully!"));
            });
        }

        [Order(5)]
        [Test]
        public void CreateMovie_Missingields_Returns400BadRequestt()
        {
            var movieBody = new MovieDTO
            {
                Title = "",
                Description = ""
            };

            var request = new RestRequest("/Movie/Create", Method.Post);
            request.AddJsonBody(movieBody);

            var response = this.client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), "Expect status code 400 BadRequest");
        }

        [Order(6)]
        [Test]
        public void EditMovie_WithInvalidID_Returns400BadRequest()
        {
            var editedMovieBody = new MovieDTO
            {
                Title = "My edited Movie",
                Description = "Edited Description..."
            };

            var request = new RestRequest("/Movie/Edit", Method.Put);
            request.AddQueryParameter("movieId", "invalid-id");
            request.AddJsonBody(editedMovieBody);

            var response = this.client.Execute(request);
            var responseItem = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(responseItem, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), "Expect status code 400 BadRequest");
                Assert.That(responseItem.Msg, Is.EqualTo("Unable to edit the movie! Check the movieId parameter or user verification!"));
            });
        }

        [Order(7)]
        [Test]
        public void DeleteMovie_WithInvalID_Returns400BadRequest()
        {
            var request = new RestRequest("/Movie/Delete", Method.Delete);
            request.AddQueryParameter("movieId", "invalid-id");

            var response = this.client.Execute(request);
            var responseItem = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(responseItem, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), "Expect status code 400 BadRequest");
                Assert.That(responseItem.Msg, Is.EqualTo("Unable to delete the movie! Check the movieId parameter or user verification!"));
            });
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            this.client?.Dispose();
        }

        // CI smoke change: verifies GitHub Actions runs on push.
    }
}