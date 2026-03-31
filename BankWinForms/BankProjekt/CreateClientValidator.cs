using FluentValidation;


namespace BankProjekt
{
    public class CreateClientValidator : AbstractValidator<Client>
    {
        public CreateClientValidator() 
        {
            RuleFor(x => x.firstName).NotEmpty();
            RuleFor(x => x.lastName).NotEmpty();
            RuleFor(x => x.phone).InclusiveBetween(1000000, 999999999);
            RuleFor(x => x.pin).InclusiveBetween(1000, 9999);
        }
    }
}
