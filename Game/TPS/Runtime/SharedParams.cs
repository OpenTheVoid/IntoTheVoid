// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SharedParams
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public abstract class SharedParams : IDynamicReference, IReference
{
  [NonSerialized]
  private int referenceID;
  [SerializeField]
  private int dynamicKey;
  [SerializeField]
  private SharedPamType pamType = SharedPamType.Editor;
  [SerializeField]
  private int id;

  public int ReferenceID
  {
    get => this.referenceID;
    set => this.referenceID = value;
  }

  public int ID
  {
    get => this.id;
    set => this.id = value;
  }

  public int DynamicKey
  {
    get => this.dynamicKey;
    set => this.dynamicKey = value;
  }

  public SharedPamType PamType
  {
    get => this.pamType;
    set => this.pamType = value;
  }

  public abstract object RawValue { get; set; }

  public abstract object GetParamsValue();

  public abstract object GetParamsValue(int uid);

  public abstract void SetParamsValue(object value);

  public abstract void SafeSetReferenceID(int id);

  public abstract SharedParams Copy();

  public abstract void Clear();

  public bool InvalidDynamicParams()
  {
    return this.PamType == SharedPamType.Dynamic && (this.ID == 0 || this.DynamicKey == 0);
  }
}
