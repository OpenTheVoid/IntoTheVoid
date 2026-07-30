// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.MyLayerMask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public struct MyLayerMask
{
  [HideInInspector]
  [SerializeField]
  private LayerMask m_Mask;
  [SerializeField]
  private LayerEnum m_Enum;

  public static implicit operator int(MyLayerMask mask) => (int) mask.m_Mask;

  public static implicit operator MyLayerMask(int intVal)
  {
    MyLayerMask myLayerMask;
    myLayerMask.m_Mask = (LayerMask) intVal;
    myLayerMask.m_Enum = GameLayerManager.LayerMaskToEnums((LayerMask) intVal);
    return myLayerMask;
  }

  public int value
  {
    get => (int) this.m_Mask;
    set
    {
      this.m_Mask = (LayerMask) value;
      this.m_Enum = GameLayerManager.LayerMaskToEnums(this.m_Mask);
    }
  }

  public LayerEnum Enum
  {
    get => this.m_Enum;
    set => this.m_Enum = value;
  }

  public void OnChangeEnums() => this.m_Mask = GameLayerManager.ToLayer(this.m_Enum);
}
