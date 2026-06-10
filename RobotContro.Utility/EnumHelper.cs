
using EnumsNET;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Reflection;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml;

namespace RobotContro.Utility
{
    public class EnumHelper
    {
        /// <summary>
        /// 返回枚举值的描述信息
        /// Add By James 20190916
        /// </summary>
        /// <param name="value">要获取描述信息的枚举值。</param>
        /// <returns>枚举值的描述信息。</returns>
        public static string GetDescription(System.Enum value)
        {
            return value.GetType()
                .GetMember(value.ToString())
                .FirstOrDefault()?
                .GetCustomAttribute<DescriptionAttribute>()?
                .Description;

        }

        /// <summary>
        /// Add By James 20210721
        /// 获取枚举项列表
        /// </summary>
        public static List<T> GetEnumList<T, TEnum>() where T : new()
        {
            List<T> values = new List<T>();

            if (!typeof(TEnum).IsEnum) throw new ArgumentException("请输入枚举对象", "enumObj");

            var enums = Enums.GetValues(typeof(TEnum));
            Type t = typeof(T);
            PropertyInfo[] PropertyInfo = t.GetProperties();
            foreach (var enumValue in enums)
            {
                T obj = new T();
                foreach (PropertyInfo s in PropertyInfo)
                {

                    if (s.PropertyType == typeof(string))
                    {
                        s.SetValue(obj, EnumHelper.GetDescription((System.Enum)enumValue));
                    }
                    if (s.PropertyType == typeof(int))
                    {
                        s.SetValue(obj, Convert.ToInt32(enumValue));
                    }

                }

                values.Add(obj);
            }
            return values;
        }

    }
}
