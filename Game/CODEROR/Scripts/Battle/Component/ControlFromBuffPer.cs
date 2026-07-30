// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.ControlFromBuffPer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class ControlFromBuffPer : ControlFromCharacter<float>
{
  public SharedPInt BuffID;
  public SharedPBool Reverse;

  public override void SafeSetReferenceID(int uid)
  {
    this.BuffID?.SafeSetReferenceID(uid);
    this.Reverse?.SafeSetReferenceID(uid);
  }

  public override ControlFrom<float> Copy()
  {
    ControlFromBuffPer controlFromBuffPer = ReferencePool.Acquire<ControlFromBuffPer>();
    controlFromBuffPer.BuffID = this.BuffID?.Copy();
    controlFromBuffPer.Reverse = this.Reverse?.Copy();
    return (ControlFrom<float>) controlFromBuffPer;
  }

  public override void Clear()
  {
    SharedPInt buffId = this.BuffID;
    if (buffId != null)
      ((IReference) buffId).Release();
    SharedPBool reverse = this.Reverse;
    if (reverse == null)
      return;
    ((IReference) reverse).Release();
  }

  public override void Init()
  {
  }

  public override bool TryGetValue(out float value)
  {
    value = 0.0f;
    SharedPInt buffId = this.BuffID;
    int buffID = buffId != null ? buffId.GetValue() : 0;
    if (this._characterUnit == null || buffID == 0)
      return false;
    BuffUnit buff = Singleton<BuffManager>.instance.GetBuff((IBuffTarget) this._characterUnit, buffID);
    float num1 = (float) ((double) (buff?.buffLayer ?? 0.0));
    float num2 = (float) ((double) (buff?.MaxStack ?? 1.0));
    SharedPBool reverse = this.Reverse;
    bool flag = reverse != null && reverse.GetValue();
    float num3 = num1 / num2;
    value = flag ? 1f - num3 : num3;
    return true;
  }
}
