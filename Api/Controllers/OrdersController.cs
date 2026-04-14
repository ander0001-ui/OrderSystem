namespace OrderSystem.Api.Controllers;

using Microsoft.AspNetCore.Mvc;
using OrderSystem.Services;
using OrderSystem.Models;

/// <summary>
/// Controlador para gerenciar ordens.
/// </summary>
[ApiController]
[Route("api/orders")]
public class ControladorOrdens : ControllerBase
{
    private readonly IGeradorOdem _orderGenerator;
    private readonly IAcumuladorOdem _accumulator;
    private readonly ILogger<ControladorOrdens> _logger;

    public ControladorOrdens(
        IGeradorOdem orderGenerator,
        IAcumuladorOdem accumulator,
        ILogger<ControladorOrdens> logger)
    {
        _orderGenerator = orderGenerator ?? throw new ArgumentNullException(nameof(orderGenerator));
        _accumulator = accumulator ?? throw new ArgumentNullException(nameof(accumulator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Cria uma nova ordem (NewOrderSingle).
    /// </summary>
    /// <param name="request">Dados da ordem a criar.</param>
    /// <returns>Detalhes da ordem criada.</returns>
    [HttpPost("create")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult CriarOrdem([FromBody] RequisicaoCriacaoOdem request)
    {
        try
        {
            var order = _orderGenerator.CriarNovaOdem(request);
            _logger.LogInformation("Ordem criada: {OrderId}", order.OrderId);
            
            return CreatedAtAction(nameof(ObterOrdem), new { id = order.OrderId }, order);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Erro ao criar ordem: {Message}", ex.Message);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado ao criar ordem");
            return StatusCode(500, new { error = "Erro ao processar a ordem" });
        }
    }

    /// <summary>
    /// Retorna informações de uma ordem específica.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult ObterOrdem(string id)
    {
        return Ok(new { orderId = id, message = "Consulte o acumulador para detalhes da ordem" });
    }

    /// <summary>
    /// Retorna a exposição financeira de um símbolo.
    /// </summary>
    /// <param name="symbol">Símbolo (ex: PETR4, VALE3, VIA4)</param>
    [HttpGet("exposure/{symbol}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult ObterExposicao(string symbol)
    {
        try
        {
            var exposure = _accumulator.ObterExposicao(symbol);
            return Ok(new
            {
                symbol,
                buyExposure = exposure.BuyExposure,
                sellExposure = exposure.SellExposure,
                netExposure = exposure.NetExposure
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Retorna a exposição financeira de todos os símbolos.
    /// </summary>
    [HttpGet("exposure")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult ObterTodosAsExposicoes()
    {
        var exposures = _accumulator.ObterExposicaoPorSimbolo();
        var result = exposures.Select(kvp => new
        {
            symbol = kvp.Key,
            buyExposure = kvp.Value.BuyExposure,
            sellExposure = kvp.Value.SellExposure,
            netExposure = kvp.Value.NetExposure
        }).ToList();

        return Ok(result);
    }
}
