using kt10_ado.Models;
using kt10_ado.Models.Api;
using kt10_ado.Services;
using Microsoft.AspNetCore.Mvc;

namespace kt10_ado.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserStore userStore) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UserResponseDto>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<UserResponseDto>> GetAll()
    {
        var list = userStore.GetAll().Select(ToDto).ToList();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<UserResponseDto> GetById(int id)
    {
        var user = userStore.GetById(id);
        if (user is null)
            return NotFound(new { message = $"Пользователь с идентификатором {id} не найден." });

        return Ok(ToDto(user));
    }

    [HttpPost]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<UserResponseDto> Create([FromBody] UserCreateDto dto)
    {
        var (ok, created, error) = userStore.TryAdd(dto.Username.Trim(), dto.Email.Trim(), dto.Password);
        if (!ok)
            return Conflict(new { message = error });

        return CreatedAtAction(nameof(GetById), new { id = created!.Id }, ToDto(created));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<UserResponseDto> Update(int id, [FromBody] UserUpdateDto dto)
    {
        if (userStore.GetById(id) is null)
            return NotFound(new { message = $"Пользователь с идентификатором {id} не найден." });

        var (ok, error) = userStore.TryUpdate(id, dto.Username.Trim(), dto.Email.Trim(), dto.Password);
        if (!ok && error is null)
            return NotFound(new { message = $"Пользователь с идентификатором {id} не найден." });
        if (!ok)
            return Conflict(new { message = error });

        var updated = userStore.GetById(id)!;
        return Ok(ToDto(updated));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        if (!userStore.TryDelete(id))
            return NotFound(new { message = $"Пользователь с идентификатором {id} не найден." });

        return NoContent();
    }

    private static UserResponseDto ToDto(UserRecord u) =>
        new() { Id = u.Id, Username = u.Username, Email = u.Email };
}
