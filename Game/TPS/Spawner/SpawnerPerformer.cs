// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.SpawnerPerformer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public class SpawnerPerformer : MonoBehaviour
{
  [SerializeField]
  private int shtLevelID;
  [SerializeField]
  private string uid;
  [SerializeField]
  private SpawnerPerformerUnitType unitType;
  [SerializeField]
  private bool crossRoomUse;
  private Action<string, BeObject, bool> loadCBFun;
  private BeObject loadObj;

  public void LoadEntity(Action<string, BeObject, bool> callBackFun)
  {
    this.loadCBFun = callBackFun;
    this.loadObj = (BeObject) null;
    if (this.unitType == SpawnerPerformerUnitType.Allied)
      Singleton<AlliedManager>.instance.CreateAlliedAsync(this.shtLevelID, this.transform.position, Quaternion.identity, callBack: new CreateBeObjectSuccessCallback(this.EntityLoadEnd));
    else if (this.unitType == SpawnerPerformerUnitType.Enemy)
    {
      EnemyManager instance = Singleton<EnemyManager>.instance;
      int shtLevelId = this.shtLevelID;
      Vector3 position = this.transform.position;
      RoomBase activeRoom = Singleton<MapManager>.instance.activeRoom;
      int enemyLv1 = this.GetEnemyLv(this.shtLevelID);
      CreateBeObjectSuccessCallback CallBack = new CreateBeObjectSuccessCallback(this.EntityLoadEnd);
      int enemyLv2 = enemyLv1;
      instance.CreateEnemyAsync(shtLevelId, position, roomBase: activeRoom, CallBack: CallBack, enemyLv: enemyLv2, visible: false).AddState(StateFlag.HideHpBar);
    }
    else
    {
      if (this.unitType != SpawnerPerformerUnitType.Interaction)
        return;
      Singleton<InteractiveManager>.instance.Create(this.shtLevelID, this.transform.position, Quaternion.identity, callBack: new CreateBeObjectSuccessCallback(this.EntityLoadEnd), visible: false);
    }
  }

  private void EntityLoadEnd(BeObject beObject)
  {
    if (beObject is BeAIObject beAiObject)
      beAiObject.EnterAppearState();
    this.loadObj = beObject;
    this.loadCBFun(this.uid, beObject, this.crossRoomUse);
  }

  private int GetEnemyLv(int emyLevelID)
  {
    int lv = 1;
    EnemyLevelSht enemyLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(emyLevelID);
    if (enemyLevelSht == null)
    {
      LogManager.LogError($"[EnemyLevelSht] 找不到id : {emyLevelID}");
      return lv;
    }
    Singleton<MapManager>.instance.activeRoom.GetEnemyLv(enemyLevelSht.EnmType, ref lv);
    return lv;
  }

  public void Dispose()
  {
    if (!(bool) (UnityEngine.Object) this.loadObj)
      return;
    this.loadObj = (BeObject) null;
  }
}
