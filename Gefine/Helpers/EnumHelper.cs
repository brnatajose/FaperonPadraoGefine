using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Helpers
{
    public static class EnumHelper
    {
        /// <summary>
        /// Obtém uma SelectList para um enum, usando DescriptionAttribute quando disponível
        /// </summary>
        public static SelectList GetEnumSelectListWithDescriptions<TEnum>() where TEnum : struct, Enum
        {
            var items = GetEnumDescriptions<TEnum>().Select(e => new SelectListItem
            {
                Value = e.Key.ToString(),
                Text = e.Value,
                Selected = false
            }).ToList();

            return new SelectList(items, "Value", "Text");
        }

        /// <summary>
        /// Obtém a descrição de um valor enum a partir do DescriptionAttribute
        /// </summary>
        public static string GetEnumDescription<TEnum>(TEnum value) where TEnum : struct, Enum
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description ?? value.ToString();
        }

        /// <summary>
        /// Obtém um dicionário com todos os valores e descrições de um enum
        /// </summary>
        public static Dictionary<TEnum, string> GetEnumDescriptions<TEnum>() where TEnum : struct, Enum
        {
            return Enum.GetValues(typeof(TEnum))
                       .Cast<TEnum>()
                       .ToDictionary(e => e, e => GetEnumDescription(e));
        }

        /// <summary>
        /// Converte uma string para o valor enum correspondente (case insensitive)
        /// </summary>
        public static TEnum ParseEnum<TEnum>(string value, TEnum defaultValue = default) where TEnum : struct, Enum
        {
            if (string.IsNullOrWhiteSpace(value))
                return defaultValue;

            return Enum.TryParse<TEnum>(value, true, out var result) ? result : defaultValue;
        }

        /// <summary>
        /// Obtém todos os valores de um enum como IEnumerable
        /// </summary>
        public static IEnumerable<TEnum> GetEnumValues<TEnum>() where TEnum : struct, Enum
        {
            return Enum.GetValues(typeof(TEnum)).Cast<TEnum>();
        }

        /// <summary>
        /// Verifica se um valor existe no enum
        /// </summary>
        public static bool IsDefined<TEnum>(TEnum value) where TEnum : struct, Enum
        {
            return Enum.IsDefined(typeof(TEnum), value);
        }

        /// <summary>
        /// Obtém o DisplayNameAttribute de um valor enum (usado em MVC)
        /// </summary>
        public static string GetEnumDisplayName<TEnum>(TEnum value) where TEnum : struct, Enum
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DisplayNameAttribute>();
            return attribute?.DisplayName ?? value.ToString();
        }

        /// <summary>
        /// Obtém uma lista de SelectListItem para uso em dropdowns com um item padrão opcional
        /// </summary>
        public static List<SelectListItem> GetEnumSelectListItems<TEnum>(
            string? defaultText = null, string? defaultValue = null, bool insertDefault = true)
            where TEnum : struct, Enum
        {
            var items = GetEnumDescriptions<TEnum>()
                .Select(e => new SelectListItem
                {
                    Value = e.Key.ToString(),
                    Text = e.Value
                })
                .ToList();

            if (insertDefault && !string.IsNullOrEmpty(defaultText))
            {
                items.Insert(0, new SelectListItem
                {
                    Value = defaultValue ?? "",
                    Text = defaultText
                });
            }

            return items;
        }
    }
}