using ECommerce.API.DTOs;
using ECommerce.Core.Interfaces;
using ECommerce.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;

    public OrdersController(IOrderRepository orderRepository, IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderDto dto)
    {
        var orderItems = new List<OrderItem>();

        foreach (var item in dto.OrderItems)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product == null)
                return BadRequest($"Product {item.ProductId} not found");

            if (product.AvailableQuantity < item.Quantity)
                return BadRequest($"Insufficient stock for product {product.Name}");

            product.AvailableQuantity -= item.Quantity;

            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            });
        }

        var totalItems = orderItems.Sum(x => x.Quantity);
        var subtotal = orderItems.Sum(x => x.UnitPrice * x.Quantity);

        var discountRate = totalItems switch
        {
            >= 5 => 0.10m,
            >= 2 => 0.05m,
            _ => 0m
        };

        var order = new Order
        {
            CustomerName = dto.CustomerName,
            CustomerEmail = dto.CustomerEmail,
            CreatedAt = DateTime.UtcNow,
            DiscountRate = discountRate,
            FinalTotal = subtotal - (subtotal * discountRate),
            OrderItems = orderItems
        };

        await _orderRepository.AddAsync(order);
        return Ok(order);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order == null) return NotFound();
        return Ok(order);
    }
}