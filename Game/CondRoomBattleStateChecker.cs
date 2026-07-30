// Decompiled with JetBrains decompiler
// Type: CondRoomBattleStateChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Map;

#nullable disable
public class CondRoomBattleStateChecker : ConditionBase
{
  public RoomState battleState;
  public SharedPBool checkCharacter;

  public override void OnAwake(int uid) => this.checkCharacter?.SafeSetReferenceID(uid);

  public override void Clear()
  {
    SharedPBool checkCharacter = this.checkCharacter;
    if (checkCharacter == null)
      return;
    ((IReference) checkCharacter).Release();
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is EntityUnit beUnit))
      return false;
    RoomBase activeRoom = Singleton<MapManager>.instance.activeRoom;
    if (activeRoom == null)
    {
      LogManager.LogError("CondRoomBattleStateChecker 没有找到character房间数据");
      return true;
    }
    SharedPBool checkCharacter = this.checkCharacter;
    if ((checkCharacter != null ? (checkCharacter.Value ? 1 : 0) : 0) == 0)
      return (this.battleState & activeRoom.curRoomState) != 0;
    RoomBase roomBase = beUnit.RoomBase;
    if (roomBase == null && beUnit.OriginalCreator is EntityUnit originalCreator)
      roomBase = originalCreator.RoomBase;
    if (roomBase != null)
      return false;
    LogManager.LogError("CondRoomBattleStateChecker 没有找到房间数据 查看是否Spawner生成");
    return false;
  }

  public override IConditionComponent Copy()
  {
    CondRoomBattleStateChecker battleStateChecker = ReferencePool.Acquire<CondRoomBattleStateChecker>();
    battleStateChecker.battleState = this.battleState;
    battleStateChecker.checkCharacter = this.checkCharacter?.Copy();
    return (IConditionComponent) battleStateChecker;
  }
}
