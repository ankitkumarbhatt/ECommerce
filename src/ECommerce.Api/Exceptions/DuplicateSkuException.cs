namespace ECommerce.Api.Exceptions
{
    public class DuplicateSkuException : Exception
    {
        public string Sku { get; }

        public DuplicateSkuException(string sku)
            : base($"Product with SKU '{sku}' already exists.")
        {
            Sku = sku;
        }
    }
}
