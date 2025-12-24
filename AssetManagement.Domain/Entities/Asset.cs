namespace AssetManagement.Domain.Entities
{
    public class Asset
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Type { get; private set; }
        public decimal Value { get; private set; }
        public DateTime AcquisitionDate { get; private set; }

        // Forma de criar um Ativo. 
        // Pode barrar nomes vazios ou valores negativos no futuro.
        public Asset(string name, string type, decimal value, DateTime acquisitionDate)
        {
            Id = Guid.NewGuid(); // O sistema gera o ID automaticamente
            Name = name;
            Type = type;
            Value = value;
            AcquisitionDate = acquisitionDate;
        }

        // Exemplo de método para alteração controlada (Encapsulamento)
        public void UpdateValue(decimal newValue)
        {
            if (newValue < 0) throw new ArgumentException("Value cannot be negative");
            Value = newValue;
        }
    }
}