# AppReservation
An application developed for an engineering thesis, designed to identify train seats that remain unoccupied for the longest duration along segments of a route. 

The project addresses a common challenge in reservation systems: when no single seat is available for the entire duration of a journey, the application analyzes segment-based reservations to pinpoint seats that remain free for the greatest number of consecutive segments between stations. It is designed to manage trains, routes and railway reservations.

The primary use cases for all users include registering and logging into the system, as well as viewing lists of trains and routes. Additionally, a logged-in user can export and import CSV files containing route and reservation data, and search for seats that have remained available for the longest period (based on data from the database or a CSV file). Users with the administrator role have extended functionality, which includes managing resources (trains, carriages, seats, routes, stations, and reservations) and importing actual routes through integration with an external system actor—the PKP PLK API.

Technologies used

* **Backend:** ASP.NET Core, C#, Entity Framework Core, ASP.NET Core Identity
* **Database:** SQLite
* **Frontend:** Razor Views, Bootstrap 5, HTML5, CSS3, JavaScript
* **Integrations:** OpenData API PKP PLK (`HttpClient`, `System.Text.Json`)
