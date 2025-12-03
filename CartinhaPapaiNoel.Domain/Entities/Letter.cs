namespace CartinhaPapaiNoel.Domain.Entities;

public class Letter
{
    public int Id { get; set; }
    public string ChildName { get; set; } = string.Empty;
    public Address Address { get; set; } = new();
    public int ChildAge { get; set; }
    public string LetterText { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public Letter() 
    {
        CreatedAt = DateTime.Now;
    }

    public Letter(string childName, Address address, int childAge, string letterText)
    {
        ChildName = childName;
        Address = address;
        ChildAge = childAge;
        LetterText = letterText;
        CreatedAt = DateTime.Now;
        
        ValidateLetter();
    }

    private void ValidateLetter()
    {
        // Nome da criança (tamanho mínimo 3 e máximo 255)
        if (string.IsNullOrWhiteSpace(ChildName))
            throw new ArgumentException("Child name is required", nameof(ChildName));

        if (ChildName.Length < 3)
            throw new ArgumentException("Child name must be at least 3 characters long", nameof(ChildName));

        if (ChildName.Length > 255)
            throw new ArgumentException("Child name must not exceed 255 characters", nameof(ChildName));

        // Endereço obrigatório
        if (Address == null)
            throw new ArgumentException("Address is required", nameof(Address));

        // Idade da criança (não aceitar maiores de 15 anos)
        if (ChildAge <= 0)
            throw new ArgumentException("Child age must be greater than 0", nameof(ChildAge));

        if (ChildAge >= 15)
            throw new ArgumentException("Child age must be less than 15 years", nameof(ChildAge));

        // Texto da carta (string máximo 500 caracteres)
        if (string.IsNullOrWhiteSpace(LetterText))
            throw new ArgumentException("Letter text is required", nameof(LetterText));

        if (LetterText.Length > 500)
            throw new ArgumentException("Letter text must not exceed 500 characters", nameof(LetterText));
    }

    public void UpdateLetter(string childName, Address address, int childAge, string letterText)
    {
        ChildName = childName;
        Address = address;
        ChildAge = childAge;
        LetterText = letterText;
        
        ValidateLetter();
    }
}