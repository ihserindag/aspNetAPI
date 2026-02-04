namespace ProductsAPI.DTO
{
  public class ProductDTO
  {
    public int ProductId { get; set; }
    public required string ProductName { get; set; }
    public decimal Price { get; set; }
  }
}