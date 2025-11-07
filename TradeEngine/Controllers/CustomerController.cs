using Microsoft.AspNetCore.Mvc;
using TradeEngine.DataContracts;
using TradeEngine.Repositories;

namespace TradeEngine.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CustomerController : Controller
{
    private readonly ICustomerRepository _repository;

    public CustomerController(ICustomerRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomer customer, CancellationToken cancellationToken)
    {
        await Task.Yield();
        
        return Ok(1);
    }
}