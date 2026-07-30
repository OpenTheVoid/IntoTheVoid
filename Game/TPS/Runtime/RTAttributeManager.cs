// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RTAttributeManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class RTAttributeManager
{
  [SerializeField]
  private Dictionary<int, RTAttribute> attributeMap = new Dictionary<int, RTAttribute>();

  public RTAttributeManager(BeObject beObj) => this.Initialize(beObj);

  private void Initialize(BeObject beObj)
  {
    this.attributeMap.Clear();
    IBeUnitAttr attr = beObj.beUnit.Attr;
    for (int index = 0; index < 449; ++index)
    {
      RTAttribute rtAttribute = new RTAttribute();
      rtAttribute.Initialize(beObj);
      rtAttribute.MaxValue = (float) int.MaxValue;
      rtAttribute.MinValue = 0.0f;
      rtAttribute.SetValue(attr.GetValue(index));
      this.attributeMap.Add(index, rtAttribute);
    }
    this.GetAttribute(AttributeType.CurHp).MaxValue = attr.GetValue(1);
    this.GetAttribute(AttributeType.CurShd).MaxValue = attr.GetValue(3);
    this.GetAttribute(AttributeType.CurEnergy).MaxValue = attr.GetValue(33);
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, float, float>((object) beObj.beUnit, "OnAttrValueChange", new Action<int, float, float>(this.OnAttrStateValueChange));
  }

  private void OnAttrStateValueChange(int attr, float finalValue, float changedValue)
  {
    RTAttribute attribute = this.GetAttribute(attr);
    if (attribute == null)
    {
      Debug.LogError((object) $"RTAttribute 中获取rtAttr为空: {attr}, {finalValue}, {changedValue}");
    }
    else
    {
      attribute.SetValue(finalValue);
      switch (attr)
      {
        case 1:
          this.GetAttribute(AttributeType.CurHp).MaxValue = finalValue;
          break;
        case 3:
          this.GetAttribute(AttributeType.CurShd).MaxValue = finalValue;
          break;
        case 33:
          this.GetAttribute(AttributeType.CurEnergy).MaxValue = finalValue;
          break;
      }
    }
  }

  public RTAttribute GetAttribute(AttributeType eType)
  {
    if (this.attributeMap == null)
      return (RTAttribute) null;
    RTAttribute rtAttribute;
    return !this.attributeMap.TryGetValue((int) eType, out rtAttribute) ? (RTAttribute) null : rtAttribute;
  }

  public RTAttribute GetAttribute(int eType)
  {
    return eType > 449 ? (RTAttribute) null : this.GetAttribute((AttributeType) eType);
  }
}
