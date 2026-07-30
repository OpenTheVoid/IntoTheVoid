// Decompiled with JetBrains decompiler
// Type: CommonDispatchEntityUniversalEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;

#nullable disable
public class CommonDispatchEntityUniversalEventComponent : CommonComponentBase
{
  public SharedPInt EntityID;
  public SharedPInt EventID;
  public bool MpServerOnly;
  public bool SyncToClient;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool IsStateless => true;

  public override void OnEnter(BaseUnit context)
  {
    if (context == null)
      return;
    int uid = context.UID;
    if (this.MpServerOnly)
      return;
    SharedPInt entityId = this.EntityID;
    int excelID = entityId != null ? entityId.GetValue(uid) : 0;
    SharedPInt eventId = this.EventID;
    int num = eventId != null ? eventId.GetValue(uid) : 0;
    List<EntityUnit> unitListByExcelId = Singleton<EntityManager>.GetInstance().GetUnitListByExcelID(excelID);
    if (unitListByExcelId == null)
      return;
    foreach (EntityUnit entityUnit in unitListByExcelId)
    {
      if (entityUnit != null)
      {
        string str = "";
        switch (num)
        {
          case 1:
            str = "EntityUniversalEvent1";
            break;
          case 2:
            str = "EntityUniversalEvent2";
            break;
          case 3:
            str = "EntityUniversalEvent3";
            break;
          case 4:
            str = "EntityUniversalEvent4";
            break;
          case 5:
            str = "EntityUniversalEvent5";
            break;
          case 6:
            str = "EntityUniversalEvent6";
            break;
          case 7:
            str = "EntityUniversalEvent7";
            break;
          case 8:
            str = "EntityUniversalEvent8";
            break;
          default:
            LogManager.LogError($"未实现派发事件类型QuestEntityUniversalEvent{num}");
            break;
        }
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>((object) entityUnit, str, 0, 0, 0, 0, 0);
      }
    }
  }

  public override bool OnEnter() => true;

  public override bool OnExit() => true;
}
