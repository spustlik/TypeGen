using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace TypeGen.Generators.Reflection
{
    public static class AttributesExtensions
    {
        private const string PREFIX = "TYPEGEN:";
        public static Dictionary<string, string> GetCategoriesFromAttribute(this MethodInfo source)
        {
            return GetCats(() => source.GetCustomAttributes());
        }
        public static Dictionary<string, string> GetCategoriesFromAttribute(this MemberInfo source)
        {
            return GetCats(() => source.GetCustomAttributes());
        }

        private static Dictionary<string, string> GetCats(Func<IEnumerable<Attribute>> getAttributes)
        {
            var descr = getAttributes()
                .OfType<DescriptionAttribute>()
                .Select(a => a.Description)
                .Where(d => d.StartsWith(PREFIX, StringComparison.InvariantCultureIgnoreCase))
                .FirstOrDefault();
            if (!String.IsNullOrEmpty(descr))
                Console.WriteLine("Warning: [Description(\"TYPEGEN...\")] attribute was replaced by [Category(\"TYPEGEN:cat1,cat2,...\")] attribute");
            var cats = getAttributes()
                .OfType<CategoryAttribute>()
                .Select(cat => cat.Category)
                .Where(cat => cat.StartsWith(PREFIX, StringComparison.InvariantCultureIgnoreCase))
                .SelectMany(cat => cat.Substring(8).Split(','))
                .Select(cs => cs.Split(new[] { ':' }, 2))
                .ToDictionary(csp => csp[0], csp => csp.Skip(1).FirstOrDefault());
            cats = new Dictionary<string, string>(cats, StringComparer.InvariantCultureIgnoreCase);
            return cats;
        }
    }
}
