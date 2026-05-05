using Azure.AI.OpenAI;
using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml;

namespace StoryCreator.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public string StoryContent { get; set; }

        [BindProperty]
        public IFormFile UploadedDocument { get; set; }
        public string FilePath { get; set; }
        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public void OnPost()
        {
            if (UploadedDocument != null && UploadedDocument.Length > 0)
            {
                using var stream = new MemoryStream();
                UploadedDocument.CopyTo(stream);
                stream.Position = 0;
                
                // Save the uploaded file to a temporary location
                var tempFilePath = Path.GetTempFileName();
                using (var fileStream = new FileStream(tempFilePath, FileMode.Create))
                {
                    stream.CopyTo(fileStream);
                }

                // Read the content from the uploaded Word document
                string Requirement = ReadTestCasesFromWordDocument(tempFilePath);

                // Pass the content to the AI model
                ProcessTestCaseContent(Requirement);

                // Clean up the temporary file
                System.IO.File.Delete(tempFilePath);
            }
        }

        private void ProcessTestCaseContent(string Requirement)
        {
            string endpoint = "https://aiscenarios.openai.azure.com/";
            string key = "BAeJwdrldHt6yfjX4EGp5qyzdA1NHkSjq7vLKvv3pQlTulGYbNMcJQQJ99AKACYeBjFXJ3w3AAABACOGcPfO"; // Replace with your actual API key
            string deploymentName = "gpt-4-2";

            OpenAIClient client = new(new Uri(endpoint), new AzureKeyCredential(key));

            string prompt = $@"
Generate only testscenarios for  the following Requirement. 
Format the output as plain text without bold or special formatting. 
Write the testscenarios continuously until the line ends

Business Requirement:
{Requirement}";




            ChatCompletionsOptions chatCompletionsOptions = new ChatCompletionsOptions()
            {
                Messages =
                {
                    new ChatMessage(ChatRole.System, "You are a helpful AI bot."),
                    new ChatMessage(ChatRole.User, prompt)
                }
            };

            try
            {
                // Send the request to OpenAI
                ChatCompletions chatCompletionsResponse = client.GetChatCompletions(deploymentName, chatCompletionsOptions);

                // Store the generated content
                StoryContent = chatCompletionsResponse.Choices[0].Message.Content;

                // Log the generated content
                _logger.LogInformation($"Generated Story Content: {StoryContent}");

                // Sanitize filename
                string sanitizedFilename = SanitizeFileName($"{Guid.NewGuid()}");

                // Log the sanitized filename
                _logger.LogInformation($"Sanitized Filename: {sanitizedFilename}");
                string fileName = "TestScenario_Generator.docx";  // Unique filename

                // Define the directory where the document will be saved
                string storiesDirectory = Path.Combine("C:", "story-generator-main", "wwwroot", "stories");

                // Ensure the directory exists
                if (!Directory.Exists(storiesDirectory))
                {
                    Directory.CreateDirectory(storiesDirectory);
                }

                // Full file path with .docx extension
                //string filePath = Path.Combine(storiesDirectory, sanitizedFilename + ".docx");
                
                /*
                // Check if the full path exceeds the maximum length
                if (filePath.Length > 255)
                {
                    _logger.LogWarning($"Filename is too long, truncating: {filePath}");
                    filePath = filePath.Substring(0, 255);
                }
                */
               
                FilePath = Path.Combine(storiesDirectory, fileName); // Full file path to save document

                SaveStoryContentToWordDocument(StoryContent, FilePath); // Save to Word document

                // Set the relative file path to display on the webpage
                FilePath = "/stories/" + fileName; // Set the relative path for display
                // Save the content to the Word document
                //SaveStoryContentToWordDocument(StoryContent, filePath);
            }
            catch (Exception ex)
            {
                // Log any errors that occur
                _logger.LogError($"Error during OpenAI request: {ex.Message}");
            }
        }

        private string ReadTestCasesFromWordDocument(string filePath)
        {
            using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(filePath, false))
            {
                Body body = wordDoc.MainDocumentPart.Document.Body;
                return body.InnerText;
            }
        }

        private string SanitizeFileName(string filename)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            string sanitizedFileName = string.Join("_", filename.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries));

            if (sanitizedFileName.Length > 255)
            {
                sanitizedFileName = sanitizedFileName.Substring(0, 255);
            }

            return sanitizedFileName;
        }

        private void SaveStoryContentToWordDocument(string storyContent, string filePath)
        {
            try
            {
                using (WordprocessingDocument wordDoc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document))
                {
                    MainDocumentPart mainPart = wordDoc.AddMainDocumentPart();
                    mainPart.Document = new Document(
                        new Body(
                            new Paragraph(
                                new Run(new Text(storyContent))
                            )
                        )
                    );
                    wordDoc.Save();
                    _logger.LogInformation($"Word document saved successfully at: {filePath}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error saving Word document: {ex.Message}");
            }
        }
    }

    public class StoryDetails
    {
        public string TestcaseKeyword { get; set; }
    }
}