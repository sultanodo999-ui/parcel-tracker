using Microsoft.AspNetCore.Mvc;
using ParcelTracker.Api.Dtos;
using ParcelTracker.Api.Services;

namespace ParcelTracker.Api.Controllers;

[ApiController]
[Route("api/parcels")]
public class ParcelsController(IParcelService parcels) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<ParcelResponse>> Get([FromQuery] ParcelQuery query, CancellationToken ct) =>
        parcels.GetAsync(query, ct);

    [HttpGet("{id:int}")]
    [ProducesResponseType<ParcelResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ParcelResponse>> GetById(int id, CancellationToken ct)
    {
        var parcel = await parcels.GetByIdAsync(id, ct);
        return parcel is null ? NotFound() : parcel;
    }

    [HttpPost]
    [ProducesResponseType<ParcelResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ParcelResponse>> Create(ParcelRequest request, CancellationToken ct)
    {
        try
        {
            var parcel = await parcels.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = parcel.Id }, parcel);
        }
        catch (DuplicateTrackingNumberException ex)
        {
            return Problem(ex.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<ParcelResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ParcelResponse>> Update(int id, ParcelRequest request, CancellationToken ct)
    {
        try
        {
            var parcel = await parcels.UpdateAsync(id, request, ct);
            return parcel is null ? NotFound() : parcel;
        }
        catch (DuplicateTrackingNumberException ex)
        {
            return Problem(ex.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        await parcels.DeleteAsync(id, ct) ? NoContent() : NotFound();
}
