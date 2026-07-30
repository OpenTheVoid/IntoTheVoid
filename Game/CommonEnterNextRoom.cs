// Decompiled with JetBrains decompiler
// Type: CommonEnterNextRoom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Quest;

#nullable disable
public class CommonEnterNextRoom : CommonComponentBase
{
  public SharedPInt m_RoomIndex;

  public override void OnAwake(int uid) => this.m_RoomIndex?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonEnterNextRoom commonEnterNextRoom = ReferencePool.Acquire<CommonEnterNextRoom>();
    commonEnterNextRoom.m_RoomIndex = this.m_RoomIndex?.Copy();
    return (IComponent) commonEnterNextRoom;
  }

  public override void Clear()
  {
    SharedPInt roomIndex = this.m_RoomIndex;
    if (roomIndex == null)
      return;
    ((IReference) roomIndex).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_RoomIndex == null || this.m_RoomIndex.Value < 0)
      return false;
    QuestEvent.SwitchRoom(new ValuePars(this.m_RoomIndex.Value, 1, 1, 1, 0, 0));
    return true;
  }

  public override bool OnExit() => true;
}
