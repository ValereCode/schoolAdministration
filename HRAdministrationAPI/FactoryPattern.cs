using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRAdministrationAPI
{
    public class FactoryPattern<K, T> where T : class,K, new()
    {
        private static readonly Lazy<FactoryPattern<K, T>> _instance = new Lazy<FactoryPattern<K, T>>(() => new FactoryPattern<K, T>());
        public static FactoryPattern<K, T> Instance => _instance.Value;
        private FactoryPattern()
        {
        }
        public static K CreateInstance()
        {
            return new T();
        }
    }
}
