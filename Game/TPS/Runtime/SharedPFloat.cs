// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SharedPFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SharedPFloat : SharedParams<float>
{
  [SerializeField]
  private byte index;
  [NonSerialized]
  private AllValueSht _cachedExcelData;
  [NonSerialized]
  private int _cachedExcelId = -1;

  public byte Index
  {
    get => this.index;
    set => this.index = value;
  }

  public static SharedPFloat EditorAcquire(float result = 0.0f)
  {
    SharedPFloat sharedPfloat = new SharedPFloat();
    sharedPfloat.Value = result;
    return sharedPfloat;
  }

  public static SharedPFloat Acquire() => ReferencePool.Acquire<SharedPFloat>();

  public static SharedPFloat Acquire(float value)
  {
    SharedPFloat sharedPfloat = ReferencePool.Acquire<SharedPFloat>();
    sharedPfloat.SetValue(value);
    return sharedPfloat;
  }

  public static void Release(SharedPFloat param)
  {
    if (param == null)
      return;
    ((IReference) param).Release();
  }

  public SharedPFloat Copy()
  {
    SharedPFloat sharedPfloat = this.CopyToParam<SharedPFloat>(SharedPFloat.Acquire());
    sharedPfloat.index = this.index;
    return sharedPfloat;
  }

  public override SharedParams<float> CopySelf()
  {
    SharedPFloat sharedPfloat = this.CopyToParam<SharedPFloat>(SharedPFloat.Acquire());
    sharedPfloat.index = this.index;
    return (SharedParams<float>) sharedPfloat;
  }

  private void GetExcelValue()
  {
    if (this.PamType != SharedPamType.Excel)
      return;
    if (this._cachedExcelId != this.ID)
    {
      this._cachedExcelData = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(this.ID);
      this._cachedExcelId = this.ID;
      if (this._cachedExcelData == null)
      {
        Debug.LogError((object) ("[AllValueSht] 表格数据错误!" + this.ID.ToString()));
        return;
      }
    }
    if (this._cachedExcelData == null)
      return;
    switch (this.Index)
    {
      case 1:
        this.mValue = this._cachedExcelData.Val_1;
        break;
      case 2:
        this.mValue = this._cachedExcelData.Val_2;
        break;
      case 3:
        this.mValue = this._cachedExcelData.Val_3;
        break;
      case 4:
        this.mValue = this._cachedExcelData.Val_4;
        break;
      case 5:
        this.mValue = this._cachedExcelData.Val_5;
        break;
      case 6:
        this.mValue = this._cachedExcelData.Val_6;
        break;
      case 7:
        this.mValue = this._cachedExcelData.Val_7;
        break;
      case 8:
        this.mValue = this._cachedExcelData.Val_8;
        break;
      case 9:
        this.mValue = this._cachedExcelData.Val_9;
        break;
    }
  }

  public override float GetValue()
  {
    if (this.PamType == SharedPamType.Excel)
      this.GetExcelValue();
    return base.GetValue();
  }
}
