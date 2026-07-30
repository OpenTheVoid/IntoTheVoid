// Decompiled with JetBrains decompiler
// Type: VALUE
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class VALUE : IReference
{
  public SharedPInt CardID;
  public int CardLevel;
  public SharedPFloat val;
  public SharedPBool bMult;

  public void SafeSetReferenceID(int uid)
  {
    this.CardID?.SafeSetReferenceID(uid);
    this.val?.SafeSetReferenceID(uid);
    this.bMult?.SafeSetReferenceID(uid);
  }

  public VALUE Copy()
  {
    VALUE obj = ReferencePool.Acquire<VALUE>();
    obj.CardID = this.CardID?.Copy();
    obj.CardLevel = this.CardLevel;
    obj.bMult = this.bMult?.Copy();
    obj.val = this.val?.Copy();
    return obj;
  }

  public void Clear()
  {
    SharedPInt cardId = this.CardID;
    if (cardId != null)
      ((IReference) cardId).Release();
    SharedPFloat val = this.val;
    if (val != null)
      ((IReference) val).Release();
    SharedPBool bMult = this.bMult;
    if (bMult == null)
      return;
    ((IReference) bMult).Release();
  }
}
