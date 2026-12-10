using Dapper;
using GamingAdminAPI.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace GamingAdminAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        private readonly IDbConnection _db;

        // Constructor
        public GamesController(IDbConnection db)
        {
            _db = db;
        }

        // GET api/games
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Game>>> GetAllGames()
        {
            var sql = @"SELECT g.*,
        (SELECT COUNT(*) FROM GamerReview r
         WHERE r.GameId = g.Id AND r.IsPublished = 1) AS ReviewCount,
        gn.*, gr.*
        FROM Game g
        INNER JOIN Genre gn ON g.GenreId = gn.Id
        INNER JOIN GamerRating gr ON g.GamerRatingId = gr.Id
        ORDER BY g.Title";

            var games = await _db.QueryAsync<Game, Genre, GamerRating, Game>( // table 1, table 2, table 3, return type
                sql,
                (game, genre, rating) =>
                {
                    // function executes for each row returned
                    game.Genre = genre;
                    game.GamerRating = rating;
                    return game;
                },
                splitOn: "Id,Id" // split where the Genre and GamerRating Id columns start
                );

            return Ok(games);
        }

        // GET api/games/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Game>> GetGameById(int id)
        {
            // LEFT OUTER JOINs on reviews and users so a game with no reviews is still returned
            var sql = @"SELECT g.*, gn.*, gr.*, r.*, u.*
                FROM Game g
                INNER JOIN Genre gn ON g.GenreId = gn.Id
                INNER JOIN GamerRating gr ON g.GamerRatingId = gr.Id
                LEFT OUTER JOIN GamerReview r ON g.Id = r.GameId
                LEFT OUTER JOIN UserSnapshot u ON u.UserId = r.CreatedBy
                WHERE g.Id = @Id";

            // Create a null Game object that we populate from the query results
            Game? game = null;

            await _db.QueryAsync<Game, Genre, GamerRating, Review, User, Game>( // 5 tables, return type
                sql,
                (g, gn, gr, r, u) =>
                {
                    // populate the game object with the first row of data
                    if (game == null)
                    {
                        game = g;
                        game.Genre = gn;
                        game.GamerRating = gr;
                        game.Reviews = new List<Review>();
                    }

                    // add the review to the game's Reviews list if it exists
                    if (r != null)
                    {
                        r.User = u;
                        game.Reviews.Add(r);
                    }

                    return game;
                },
                new { Id = id }, // replace @Id in the sql
                splitOn: "Id,Id,Id,UserId" // specify what columns to split on
                );

            if (game == null)
            {
                return NotFound();
            }

            return Ok(game);
        }
    }
}
