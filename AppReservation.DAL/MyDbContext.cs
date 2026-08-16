using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AppReservation.Model;

namespace AppReservation.DAL
{
    public class MyDbContext : IdentityDbContext<IdentityUser>
    {
        //...
        public DbSet<Car> Cars { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Station> Stations { get; set; }
        public DbSet<StationRoute> StationRoutes { get; set; }
        public DbSet<Train> Trains { get; set; }

        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseLazyLoadingProxies();
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //Relacja stacji początkowej
            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.StationRouteFrom)
                .WithMany(sr => sr.ReservationFrom)
                .HasForeignKey(r => r.StationRouteFromId)
                .OnDelete(DeleteBehavior.Restrict);
            //stacji końcowej
            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.StationRouteTo)
                .WithMany(sr => sr.ReservationTo)
                .HasForeignKey(r => r.StationRouteToId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Seat)
                .WithMany(s => s.Reservations)
                .HasForeignKey(r => r.SeatId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Route)
                .WithMany(rt => rt.Reservations)
                .HasForeignKey(r => r.RouteId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
