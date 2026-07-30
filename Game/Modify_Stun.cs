// Decompiled with JetBrains decompiler
// Type: Modify_Stun
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class Modify_Stun : OnStateChangeTrigger
{
  private BeUnit beUnit;

  protected override bool CurState => this.beUnit.HasState(StateFlag.Stun);

  public void Init(BeUnit beUnit) => this.beUnit = beUnit;

  public override void OnChange(bool curState) => this.beUnit.beObject.StateStun(curState);

  public override void Clear()
  {
    base.Clear();
    this.beUnit = (BeUnit) null;
  }
}
