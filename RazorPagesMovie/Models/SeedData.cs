using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Data;

namespace RazorPagesMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new RazorPagesMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<RazorPagesMovieContext>>()))
        {
            if (context == null || context.Movie == null)
            {
                throw new ArgumentNullException("Null RazorPagesMovieContext");
            }

            // Look for any movies.
            if (context.Movie.Any())
            {
                return;   // DB has been seeded
            }

            context.Movie.AddRange(
                new Movie
                {
                    Title = "When Harry Met Sally",
                    ReleaseDate = DateTime.Parse("1989-2-12"),
                    Genre = "Romantic Comedy",
                    Price = 7.99M,
                    Rating = "R"
                },

                new Movie
                {
                    Title = "Ghostbusters ",
                    ReleaseDate = DateTime.Parse("1984-3-13"),
                    Genre = "Comedy",
                    Price = 8.99M,
                    Rating = "PG"
                },

                new Movie
                {
                    Title = "Ghostbusters 2",
                    ReleaseDate = DateTime.Parse("1986-2-23"),
                    Genre = "Comedy",
                    Price = 9.99M,
                    Rating = "PG-13"
                },

                new Movie
                {
                    Title = "Rio Bravo",
                    ReleaseDate = DateTime.Parse("1959-4-15"),
                    Genre = "Western",
                    Price = 3.99M,
                    Rating = "NR"
                },
                new Movie
                {
                    Title = "Black Panther",
                    ReleaseDate = DateTime.Parse("2018-2-16"),
                    Genre = "Action",
                    Price = 12.99M,
                    Rating = "PG-13"
                },

                new Movie
                {
                    Title = "The Chosen",
                    ReleaseDate = DateTime.Parse("2019-4-21"),
                    Genre = "Drama",
                    Price = 10.99M,
                    Rating = "PG"
                },

                new Movie
                {
                    Title = "Spider-Man: No Way Home",
                    ReleaseDate = DateTime.Parse("2021-12-17"),
                    Genre = "Action",
                    Price = 15.99M,
                    Rating = "PG-13"
                }
            );
            context.SaveChanges();
        }
    }
}