using Cwiczenia7.DTOs;
using Cwiczenia7.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cwiczenia7.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PCsController : ControllerBase
{
    private readonly IPCService _pcService;
    
    public PCsController(IPCService pcService)
    {
        _pcService = pcService;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pcs = await _pcService.GetAllPCsAsync();
        return Ok(pcs);
    }
    
    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetComponents(int id)
    {
        var pcDetails = await _pcService.GetPCByIdAsync(id);
        
        if (pcDetails == null)
            return NotFound($"Komputer o ID {id} nie istnieje.");

        return Ok(pcDetails);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PCCreateUpdateDto dto)
    {
        var newId = await _pcService.CreatePCAsync(dto);
        return Created($"api/pcs/{newId}", dto); 
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] PCCreateUpdateDto dto)
    {
        var updated = await _pcService.UpdatePCAsync(id, dto);
        
        if (!updated)
            return NotFound($"Komputer o ID {id} nie istnieje.");

        return Ok("Dane komputera zostały zaktualizowane.");
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcService.DeletePCAsync(id);
        
        if (!deleted)
            return NotFound($"Komputer o ID {id} nie istnieje.");

        return NoContent();
    }
}