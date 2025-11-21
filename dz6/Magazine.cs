namespace dz6
{
    internal class Magazine
    {
        public string Name { get; set; }
        public string Year { get; set; }
        public string Description { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public uint Employees { get; set; }

        public Magazine()
        {
            Name = "Unspecified";
            Year = "Unspecified";
            Description = "Unspecified";
            PhoneNumber = "Unspecified";
            Email = "Unspecified";
            Employees = 0;
        }
        public Magazine(string name, string year, string description, string phoneNumber, string email, uint employees)
        {
            Name = name;
            Year = year;
            Description = description;
            PhoneNumber = phoneNumber;
            Email = email;
            Employees = employees;
        }


        public void enter()
        {
            Console.Write("Enter magazine's name: ");
            Name = Console.ReadLine();
            Console.Write("Enter the year of publication of the magazine: ");
            Year = Console.ReadLine();
            Console.Write("Enter magazine's description: ");
            Description = Console.ReadLine();
            Console.Write("Enter contact phone number: ");
            PhoneNumber = Console.ReadLine();
            Console.Write("Enter email address: ");
            Email = Console.ReadLine();
            Console.Write("Enter number of employees: ");
            Employees = Convert.ToUInt32(Console.ReadLine());
        }

        public static Magazine operator +(Magazine lhs, Magazine rhs)
            => new Magazine(lhs.Name, lhs.Year, lhs.Description, lhs.PhoneNumber, lhs.Email, (lhs.Employees + rhs.Employees));
        public override string ToString()
        {
            return $"Magazine {Name} \nYear: {Year} \nDescription: {Description} " +
                $"\nPhone number: {PhoneNumber} \nEmail: {Email} \nNumber of employees: {Employees}\n";
        }

        public static Magazine operator -(Magazine lhs, Magazine rhs)
           => new Magazine(lhs.Name, lhs.Year, lhs.Description, lhs.PhoneNumber, lhs.Email, (lhs.Employees - rhs.Employees));

        public static bool operator ==(Magazine lhs, Magazine rhs) => lhs.Employees.Equals(rhs.Employees);
        public static bool operator !=(Magazine lhs, Magazine rhs) => !lhs.Employees.Equals(rhs.Employees);
        public static bool operator <(Magazine lhs, Magazine rhs) => lhs.Employees < rhs.Employees;
        public static bool operator >(Magazine lhs, Magazine rhs) => lhs.Employees > rhs.Employees;
    }
}
