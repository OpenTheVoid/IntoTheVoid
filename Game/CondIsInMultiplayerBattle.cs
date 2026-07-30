// Decompiled with JetBrains decompiler
// Type: CondIsInMultiplayerBattle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using TPS.RunTime;

#nullable disable
public class CondIsInMultiplayerBattle : ConditionBase
{
  public SharedPBool CheckValue;

  public override void EditorInit() => this.CheckValue = SharedPBool.Acquire();

  public override void OnAwake(int uid) => this.CheckValue?.SafeSetReferenceID(uid);

  public override void Clear()
  {
    SharedPBool checkValue = this.CheckValue;
    if (checkValue == null)
      return;
    ((IReference) checkValue).Release();
  }

  public override bool OnCondition()
  {
    return Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle == this.CheckValue.Value;
  }

  public override IConditionComponent Copy()
  {
    CondIsInMultiplayerBattle multiplayerBattle = ReferencePool.Acquire<CondIsInMultiplayerBattle>();
    multiplayerBattle.CheckValue = this.CheckValue?.Copy();
    return (IConditionComponent) multiplayerBattle;
  }
}
