using E_Commerce_Talabat.Application.Contracts;
using E_Commerce_Talabat.Application.Dtos.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce_Talabat.API.Controllers
{

    public class OrdersController : ApiBaseController
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }
        #region Create Order
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto orderDto, CancellationToken ct)
            => ToActionResult(await _orderService.CreateOrderAsync(orderDto, GetEmailFromToken(), ct));

        #endregion
        #region Get All Orders For User
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetAllOrders(CancellationToken ct)
            => ToActionResult(await _orderService.GetAllOrdersForUserAsync(GetEmailFromToken(), ct));

        #endregion
        #region MyRegion
        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderToReturnDto>> GetOrderById(Guid id, CancellationToken ct)
            => ToActionResult(await _orderService.GetOrderByIdAndEmailForUserAsync(id, GetEmailFromToken(), ct));


        #endregion
        #region Get All DeliveryMethods
        [HttpGet("deliveryMethod")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethodDto>>> GetAllDeliveryMethod(CancellationToken ct)
            => ToActionResult(await _orderService.GetDeliveryMethodsAsync(ct));
        #endregion



    }
}
