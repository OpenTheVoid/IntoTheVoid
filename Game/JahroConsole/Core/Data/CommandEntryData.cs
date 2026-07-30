// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Data.CommandEntryData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Registry;
using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace JahroConsole.Core.Data;

[Serializable]
internal struct CommandEntryData
{
  [SerializeField]
  internal bool Favorite;
  [SerializeField]
  internal string SimpleName;
  [SerializeField]
  internal string[] DefaultValues;

  internal static CommandEntryData ExtractData(ConsoleCommandEntry entry)
  {
    CommandEntryData data = new CommandEntryData();
    data.SimpleName = entry.SimpleName;
    data.Favorite = entry.Favorite;
    object[] latestParams = entry.LatestParams;
    if (latestParams != null)
    {
      string[] strArray = new string[latestParams.Length];
      for (int index = 0; index < latestParams.Length; ++index)
      {
        object obj1 = latestParams[index];
        if (obj1 != null)
        {
          if (obj1 is Array)
          {
            string str = "";
            foreach (object obj2 in obj1 as IEnumerable)
              str = $"{str}{obj2.ToString()}|";
            strArray[index] = str;
          }
          else
            strArray[index] = obj1.ToString();
        }
      }
      data.DefaultValues = strArray;
    }
    return data;
  }

  internal static void ApplyData(CommandEntryData entryData, ConsoleCommandEntry entry)
  {
    entry.SetFavorite(entryData.Favorite, true);
    string[] defaultValues = entryData.DefaultValues;
    ParameterInfo[] parameters = entry.MethodInfo.GetParameters();
    entry.LatestParams = (object[]) null;
    if (defaultValues.Length != parameters.Length)
      return;
    object[] objArray = new object[parameters.Length];
    for (int index = 0; index < parameters.Length; ++index)
    {
      ParameterInfo parameterInfo = parameters[index];
      string str = defaultValues[index];
      object obj = (object) null;
      if (!string.IsNullOrEmpty(str))
      {
        if (parameterInfo.ParameterType.IsPrimitive)
        {
          object result;
          if (ConsoleCommandsParamsMapper.MapPrimitiveEntryParams(parameterInfo.ParameterType, str, out result))
          {
            obj = result;
          }
          else
          {
            Debug.LogWarning((object) ("Couldn't map primitive type from string to object -> " + str));
            return;
          }
        }
        else if (parameterInfo.ParameterType.Equals(typeof (string)))
          obj = (object) str;
        else if (parameterInfo.ParameterType.Equals(typeof (Vector3)))
          obj = TypesConverter.CustomVector3StringToObject(str);
        else if (parameterInfo.ParameterType.Equals(typeof (Vector2)))
          obj = TypesConverter.CustomVector2StringToObject(str);
        else if (parameterInfo.ParameterType.IsArray)
        {
          object result;
          if (ConsoleCommandsParamsMapper.MapCustomStringArrayToObject(parameterInfo, str, out result))
          {
            obj = result;
          }
          else
          {
            Debug.LogWarning((object) ("Couldn't map array from string to object -> " + str));
            return;
          }
        }
        else if (parameterInfo.ParameterType.IsEnum)
        {
          try
          {
            obj = Enum.Parse(parameterInfo.ParameterType, str);
          }
          catch (Exception ex)
          {
            Console.WriteLine((object) ex);
          }
        }
        objArray[index] = obj;
      }
    }
    entry.LatestParams = objArray;
  }
}
