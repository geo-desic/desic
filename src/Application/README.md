# Application Project

This project is the [application](https://github.com/jasontaylordev/CleanArchitecture/tree/main/src/Application) (aka use cases) layer.
- Application specific (not enterprise wide) use cases
- Orchestrating the flow of data to and from the domain layer
- Example Contents
  - Application services and use case handlers (e.g. [CreateUserRequestHandler.cs](Users/Create/CreateUserRequestHandler.cs))
  - Data transfer objects (DTOs), named with a `Model` suffix so they don't clash with the domain entities (e.g. [UserModel](Users/UserModel.cs) for the domain `User`)
  - Application specific rules and validation (e.g. [CreateUserValidator.cs](Users/Create/CreateUserValidator.cs), applied to the request by [CreateUserRequestValidator.cs](Users/Create/CreateUserRequestValidator.cs) and run before the handler by [ValidationBehavior.cs](Common/Behaviors/ValidationBehavior.cs))

This library is not for defining any persistence formats which are in [Infrastructure.Data.Configurations](../Infrastructure/Data/Configurations).

This library depends on [Domain](../Domain) but should **not** depend on any outer layers: [Infrastructure](../Infrastructure), [Api](../Api), or [web](../web).