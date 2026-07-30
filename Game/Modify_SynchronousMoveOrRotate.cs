// Decompiled with JetBrains decompiler
// Type: Modify_SynchronousMoveOrRotate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Opsive.UltimateCharacterController.Game;
using TPS.RunTime;

#nullable disable
public class Modify_SynchronousMoveOrRotate : IModifyState, IReference
{
  private CharacterUnit charaUnit;
  private bool syncMoveChange;
  private bool syncRotChange;
  private bool lastSyncMove;
  private bool lastSyncRot;

  public void Init(CharacterUnit beUnit) => this.charaUnit = beUnit;

  public void ModifyState()
  {
    bool flag1 = this.charaUnit.HasState(StateFlag.SynchronousMove);
    this.syncMoveChange = this.lastSyncMove != flag1;
    if (this.syncMoveChange)
    {
      this.lastSyncMove = flag1;
      this.charaUnit.beObject.CharacterLocomotion.SynchronousMove = flag1;
    }
    bool flag2 = this.charaUnit.HasState(StateFlag.SynchronousRot);
    this.syncRotChange = this.lastSyncRot != flag2;
    if (this.syncRotChange)
    {
      this.lastSyncRot = flag2;
      this.charaUnit.beObject.CharacterLocomotion.SynchronousRot = flag2;
      this.charaUnit.beObject.CharacterLocomotion.SyncPlatfromRotation();
    }
    if (flag2)
      this.charaUnit.beObject.CharacterLocomotion.AlignToGravity = false;
    else
      this.charaUnit.beObject.CharacterLocomotion.AlignToGravity = true;
    if (this.syncMoveChange && !flag1)
      this.charaUnit.beObject.CharacterLocomotion.ResetPlatformMovement();
    bool flag3 = flag1 | flag2;
    if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      this.charaUnit.beObject.CharacterLocomotion.UpdateLocation = flag3 ? KinematicObjectManager.UpdateLocation.Update : KinematicObjectManager.UpdateLocation.FixedUpdate;
    this.charaUnit.beObject.CharacterLocomotion.Stickiness = flag3 ? 1f : 0.2f;
  }

  public void Dispose() => ReferencePool.Release((IReference) this);

  public void Clear()
  {
    this.charaUnit = (CharacterUnit) null;
    this.syncMoveChange = false;
    this.syncRotChange = false;
    this.lastSyncMove = false;
    this.lastSyncRot = false;
  }
}
