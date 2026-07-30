// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.ControlFromBuffLayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class ControlFromBuffLayer : ControlFromCharacter<int>
{
  public SharedPInt BuffID;

  public override void SafeSetReferenceID(int uid) => this.BuffID?.SafeSetReferenceID(uid);

  public override ControlFrom<int> Copy()
  {
    ControlFromBuffLayer controlFromBuffLayer = ReferencePool.Acquire<ControlFromBuffLayer>();
    controlFromBuffLayer.BuffID = this.BuffID?.Copy();
    return (ControlFrom<int>) controlFromBuffLayer;
  }

  public override void Clear()
  {
    SharedPInt buffId = this.BuffID;
    if (buffId == null)
      return;
    ((IReference) buffId).Release();
  }

  public override void Init()
  {
  }

  public override bool TryGetValue(out int value)
  {
    value = 0;
    SharedPInt buffId = this.BuffID;
    int buffID = buffId != null ? buffId.GetValue() : 0;
    if (this._characterUnit == null || buffID == 0)
      return false;
    BuffUnit buff = Singleton<BuffManager>.instance.GetBuff((IBuffTarget) this._characterUnit, buffID);
    value = buff != null ? buff.buffLayer : 0;
    return true;
  }
}
