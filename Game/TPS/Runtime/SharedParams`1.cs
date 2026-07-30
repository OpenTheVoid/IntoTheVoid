// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SharedParams`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class SharedParams<T> : SharedParams
{
  [SerializeField]
  protected T mValue;

  public override object RawValue
  {
    get => (object) this.Value;
    set => this.Value = (T) value;
  }

  public virtual T Value
  {
    get => this.GetValue();
    set => this.SetValue(value);
  }

  public virtual T GetValue(int uid)
  {
    return this.PamType == SharedPamType.Dynamic ? DynamicParamsPool.GetParams<T>(this.ID, this.DynamicKey, uid) : this.GetValue();
  }

  public override object GetParamsValue(int uid) => (object) this.GetValue(uid);

  public virtual T GetValue()
  {
    if (this.PamType == SharedPamType.Dynamic)
      this.mValue = DynamicParamsPool.GetParams<T>(this.ID, this.DynamicKey, this.ReferenceID);
    return this.mValue;
  }

  public virtual void SetValue(T value)
  {
    switch (this.PamType)
    {
      case SharedPamType.Dynamic:
        DynamicParamsPool.SetParams<T>(this.ID, this.DynamicKey, this.ReferenceID, value);
        break;
      case SharedPamType.Excel:
        this.mValue = value;
        break;
      default:
        this.mValue = value;
        break;
    }
  }

  public virtual void SetValue(int uid, T value)
  {
    if (this.PamType == SharedPamType.Dynamic)
      DynamicParamsPool.SetParams<T>(this.ID, this.DynamicKey, uid, value);
  }

  public override string ToString()
  {
    return $"ID:{this.ID} , DynamicKey{this.DynamicKey} Value{this.GetValue().ToString()}";
  }

  public override object GetParamsValue() => (object) this.GetValue();

  public override void SetParamsValue(object value) => this.SetValue((T) value);

  public override void SafeSetReferenceID(int id)
  {
    if (this.ReferenceID != 0)
      return;
    this.ReferenceID = id;
  }

  public virtual SharedParams<T> CopySelf()
  {
    return this.CopyToParam<SharedParams<T>>(ReferencePool.Acquire<SharedParams<T>>());
  }

  public override SharedParams Copy() => (SharedParams) this.CopySelf();

  public override void Clear()
  {
  }

  protected TChild CopyToParam<TChild>(TChild copied) where TChild : SharedParams<T>
  {
    copied.PamType = this.PamType;
    switch (this.PamType)
    {
      case SharedPamType.Dynamic:
        copied.ReferenceID = this.ReferenceID;
        copied.ID = this.ID;
        copied.DynamicKey = this.DynamicKey;
        break;
      case SharedPamType.Excel:
        copied.mValue = this.Value;
        copied.ID = this.ID;
        break;
      case SharedPamType.Editor:
        copied.Value = this.Value;
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    return copied;
  }
}
