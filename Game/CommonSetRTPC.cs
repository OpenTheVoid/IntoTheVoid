// Decompiled with JetBrains decompiler
// Type: CommonSetRTPC
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonSetRTPC : CommonComponentBase
{
  public SharedPString RTPCName;
  public SharedPFloat RTPCValue;

  public override void EditorInit()
  {
    this.RTPCName = SharedPString.Acquire();
    this.RTPCValue = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.RTPCName?.SafeSetReferenceID(uid);
    this.RTPCValue?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSetRTPC commonSetRtpc = ReferencePool.Acquire<CommonSetRTPC>();
    commonSetRtpc.RTPCName = this.RTPCName?.Copy();
    commonSetRtpc.RTPCValue = this.RTPCValue?.Copy();
    return (IComponent) commonSetRtpc;
  }

  public override void Clear()
  {
    SharedPString rtpcName = this.RTPCName;
    if (rtpcName != null)
      ((IReference) rtpcName).Release();
    SharedPFloat rtpcValue = this.RTPCValue;
    if (rtpcValue == null)
      return;
    ((IReference) rtpcValue).Release();
  }

  public override bool OnEnter()
  {
    if (this.RTPCName == null || this.RTPCValue == null)
      return false;
    Singleton<AudioManager>.GetInstance().SetRTPC(this.RTPCName.Value, this.RTPCValue.Value);
    return base.OnEnter();
  }
}
