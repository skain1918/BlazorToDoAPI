using Microsoft.EntityFrameworkCore;
using BlazorAPI.Data;
using BlazorAPI.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
namespace BlazorAPI.Controllers;

public static class MissionEndpoints
{
    public static void MapMissionEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Mission").WithTags(nameof(Mission));

        group.MapGet("/", async (ToDoDbContext db) =>
        {
            return await db.Missions.ToListAsync();
        })
        .WithName("GetAllMissions")
        .WithOpenApi();

        group.MapGet("/{id}", async Task<Results<Ok<Mission>, NotFound>> (int id, ToDoDbContext db) =>
        {
            return await db.Missions.AsNoTracking()
                .FirstOrDefaultAsync(model => model.Id == id)
                is Mission model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetMissionById")
        .WithOpenApi();

        group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (int id, Mission mission, ToDoDbContext db) =>
        {
            var affected = await db.Missions
                .Where(model => model.Id == id)
                .ExecuteUpdateAsync(setters => setters
                    //.SetProperty(m => m.Id, mission.Id) //Id by se nemělo měnit, tvoří se automaticky při přidání do db a je primárním klíčem
                    .SetProperty(m => m.Title, mission.Title)
                    .SetProperty(m => m.Description, mission.Description)
                    .SetProperty(m => m.Deadline, mission.Deadline)
                    .SetProperty(m => m.IsCompleted, mission.IsCompleted)
                    );
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdateMission")
        .WithOpenApi();

        group.MapPost("/", async (Mission mission, ToDoDbContext db) =>
        {
            db.Missions.Add(mission);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/Mission/{mission.Id}",mission);
        })
        .WithName("CreateMission")
        .WithOpenApi();

        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int id, ToDoDbContext db) =>
        {
            var affected = await db.Missions
                .Where(model => model.Id == id)
                .ExecuteDeleteAsync();
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeleteMission")
        .WithOpenApi();
    }
}
