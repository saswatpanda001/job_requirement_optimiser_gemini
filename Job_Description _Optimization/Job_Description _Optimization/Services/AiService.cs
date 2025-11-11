
using Job_Description_Optimization.DTOs;
using System.Text;
using System.Text.Json;


namespace Job_Description_Optimization.Models.Services
{
    public class GeminiAIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<GeminiAIService> _logger;

        public GeminiAIService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<GeminiAIService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<string> AnalyzeJobDescriptionAsync(string content)
        {
            var apiKey = _configuration["Gemini:ApiKey"];

            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogWarning("Gemini API key not configured. Using mock analysis.");
                return GenerateMockAnalysis(content);
            }

            var prompt = $@"You are an expert HR analyst. Analyze this job description and return ONLY valid JSON.

Job Description:
{content}

Return this exact JSON structure:
{{
  ""overallScore"": 72,
  ""matchabilityScore"": 68,
  ""categories"": [
    {{
      ""name"": ""Job Title"",
      ""score"": 8,
      ""maxScore"": 10,
      ""priority"": ""Critical"",
      ""issues"": [
        {{
          ""id"": 1,
          ""text"": ""Issue description"",
          ""severity"": ""critical"",
          ""suggestion"": ""Recommendation"",
          ""original"": ""Original text"",
          ""suggested"": ""Improved text"",
          ""accepted"": null
        }}
      ]
    }},
    {{
      ""name"": ""Bias & Compliance"",
      ""score"": 5,
      ""maxScore"": 10,
      ""priority"": ""Critical"",
      ""issues"": []
    }},
    {{
      ""name"": ""Responsibilities"",
      ""score"": 7,
      ""maxScore"": 10,
      ""priority"": ""Recommended"",
      ""issues"": []
    }},
    {{
      ""name"": ""Qualifications"",
      ""score"": 6,
      ""maxScore"": 10,
      ""priority"": ""Critical"",
      ""issues"": []
    }},
    {{
      ""name"": ""Language Clarity"",
      ""score"": 8,
      ""maxScore"": 10,
      ""priority"": ""Recommended"",
      ""issues"": []
    }}
  ],
  ""matchabilityHints"": {{
    ""keyFieldsCoverage"": 75,
    ""missingKeywords"": [""SQL"", ""Python""],
    ""readinessLevel"": ""Good"",
    ""suggestions"": [""Add technical skills"", ""Include salary range""]
  }}
}}

Analyze for: job title clarity, bias/discrimination, vague language, missing qualifications, completeness.
Return ONLY the JSON, no markdown or explanation.";

            try
            {
                var requestBody = new
                {
                    contents = new[]
                    {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            },
                    generationConfig = new
                    {
                        temperature = 0.7,
                        maxOutputTokens = 8000
                    }
                };

                var json = JsonSerializer.Serialize(requestBody);
                using var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

                var requestUrl = $"https://generativelanguage.googleapis.com/v1/models/gemini-2.5-flash:generateContent?key={apiKey}";
                _logger.LogInformation("Sending request to Gemini API...");

                using var response = await _httpClient.PostAsync(requestUrl, httpContent);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Gemini API returned error {StatusCode}: {Response}",
                        response.StatusCode, responseContent);

                    return GenerateMockJobDescription(prompt);
                }

                // Safely parse the JSON
                JsonElement result;
                try
                {
                    result = JsonSerializer.Deserialize<JsonElement>(responseContent);
                }
                catch (JsonException jsonEx)
                {
                    _logger.LogError(jsonEx, "Failed to parse Gemini API response: {Response}", responseContent);
                    return GenerateMockJobDescription(prompt);
                }

                // Validate structure: candidates → content → parts → text
                if (!result.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
                {
                    _logger.LogWarning("Gemini response has no candidates. Using mock data.");
                    return GenerateMockJobDescription(prompt);
                }

                var candidate = candidates[0];

                if (!candidate.TryGetProperty("content", out var contentElement))
                {
                    _logger.LogWarning("Gemini response missing 'content' element. Using mock data.");
                    return GenerateMockJobDescription(prompt);
                }

                if (!contentElement.TryGetProperty("parts", out var parts) || parts.GetArrayLength() == 0)
                {
                    _logger.LogWarning("Gemini response missing 'parts'. Using mock data.");
                    return GenerateMockJobDescription(prompt);
                }

                var aiResponse = parts[0].GetProperty("text").GetString();

                if (string.IsNullOrWhiteSpace(aiResponse))
                {
                    _logger.LogWarning("Gemini returned empty text content. Using mock data.");
                    return GenerateMockJobDescription(prompt);
                }

                // Clean up markdown/code formatting
                aiResponse = aiResponse.Replace("```json", "").Replace("```", "").Trim();

                _logger.LogInformation("Successfully generated job description using Gemini API.");
                return aiResponse;
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Network or connectivity issue when calling Gemini API.");
                return GenerateMockJobDescription(prompt);
            }
            catch (TaskCanceledException timeoutEx)
            {
                _logger.LogError(timeoutEx, "Gemini API request timed out.");
                return GenerateMockJobDescription(prompt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while generating job description.");
                return GenerateMockJobDescription(prompt);
            }
        }


        public async Task<SocialPostDto> GenerateSocialPostsAsync(string jobDescription, string tone = "professional")
        {
            try
            {
                var prompt = $@"
You are an expert HR content writer. Generate social media posts for this job description.

JOB DESCRIPTION:
{jobDescription}

REQUIREMENTS:
- Tone: {tone}
- Return ONLY valid JSON, no markdown or additional text
- LinkedInPost: 150-300 characters, professional tone
- TwitterPost: Max 280 characters, engaging and concise
- InstagramCaption: 100-500 characters, can use emojis, friendly tone
- Hashtags: 5-8 relevant hashtags, comma-separated

RETURN THIS EXACT JSON FORMAT:
{{
    ""linkedInPost"": ""Your LinkedIn post here..."",
    ""twitterPost"": ""Your Twitter post here..."",
    ""instagramCaption"": ""Your Instagram caption here..."",
    ""hashtags"": ""#Hiring #Tech #YourIndustry""
}}

IMPORTANT: Return ONLY the JSON object, no other text.";

                var apiKey = _configuration["Gemini:ApiKey"]; // Use configuration instead of Environment

                if (string.IsNullOrEmpty(apiKey))
                {
                    _logger.LogWarning("Gemini API key not configured. Using mock social posts.");
                    return GenerateMockSocialPosts(jobDescription, tone);
                }

                var requestBody = new
                {
                    contents = new[]
                    {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            },
                    generationConfig = new
                    {
                        temperature = 0.7,
                        maxOutputTokens = 1000
                    }
                };

                var json = JsonSerializer.Serialize(requestBody);
                using var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

                var requestUrl = $"https://generativelanguage.googleapis.com/v1/models/gemini-2.5-flash:generateContent?key={apiKey}";

                using var response = await _httpClient.PostAsync(requestUrl, httpContent);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"Gemini API error {response.StatusCode}: {responseContent}");
                    return GenerateMockSocialPosts(jobDescription, tone);
                }

                // Parse the response safely
                var result = JsonSerializer.Deserialize<JsonElement>(responseContent);

                if (!result.TryGetProperty("candidates", out var candidates) ||
                    candidates.GetArrayLength() == 0 ||
                    !candidates[0].TryGetProperty("content", out var content) ||
                    !content.TryGetProperty("parts", out var parts) ||
                    parts.GetArrayLength() == 0)
                {
                    throw new Exception("Invalid response format from Gemini API");
                }

                var text = parts[0].GetProperty("text").GetString();

                if (string.IsNullOrWhiteSpace(text))
                    throw new Exception("Empty response from Gemini API");

                // Clean the response - remove markdown code blocks
                text = text.Replace("```json", "").Replace("```", "").Trim();

                try
                {
                    // Use System.Text.Json for consistency
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    };

                    var socialPost = JsonSerializer.Deserialize<SocialPostDto>(text, options);

                    // Validate required fields
                    if (string.IsNullOrEmpty(socialPost.LinkedInPost) ||
                        string.IsNullOrEmpty(socialPost.TwitterPost))
                    {
                        throw new Exception("Incomplete social post data from AI");
                    }

                    return socialPost;
                }
                catch (JsonException jsonEx)
                {
                    _logger.LogError($"Failed to parse social post JSON: {jsonEx.Message}. Response: {text}");

                    // Fallback: Extract content from text response
                    return CreateFallbackSocialPost(text, jobDescription);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error generating social posts: {ex.Message}");
                return GenerateMockSocialPosts(jobDescription, tone);
            }
        }

        private SocialPostDto GenerateMockSocialPosts(string jobDescription, string tone)
        {
            // Extract job title from description for more relevant mock data
            var jobTitle = ExtractJobTitle(jobDescription);

            return new SocialPostDto
            {
                LinkedInPost = $"We're hiring a {jobTitle}! Join our innovative team and make an impact. Competitive benefits and growth opportunities. Apply now!",
                TwitterPost = $"🚀 Opportunity alert! We're hiring a {jobTitle}. Join our dynamic team and grow with us. #Hiring #Careers",
                InstagramCaption = $"🌟 New opportunity! We're looking for a {jobTitle} to join our amazing team. \n\nTag someone who'd be perfect for this role! 👇\n\n#NowHiring #CareerOpportunity",
                Hashtags = "#Hiring #Jobs #Career #Opportunity #NowHiring"
            };
        }

        private SocialPostDto CreateFallbackSocialPost(string aiText, string jobDescription)
        {
            var jobTitle = ExtractJobTitle(jobDescription);

            return new SocialPostDto
            {
                LinkedInPost = aiText.Length > 300 ? aiText.Substring(0, 300) : aiText,
                TwitterPost = aiText.Length > 280 ? aiText.Substring(0, 280) : aiText,
                InstagramCaption = aiText,
                Hashtags = "#Hiring #Jobs #Career"
            };
        }

        private string ExtractJobTitle(string jobDescription)
        {
            // Simple extraction - first line or look for common patterns
            var lines = jobDescription.Split('\n');
            var firstLine = lines.FirstOrDefault()?.Trim();

            if (!string.IsNullOrEmpty(firstLine) && firstLine.Length < 100)
                return firstLine;

            return "Skilled Professional";
        }



        public async Task<string> GenerateJobDescriptionAsync(string prompt)
        {
            var apiKey = _configuration["Gemini:ApiKey"];

            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogWarning("Gemini API key not configured. Using mock generation.");
                return GenerateMockJobDescription(prompt);
            }

            var enhancedPrompt = $@"{prompt}

Create a professional, inclusive job description (under 500 words) with:
- Clear job title
- 2-4 sentence role summary
- 6-10 action-oriented responsibilities
- Required and preferred qualifications
- Company culture statement
- Benefits and compensation
- Working conditions
- Bias-free, inclusive language

Format with clear sections.";

            try
            {
                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = enhancedPrompt }
                            }
                        }
                    },
                    generationConfig = new
                    {
                        temperature = 0.8,
                        maxOutputTokens = 4000
                    }
                };

                var json = JsonSerializer.Serialize(requestBody);
                var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(
                    $"https://generativelanguage.googleapis.com/v1/models/gemini-2.5-flash:generateContent?key={apiKey}",
                    httpContent
                );

                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"Gemini API error: {responseContent}");
                    return GenerateMockJobDescription(prompt);
                }

                var result = JsonSerializer.Deserialize<JsonElement>(responseContent);

                // Check if response has candidates
                if (!result.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
                {
                    _logger.LogWarning("No candidates in response. Using mock generation.");
                    return GenerateMockJobDescription(prompt);
                }

                var candidate = candidates[0];

                // Check if content exists
                if (!candidate.TryGetProperty("content", out var contentElement))
                {
                    _logger.LogWarning("No content in response. Using mock generation.");
                    return GenerateMockJobDescription(prompt);
                }

                // Check if parts exist
                if (!contentElement.TryGetProperty("parts", out var parts) || parts.GetArrayLength() == 0)
                {
                    _logger.LogWarning("No parts in response. Using mock generation.");
                    return GenerateMockJobDescription(prompt);
                }

                var generatedJD = parts[0].GetProperty("text").GetString();

                return generatedJD;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error calling Gemini API: {ex.Message}");
                _logger.LogError($"Stack trace: {ex.StackTrace}");
                return GenerateMockJobDescription(prompt);
            }
        }

        private string GenerateMockAnalysis(string content)
        {
            return JsonSerializer.Serialize(new
            {
                overallScore = 72,
                matchabilityScore = 68,
                categories = new[]
                {
                    new
                    {
                        name = "Job Title",
                        score = 6,
                        maxScore = 10,
                        priority = "Critical",
                        issues = new[]
                        {
                            new
                            {
                                id = 1,
                                text = "Job title could be more specific",
                                severity = "recommended",
                                suggestion = "Consider adding seniority level",
                                original = "",
                                suggested = "Add Senior/Junior/Mid-level prefix",
                                accepted = (bool?)null
                            }
                        }
                    },
                    new
                    {
                        name = "Role Summary",
                        score = 7,
                        maxScore = 10,
                        priority = "Recommended",
                        issues = new[]
                        {
                            new
                            {
                                id = 2,
                                text = "Role summary needs more specific outcomes",
                                severity = "recommended",
                                suggestion = "Add measurable impact and scope",
                                original = "",
                                suggested = "Include specific business impact and key deliverables",
                                accepted = (bool?)null
                            }
                        }
                    },
                    new
                    {
                        name = "Responsibilities",
                        score = 8,
                        maxScore = 10,
                        priority = "Recommended",
                        issues = new[]
                        {
                            new
                            {
                                id = 3,
                                text = "Responsibilities are well-defined",
                                severity = "low",
                                suggestion = "Consider marking 3-5 core responsibilities",
                                original = "",
                                suggested = "Tag critical duties as [Core]",
                                accepted = (bool?)null
                            }
                        }
                    },
                    new
                    {
                        name = "Qualifications",
                        score = 6,
                        maxScore = 10,
                        priority = "Critical",
                        issues = new[]
                        {
                            new
                            {
                                id = 4,
                                text = "Missing specific technical requirements",
                                severity = "critical",
                                suggestion = "Add required technical skills",
                                original = "",
                                suggested = "List specific tools, languages, or certifications required",
                                accepted = (bool?)null
                            }
                        }
                    },
                    new
                    {
                        name = "Company Culture & Values",
                        score = 4,
                        maxScore = 10,
                        priority = "Nice-to-Have",
                        issues = new[]
                        {
                            new
                            {
                                id = 5,
                                text = "Missing company culture section",
                                severity = "nice-to-have",
                                suggestion = "Add company values and culture",
                                original = "",
                                suggested = "We value collaboration, innovation, and continuous learning",
                                accepted = (bool?)null
                            }
                        }
                    },
                    new
                    {
                        name = "Benefits & Perks",
                        score = 5,
                        maxScore = 10,
                        priority = "Nice-to-Have",
                        issues = new[]
                        {
                            new
                            {
                                id = 6,
                                text = "Add salary range for transparency",
                                severity = "nice-to-have",
                                suggestion = "Include compensation details",
                                original = "",
                                suggested = "Salary Range: $80,000 - $110,000 CAD based on experience",
                                accepted = (bool?)null
                            }
                        }
                    },
                    new
                    {
                        name = "Working Conditions",
                        score = 7,
                        maxScore = 10,
                        priority = "Recommended",
                        issues = new[]
                        {
                            new
                            {
                                id = 7,
                                text = "Clarify work arrangement",
                                severity = "recommended",
                                suggestion = "Specify remote/hybrid/onsite details",
                                original = "",
                                suggested = "Hybrid: 3 days in office, 2 days remote",
                                accepted = (bool?)null
                            }
                        }
                    },
                    new
                    {
                        name = "Language Clarity",
                        score = 8,
                        maxScore = 10,
                        priority = "Recommended",
                        issues = new[]
                        {
                            new
                            {
                                id = 8,
                                text = "Language is generally clear",
                                severity = "low",
                                suggestion = "Remove any remaining jargon",
                                original = "",
                                suggested = "Use plain language for broader appeal",
                                accepted = (bool?)null
                            }
                        }
                    },
                    new
                    {
                        name = "Bias & Compliance",
                        score = 9,
                        maxScore = 10,
                        priority = "Critical",
                        issues = new[]
                        {
                            new
                            {
                                id = 9,
                                text = "Language appears inclusive",
                                severity = "low",
                                suggestion = "Continue using gender-neutral pronouns",
                                original = "",
                                suggested = "Use they/them throughout",
                                accepted = (bool?)null
                            }
                        }
                    }
                },
                matchabilityHints = new
                {
                    keyFieldsCoverage = 75,
                    missingKeywords = new[] { "specific technical skills", "years of experience", "education requirements" },
                    readinessLevel = "Good",
                    suggestions = new[]
                    {
                        "Add specific technical skill requirements",
                        "Include years of experience needed",
                        "Specify education requirements clearly"
                    }
                }
            });
        }


       













































        private string GenerateMockJobDescription(string prompt)
        {
            return @"Software Engineer

Location: Toronto, ON | Hybrid
Employment Type: Full-time

About the Role:
We are seeking a talented Software Engineer to join our innovative technology team. This position offers an exciting opportunity to work on cutting-edge projects that directly impact our business outcomes while developing your technical expertise in a collaborative environment.

Key Responsibilities:
- Design, develop, and maintain scalable software applications using modern technologies
- Collaborate with cross-functional teams to define, design, and ship new features
- Write clean, maintainable, and well-documented code following best practices
- Participate in code reviews and provide constructive feedback to team members
- Debug and resolve technical issues in production environments
- Contribute to technical documentation and knowledge sharing
- Stay current with emerging technologies and industry trends
- Mentor junior developers and contribute to team growth

Required Qualifications:
- Bachelor's degree in Computer Science, Software Engineering, or related field
- 3+ years of professional software development experience
- Proficiency in at least one modern programming language (Java, Python, JavaScript, or C#)
- Strong understanding of data structures, algorithms, and software design principles
- Experience with version control systems (Git)
- Excellent problem-solving and analytical skills
- Strong communication and teamwork abilities

Preferred Qualifications:
- Experience with cloud platforms (AWS, Azure, or Google Cloud)
- Knowledge of containerization technologies (Docker, Kubernetes)
- Familiarity with CI/CD pipelines and DevOps practices
- Experience with Agile/Scrum development methodologies
- Contributions to open-source projects

What We Offer:
- Competitive salary range: $80,000 - $120,000 CAD based on experience
- Comprehensive health and dental benefits
- Professional development budget ($2,000 annually)
- Flexible work arrangements (hybrid: 3 days in office, 2 days remote)
- Collaborative and inclusive team culture
- Modern office facilities and equipment
- Regular team events and social activities

Working Conditions:
- Hybrid work model: Tuesday-Thursday in office (Toronto downtown)
- Flexible hours (core hours: 10am-3pm ET)
- Minimal travel required (less than 5%)
- Standard work week: 40 hours

We are committed to building a diverse and inclusive workplace where everyone can thrive. We encourage applications from all qualified candidates and provide equal employment opportunities regardless of race, color, religion, gender, sexual orientation, age, national origin, disability, or any other protected characteristic.";
        }
    }
}

