# Learning ASP.NET Core

A personal learning journey focused on understanding the fundamentals of **ASP.NET Core** and backend web development using **C#** and **.NET**.

This repository contains a collection of small projects and exercises that cover the essential concepts of ASP.NET Core — from the basics of web applications to middleware, routing, request/response handling, controllers, action results, static files, and MVC patterns.

> **Goal:** This repository is not about building a large production system, but about deepening practical understanding through hands-on learning and experimentation.

---

## Overview

This project is a structured collection of examples designed to help learn and practice:

- ASP.NET Core minimal hosting
- Middleware pipeline
- Routing and route parameters
- HTTP requests and responses
- Headers and query strings
- Request body handling
- MVC controllers
- Action results
- Static file handling
- Custom route constraints
- Basic frontend/backend integration concepts

Each project in this repository focuses on a specific concept and is intended to make learning easier by isolating a single idea into a manageable example.

---

## Why This Repository Exists

I created this repository as part of my learning process to better understand how ASP.NET Core works internally and how real web applications are built from the ground up.

The focus is on:

- Understanding the request pipeline
- Learning how routes are matched
- Working with middleware and application flow
- Mastering HTTP fundamentals
- Exploring controllers and MVC behavior
- Improving development confidence through practical examples

---
## 🛠️ Tech Stack

<p align="left">
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/csharp/csharp-original.svg" alt="C#" width="40" height="40"/>
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/dotnetcore/dotnetcore-original.svg" alt="ASP.NET Core" width="40" height="40"/>
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/dot-net/dot-net-original.svg" alt=".NET" width="40" height="40"/>
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/visualstudio/visualstudio-plain.svg" alt="Visual Studio" width="40" height="40"/>
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/vscode/vscode-original.svg" alt="VS Code" width="40" height="40"/>
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/postman/postman-original.svg" alt="Postman" width="40" height="40"/>
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/git/git-original.svg" alt="Git" width="40" height="40"/>
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/github/github-original.svg" alt="GitHub" width="40" height="40"/>
</p>



## Project-by-Project Learning Overview

- `AppRunMethod` — Demonstrates the terminal `app.Run()` pattern and simple response handling in a minimal ASP.NET Core app.
- `ConventionalCustomMiddleware` — Shows how to create conventional custom middleware classes and register them with extension methods.
- `CustomMiddlewarePractising` — Explores custom middleware using `IMiddleware`, service registration, and pipeline ordering.
- `Exercise1_HttpHeaders` — Reads a request header (`User-Agent`) and sends a custom response header back to the client.
- `Exercise2_HttpHeaders` — Demonstrates how to read query-string values and return HTML content based on request headers and parameters.
- `Exercise3_MathAppThroughHttpGet` — A small calculator application that performs arithmetic using query parameters in a GET request.
- `IntroToRoutingExample` — Introduces path mapping, route handling, and fallback routing in ASP.NET Core.
- `IntroductionToMiddleware` — Basic middleware example showing how middleware executes in the request pipeline.
- `MiddlewareChainPractising` — Demonstrates the sequence of middleware execution and response flow through a middleware chain.
- `MyFirstApp` — First minimal ASP.NET Core app returning a simple string response.
- `MyFirstAppReviewing` — A simplified review of the first ASP.NET Core app with a minimal route example.
- `ReadingRequestBody` — Reads and parses request body content to extract values and respond accordingly.
- `RequestHeadersDictionary` — Shows how request headers are accessed and manipulated using the request header dictionary.
- `ResponseHeadersDictionary` — Demonstrates adding and setting custom response headers in a simple app.
- `RoutingUsingMapGet_MapPost` — Uses `MapGet` and `MapPost` to demonstrate HTTP method-specific route handling.
- `RoutingUsingRouteParametersExample` — Covers route parameters, default values, optional values, and fallback route behavior.
- `StringExtensionMethodExample` — Shows how to create and use a custom string extension method in C#.
- `aspnet_pro020_RouteValuesConstraintsImplemention` — Demonstrates route value constraints such as `int`, `datetime`, `guid`, and custom constraints.
- `aspnet_pro021_WebRootAndUseStaticFiles` — Shows how to configure the web root and serve static files from a custom folder.
- `aspnet_pro022_DictionaryReview` — A review project focused on using dictionaries in C#.
- `aspnet_pro023_ControllersFirstProject` — First ASP.NET Core MVC controller example using attribute routing.
- `aspnet_pro024_ControllerWithMultipleActions` — Demonstrates multiple controller actions and route patterns inside a controller.
- `aspnet_pro025_ContentResultAsActionResult` — Explores `ContentResult` and returning plain text content from controller actions.
- `aspnet_pro026_JsonResultAsIActionResult` — Demonstrates returning JSON results from controller actions.
- `aspnet_pro027_FileResultAsActionResult` — Shows different ways to return files from controller actions.
- `aspnet_pro028_IActionResultAsActionRestult` — Explains `IActionResult` and how it can return different result types.
- `aspnet_pro029_IActionResultExample_OnlineLibraryValidation` — Demonstrates action result validation flow, route values, and file redirect scenarios.
- `postman_practising` — A small practice project used to test and explore API behavior using tools like Postman.

<div align="center">

**Wishing you a great learning journey — and to myself, Samuel Yacoub steady progress and deeper understanding.**

*Keep building, keep exploring.*

</div>