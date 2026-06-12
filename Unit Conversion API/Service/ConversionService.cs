using Unit_Conversion_API.Models;
using Unit_Conversion_API.Repository;

namespace Unit_Conversion_API.Service
{
    public class ConversionService : IConversionService
    {
        private readonly IUnitRepository _repository;

        public ConversionService(IUnitRepository repository)
        {
            _repository = repository;
        }

        public async Task<ConversionResponse> ConvertAsync(
            ConversionRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request),
                    "Request cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(request.Category))
            {
                throw new ArgumentException(
                    "Category is required.");
            }

            if (request.Category.Equals("Temperature",
                StringComparison.OrdinalIgnoreCase))
            {
                return HandleTemperature(request);
            }

            var source =
                await _repository.GetByNameAsync(request.FromUnit);

            var target =
                await _repository.GetByNameAsync(request.ToUnit);

            if (source == null)
            {
                throw new KeyNotFoundException(
                    $"Source unit '{request.FromUnit}' not found.");
            }

            if (target == null)
            {
                throw new KeyNotFoundException(
                    $"Target unit '{request.ToUnit}' not found.");
            }

            double result =
                request.Value *
                (double)source.ConversionFactor /
                (double)target.ConversionFactor;

            return new ConversionResponse
            {
                OriginalValue = request.Value,
                FromUnit = request.FromUnit,
                ToUnit = request.ToUnit,
                ConvertedValue = result
            };
        }

        private ConversionResponse HandleTemperature(
            ConversionRequest request)
        {
            double result;

            if (request.FromUnit.Equals("Celsius",
                StringComparison.OrdinalIgnoreCase) &&
                request.ToUnit.Equals("Fahrenheit",
                StringComparison.OrdinalIgnoreCase))
            {
                result = (request.Value * 9 / 5) + 32;
            }
            else if (request.FromUnit.Equals("Fahrenheit",
                StringComparison.OrdinalIgnoreCase) &&
                request.ToUnit.Equals("Celsius",
                StringComparison.OrdinalIgnoreCase))
            {
                result = (request.Value - 32) * 5 / 9;
            }
            else
            {
                throw new ArgumentException(
                    $"Temperature conversion from '{request.FromUnit}' to '{request.ToUnit}' is not supported.");
            }

            return new ConversionResponse
            {
                OriginalValue = request.Value,
                FromUnit = request.FromUnit,
                ToUnit = request.ToUnit,
                ConvertedValue = result
            };
        }
    }
}