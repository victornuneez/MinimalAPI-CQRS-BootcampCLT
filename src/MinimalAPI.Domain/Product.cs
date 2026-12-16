
namespace MinimalAPI.Domain
{
    public class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string? Description { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }


        public Product(string name, string? description, decimal price, int stock)
        {
            ValidateName(name);
            ValidateDescription(description);
            ValidatePrice(price);
            ValidateStock(stock);


            Name = name.Trim();
            Description = description?.Trim();
            Price = price;
            Stock = stock;
            // Utilizamos UtcNow porque guarda una hora universal unica que luego el frontend puede convertir a la zona horaria local de cada usuario.
            CreatedAt = DateTime.UtcNow;
        }

        public void Update(string name, string? description, decimal price, int stock)
        {
            ValidateName(name);
            ValidateDescription(description);
            ValidatePrice(price);
            ValidateStock(stock);

            Name = name.Trim();
            Description = description?.Trim();
            Price = price;
            Stock = stock;

            UpdatedAt = DateTime.UtcNow;
        }

        private void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre es obligatorio");

            if (name.Length > 100)
                throw new ArgumentException("El nombre no puede tener mas de 100 caracteres");
        }

        private void ValidateDescription(string? description)
        {
            if (description != null && description.Length > 500)
                throw new ArgumentException("La descripcion no puede tener mas de 500 caracteres");
        }

        private void ValidatePrice(decimal price)
        {
            if (price <= 0)
                throw new ArgumentException("El precio no puede ser negativo o cero");
        }

        private void ValidateStock(int stock)
        {
            if (stock < 0)
                throw new ArgumentException("El stock no puede ser negativo");
        }
    }
}
