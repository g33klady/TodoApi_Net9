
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
## Resources
Some resources mentioned or useful:
* Insomnia HTTP Client (https://insomnia.rest/)
* Random string generator (https://goo.gl/sQ9Zej)
* http://unicodesnowmanforyou.com/
* Which Tests Should We Automate - Angie Jones (https://www.youtube.com/watch?v=VL-_pnICmGY)
* Chrome Dev Tools Network Reference
 (https://developers.google.com/web/tools/chrome-devtools/network-performance/reference)
* Testing Heuristics Cheat Sheet (http://testobsessed.com/wp-content/uploads/2011/04/testheuristicscheatsheetv1.pdf)