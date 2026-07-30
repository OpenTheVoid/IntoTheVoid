// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LinkAllValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.OdinInspector;
using System.Collections;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class LinkAllValue : 
  IDynamicParams<LinkAllValue>,
  IDynamicReference,
  IDynamicCopy<LinkAllValue>,
  IReference,
  IDynamicEditorInit
{
  [SerializeField]
  private SharedPInt excelID;
  [SerializeField]
  private int _index;

  public float Value => this.GetValue(this._index);

  public void EditorInit(int uid)
  {
  }

  public void SafeSetReferenceID(int uid) => this.excelID?.SafeSetReferenceID(uid);

  public LinkAllValue Copy()
  {
    LinkAllValue linkAllValue = ReferencePool.Acquire<LinkAllValue>();
    linkAllValue.excelID = this.excelID?.Copy();
    linkAllValue._index = this._index;
    return linkAllValue;
  }

  private IEnumerable GetIndex()
  {
    ValueDropdownList<int> index = new ValueDropdownList<int>();
    for (int indexValue = 1; indexValue <= 20; ++indexValue)
    {
      float num = this.GetValue(indexValue);
      index.Add($"[{indexValue}]{num}", indexValue);
    }
    return (IEnumerable) index;
  }

  private float GetValue(int indexValue)
  {
    if (this.excelID == null)
      return 0.0f;
    AllValueSht allValueSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(this.excelID.Value);
    if (allValueSht == null)
    {
      Debug.LogError((object) ("[AllValueSht] 表格数据错误!" + this.excelID?.ToString()));
      return 0.0f;
    }
    switch (indexValue)
    {
      case 1:
        return allValueSht.Val_1;
      case 2:
        return allValueSht.Val_2;
      case 3:
        return allValueSht.Val_3;
      case 4:
        return allValueSht.Val_4;
      case 5:
        return allValueSht.Val_5;
      case 6:
        return allValueSht.Val_6;
      case 7:
        return allValueSht.Val_7;
      case 8:
        return allValueSht.Val_8;
      case 9:
        return allValueSht.Val_9;
      case 10:
        return allValueSht.Val_10;
      case 11:
        return allValueSht.Val_11;
      case 12:
        return allValueSht.Val_12;
      case 13:
        return allValueSht.Val_13;
      case 14:
        return allValueSht.Val_14;
      case 15:
        return allValueSht.Val_15;
      case 16 /*0x10*/:
        return allValueSht.Val_16;
      case 17:
        return allValueSht.Val_17;
      case 18:
        return allValueSht.Val_18;
      case 19:
        return allValueSht.Val_19;
      case 20:
        return allValueSht.Val_20;
      default:
        return 0.0f;
    }
  }

  public void Clear()
  {
    SharedPInt excelId = this.excelID;
    if (excelId == null)
      return;
    ((IReference) excelId).Release();
  }

  public void EditorInit()
  {
  }
}
