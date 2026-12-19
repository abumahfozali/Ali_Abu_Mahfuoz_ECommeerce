namespace Ali_Abu_Mahfuoz_ECommeerce.Models
{
    public class Book
    {
        public string Title { get; }
        public decimal Price { get; private set; }
        public Book(string title, decimal price) {
            title = title;
            if (!TryChangePrice(price))
                throw new ArgumentOutOfRangeException();

        }
        public bool TryChangePrice(decimal price)
        {

            if (Price < 0) return false;
            Price = price;
            return true;
        }

    }
  
  
    
} 