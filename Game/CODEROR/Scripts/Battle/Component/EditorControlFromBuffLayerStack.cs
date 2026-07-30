// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.EditorControlFromBuffLayerStack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class EditorControlFromBuffLayerStack : EditorControlFromCharacterBoolCondBase
{
  public int BuffID;
  private int oldLayer;

  public override void Init() => this.oldLayer = 0;

  public override bool TryGetValue(out bool value)
  {
    value = false;
    if (this._characterUnit == null || this.BuffID == 0)
      return false;
    BuffUnit buff = Singleton<BuffManager>.instance.GetBuff((IBuffTarget) this._characterUnit, this.BuffID);
    int buffLayer = buff != null ? buff.buffLayer : 0;
    value = buffLayer > this.oldLayer;
    this.oldLayer = buffLayer;
    return true;
  }
}
