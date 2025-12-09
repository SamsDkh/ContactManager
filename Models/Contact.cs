namespace ContactManager.Models
{
    public class Contact
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email {get; set;} = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public DateTime? BirthDate { get; set; }
        public int? Age {get
            {
                if(!BirthDate.HasValue) return null;

                var today = DateTime.Today;
                var age = today.Year - BirthDate.Value.Year;
                if(BirthDate.Value.Date > today.AddYears(-age))
                    age--;
                return age;       
            }
        }

        public override string ToString()
        {
            return $"[{Id}] {FullName} - {Email} - {Phone}";
        }

    }
}