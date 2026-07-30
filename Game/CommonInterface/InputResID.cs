// Decompiled with JetBrains decompiler
// Type: CommonInterface.InputResID
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
namespace CommonInterface;

public class InputResID : ResIDBase
{
  public SharedPInt ResID;

  public override void SafeSetReferenceID(int uid) => this.ResID?.SafeSetReferenceID(uid);

  public override IResID Copy()
  {
    InputResID inputResId = ReferencePool.Acquire<InputResID>();
    inputResId.ResID = this.ResID?.Copy();
    return (IResID) inputResId;
  }

  public override void Clear()
  {
    SharedPInt resId = this.ResID;
    if (resId == null)
      return;
    ((IReference) resId).Release();
  }

  public override bool TryGet(out int resID)
  {
    resID = 0;
    if (this.ResID == null)
      return false;
    resID = this.ResID.GetValue();
    return true;
  }
}
