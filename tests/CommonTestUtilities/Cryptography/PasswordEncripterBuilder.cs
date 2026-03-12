using MyRecipeBook.Domain.Security.Criptography;
using MyRecipeBook.Infrastructure.Security.Criptography;

namespace CommonTestUtilities.Cryptography
{
    public class PasswordEncripterBuilder
    {
        public static IPasswordEncripter Build() => new BCryptNet();
    }
}
