// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EffectToMaterialPropertyColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class EffectToMaterialPropertyColor : EffectToMaterialPropertyBase
{
  private Dictionary<Material, Color> orinValueDic;

  public override void SafeSetReferenceID(int uid) => this.PropertyName?.SafeSetReferenceID(uid);

  public override EffectToBase Copy()
  {
    EffectToMaterialPropertyColor materialPropertyColor = ReferencePool.Acquire<EffectToMaterialPropertyColor>();
    materialPropertyColor.PropertyName = this.PropertyName?.Copy();
    return (EffectToBase) materialPropertyColor;
  }

  public override void Clear()
  {
    SharedPString propertyName = this.PropertyName;
    if (propertyName == null)
      return;
    ((IReference) propertyName).Release();
  }

  public override void Init(Transform child)
  {
    this.name = this.PropertyName.GetValue();
    if (this.name == null)
      return;
    this.materials = child.gameObject.GetComponent<Renderer>()?.materials;
    if (this.materials == null)
      return;
    this.orinValueDic = IDictionaryPool<Material, Color>.Get();
    foreach (Material material in this.materials)
      this.orinValueDic[material] = material.GetColor(this.name);
  }

  public override void UnInit()
  {
    if (this.name == null || this.materials == null)
      return;
    this.name = (string) null;
    if (this.orinValueDic != null && this.orinValueDic.Count > 0)
    {
      foreach (Material material in this.materials)
        material.SetColor(this.name, this.orinValueDic[material]);
    }
    this.materials = (Material[]) null;
    IDictionaryPool<Material, Color>.Release(this.orinValueDic);
    this.orinValueDic = (Dictionary<Material, Color>) null;
  }

  public override void Invoke(float value)
  {
    if (this.name == null || LinqExtensions.IsNullOrEmpty<Material>((IList<Material>) this.materials))
      return;
    Color color = new Color(value, value, value);
    foreach (Material material in this.materials)
      material.SetColor(this.name, color);
  }
}
