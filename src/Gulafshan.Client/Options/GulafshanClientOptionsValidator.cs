using Microsoft.Extensions.Options;

namespace Gulafshan.Client.Options
{
    public class GulafshanClientOptionsValidator : IValidateOptions<GulafshanClientOptions>
    {
        public ValidateOptionsResult Validate(string name, GulafshanClientOptions options)
        {
            var result = ValidateOptionsResult.Success;

            if (options.Url == null)
            {
                result = ValidateOptionsResult.Fail("BaseUrl cannot be null");
            }

            return result;
        }
    }
}
