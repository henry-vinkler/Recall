# Recall API - Postman Collection Guide

## Overview
This Postman collection provides comprehensive API testing for the Recall Quiz Application backend. It includes automated tests, environment variables, and follows REST API best practices.

## Collection File
📄 **File:** `RecallAPI.postman_collection.json`

## How to Import

1. Open Postman
2. Click **Import** button (top left)
3. Select the `RecallAPI.postman_collection.json` file
4. The collection will be imported with all requests and tests

## Environment Variables

The collection uses the following variables:

### Collection Variables (Pre-configured)
- `base_url` - Base API URL (default: `http://localhost:5000/api`)

### Dynamic Variables (Auto-generated during tests)
- `auth_token` - JWT authentication token
- `user_id` - Current user ID
- `test_email` - Unique test email
- `test_username` - Unique test username
- `test_password` - Test password
- `quiz_source_id` - ID of created/selected quiz source
- `quiz_source_title` - Quiz source title
- `quiz_id` - ID of created/selected quiz
- `question_id` - ID of first question in quiz
- `answer_id` - ID of first answer

## Collection Structure

### 1. Auth (3 endpoints)
Authentication and user management endpoints:
- ✅ **Register User** - Create new user account with auto-generated test data
- ✅ **Login** - Authenticate and receive JWT token
- ✅ **Get Current User** - Fetch authenticated user profile (requires auth)

### 2. Quiz Sources (6 endpoints)
Manage quiz source documents:
- ✅ **Get All Quiz Sources** - List all available sources
- ✅ **Create Quiz Source** - Add new quiz source with content
- ✅ **Get Quiz Source by ID** - Retrieve specific source
- ✅ **Update Quiz Source** - Modify existing source
- ✅ **Check Quiz Source Exists** - HEAD request to verify existence
- ✅ **Delete Quiz Source** - Remove quiz source

### 3. Quizzes (8 endpoints)
Quiz generation and management:
- ✅ **Generate Quiz** - AI-powered quiz generation from source
- ✅ **Get All Quizzes** - List all quizzes
- ✅ **Get All Quizzes by Source** - Filter quizzes by source ID
- ✅ **Get Quiz by ID** - Retrieve specific quiz with all data
- ✅ **Take Quiz (Student View)** - Get quiz without correct answer flags
- ✅ **Check Answer** - Validate if a submitted answer is correct
- ✅ **Update Quiz** - Modify or create quiz

### 4. Future Development (10 endpoints) — NOT VALIDATED!
Planned endpoints for future implementation:
- 🔮 **Get User Quiz Results** - User's quiz attempt history
- 🔮 **Submit Quiz Attempt** - Submit completed quiz with answers
- 🔮 **Get Quiz Leaderboard** - Top scores for a quiz
- 🔮 **Get User Profile** - Detailed profile with statistics
- 🔮 **Update User Profile** - Modify user information
- 🔮 **Change Password** - Update user password
- 🔮 **Get Quiz Categories** - List all categories
- 🔮 **Search Quiz Sources** - Search functionality
- 🔮 **Get Quiz Analytics** - Admin analytics dashboard
- 🔮 **Export Quiz to PDF** - Export functionality

## Features

### ✨ Automated Testing
Each request includes automated tests that validate:
- HTTP status codes
- Response structure
- Data types
- Required fields
- Response times

### 🔄 Data Flow
The collection is designed to work sequentially:
1. Register creates user and stores token
2. Login can use stored credentials
3. Create Quiz Source stores the source ID
4. Generate Quiz uses the source ID and stores quiz/question/answer IDs
5. Subsequent requests use these stored values

### 🎯 Dynamic Data Generation
Pre-request scripts automatically generate:
- Unique usernames and emails (timestamp-based)
- Test passwords
- Quiz source titles

### 📝 Comprehensive Documentation
Each endpoint includes:
- Description of functionality
- Request parameters
- Response codes
- Error scenarios
- Example payloads

## Usage Examples

### Quick Start Flow

1. **Run "Register User"**
   - Generates unique credentials
   - Stores auth token automatically

2. **Create Quiz Source**
   - Creates a new quiz source
   - Stores source ID for later use

3. **Generate Quiz**
   - Uses stored source ID
   - Generates AI quiz with 5 questions
   - Stores quiz, question, and answer IDs

4. **Take Quiz (Student View)**
   - Get quiz without correct answers shown

5. **Check Answer**
   - Submit answer to see if correct
   - Uses stored question/answer IDs

### Testing Authentication

```
1. Register User → stores token
2. Get Current User → uses stored token
3. Login → refreshes token with same credentials
```

### Testing Quiz Workflow

```
1. Create Quiz Source → stores source_id
2. Generate Quiz → uses source_id, stores quiz_id
3. Get Quiz by ID → retrieves full quiz
4. Take Quiz → student view without answers
5. Check Answer → validate student response
```

## Customization

### Change Base URL

Edit the collection variable:
```json
"variable": [
  {
    "key": "base_url",
    "value": "https://your-api-domain.com/api"
  }
]
```

### Use Different Test Data

Modify pre-request scripts in individual requests or add to collection-level pre-request script.

### Add Custom Tests

Add to the "Tests" tab of any request:
```javascript
pm.test("Your custom test", function () {
    var jsonData = pm.response.json();
    pm.expect(jsonData).to.have.property('yourField');
});
```

## Global Scripts

### Pre-request Script
Logs the request URL for debugging.

### Test Script
Validates JSON responses automatically.

## Tips

1. **Run Collection** - Use Postman's Collection Runner to execute all requests sequentially
2. **Environment Setup** - Create a Postman environment for different servers (dev, staging, prod)
3. **Monitor Tests** - Check the Test Results tab after each request
4. **Console Logs** - Open Postman Console (View → Show Postman Console) for detailed logs
5. **Save Responses** - Use "Save Response" to create example responses for documentation

## Troubleshooting

### No auth_token Error
- Run "Register User" or "Login" first to generate a token

### Quiz Source ID Missing
- Run "Create Quiz Source" before "Generate Quiz"

### 404 Errors
- Ensure the backend server is running on the correct URL
- Check that the base_url variable matches your server

### 401 Unauthorized
- Token may have expired - run "Login" again
- Ensure requests requiring auth have the Bearer token in Authorization header

## Future Enhancements

The "Future Development" folder contains planned endpoints for:
- User quiz results and history
- Leaderboards and competition features
- Advanced profile management
- Password management
- Category-based organization
- Search functionality
- Analytics and reporting
- Export capabilities

These can be implemented as the backend API evolves.

---

**Version:** 1.0
**Format:** Postman Collection v2.1.0
**Last Updated:** November 2025
