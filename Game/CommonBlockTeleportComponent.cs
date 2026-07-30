// Decompiled with JetBrains decompiler
// Type: CommonBlockTeleportComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonBlockTeleportComponent : CommonComponentBase
{
  public SharedPBool isEnable;

  public override void EditorInit() => this.isEnable = SharedPBool.EditorAcquire(true);

  public override void OnAwake(int uid) => this.isEnable?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonBlockTeleportComponent teleportComponent = ReferencePool.Acquire<CommonBlockTeleportComponent>();
    teleportComponent.isEnable = this.isEnable?.Copy();
    return (IComponent) teleportComponent;
  }

  public override void Clear()
  {
    SharedPBool isEnable = this.isEnable;
    if (isEnable == null)
      return;
    ((IReference) isEnable).Release();
  }

  public override bool OnEnter()
  {
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    SharedPBool isEnable = this.isEnable;
    if ((isEnable != null ? (isEnable.GetValue() ? 1 : 0) : 0) != 0)
      character.AddState(StateFlag.BlockTeleport);
    else
      character.RemoveState(StateFlag.BlockTeleport);
    return true;
  }

  public override bool OnExit() => true;
}
