using System.Text.Json.Serialization.Metadata;
using System.Text.Json.Serialization;

namespace TickeMa.Config
{
    public static class JsonPolymorphismContract
    {
        //public static void ConfigureHallElements(JsonTypeInfo jsonTypeInfo)
        //{
        //    // Применяем логику ТОЛЬКО к базовому типу
        //    if (jsonTypeInfo.Type == typeof(HallElementDto))
        //    {
        //        jsonTypeInfo.PolymorphismOptions = new JsonPolymorphismOptions
        //        {
        //            TypeDiscriminatorPropertyName = "$type", //имя поля для дискриминатора
        //            IgnoreUnrecognizedTypeDiscriminators = true, //игнорировать неизвестные дискриминаторы от фронта
        //            UnknownDerivedTypeHandling = JsonUnknownDerivedTypeHandling.FailSerialization, //поведение при неизвестных типах от меня
        //            DerivedTypes = // Регистрируем всех наследников в одном месте
        //        {
        //            new JsonDerivedType(typeof(SeatDto), "seat"),
        //        }
        //        };
        //    }
        //}
    }
}