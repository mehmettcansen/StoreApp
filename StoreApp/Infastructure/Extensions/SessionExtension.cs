using StoreApp.Entities.Models;
using System.Runtime.Intrinsics.X86;
using System.Text.Json;

namespace StoreApp.Infastructure.Extensions
{

    /*    
    📌 Bu dosya ne yapıyor?
    Bu C# static sınıfı, ASP.NET Core'da Session için JSON veri saklama/okuma kolaylığı sağlar.

    ASP.NET’in default session yapısı string saklar.
    Ama biz nesne (ör.Cart, User, Product) saklamak isteriz.

    İşte bu Extension Method’lar sayesinde:
    Herhangi bir nesneyi → JSON string’e çevirip Session’a yazabiliriz.
    ✅ Session’dan string’i alıp → nesneye dönüştürebiliriz.

    ✅ Extension Method’un Avantajı
Session normalde sadece string saklar
Bu extension ile → İstediğin nesneyi kolayca saklarsın.
    */


    public static class SessionExtension
    {
        public static void SetJson(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        public static void SetJson<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }
        public static T? GetJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default(T) : JsonSerializer.Deserialize<T>(value);
        }
    }
}
