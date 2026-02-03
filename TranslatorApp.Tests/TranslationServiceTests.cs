using Moq;
using Moq.Protected;
using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Backend.Services;

namespace TranslatorApp.Tests
{
	public class TranslationServiceTests
	{
		private TranslationService CreateService(HttpResponseMessage fakeResponse, string envVar = "OPENAI_API_KEY")
		{
			var handlerMock = new Mock<HttpMessageHandler>();
			handlerMock
				.Protected()
				.Setup<Task<HttpResponseMessage>>("SendAsync",
					ItExpr.IsAny<HttpRequestMessage>(),
					ItExpr.IsAny<CancellationToken>())
				.ReturnsAsync(fakeResponse);

			var httpClient = new HttpClient(handlerMock.Object);

			var config = new ConfigurationBuilder().Build();
			var logger = Mock.Of<ILogger<TranslationService>>();

			Environment.SetEnvironmentVariable(envVar, "test-key");
			return new TranslationService(httpClient, config, logger);
		}

		[Fact]
		public async Task TranslateWithChatGptAsync_ShouldReturnTranslatedText_WhenApiResponseIsValid()
		{
			// Arrange
			var json = @"{
            ""choices"": [
                {
                    ""message"": {
                        ""content"": ""Bonjour""
                    }
                }
            ]
        }";
			var response = new HttpResponseMessage(HttpStatusCode.OK)
			{
				Content = new StringContent(json)
			};

			var service = CreateService(response);

			// Act
			var result = await service.TranslateWithChatGptAsync("Hello", "en", "fr");

			// Assert
			Assert.Equal("Bonjour", result);
		}

		[Fact]
		public async Task TranslateWithChatGptAsync_ShouldReturnErrorMessage_WhenApiKeyIsMissing()
		{
			// Arrange
			Environment.SetEnvironmentVariable("OPENAI_API_KEY", null);
			var service = CreateService(new HttpResponseMessage(HttpStatusCode.OK));

			// Act
			var result = await service.TranslateWithChatGptAsync("Hello", "en", "fr");

			// Assert
			Assert.StartsWith("(Hiba", result);
		}

		[Fact]
		public async Task TranslateWithChatGptAsync_ShouldReturnError_WhenContentIsMissing()
		{
			var json = @"{
				""choices"": [
					{
						""message"": { }
					}
				]
			}";
			var response = new HttpResponseMessage(HttpStatusCode.OK)
			{
				Content = new StringContent(json)
			};

			var service = CreateService(response);
			var result = await service.TranslateWithChatGptAsync("Hello", "en", "fr");

			Assert.StartsWith("(Hiba", result);
		}

		[Fact]
		public async Task TranslateWithChatGptAsync_ShouldReturnErrorMessage_WhenHttpFails()
		{
			var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
			{
				Content = new StringContent("Server error")
			};

			var service = CreateService(response);

			var result = await service.TranslateWithChatGptAsync("Hello", "en", "fr");

			Assert.StartsWith("(Hiba", result);
		}

		[Fact]
		public async Task TranslateWithDeepLAsync_ShouldReturnTranslatedText_WhenApiResponseIsValid()
		{
			var json = @"{
				""translations"": [
					{ ""text"": ""Bonjour"" }
				]
			}";
			var response = new HttpResponseMessage(HttpStatusCode.OK)
			{
				Content = new StringContent(json)
			};

			var service = CreateService(response, "DEEPL_API_KEY");
			var result = await service.TranslateWithDeepLAsync("Hello", "en", "fr");

			Assert.Equal("Bonjour", result);
		}

		[Fact]
		public async Task TranslateWithDeepLAsync_ShouldReturnErrorMessage_WhenApiKeyIsMissing()
		{
			Environment.SetEnvironmentVariable("DEEPL_API_KEY", null);
			var service = CreateService(new HttpResponseMessage(HttpStatusCode.OK), "DEEPL_API_KEY");

			var result = await service.TranslateWithDeepLAsync("Hello", "en", "fr");

			Assert.StartsWith("(Hiba", result);
		}

		[Fact]
		public async Task TranslateWithDeepLAsync_ShouldReturnError_WhenContentIsMissing()
		{
			var json = @"{
				""choices"": [
					{
						""message"": { }
					}
				]
			}";
			var response = new HttpResponseMessage(HttpStatusCode.OK)
			{
				Content = new StringContent(json)
			};

			var service = CreateService(response);
			var result = await service.TranslateWithDeepLAsync("Hello", "en", "fr");

			Assert.StartsWith("(Hiba", result);
		}

		[Fact]
		public async Task TranslateWithDeepLAsync_ShouldReturnErrorMessage_WhenHttpFails()
		{
			var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
			{
				Content = new StringContent("Server error")
			};

			var service = CreateService(response);

			var result = await service.TranslateWithDeepLAsync("Hello", "en", "fr");

			Assert.StartsWith("(Hiba", result);
		}

		[Fact]
		public async Task TranslateWithGoogleUnofficialAsync_ShouldReturnTranslatedText_WhenApiResponseIsValid()
		{
			var json = @"[[[ ""Bonjour"", ""Hello"", null, null ]], null, ""en""]";
			var response = new HttpResponseMessage(HttpStatusCode.OK)
			{
				Content = new StringContent(json)
			};

			var service = CreateService(response);
			var result = await service.TranslateWithGoogleUnofficialAsync("Hello", "en", "fr");

			Assert.Equal("Bonjour", result);
		}

		[Fact]
		public async Task TranslateWithGoogleUnofficialAsync_ShouldReturnErrorMessage_WhenInvalidJson()
		{
			var invalidJson = @"{ bad json }";
			var response = new HttpResponseMessage(HttpStatusCode.OK)
			{
				Content = new StringContent(invalidJson)
			};

			var service = CreateService(response);
			var result = await service.TranslateWithGoogleUnofficialAsync("Hello", "en", "fr");

			Assert.Contains("Hiba", result);
		}

		[Fact]
		public async Task TranslateWithMicrosoftAsync_ShouldReturnTranslatedText_WhenApiResponseIsValid()
		{
			var json = @"[
				{
					""translations"": [
						{ ""text"": ""Bonjour"" }
					]
				}
			]";
			var response = new HttpResponseMessage(HttpStatusCode.OK)
			{
				Content = new StringContent(json)
			};

			var service = CreateService(response, "MICROSOFT_TRANSLATOR_KEY");
			var result = await service.TranslateWithMicrosoftAsync("Hello", "en", "fr");

			Assert.Equal("Bonjour", result);
		}

		[Fact]
		public async Task TranslateWithMicrosoftAsync_ShouldReturnErrorMessage_WhenApiKeyIsMissing()
		{
			Environment.SetEnvironmentVariable("MICROSOFT_TRANSLATOR_KEY", null);
			var service = CreateService(new HttpResponseMessage(HttpStatusCode.OK), "MICROSOFT_TRANSLATOR_KEY");

			var result = await service.TranslateWithMicrosoftAsync("Hello", "en", "fr");

			Assert.StartsWith("(Hiba", result);
		}

		[Fact]
		public async Task TranslateWithMicrosoftAsync_ShouldReturnError_WhenContentIsMissing()
		{
			var json = @"{
				""choices"": [
					{
						""message"": { }
					}
				]
			}";
			var response = new HttpResponseMessage(HttpStatusCode.OK)
			{
				Content = new StringContent(json)
			};

			var service = CreateService(response);
			var result = await service.TranslateWithMicrosoftAsync("Hello", "en", "fr");

			Assert.StartsWith("(Hiba", result);
		}

		[Fact]
		public async Task TranslateWithMicrosoftAsync_ShouldReturnErrorMessage_WhenHttpFails()
		{
			var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
			{
				Content = new StringContent("Server error")
			};

			var service = CreateService(response);

			var result = await service.TranslateWithMicrosoftAsync("Hello", "en", "fr");

			Assert.StartsWith("(Hiba", result);
		}
	}
}