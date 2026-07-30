// Decompiled with JetBrains decompiler
// Type: TPS.Utility.AttributeTypeUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.Utility;

public class AttributeTypeUtility
{
  private static Dictionary<string, AttributeType> stringAttrMap;
  private static Dictionary<string, SystemAttributeType> systemStringAttrMap;

  static AttributeTypeUtility()
  {
    int num = 449;
    AttributeTypeUtility.stringAttrMap = new Dictionary<string, AttributeType>();
    for (int index = 0 + 1; index < num; ++index)
    {
      AttributeType attributeType = (AttributeType) index;
      string name = Enum.GetName(typeof (AttributeType), (object) attributeType);
      if (name != null)
        AttributeTypeUtility.stringAttrMap[name] = attributeType;
    }
  }

  public static bool GetAttributeTypeByString(string attrName, out AttributeType attrType)
  {
    return AttributeTypeUtility.stringAttrMap.TryGetValue(attrName, out attrType);
  }

  public static bool GetSystemAttributeByString(
    string attributeName,
    out SystemAttributeType attributeType)
  {
    Dictionary<string, SystemAttributeType> systemStringAttrMap = AttributeTypeUtility.systemStringAttrMap;
    if (systemStringAttrMap == null || systemStringAttrMap.Count <= 0)
    {
      if (AttributeTypeUtility.systemStringAttrMap == null)
        AttributeTypeUtility.systemStringAttrMap = new Dictionary<string, SystemAttributeType>(11);
      int num = 67;
      for (int index = 0 + 1; index < num; ++index)
      {
        SystemAttributeType systemAttributeType = (SystemAttributeType) index;
        string name = Enum.GetName(typeof (SystemAttributeType), (object) systemAttributeType);
        if (name != null)
          AttributeTypeUtility.systemStringAttrMap[name] = systemAttributeType;
      }
    }
    return AttributeTypeUtility.systemStringAttrMap.TryGetValue(attributeName, out attributeType);
  }
}
