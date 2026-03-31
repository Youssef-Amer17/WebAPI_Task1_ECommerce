namespace WebAPI_Task1_ECommerce.Dtos
{
    public class CreateOrderRequest
    {
        public DateTime OrderDate { get; set; }
        public int CustomerId { get; set; }
    }
}
