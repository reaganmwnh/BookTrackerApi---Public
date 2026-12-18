# Book Tracker API
Book Tracker is an api for users to store reviews of books and track the books that they have read. This is a working project and not currently a deployed application.

### Tech Stack
* ASP.NET Core/ .NET 10
* EF Core with SQL Server
* ASP.NET Core Identity Bearer tokens
* xUnit

## Prerequisites
* .NET 10 SDK 
* SQL Server as default instance on localhost with Windows auth
* Windows (connection string uses Trusted_Connection)
* Book Tracker Schema 
* ISBNdb API key - [ISBNdb](https://isbndb.com/isbndb-api-documentation-v2#description/introduction)- ISBNdb is a paid service. Application will not run without API key

## Setup
1. Clone Repo [BookTrackerApi](https://github.com/reaganmwnh/BookTrackerApi) and [BookTrackerSchema](https://github.com/reaganmwnh/BookTrackerSchema)
2. Create the db - publish Book Tracker Schema to your localhost, make sure the db is named BookTracker
3. Set API key - from the API folder run ```dotnet user-secrets set "IsbnApi:ApiKey" "<your-key>"``` (My key is not in the repo)
4. Run the project ```dotnet run --launch-profile https``` API listens on https://localhost:7211 & http://localhost:5091 from `launchSettings.json`

## Usage
* POST /api/users/register-user with a username and password
* POST /api/users/login returns an access token
* Send `Authorization: Bearer <token>` with every request going forward. Every endpoint requires a token (except register and login)
### Ex:
* GET /api/books/get-all-books?page=1&pageSize=10 returns list of books from the Book Tracker db, paginated down to 10
* POST /api/isbn/import-book-from-isbn/{isbn} imports a book from isbn if it is not already stored in the db. Copies book object to db


## Testing
Tests are run with dotnet test. Tests do not need SQL Server or an API key, they run using SQLite and a fake ISBN service
Tests are unit tests, service tests on SQLite, and integration tests.
* Run from root
```bash 
dotnet test
``` 
## Current Decisions
* ISBN numbers are stored as ISBN-13 (and validated)
* kebab-case routes with verbs because I like it that way
* Entity named keys (ex. BookId) for clarity
* ProblemDetails for robust error information
* Trying to access another user's reviews returns a 404 so their existence is not revealed
* When Books/Reviews not found, throws NotFoundException, returned as 404

## Future Additions
The program is in its earliest mvp stage. Here are some things that are planned for future development
* Reporting - this is the next addition, full reports on reading and other statistics that go into reviews
* Recommendations - using other tags and information from reviews should be able to provide robust user recommendations
* Public Reviews - planned to be able to browse other reviews users have tagged as public

## Known limitations
* User bookshelf isn't paginated
* If two users attempt to add the same tag at the same time, the operation would fail. This is very unlikely to happen, but is noted for a potential issue.
* Searching from ISBN is not returned as a paged response

## AI Policy
AI did not generate this project. This project was created to practice development, not for the product. AI acted as an advising senior developer, analyzing the program and recommending changes. It also provided step-by-step instructions for new types of development tasks. Some pieces of code (no more than a few lines) were copied when practical.