using AutoMapper;
using E_Commerce_Talabat.Application.Common;
using E_Commerce_Talabat.Application.Contracts;
using E_Commerce_Talabat.Application.Dtos.Order;
using E_Commerce_Talabat.Application.Specifications;
using E_Commerce_Talabat.Domain.Contracts;
using E_Commerce_Talabat.Domain.Entites.Orders;
using E_Commerce_Talabat.Domain.Entites.Products;

namespace E_Commerce_Talabat.Application.Services
{
    internal class OrderService : IOrderService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OrderService(IBasketRepository basketRepository,IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        
        public async Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDto, string buyerEmail, CancellationToken ct = default)
        {
            //Get Items
            var basket = await _basketRepository.GetBasketByIdAsync(orderDto.BasketId, ct);
            if (basket == null)
                return Error.NotFound("Basket .Not Found", $"Basket With Id {orderDto.BasketId} Is Not Found");
            if(basket.BasketItems.Count==0)
                return Error.Validation("Basket Is Empty", "Cannot Create Order With Empty Basket");
            var items = new List<OrderItem>(basket.BasketItems.Count);
            var productIds = basket.BasketItems.Select(x => x.Id).ToHashSet();
            var products = (await _unitOfWork.GetRepository<Product, int>()
                .GetAllAsync(new ProductWithIdSpecification(productIds), ct)).ToDictionary(x => x.Id);
            foreach(var item in basket.BasketItems)
            {
                //Get Product
                if (!products.TryGetValue(item.Id, out var product))
                    return Error.NotFound("Product.Not Found", $"Product With {item.Id} NotFound");
                items.Add(new OrderItem()
                {
                    Price = product.Price,
                    Quantity = item.Quantity,
                    Product = new ProductItemOrdered()
                    {
                        PictureUrl=product.PictureUrl,
                        ProductName=product.Name,
                        ProductId=product.Id
                    }
                });
            }
            //Get OrderAddress
            var orderAddress = _mapper.Map<OrderAddress>(orderDto.ShipToAddress);
            //Get DeliveryMethod
            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>()
                .GetByIdAsync(orderDto.DeliveryMethod);
            if (deliveryMethod == null)
                return Error.NotFound("DeliveryMethod.Not Found", $"DeliveryMethod With Id {orderDto.DeliveryMethod} Not Found");
            //get SubTotal
            var subTotal = items.Sum(x => x.Quantity * x.Price);

            //Create Order
            var order = new Order(buyerEmail, orderAddress, items, deliveryMethod, subTotal);
             _unitOfWork.GetRepository<Order, Guid>().Add(order);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            if (result == 0)
                return Error.Failure();
            else
            {
                await _basketRepository.DeleteBasketAsync(orderDto.BasketId, ct);
                return _mapper.Map<OrderToReturnDto>(order);
            } 

        }

        public async Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrdersForUserAsync(string email, CancellationToken ct = default)
        {
            var orders = await _unitOfWork.GetRepository<Order, Guid>().GetAllAsync(new OrderSpecification(email), ct);
            if (orders.Any())
                return Result<IReadOnlyList<OrderToReturnDto>>.OK(_mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders));
            else
                return Error.NotFound("Orders.Not Found", $"Orders Not Found For User With Email {email} ");
            
        }

        public async Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodsAsync( CancellationToken ct = default)
        {
            var deliveryMethods = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetAllAsync(ct);
            if (deliveryMethods.Any())
                return Result<IReadOnlyList<DeliveryMethodDto>>.OK(_mapper.Map<IReadOnlyList<DeliveryMethodDto>>(deliveryMethods));
            else
                return Error.NotFound("DeliveryMethod.Not Found");
        }

        public async Task<Result<OrderToReturnDto>> GetOrderByIdAndEmailForUserAsync(Guid id, string email, CancellationToken ct = default)
        {
            var order = await _unitOfWork.GetRepository<Order, Guid>().GetByIdAsync(new OrderSpecification(id, email), ct);
            if (order == null)
                return Error.NotFound("Order.Not Found", $"Order With Id {id} For User With Email {email} Not Found.");
            else
                return _mapper.Map<OrderToReturnDto>(order);

        }
    }
}
