using Microsoft.AspNetCore.Mvc;
using SupersetBackend.Services;

[ApiController]
[Route("api/superset")]
public class SupersetController : ControllerBase
{
    private readonly SupersetService _service;

    public SupersetController(SupersetService service)
    {
        _service = service;
    }

    [HttpGet("guest-token")]
    public async Task<IActionResult> GetGuestToken()
    {
        var token = await _service.GetGuestToken();
        return Ok(new { token });
    }

    [HttpGet("embedded-id")]
    public async Task<IActionResult> GetEmbeddedId()
    {
        Console.WriteLine("------------inside the get embed id controller function");
        var embeddedId = await _service.GetEmbeddedId();
        return Ok(new {embeddedId});
    }

    // [HttpGet("me")]
    // public async Task<IActionResult> GetMyDetails()
    // {
    //     Console.WriteLine("------------inside the get details controller function");
    //     var mydetails = await _service.GetMyDetailsFromSuperset();
    //     return Ok(new {mydetails});
    // }

    // [HttpPost("create-dataset")]
    // public async Task<IActionResult> CreateDataset()
    // {
    //     await _service.CreateDatasetInSuperset();
    //     return Ok("Dataset is created");
    // }
}