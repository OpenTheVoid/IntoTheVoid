// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Registry.ConsoleCommandsParamsMapper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace JahroConsole.Core.Registry;

internal static class ConsoleCommandsParamsMapper
{
  internal static object[] MapParams(
    List<ConsoleCommandEntry> entries,
    string[] args,
    out ConsoleCommandEntry targetEntry)
  {
    targetEntry = (ConsoleCommandEntry) null;
    object[] objArray1 = (object[]) null;
    float num = (float) int.MinValue;
    foreach (ConsoleCommandEntry entry in entries)
    {
      float score;
      object[] objArray2 = ConsoleCommandsParamsMapper.PickEntry(entry, args, out score);
      if ((double) score > (double) num && (double) score >= 0.0)
      {
        num = score;
        targetEntry = entry;
        objArray1 = objArray2;
      }
    }
    return objArray1;
  }

  private static object[] PickEntry(ConsoleCommandEntry entry, string[] args, out float score)
  {
    ParameterInfo[] parameters = entry.MethodInfo.GetParameters();
    if (parameters.Length == 0)
    {
      score = 0.1f;
      return (object[]) null;
    }
    if (parameters.Length == 1 && !parameters[0].ParameterType.IsPrimitive)
    {
      if (parameters[0].ParameterType.IsArray)
        return ConsoleCommandsParamsMapper.PickArrayEntry(parameters[0], args, out score);
      if (parameters[0].ParameterType == typeof (Vector3) && args.Length == 3)
      {
        float result1;
        float result2;
        float result3;
        if (float.TryParse(args[0], out result1) && float.TryParse(args[1], out result2) && float.TryParse(args[2], out result3))
        {
          object[] objArray = new object[1]
          {
            (object) new Vector3(result1, result2, result3)
          };
          score = 0.9f;
          return objArray;
        }
        score = -1f;
        return (object[]) null;
      }
      if (parameters[0].ParameterType == typeof (Vector2) && args.Length == 2)
      {
        float result4;
        float result5;
        if (float.TryParse(args[0], out result4) && float.TryParse(args[1], out result5))
        {
          object[] objArray = new object[1]
          {
            (object) new Vector2(result4, result5)
          };
          score = 0.8f;
          return objArray;
        }
        score = -1f;
        return (object[]) null;
      }
      if (parameters[0].ParameterType == typeof (string) && args.Length >= 1)
      {
        object[] objArray = new object[1]
        {
          (object) string.Concat(args)
        };
        score = 0.3f;
        return objArray;
      }
      if (parameters[0].ParameterType.IsEnum)
      {
        if (args.Length == 1)
        {
          object[] objArray;
          try
          {
            objArray = new object[1]
            {
              Enum.Parse(parameters[0].ParameterType, args[0], true)
            };
          }
          catch
          {
            score = -1f;
            return (object[]) null;
          }
          score = 0.8f;
          return objArray;
        }
      }
    }
    else if (parameters.Length == args.Length)
    {
      object[] objArray = new object[parameters.Length];
      int index = 0;
      foreach (ParameterInfo parameterInfo in parameters)
      {
        if (parameterInfo.ParameterType.IsPrimitive)
        {
          object result;
          if (ConsoleCommandsParamsMapper.MapPrimitiveEntryParams(parameterInfo.ParameterType, args[index], out result))
          {
            objArray[index] = result;
            ++index;
          }
          else
          {
            score = -1f;
            return (object[]) null;
          }
        }
        else
        {
          score = -1f;
          return (object[]) null;
        }
      }
      score = 0.9f;
      return objArray;
    }
    score = -1f;
    return (object[]) null;
  }

  internal static object[] PickArrayEntry(
    ParameterInfo parameterInfo,
    string[] args,
    out float score)
  {
    if (args.Length == 0)
    {
      score = 0.0f;
      return (object[]) null;
    }
    object[] objArray1 = (object[]) null;
    if (parameterInfo.ParameterType == typeof (string[]))
    {
      object[] objArray2 = (object[]) new string[1][]
      {
        args
      };
      score = 0.2f;
      return objArray2;
    }
    if (parameterInfo.ParameterType == typeof (int[]))
    {
      int[] numArray = new int[args.Length];
      for (int index = 0; index < args.Length; ++index)
      {
        int result;
        if (int.TryParse(args[index], out result))
        {
          numArray[index] = result;
        }
        else
        {
          score = -1f;
          return (object[]) null;
        }
      }
      score = 1f;
      return (object[]) new int[1][]{ numArray };
    }
    if (parameterInfo.ParameterType == typeof (float[]))
    {
      float[] numArray = new float[args.Length];
      for (int index = 0; index < args.Length; ++index)
      {
        float result;
        if (float.TryParse(args[index], out result))
        {
          numArray[index] = result;
        }
        else
        {
          score = -1f;
          return (object[]) null;
        }
      }
      score = 1f;
      return (object[]) new float[1][]{ numArray };
    }
    if (parameterInfo.ParameterType == typeof (bool[]))
    {
      bool[] flagArray = new bool[args.Length];
      for (int index = 0; index < args.Length; ++index)
      {
        bool result;
        if (bool.TryParse(args[index], out result))
        {
          flagArray[index] = result;
        }
        else
        {
          score = -1f;
          return (object[]) null;
        }
      }
      score = 1f;
      return (object[]) new bool[1][]{ flagArray };
    }
    score = -1f;
    return objArray1;
  }

  internal static bool MapPrimitiveEntryParams(System.Type type, string arg, out object result)
  {
    int result1;
    if (type.Equals(typeof (int)) && int.TryParse(arg, out result1))
    {
      result = (object) result1;
      return true;
    }
    float result2;
    if (type.Equals(typeof (float)) && float.TryParse(arg, out result2))
    {
      result = (object) result2;
      return true;
    }
    double result3;
    if (type.Equals(typeof (double)) && double.TryParse(arg, out result3))
    {
      result = (object) result3;
      return true;
    }
    bool result4;
    if (type.Equals(typeof (bool)) && bool.TryParse(arg, out result4))
    {
      result = (object) result4;
      return true;
    }
    result = (object) null;
    return false;
  }

  internal static bool MapCustomStringArrayToObject(
    ParameterInfo parameterInfo,
    string value,
    out object result)
  {
    string[] strArray = value.Split('|', StringSplitOptions.None);
    System.Type parameterType = parameterInfo.ParameterType;
    object[] objArray = new object[strArray.Length - 1];
    System.Type type;
    if (parameterType.Equals(typeof (int[])))
      type = typeof (int);
    else if (parameterType.Equals(typeof (float[])))
      type = typeof (float);
    else if (parameterType.Equals(typeof (double[])))
      type = typeof (double);
    else if (parameterType.Equals(typeof (bool[])))
    {
      type = typeof (bool);
    }
    else
    {
      if (parameterType.Equals(typeof (string[])))
      {
        result = (object) strArray;
        return true;
      }
      result = (object) null;
      return false;
    }
    for (int index = 0; index < objArray.Length; ++index)
    {
      string str = strArray[index];
      object result1;
      if (ConsoleCommandsParamsMapper.MapPrimitiveEntryParams(type, str, out result1))
      {
        objArray[index] = result1;
      }
      else
      {
        result = (object) null;
        return false;
      }
    }
    result = (object) objArray;
    return true;
  }

  private static bool IsOverriden() => false;

  internal static bool HasParams(MethodInfo methodInfo) => methodInfo.GetParameters().Length != 0;
}
