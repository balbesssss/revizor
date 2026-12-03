namespace Revizor_Service.Domain.Entity;
public class Facility
{
    private Facility() { }
    public Facility(string title, string location)
    {        
        Title = title;
        Location = location;
    }

    public Guid Id { get; private set; }
    private string _title;
    public string Title 
    {
        get => _title; 
        private set
        {
            if (value.Length < 6 || value.Length >= 100 || string.IsNullOrWhiteSpace(value)) throw new ArgumentException ("Title length must be 6..100");
            _title = value;
        } 
    }
    private string _location;
    public string Location 
    { 
        get => _location; 
        private set
        {
            if (value.Length < 6 || value.Length >= 100 || string.IsNullOrWhiteSpace(value)) throw new ArgumentException ("Location length must be 6..100");
            _location = value;
        }
    }

    public void Update(string? title, string? location)
    {
        if (title is not null) 
            Title = title;

        if (location is not null)
            Location = location;
    }
}