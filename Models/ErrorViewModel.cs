namespace PRELIM_LAB3_BSIT_31Section_RonnelJohn_Vicente.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
    public interface IDescribeable
    {
        string GetDescription();
    }
    public abstract class BaseEntity : IDescribeable
    {
        public string FirstName { get; set; } = "";
        public string MiddleName { get; set; } = "";
        public string LastName { get; set; } = "";
        public DateTime BirthDay { get; set; }

        public int GetAge()
        {
            return DateTime.Today.Year - BirthDay.Year -
                   (DateTime.Today.DayOfYear < BirthDay.DayOfYear ? 1 : 0);
        }

        public string GetFullName()
        {
            return $"{FirstName} {MiddleName} {LastName}".Trim();
        }

        public virtual string GetDescription()
        {
            return $"Entity: {GetFullName()} ({GetAge()} years old)";
        }
    }
    public class Customer : BaseEntity
    {
        public string CustomerId { get; set; } = "";

        public override string GetDescription()
        {
            return $"Regular Customer, {GetFullName()} {GetAge()} {CustomerId}";
        }
    }
    public class VipCustomer : Customer
    {
        public bool IsVip { get; set; } = true;

        public override string GetDescription()
        {
            return $"VIP Customer, {GetFullName()} {GetAge()} {CustomerId}";
        }
    }
}
