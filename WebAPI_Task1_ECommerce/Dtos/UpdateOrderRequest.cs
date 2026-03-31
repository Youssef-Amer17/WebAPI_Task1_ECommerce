namespace WebAPI_Task1_ECommerce.Dtos
{
    public class UpdateOrderRequest
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public int CustomerId { get; set; }
    }
}
