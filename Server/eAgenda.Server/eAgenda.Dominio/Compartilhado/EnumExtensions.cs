using System.ComponentModel;
using System.Globalization;

namespace eAgenda.Dominio.Compartilhado;

public static class EnumExtensions
{
    /// <summary>
    /// Retrieves the description associated with an enumeration value.
    /// </summary>
    /// <remarks>This method searches for a <see cref="DescriptionAttribute"/> applied to the specified
    /// enumeration value. If the attribute is present, its <see cref="DescriptionAttribute.Description"/> property is
    /// returned. If the attribute is not found, the method returns <see langword="null"/>.</remarks>
    /// <typeparam name="T">The type of the enumeration. Must implement <see cref="IConvertible"/>.</typeparam>
    /// <param name="e">The enumeration value for which to retrieve the description.</param>
    /// <returns>The description specified by the <see cref="DescriptionAttribute"/> applied to the enumeration value, or <see
    /// langword="null"/> if no description is found.</returns>
    public static string GetDescription<T>(this T e) where T : IConvertible
    {
        if (e is Enum)
        {
            Type type = e.GetType();
            Array values = System.Enum.GetValues(type);

            foreach (int val in values)
            {
                if (val == e.ToInt32(CultureInfo.InvariantCulture))
                {
                    var memInfo = type.GetMember(type.GetEnumName(val));
                    var descriptionAttribute = memInfo[0]
                        .GetCustomAttributes(typeof(DescriptionAttribute), false)
                        .FirstOrDefault() as DescriptionAttribute;

                    if (descriptionAttribute != null)
                    {
                        return descriptionAttribute.Description;
                    }
                }
            }
        }

        return null; // could also return string.Empty
    }
}