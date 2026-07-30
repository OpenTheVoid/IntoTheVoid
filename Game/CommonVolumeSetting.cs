// Decompiled with JetBrains decompiler
// Type: CommonVolumeSetting
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonVolumeSetting : CommonComponentBase
{
  public SharedPInt ResID;
  public SharedPBool Revert;

  public override void OnAwake(int uid)
  {
    this.ResID?.SafeSetReferenceID(uid);
    this.Revert?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonVolumeSetting commonVolumeSetting = ReferencePool.Acquire<CommonVolumeSetting>();
    commonVolumeSetting.ResID = this.ResID?.Copy();
    commonVolumeSetting.Revert = this.Revert?.Copy();
    return (IComponent) commonVolumeSetting;
  }

  public override void Clear()
  {
    SharedPInt resId = this.ResID;
    if (resId != null)
      ((IReference) resId).Release();
    SharedPBool revert = this.Revert;
    if (revert == null)
      return;
    ((IReference) revert).Release();
  }

  public override bool OnEnter()
  {
    if (this.ResID == null || this.ResID.Value == 0)
      return false;
    Singleton<VolumeManager>.GetInstance().Take(this.ResID.Value);
    return true;
  }

  public override bool OnExit()
  {
    SharedPBool revert = this.Revert;
    if ((revert != null ? (revert.Value ? 1 : 0) : 0) != 0)
      Singleton<VolumeManager>.GetInstance().Revert(this.ResID.Value);
    return true;
  }
}
