
# How to run the ToDo App
In Visual Studio 2022, clone the repository; build the solution and restore the NuGet packages. If you don't have .NET 9, you may need to install some SDK packages.
Run the solution - a browser window will open to the web app.
You can access the API at the browser address `/api` for example. `https://localhost:7159/api`
You can access the Swagger/OpenAPI by appending `/swagger` to the web address in the browser

### Note
You'll need to provide a header with key "CanAccess" and value "true" to use the API via Postman. When using the Swagger specification, select the Authorization button and enter the value "true".

If you run with HTTPS, you will need to set your HTTP client to ignore unsigned certificates

## This solution is meant to be used for instructional purposes only

# Have Some Cake With Your Frosting: Testing The UI and API Layers
## Browserstack Breakpoint 2026 Abstract
Web services and APIs house the critical business logic and hidden bugs within our applications, yet testing often drifts toward the UI. By shifting focus to APIs, we can test in isolation or combine them with UI checks to troubleshoot effectively and gain a complete architectural picture. In this talk, attendees will learn why API testing is vital, how HTTP response codes fit in our testing, and how to translate familiar UI tests into API tests. We will also cover how to identify the API calls your GUI is making and how to leverage an HTTP client for more robust testing.
## Resources
Some resources mentioned or useful:
* Insomnia HTTP Client (https://insomnia.rest/)
* Slides for the talk, in this repo: https://github.com/g33klady/TodoApi_Net9/blob/main/TestingAcrossTheStacks_Breakpoint2026.pptx
* Random string generator (https://goo.gl/sQ9Zej)
* Which Tests Should We Automate - Angie Jones (https://www.youtube.com/watch?v=VL-_pnICmGY)
* Edge Dev Tools Network Reference (https://learn.microsoft.com/en-us/microsoft-edge/devtools/network/)
* Chrome Dev Tools Network Reference
 (https://developers.google.com/web/tools/chrome-devtools/network-performance/reference)
* Testing Heuristics Cheat Sheet (http://testobsessed.com/wp-content/uploads/2011/04/testheuristicscheatsheetv1.pdf)