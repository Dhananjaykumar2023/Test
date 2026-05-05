# Project Analysis & Implementation Plan

**Generated:** May 5, 2026

---

## TABLE OF CONTENTS
1. [Project Overview](#project-overview)
2. [Project Structure](#project-structure)
3. [Current Functionality](#current-functionality)
4. [Issues & Concerns](#issues--concerns)
5. [Implementation Plan](#implementation-plan)
6. [Technical Stack](#technical-stack)

---

## PROJECT OVERVIEW

**Type:** ASP.NET Core 7.0 Razor Pages Web Application (Dual Projects)

**Purpose:** Automatically generate test cases and test scenarios from uploaded Word documents using Azure OpenAI GPT-4 AI model.

**Framework:** .NET 7.0 with Razor Pages

**License:** Apache 2.0

**Primary Dependencies:**
- `Azure.AI.OpenAI` (v1.0.0-beta.6)
- `DocumentFormat.OpenXml` (v3.1.1)

---

## PROJECT STRUCTURE

```
Test/
├── .git/                                          # Version control
├── story-generator and TestCaseGen and keywords/
│   ├── story-generator-main/                      # Project 1: Story Generator
│   │   ├── Pages/
│   │   │   ├── Index.cshtml
│   │   │   └── Index.cshtml.cs                   # Main application logic
│   │   ├── Properties/
│   │   ├── wwwroot/
│   │   │   └── stories/                          # Output document folder
│   │   ├── appsettings.json
│   │   ├── Program.cs
│   │   └── StoryCreator.csproj
│   │
│   ├── story-generator and TestCaseGen/
│   │   ├── story-generator-main/                 # Duplicate of Project 1
│   │   └── TestcaseGen/                          # Project 2: Test Case Generator
│   │       ├── Pages/
│   │       ├── Properties/
│   │       ├── wwwroot/
│   │       ├── appsettings.json
│   │       ├── Program.cs
│   │       └── StoryCreator.csproj
│   │
│   └── Test Case inputs/                         # Sample input documents
│       ├── Business Requirement.docx
│       ├── Keyword_Generator.docx
│       ├── TestCase_Generator.docx
│       └── TestScenario_Generator.docx
│
└── test.txt                                      # Empty file
```

---

## CURRENT FUNCTIONALITY

### Project 1: Story Generator (story-generator-main)

**Purpose:** Convert test scenarios from Word documents into comprehensive test cases using AI.

**Workflow:**
1. User uploads a Word document (.docx) via the Razor Pages web interface
2. Application extracts text content from the Word document
3. Content is sent to Azure OpenAI GPT-4 API for processing
4. AI generates detailed test cases based on scenarios
5. Generated test cases are saved to a new Word document
6. Output file stored in `wwwroot/stories/` directory

**Key Classes & Methods:**
- `IndexModel` - Main page model for handling uploads and generation
- `ReadTestCasesFromWordDocument()` - Extracts text from .docx files
- `ProcessTestCaseContent()` - Calls Azure OpenAI API and processes response
- `SanitizeFileName()` - Cleans filenames before saving
- Output: `TestCase_Generator.docx`

**Configuration:**
```csharp
string endpoint = "https://aiscenarios.openai.azure.com/";
string deploymentName = "gpt-4-2";
```

### Project 2: TestcaseGen

**Purpose:** Similar functionality to Project 1 with nearly identical structure.

**Status:** Nearly identical to story-generator-main - appears to be a duplicate.

---

## ISSUES & CONCERNS

### 🔴 CRITICAL SECURITY ISSUES

#### 1. Hardcoded API Key (HIGH SEVERITY)
**Location:** `Pages/Index.cshtml.cs` - ProcessTestCaseContent() method

**Issue:**
```csharp
string key = "BAeJwdrldHt6yfjX4EGp5qyzdA1NHkSjq7vLKvv3pQlTulGYbNMcJQQJ99AKACYeBjFXJ3w3AAABACOGcPfO";
```
The Azure OpenAI API key is exposed in source code.

**Risk:**
- Key is visible in version control history
- Anyone with repository access can access Azure resources
- Potential for unauthorized API usage and costs
- Security breach if code becomes public

**Solution Required:**
- Move to `appsettings.json` with environment variable override
- Use Azure Key Vault for production
- Remove key from git history

---

### 🟠 ARCHITECTURAL ISSUES

#### 1. Code Duplication
- Two nearly identical projects (story-generator-main and TestcaseGen)
- Duplicate logic for document processing and AI integration
- Maintenance nightmare - changes must be made in both places

#### 2. Hardcoded File Paths
**Location:** `Pages/Index.cshtml.cs`
```csharp
string storiesDirectory = Path.Combine("C:", "story-generator-main", "wwwroot", "stories");
```
- Windows-specific absolute path
- Won't work in different environments
- Won't work on non-Windows systems
- Breaks in Docker containers

#### 3. No Configuration Management
- API endpoint hardcoded
- Deployment name hardcoded
- No environment-specific settings
- No .gitignore protection

---

### 🟡 FUNCTIONALITY ISSUES

#### 1. Limited Error Handling
- No file type validation (any file can be uploaded)
- No file size limits
- Basic try-catch without specific error messages
- No user feedback for failures

#### 2. File Management
- Temporary files created in system temp directory
- No explicit cleanup mechanism for failed uploads
- No file locking for concurrent uploads
- Output filename always overwrites previous: `TestCase_Generator.docx`

#### 3. Input Validation
- No validation of uploaded file format
- No virus/malware scanning
- No content size limits
- Potential for resource exhaustion

#### 4. No User Feedback
- No progress indicators during processing
- No download functionality for generated documents
- Results not displayed in UI
- No history of generated documents

---

## IMPLEMENTATION PLAN

### PHASE 1: Security Fixes (Priority: 🔴 CRITICAL)
**Duration:** 2-3 hours
**Status:** Not Started

#### Tasks:
- [ ] Remove hardcoded API key from Index.cshtml.cs
- [ ] Create secure configuration structure in appsettings.json
- [ ] Implement environment variable support:
  ```json
  {
    "Azure": {
      "OpenAI": {
        "Endpoint": "https://aiscenarios.openai.azure.com/",
        "Key": "${AZURE_OPENAI_KEY}",
        "DeploymentName": "gpt-4-2"
      }
    }
  }
  ```
- [ ] Update Program.cs to load configuration
- [ ] Remove exposed key from git history:
  ```bash
  git filter-branch --force --index-filter "git rm --cached --ignore-unmatch [file]" --prune-empty --tag-name-filter cat -- --all
  ```
- [ ] Add `appsettings.json` to .gitignore (for local settings)
- [ ] Create `appsettings.Production.json` template

---

### PHASE 2: Code Consolidation (Priority: 🟠 HIGH)
**Duration:** 4-5 hours
**Status:** Not Started

#### Tasks:
- [ ] Analyze differences between story-generator-main and TestcaseGen projects
- [ ] Create shared service layer:
  - [ ] `IWordDocumentService` - Document I/O operations
  - [ ] `IAiGenerationService` - Azure OpenAI integration
  - [ ] `IFileManagementService` - File operations and cleanup
- [ ] Refactor common logic into services
- [ ] Decide: Merge projects or maintain as separate with shared libraries
- [ ] Update both projects to use shared services
- [ ] Remove duplicate code

---

### PHASE 3: Configuration & Environment (Priority: 🟠 HIGH)
**Duration:** 2-3 hours
**Status:** Not Started

#### Tasks:
- [ ] Move hardcoded paths to configuration:
  ```json
  {
    "Storage": {
      "OutputPath": "wwwroot/stories",
      "MaxFileSize": 10485760,
      "TempPath": "/tmp/uploads"
    }
  }
  ```
- [ ] Support environment-specific paths
- [ ] Make application platform-agnostic (Windows/Linux/Docker)
- [ ] Implement logging configuration
- [ ] Create deployment configuration guide

---

### PHASE 4: Input Validation & Security (Priority: 🟠 HIGH)
**Duration:** 3-4 hours
**Status:** Not Started

#### Tasks:
- [ ] Add file upload validation:
  - [ ] File type validation (.docx only)
  - [ ] File size limits (10 MB default)
  - [ ] Mime type validation
- [ ] Implement virus scanning (ClamAV or similar)
- [ ] Add rate limiting per IP/user
- [ ] Sanitize filenames properly
- [ ] Prevent directory traversal attacks
- [ ] Add request timeout limits
- [ ] Validate AI response content

---

### PHASE 5: Error Handling & Logging (Priority: 🟡 MEDIUM)
**Duration:** 3-4 hours
**Status:** Not Started

#### Tasks:
- [ ] Implement comprehensive exception handling
- [ ] Add structured logging (Serilog or similar)
- [ ] Create custom error messages for users
- [ ] Log all API calls and responses
- [ ] Implement error tracking (Application Insights)
- [ ] Add request/response logging
- [ ] Create error documentation

---

### PHASE 6: File Handling Improvements (Priority: 🟡 MEDIUM)
**Duration:** 2-3 hours
**Status:** Not Started

#### Tasks:
- [ ] Implement IDisposable pattern for file operations
- [ ] Add file locking for concurrent uploads
- [ ] Implement unique filenames with timestamps:
  ```
  TestCase_Generator_20260505_143022_UUID.docx
  ```
- [ ] Add document versioning
- [ ] Implement automatic cleanup of old files
- [ ] Add file backup mechanism
- [ ] Create document metadata tracking

---

### PHASE 7: Testing (Priority: 🟡 MEDIUM)
**Duration:** 6-8 hours
**Status:** Not Started

#### Tasks:
- [ ] Create unit tests for:
  - [ ] WordDocumentService (document reading/writing)
  - [ ] AiGenerationService (Azure API integration)
  - [ ] FileManagementService (file operations)
  - [ ] Input validation logic
- [ ] Create integration tests:
  - [ ] End-to-end document upload workflow
  - [ ] AI response handling
  - [ ] File output verification
- [ ] Create mock Azure OpenAI client for testing
- [ ] Setup xUnit/NUnit test framework
- [ ] Achieve minimum 80% code coverage
- [ ] Create test data fixtures

---

### PHASE 8: UI/UX Enhancements (Priority: 🟡 MEDIUM)
**Duration:** 4-5 hours
**Status:** Not Started

#### Tasks:
- [ ] Add upload progress indicator
- [ ] Implement document preview functionality
- [ ] Add download button for generated documents
- [ ] Display generation progress/status
- [ ] Show processing history
- [ ] Add batch processing capability
- [ ] Implement better error messages
- [ ] Add success notifications
- [ ] Create user documentation

---

### PHASE 9: Documentation (Priority: 🟢 LOW)
**Duration:** 3-4 hours
**Status:** Not Started

#### Tasks:
- [ ] Create API documentation (OpenAPI/Swagger)
- [ ] Write deployment guide (local, Docker, cloud)
- [ ] Create user manual with screenshots
- [ ] Document configuration options
- [ ] Write troubleshooting guide
- [ ] Create developer documentation
- [ ] Document Azure setup requirements
- [ ] Create contribution guidelines

---

### PHASE 10: Deployment & Scaling (Priority: 🟢 LOW)
**Duration:** 6-8 hours
**Status:** Not Started

#### Tasks:
- [ ] Create Dockerfile for containerization
- [ ] Setup GitHub Actions CI/CD pipeline
- [ ] Create deployment scripts
- [ ] Setup monitoring and alerting
- [ ] Implement Azure Application Insights
- [ ] Add performance metrics collection
- [ ] Create health check endpoint
- [ ] Implement request throttling/caching
- [ ] Document scaling strategies
- [ ] Create disaster recovery plan

---

## TECHNICAL STACK

| Component | Technology | Version |
|-----------|-----------|---------|
| Framework | ASP.NET Core | 7.0 |
| UI | Razor Pages | - |
| Language | C# | 11.0+ |
| AI Service | Azure OpenAI API | GPT-4 |
| Document Library | DocumentFormat.OpenXml | 3.1.1 |
| Logging | Microsoft.Extensions.Logging | - |
| Configuration | appsettings.json | - |
| Version Control | Git | - |
| Build System | .NET CLI / Visual Studio | - |

---

## DELIVERABLES CHECKLIST

- [ ] Secure configuration system
- [ ] Consolidated codebase without duplication
- [ ] Comprehensive input validation
- [ ] Automated testing suite (>80% coverage)
- [ ] Error handling and logging framework
- [ ] Docker containerization
- [ ] CI/CD pipeline
- [ ] Complete documentation
- [ ] Performance benchmarks
- [ ] Security audit report

---

## SUCCESS CRITERIA

✅ All hardcoded secrets removed and secured
✅ Code duplication eliminated
✅ Unit test coverage > 80%
✅ Zero security vulnerabilities (per OWASP)
✅ Platform-agnostic (Windows/Linux/Docker)
✅ Comprehensive error handling
✅ Deployment documentation complete
✅ User manual and API docs complete
✅ Performance benchmarks established
✅ CI/CD pipeline operational

---

## NEXT STEPS

1. **Immediate Action:** Rotate exposed Azure API key
2. **Phase 1:** Implement security fixes (critical)
3. **Phase 2:** Consolidate and refactor code
4. **Phase 3:** Add comprehensive testing
5. **Phase 4:** Deploy to production with monitoring

---

**Document Version:** 1.0
**Last Updated:** May 5, 2026
**Status:** Analysis Complete - Ready for Implementation
