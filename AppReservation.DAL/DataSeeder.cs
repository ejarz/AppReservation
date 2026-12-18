using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using AppReservation.Model;

namespace AppReservation.DAL
{
    public static class DataSeeder
    {
        public static async Task SeedDataAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<MyDbContext>();

            if (await context.Trains.AnyAsync())
            {
                return;
            }

            var random = new Random();

            //Stacje 20
            var stationNames = new List<string>
            {
                "Warszawa Centralna", 
                "Kraków Główny", 
                "Gdańsk Główny", 
                "Wrocław Główny",
                "Poznań Główny", 
                "Katowice", 
                "Łódź Fabryczna", 
                "Szczecin Główny",
                "Gdynia Główna", 
                "Bydgoszcz Główna", 
                "Lublin Główny", 
                "Białystok",
                "Częstochowa", 
                "Rzeszów Główny", 
                "Toruń Główny", 
                "Kielce",
                "Gliwice", 
                "Opole Główne", 
                "Zabrze", 
                "Olsztyn Główny"
            };

            var stations = stationNames.Select(name => new Station { Name = name }).ToList();
            await context.Stations.AddRangeAsync(stations);
            await context.SaveChangesAsync();

            //Pociągi + wagony + miejsca
            var train1 = new Train { TrainId = "EIC-101", TrainFormationNum = "P101" };
            var train2 = new Train { TrainId = "IC-202", TrainFormationNum = "I202" };
            var train3 = new Train { TrainId = "TLK-303", TrainFormationNum = "303" };
            var trains = new List<Train> { train1, train2, train3 };

            await context.Trains.AddRangeAsync(trains);
            await context.SaveChangesAsync();

            //Wagony
            var carsToGenerate = new (Train train, int carCount)[]
            {
                (train1, 5),
                (train2, 6)
            };

            var allCars = new List<Car>();
            var allSeats = new List<Seat>();

            foreach (var (train, carCount) in carsToGenerate)
            {
                for (int c = 1; c <= carCount; c++)
                {
                    var car = new Car
                    {
                        CarNum = c,
                        TrainId = train.TrainId,
                        Train = train
                    };
                    allCars.Add(car);

                    int seatsCount = random.Next(60, 81);

                    for (int s = 0; s < seatsCount; s++)
                    {
                        int seatNumber = 10 + s;
                        allSeats.Add(new Seat
                        {
                            SeatNum = seatNumber,
                            Car = car
                        });
                    }
                }
            }

            //Dla pociągu 3 - 2 wagony po 4 miejsca
            for(int c=1; c <= 2; c++)
            {
                var car = new Car
                {
                    CarNum = c,
                    TrainId = train3.TrainId,
                    Train = train3
                };
                allCars.Add(car);

                for (int s = 1; s <= 4; s++)
                {
                    allSeats.Add(new Seat
                    {
                        SeatNum = s,
                        Car = car
                    });
                }
            }

            await context.Cars.AddRangeAsync(allCars);
            await context.Seats.AddRangeAsync(allSeats);
            await context.SaveChangesAsync();

            //Trasy
            var route1 = new Route { TrainId = train1.TrainId };
            var route2 = new Route { TrainId = train2.TrainId };
            var route3 = new Route { TrainId = train1.TrainId };
            var route4 = new Route { TrainId = train3.TrainId };
            var routes = new List<Route> { route1, route2, route3, route4 };

            await context.Routes.AddRangeAsync(routes);
            await context.SaveChangesAsync();

            var stationRoutes = new List<StationRoute>();

            //trasa1
            var route1StationIndexes = new[] { 8, 2, 9, 14, 1, 6, 12, 5 };
            for (int i = 0; i < route1StationIndexes.Length; i++)
            {
                stationRoutes.Add(new StationRoute
                {
                    RouteId = route1.RouteId,
                    StationId = stations[route1StationIndexes[i]].StationId,
                    Order = i + 1,
                    ArrivalSchedule = DateTime.Today.AddHours(6).AddMinutes(i * 45),
                    DepartureSchedule = DateTime.Today.AddHours(6).AddMinutes(i * 45 + 5)
                });
            }
            route1.Date = stationRoutes
                .Where(s => s.RouteId == route1.RouteId && s.Order == 1)
                .Select(s => s.DepartureSchedule)
                .FirstOrDefault();

            //trasa2
            var route2StationIndexes = new[] { 7, 4, 14, 1, 6, 15, 13, 10, 2 };
            for (int i = 0; i < route2StationIndexes.Length; i++)
            {
                stationRoutes.Add(new StationRoute
                {
                    RouteId = route2.RouteId,
                    StationId = stations[route2StationIndexes[i]].StationId,
                    Order = i + 1,
                    ArrivalSchedule = DateTime.Today.AddHours(8).AddMinutes(i * 50),
                    DepartureSchedule = DateTime.Today.AddHours(8).AddMinutes(i * 50 + 5)
                });
            }
            route2.Date = stationRoutes
                .Where(s => s.RouteId == route2.RouteId && s.Order == 1)
                .Select(s => s.DepartureSchedule)
                .FirstOrDefault();

            //trasa3
            var route3StationIndexes = new[] { 19, 11, 1, 6, 12, 16, 17, 3 };
            for (int i = 0; i < route3StationIndexes.Length; i++)
            {
                stationRoutes.Add(new StationRoute
                {
                    RouteId = route3.RouteId,
                    StationId = stations[route3StationIndexes[i]].StationId,
                    Order = i + 1,
                    ArrivalSchedule = DateTime.Today.AddHours(18).AddMinutes(i * 40),
                    DepartureSchedule = DateTime.Today.AddHours(18).AddMinutes(i * 40 + 5)
                });
            }
            route3.Date = stationRoutes
                .Where(s => s.RouteId == route3.RouteId && s.Order == 1)
                .Select(s => s.DepartureSchedule)
                .FirstOrDefault();

            //trasa4
            var route4StationIndexes = new[] { 5, 1, 6, 12, 16, 17, 3 };
            for (int i = 0; i < route4StationIndexes.Length; i++)
            {
                stationRoutes.Add(new StationRoute
                {
                    RouteId = route4.RouteId,
                    StationId = stations[route4StationIndexes[i]].StationId,
                    Order = i + 1,
                    ArrivalSchedule = DateTime.Today.AddHours(20).AddMinutes(i * 40),
                    DepartureSchedule = DateTime.Today.AddHours(20).AddMinutes(i * 40 + 5)
                });
            }
            route4.Date = stationRoutes
                .Where(s => s.RouteId == route4.RouteId && s.Order == 1)
                .Select(s => s.DepartureSchedule)
                .FirstOrDefault();

            await context.StationRoutes.AddRangeAsync(stationRoutes);
            await context.SaveChangesAsync();

            //Rezerwacje dla trasa1
            var route1Stops = stationRoutes
                .Where(s => s.RouteId == route1.RouteId)
                .OrderBy(s => s.Order)
                .ToList();

            var train1Seats = allSeats
                .Where(s => s.Car?.TrainId == train1.TrainId)
                .ToList();

            var sampleUser = await context.Users.FirstOrDefaultAsync();

            var reservations = new List<Reservation>();

            for (int i = 0; i < 770; i++)
            {
                int fromIndex = random.Next(0, route1Stops.Count - 1);
                int toIndex = random.Next(fromIndex + 1, route1Stops.Count);
                
                var fromStop = route1Stops[fromIndex];
                var toStop = route1Stops[toIndex];

                var randomSeat = train1Seats[random.Next(train1Seats.Count)];

                reservations.Add(new Reservation
                {
                    RouteId = route1.RouteId,
                    StationRouteFromId = fromStop.StationRouteId,
                    StationRouteToId = toStop.StationRouteId,
                    SeatId = randomSeat.SeatId,
                    State = "Oczekująca",
                });
            }

            // Rezerwacja dla pociągu 4, trasa 4
            var route4Stops = stationRoutes
               .Where(s => s.RouteId == route4.RouteId)
               .OrderBy(s => s.Order)
               .ToList();

            var train3Seats = allSeats
                .Where(s => s.Car?.TrainId == train3.TrainId)
                .ToList();

            int GetStopId(int stationIndex) => route4Stops.First(s => s.StationId == stations[stationIndex].StationId).StationRouteId;

            int GetSeatId(int carNum, int seatNum) => train3Seats.First(s => s.Car?.CarNum == carNum && s.SeatNum == seatNum).SeatId;

            var reservations4 = new List<Reservation>
            {
                //Wagon 1
                // miejsce 1: 5 -> 12, 17 -> 3
                new Reservation { 
                    RouteId = route4.RouteId, 
                    SeatId = GetSeatId(1, 1), 
                    StationRouteFromId = GetStopId(5),  
                    StationRouteToId = GetStopId(12), 
                    State = "Oczekująca" },
                new Reservation { 
                    RouteId = route4.RouteId, 
                    SeatId = GetSeatId(1, 1), 
                    StationRouteFromId = GetStopId(17), 
                    StationRouteToId = GetStopId(3),  
                    State = "Oczekująca" },

                // miejsce 2: 5 -> 1, 16 -> 3
                new Reservation { 
                    RouteId = route4.RouteId, 
                    SeatId = GetSeatId(1, 2), 
                    StationRouteFromId = GetStopId(5),  
                    StationRouteToId = GetStopId(1),  
                    State = "Oczekująca" },
                new Reservation { 
                    RouteId = route4.RouteId, 
                    SeatId = GetSeatId(1, 2), 
                    StationRouteFromId = GetStopId(16), 
                    StationRouteToId = GetStopId(3),  
                    State = "Oczekująca" },

                // miejsce 3: 1 -> 17
                new Reservation { 
                    RouteId = route4.RouteId, 
                    SeatId = GetSeatId(1, 3), 
                    StationRouteFromId = GetStopId(1),  
                    StationRouteToId = GetStopId(17), 
                    State = "Oczekująca" },

                // miejsce 4: 6 -> 16
                new Reservation { 
                    RouteId = route4.RouteId, 
                    SeatId = GetSeatId(1, 4), 
                    StationRouteFromId = GetStopId(6),  
                    StationRouteToId = GetStopId(16), 
                    State = "Oczekująca" },

                // Wagon 2
                // miejsce 1: 6 -> 17
                new Reservation { 
                    RouteId = route4.RouteId, 
                    SeatId = GetSeatId(2, 1), 
                    StationRouteFromId = GetStopId(6),  
                    StationRouteToId = GetStopId(17), 
                    State = "Oczekująca" },

                // miejsce 2: 5 -> 12, 17 -> 3
                new Reservation { 
                    RouteId = route4.RouteId, 
                    SeatId = GetSeatId(2, 2), 
                    StationRouteFromId = GetStopId(5),  
                    StationRouteToId = GetStopId(12), 
                    State = "Oczekująca" },
                new Reservation { 
                    RouteId = route4.RouteId, 
                    SeatId = GetSeatId(2, 2), 
                    StationRouteFromId = GetStopId(17), 
                    StationRouteToId = GetStopId(3),  
                    State = "Oczekująca" },

                //  miejsce 3: 1 -> 16
                new Reservation { 
                    RouteId = route4.RouteId, 
                    SeatId = GetSeatId(2, 3), 
                    StationRouteFromId = GetStopId(1),  
                    StationRouteToId = GetStopId(16), 
                    State = "Oczekująca" },

                // miejsce 4: 1 -> 12
                new Reservation { 
                    RouteId = route4.RouteId, 
                    SeatId = GetSeatId(2, 4), 
                    StationRouteFromId = GetStopId(1),  
                    StationRouteToId = GetStopId(12), 
                    State = "Oczekująca" }
            };

            await context.Reservations.AddRangeAsync(reservations);
            await context.Reservations.AddRangeAsync(reservations4);
            await context.SaveChangesAsync();
        }
    }
}
