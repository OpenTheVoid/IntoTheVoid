// Decompiled with JetBrains decompiler
// Type: EasyExcel.EEUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

#nullable disable
namespace EasyExcel;

public static class EEUtility
{
  public static bool IsExcelFileSupported(string filePath)
  {
    if (string.IsNullOrEmpty(filePath) || Path.GetFileName(filePath).Contains("~$"))
      return false;
    string lower = Path.GetExtension(filePath).ToLower();
    return lower == ".xlsx" || lower == ".xls" || lower == ".xlsm" || lower == ".csv";
  }

  public static bool IsCSVFileSupported(string filePath)
  {
    return !string.IsNullOrEmpty(filePath) && !Path.GetFileName(filePath).Contains("~$") && Path.GetExtension(filePath).ToLower() == ".csv";
  }

  public static string GetFieldComment(Type classType, string fieldName)
  {
    try
    {
      return classType.GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetCustomAttributes(typeof (EECommentAttribute), true)[0] is EECommentAttribute customAttribute ? customAttribute.content : (string) null;
    }
    catch
    {
    }
    return (string) null;
  }

  public static FieldInfo GetRowDataKeyField(Type rowDataType)
  {
    return rowDataType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)[0];
  }

  public static Assembly GetSourceAssembly()
  {
    foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
    {
      IEnumerable<Type> source1 = ((IEnumerable<Type>) assembly.GetTypes()).Where<Type>((Func<Type, bool>) (t => t.IsSubclassOf(typeof (EERowDataCollection))));
      if (!(source1 is Type[] source2))
        source2 = source1.ToArray<Type>();
      if (((IEnumerable<Type>) source2).Any<Type>())
        return assembly;
    }
    return typeof (EERowDataCollection).Assembly;
  }
}
