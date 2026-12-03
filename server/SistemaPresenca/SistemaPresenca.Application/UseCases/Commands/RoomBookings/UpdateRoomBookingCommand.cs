using LiteBus.Commands.Abstractions;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using SistemaPresenca.Application.Requests.RoomBookings;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Application.UseCases.Commands.RoomBookings;

public sealed record UpdateRoomBookingCommand(Guid RoomBookingId, JsonPatchDocument<UpdateRoomBookingRequest> PatchRequest) : ICommand<Result>;