using Unit_Conversion_API.Models;

namespace Unit_Conversion_API.Service
{
    public interface IConversionService
    {
        Task<ConversionResponse> ConvertAsync(
        ConversionRequest request);
    }
}
