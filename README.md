# Translation Web Application

This is a full-stack web application that allows users to perform translations using multiple translation engines, evaluate translation quality, and analyze. The application is deployed to Microsoft Azure and uses a PostgreSQL database.

## Table of Contents

- [Features](#features)
- [Technology Stack](#technology-stack)
- [System Requirements](#system-requirements)
- [Deployment](#deployment)
- [Installation](#installation)
- [Usage](#usage)
- [Developer Info](#developer-info)
- [License](#license)

## Features

- **User registration and login**
- **Perform translations** using various translation engines (e.g. ChatGPT, Google Translate, DeepL, Microsoft Translator)
- **Evaluate translations** with rating options and comment
- **Analyze translations** select a reference translator and compare with the others
- **User profile** page with personalized statistics:
  - Total number of translations performed
  - Usage frequency of each translation engine
  - Most commonly used source and target languages
  - Evaluation statistics (number of ratings, average score)
  - Analysis insights (e.g., most used engine for analysis, average character length of analyzed translations)

## Technology Stack

- **Frontend**: React (JavaScript)
- **Backend**: C# – ASP.NET Core Web API
- **Database**: Microsoft Azure PostgreSQL server (or local Docker container)
- **Cloud Platform**: Microsoft Azure (App Services, Database for PostgreSQL)
- **Other Tools**: JWT Authentication, REST API, Axios, Entity Framework Core, Docker

## System Requirements

- **Node.js** v22.22
- **.NET SDK** v9.0
- **Database**: Microsoft Azure PostgreSQL server
- **Docker Desktop** (for running containers locally)
- **Development Tools**: Visual Studio / VS Code

## Deployment

This project has been deployed on Microsoft Azure to demonstrate its production-ready capabilities.

![Application Demo](./assets/translator_app.png)

> [!IMPORTANT]
> **Live Demo Access**: Due to cloud cost management and API usage limits, the live environment is currently set to private. 
> If you would like to access the live demo or request a walkthrough, please contact the developer directly.

## Installation

> ⚠️ External API keys are required for full functionality. See the `backend/.env` configuration section below.

### 1. Clone the repository

```bash
git clone https://github.com/szakdolgozok-siposm/egyedpal-chatgptgoogletranslate.git
cd egyedpal-chatgptgoogletranslate
```

### 2. Environment Configuration
You will need to create two .env files for proper local setup:

Root directory: .env for docker-compose running locally
```
REACT_APP_API_URL=http://localhost:5190
```

Backend directory: backend/.env
```
# PostgreSQL
PGUSER=your-db-user
PGPASSWORD="your-db-password"
PGHOST=your-db-host
PGPORT=your-db-port
PGDATABASE=your-db-name

# OpenAI
OPENAI_API_KEY=your-openai-api-key-here

# DeepL API
DEEPL_API_KEY=your-deepl-api-key-here

# Microsoft Translator API
MICROSOFT_TRANSLATOR_KEY=your-microsoft-translator-api-key-here
MICROSOFT_TRANSLATOR_REGION=your-microsoft-translator-region-here

# JWT
JWT_SECRET=your-jwt-secret
```

#### Extra tip about database and frontend `.env` file

💡 **Tip**: You can also run the PostgreSQL database locally using Docker.  
Example command:

```bash
docker run --name pg-local -e POSTGRES_USER=youruser -e POSTGRES_PASSWORD=yourpassword -e POSTGRES_DB=yourdb -p 5432:5432 -d postgres
```
Update your `PGHOST=your-db-host` and `PGPORT=your-db-port` in the backend `.env` file accordingly.

💡 **Note**: If you are not using Docker Compose and want to run the frontend with `npm start`,  
place the `.env` file inside the `frontend/` directory instead of the root, like this:

`frontend/.env`

```env
REACT_APP_API_URL=http://localhost:5190
```

### 3. Apply database migrations (forget to add it to Dockerfile, in deploy it is fixed)

Before using the backend, apply the latest Entity Framework Core migrations to initialize the database:

```bash
cd backend
dotnet ef database update
```

### 4. Build and Run with Docker or without Docker

#### Option A: Using Docker (recommended for consistency)

From the root directory:

```bash
docker-compose build
docker-compose up
```

This will build and start both the frontend and backend containers. Once complete:

Frontend is available at: http://localhost:3000
Backend API is available at: http://localhost:5190

#### Option B: Running frontend and backend separately (without Docker)

Useful for development, debugging, or if you don't want to use Docker.

Frontend:
```bash
cd frontend
npm install
npm start
```

Make sure that the frontend/.env file exists with the following content:
```bash
REACT_APP_API_URL=http://localhost:5190
```

Backend:
In a separate terminal:
```bash
cd backend
dotnet run
```

Frontend is available at: http://localhost:3000
Backend API is available at: http://localhost:5190

## Testing

To run backend tests (if available), use:

```bash
dotnet test
```

## Usage

Once the application is running locally:

- Open the frontend in your browser at: `http://localhost:3000`
- Log in using the test user or register a new account
- Use the **Translation** page to translate text with different engines
- In the **History** page, rate and run analyses on translations
- On the **Evaluation** page, modify and delete evaluations
- Visit the **Analysis** section to see the results of the analyses
- Look at the **Translator** page to see the feedbacks for each translator engine
- Check the **Profile** page for personalized usage statistics and evaluation summaries

> Note: Translation and analysis features require valid API keys to function.

## Developer Info

- **Author**: Egyed Pál
- **Year**: 2025
- **Contact**: [Egyed Pál] (https://github.com/palegyed)

## License

This project was created for educational purposes and academic evaluation.  
