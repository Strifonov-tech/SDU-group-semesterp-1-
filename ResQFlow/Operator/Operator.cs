namespace ResQFlow
{
    public class Operator
    {
        public string Name { get; private set; }
        public string Password { get; private set; }

        public Operator(string name, string password)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidOperatorException("Name cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 4)
            {
                throw new InvalidOperatorException("Password must be at least 4 characters.");
            }

            this.Name = name;
            this.Password = password;
        }

        public override string ToString()
        {
            return $"Operator {{ Name = '{Name}', Password = '[PROTECTED]' }}";
        }
    }
}