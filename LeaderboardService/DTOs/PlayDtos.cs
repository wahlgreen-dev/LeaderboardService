using System.ComponentModel.DataAnnotations;

namespace LeaderboardService.DTOs;

public record AddPlaysRequest([Range(1, 1000)] int Amount = 1);

public record PlayCountResponse(long PlayCount);
