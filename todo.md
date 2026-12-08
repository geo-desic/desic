# To Do List

- [ ] Add some entity types requiring joins / navigation properties to determine if there are any significant gaps with the existing infrastructure
- [x] Authentication design
  - [x] Authentication implementation
- [x] Authorization design
  - [x] Authorization implementation
- [x] Decide if validation behavior should be added
  - [x] If so, implement validation behavior
- [ ] Verify and enhance openapi documentation
- [ ] Determine if the Guid generation method for seeded predefined data (e.g. [SystemEntityTypes](src/Domain/EntityTypes/SystemEntityTypes.cs), predefined [TestUsers](src/Infrastructure.Data.TestData/Users/TestUsers.cs)) should be changed to conform with [UUIDv8](https://www.rfc-editor.org/rfc/rfc9562#name-uuid-version-8) (i.e. set the version and variant bits)
  - [ ] If so, implement the generation method
- [ ] Implement some basic github workflows for the repository
  - [x] CI workflow for running tests and code analysis
  - [ ] CD workflow for deploying to a staging environment
  - [ ] Dependabot for NuGet, npm and GitHub Actions updates (LTS versions only)
- [x] Add browser login to the frontend project (the api requires an access token)
- [x] Add some basic functionality to the frontend project to verify that it can successfully communicate with the api and display data