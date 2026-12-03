namespace Revizor_Service.Domain.Entity;

public class Role
{
    public int Id { get; private set; }
    private string _name;
    public string Name 
    {
        get => _name; 
        private set
        {
            if (value.Length < 3 || value.Length > 40 || string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Name role must be great than 3");
            _name = value;
        }
    }

    private Role() {}
    public Role (string name) { Name = name; }

    public void Update(string name)
    {
        if (name != null) Name = name;
    }
}
