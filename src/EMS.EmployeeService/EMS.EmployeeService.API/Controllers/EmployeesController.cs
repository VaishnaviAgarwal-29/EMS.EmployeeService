


using EMS.EmployeeService.Application.Employees.Commands;
using EMS.EmployeeService.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using EMS.EmployeeService.Application.Employees.Queries;

namespace EMS.EmployeeService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly CreateEmployeeHandler _createEmployeeHandler;

    private readonly UpdateEmployeeHandler _updateEmployeeHandler;

    private readonly DeactivateEmployeeHandler _deactivateEmployeeHandler;

    private readonly GetEmployeesHandler _getEmployeesHandler;

    //public EmployeesController(
    //    IEmployeeRepository employeeRepository,
    //    CreateEmployeeHandler createEmployeeHandler)
    //{
    //    _employeeRepository = employeeRepository;
    //    _createEmployeeHandler = createEmployeeHandler;
    //}




    public EmployeesController(
    IEmployeeRepository employeeRepository,
    CreateEmployeeHandler createEmployeeHandler,
    UpdateEmployeeHandler updateEmployeeHandler,
    DeactivateEmployeeHandler deactivateEmployeeHandler,
    GetEmployeesHandler getEmployeesHandler)
    {
        _employeeRepository = employeeRepository;
        _createEmployeeHandler = createEmployeeHandler;
        _updateEmployeeHandler = updateEmployeeHandler;
        _deactivateEmployeeHandler = deactivateEmployeeHandler;
        _getEmployeesHandler = getEmployeesHandler;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateEmployeeCommand command,
        CancellationToken cancellationToken)
    {
        var employee = await _createEmployeeHandler.HandleAsync(
            command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = employee.Id },
            employee);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var employees = await _employeeRepository.GetAllAsync(
            cancellationToken);

        return Ok(employees);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(
            id, cancellationToken);

        if (employee == null)
            return NotFound(new { message = "Employee not found." });

        return Ok(employee);
    }



    //[HttpGet]
    //public async Task<IActionResult> GetAll(
    //[FromQuery] GetEmployeesQuery query,
    //CancellationToken cancellationToken)
    //{
    //    var result = await _getEmployeesHandler.HandleAsync(
    //        query,
    //        cancellationToken);

    //    return Ok(result);
    //}


    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateEmployeeCommand command,
        CancellationToken cancellationToken)
    {
        var employee = await _updateEmployeeHandler.HandleAsync(
            id, command, cancellationToken);

        return Ok(employee);
    }


    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Deactivate(
        Guid id,
        CancellationToken cancellationToken)
    {
        await _deactivateEmployeeHandler.HandleAsync(
            id, cancellationToken);

        return NoContent();
    }

}
