// Decompiled with JetBrains decompiler
// Type: EditorTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

#nullable disable
public class EditorTool
{
  public static System.Type GetType(string typeName) => System.Type.GetType(typeName);

  public static System.Type[] GetTypes() => Assembly.Load("Assembly-CSharp").GetTypes();

  public static string[] GetAllEnumType()
  {
    List<string> stringList = new List<string>();
    System.Type[] types = Assembly.Load("Assembly-CSharp").GetTypes();
    for (int index = 0; index < types.Length; ++index)
    {
      if (types[index].IsSubclassOf(typeof (Enum)) && EditorTool.GetType(types[index].Name) != (System.Type) null)
        stringList.Add(types[index].Name);
    }
    return stringList.ToArray();
  }

  public static int GetAllEnumTypeIndex(string typeName)
  {
    string[] allEnumType = EditorTool.GetAllEnumType();
    for (int allEnumTypeIndex = 0; allEnumTypeIndex < allEnumType.Length; ++allEnumTypeIndex)
    {
      if (typeName == allEnumType[allEnumTypeIndex])
        return allEnumTypeIndex;
    }
    return -1;
  }

  public static System.Type[] GetAllChildClass(System.Type baseType)
  {
    return ((IEnumerable<Assembly>) AppDomain.CurrentDomain.GetAssemblies()).SelectMany<Assembly, System.Type>((Func<Assembly, IEnumerable<System.Type>>) (a => ((IEnumerable<System.Type>) a.GetTypes()).Where<System.Type>((Func<System.Type, bool>) (t => t.BaseType == baseType)))).ToArray<System.Type>();
  }

  public static System.Type[] GetAllChildClassByInterface(System.Type baseType)
  {
    List<System.Type> typeList = new List<System.Type>();
    foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
    {
      if (!assembly.IsDynamic && !assembly.FullName.Contains("RuntimeEmitted"))
      {
        if (!assembly.FullName.Contains("Sirenix.Serialization"))
        {
          try
          {
            System.Type[] array = ((IEnumerable<System.Type>) assembly.GetTypes()).Where<System.Type>((Func<System.Type, bool>) (t => t != (System.Type) null && !t.IsAbstract && !t.IsInterface && ((IEnumerable<System.Type>) t.GetInterfaces()).Contains<System.Type>(baseType))).ToArray<System.Type>();
            typeList.AddRange((IEnumerable<System.Type>) array);
          }
          catch (Exception ex)
          {
            Debug.LogWarning((object) $"Skipped assembly {assembly.FullName}: {ex.Message}");
          }
        }
      }
    }
    return typeList.ToArray();
  }
}
