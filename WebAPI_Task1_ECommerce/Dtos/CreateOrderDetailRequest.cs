namespace WebAPI_Task1_ECommerce.Dtos
{
    public class CreateOrderDetailRequest
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
