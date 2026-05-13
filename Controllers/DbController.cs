using Cwiczenia10.DTOs;
using Cwiczenia10.Exceptions;
using Cwiczenia10.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cwiczenia10.Controllers;
[Route("api/[controller]")]
[ApiController]
public class PCsController : ControllerBase
{
    private readonly IDbService _service;
    public PCsController(IDbService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllPCs()
    {
        var result = await _service.GetAllPCsAsync();
        return Ok(result);
    }
    
    [Route("{id}/components")]
    [HttpGet]
    public async Task<IActionResult> GetPcComponent(
        [FromRoute] int id
    )
    {
        try
        {
            var res = await _service.GetPcByIdAsync(id);
                    return Ok(res);
        } catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    [HttpPost]
    public async Task<IActionResult> CreatePc(
        [FromBody] CreatePcDto dto
    )
    {   
            var res = await _service.CreatePcAsync(dto);
            return Created($"api/pcs/{res.Id}",res); 
    }

    [Route("{id}")]
    [HttpPut]
    public async Task<IActionResult> UpdatePc(
        [FromBody] UpdatePcDto dto,
        [FromRoute] int id
    )
    {
        try
        {
            await _service.UpdatePcAsync(id, dto);
            return Ok();
        } catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    [Route("{id}")]
    [HttpDelete]
    public async Task<IActionResult> DeletePc(
        [FromRoute] int id
    )
    {
        try
        {
            await _service.DeletePcAsync(id);
            return NoContent();
        } catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}