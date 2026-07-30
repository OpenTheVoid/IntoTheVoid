// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.UI.SystemUI.UILevelManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UnityEngine;



#nullable disable
namespace CODEROR.Scripts.UI.SystemUI;

public static class UILevelManager
{
  private static int _currentToken;
  private static readonly Dictionary<int, BaseObject> MapEntities = new Dictionary<int, BaseObject>();
  private static readonly Dictionary<int, Camera> MapCameras = new Dictionary<int, Camera>();

  public static int OriginNodeID { get; private set; }

  public static CommonEntityObject DroneEntityObj { get; private set; }

  public static void HideNotShowingMap()
  {
    foreach (KeyValuePair<int, BaseObject> mapEntity in UILevelManager.MapEntities)
    {
      if (mapEntity.Key != UILevelManager._currentToken)
        EntityExtension.HideCommonEntity(mapEntity.Value);
    }
    if (UILevelManager._currentToken != 0)
    {
      Dictionary<int, BaseObject> dictionary = UILevelManager.MapEntities.Where<KeyValuePair<int, BaseObject>>((Func<KeyValuePair<int, BaseObject>, bool>) (x => x.Key == UILevelManager._currentToken)).ToDictionary<KeyValuePair<int, BaseObject>, int, BaseObject>((Func<KeyValuePair<int, BaseObject>, int>) (x => x.Key), (Func<KeyValuePair<int, BaseObject>, BaseObject>) (x => x.Value));
      UILevelManager.MapEntities.Clear();
      foreach (KeyValuePair<int, BaseObject> keyValuePair in dictionary)
        UILevelManager.MapEntities[keyValuePair.Key] = keyValuePair.Value;
    }
    else
      UILevelManager.MapEntities.Clear();
    UILevelManager.MapCameras.Clear();
    if ((UnityEngine.Object) UILevelManager.DroneEntityObj != (UnityEngine.Object) null)
    {
      EntityExtension.HideCommonEntity((BaseObject) UILevelManager.DroneEntityObj);
      UILevelManager.DroneEntityObj = (CommonEntityObject) null;
    }
    UILevelManager.OriginNodeID = 0;
  }

  public static void CreateMapEntity(CitySht citySht, Action<GameObject> onSuccess = null)
  {
    if (citySht == null)
      return;
    BaseObject baseObject;
    if (UILevelManager.MapEntities.TryGetValue(citySht.CityMapRes, out baseObject) && (UnityEngine.Object) baseObject != (UnityEngine.Object) null)
    {
      UILevelManager._currentToken = citySht.CityMapRes;
      Action<GameObject> action = onSuccess;
      if (action != null)
        action(baseObject.gameObject);
      UILevelManager.HideNotShowingMap();
    }
    else
    {
      UILevelManager._currentToken = citySht.CityMapRes;
      EntityExtension.Show3DMapEntity(citySht.CityMapRes, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
      {
        if (UILevelManager._currentToken != citySht.CityMapRes)
        {
          Action<GameObject> action = onSuccess;
          if (action != null)
            action((GameObject) null);
          EntityExtension.HideCommonEntity((BaseObject) entity);
        }
        else
        {
          UILevelManager.InitMapEntity(citySht.CityMapRes, (BaseObject) entity);
          Action<GameObject> action = onSuccess;
          if (action == null)
            return;
          action(entity.gameObject);
        }
      }));
    }
  }

  private static void InitMapEntity(int resID, BaseObject entity)
  {
    UILevelManager.HideNotShowingMap();
    entity.Visible = true;
    UILevelManager.MapEntities[resID] = entity;
    GameObject gameObject = entity.transform.gameObject;
    gameObject.SafeAddComponent<MapLevelManager>();
    gameObject.SafeAddComponent<LevelGroupProcessing>();
    gameObject.SetLayer(LayerManager.WorldMap);
    Camera mapCamera = gameObject.GetComponent<MapLevelManager>()?.mapCamera;
    if (!((UnityEngine.Object) mapCamera != (UnityEngine.Object) null))
      return;
    UILevelManager.MapCameras[resID] = mapCamera;
  }

  public static void CreateMapDroneEntity(int nodeID, Action<GameObject> onSuccess = null)
  {
    nodeID = UILevelManager.ResolveNodeID(nodeID);
    UILevelManager.OriginNodeID = nodeID;
    int droneResID = GameConfigUtilities.MapDroneLow_Mini[0];
    EntityExtension.Show3DUIEntity(droneResID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      if (!(bool) (UnityEngine.Object) entity)
        LogManager.LogError($"加载地图穿梭机失败 id={droneResID}");
      else if ((UnityEngine.Object) UILevelManager.DroneEntityObj != (UnityEngine.Object) null)
      {
        EntityExtension.HideCommonEntity((BaseObject) entity);
      }
      else
      {
        UILevelManager.SetupDroneTransform((BaseObject) entity, nodeID);
        UILevelManager.DroneEntityObj = entity;
        entity.Visible = true;
        Action<GameObject> action = onSuccess;
        if (action != null)
          action(entity.gameObject);
        Opsive.Shared.Events.EventHandler.ExecuteEvent("MapEntityLoaded");
      }
    }));
  }

  private static int ResolveNodeID(int nodeID)
  {
    if (nodeID != 0)
      return nodeID;
    LevelSht levelSht = Singleton<ExcelDataLoader>.instance.Get<LevelSht>(Singleton<LevelManager>.instance.lastLevelID);
    return levelSht == null ? 0 : levelSht.LinkNode;
  }

  private static void SetupDroneTransform(BaseObject entity, int nodeID)
  {
    int num = 240 /*0xF0*/;
    int[] droneLowMiniPosition = GameConfigUtilities.MapDroneLow_Mini_Position;
    BaseObject currentMapEntity = UILevelManager.GetCurrentMapEntity();
    if ((bool) (UnityEngine.Object) currentMapEntity)
    {
      Transform transform1 = currentMapEntity.transform;
      entity.transform.SetParent(transform1.Find("Nodes"));
      Dictionary<string, Transform> levelFollowTarget = transform1.GetComponent<LevelGroupProcessing>().GetMapLevelFollowTarget();
      string nodeKey = UILevelManager.GetNodeKey(nodeID);
      Transform transform2;
      if (!levelFollowTarget.TryGetValue(nodeKey, out transform2))
        levelFollowTarget.TryGetValue("Node1", out transform2);
      if ((UnityEngine.Object) transform2 != (UnityEngine.Object) null)
        entity.transform.localPosition = transform2.localPosition + new Vector3((float) droneLowMiniPosition[0], (float) droneLowMiniPosition[1], (float) droneLowMiniPosition[2]);
    }
    else
      entity.transform.position = Vector3.zero;
    entity.transform.localScale = new Vector3((float) num, (float) num, (float) num);
    entity.gameObject.SetLayer(LayerManager.WorldMap);
  }

  private static string GetNodeKey(int nodeID)
  {
    NodeSht nodeSht = Singleton<ExcelDataLoader>.instance.Get<NodeSht>(nodeID);
    return nodeSht == null ? "Node1" : "Node" + nodeSht.NodeNumber.ToString();
  }

  public static void DestroyMapEntity()
  {
    UILevelManager._currentToken = 0;
    UILevelManager.HideNotShowingMap();
  }

  public static BaseObject GetCurrentMapEntity()
  {
    BaseObject baseObject;
    return UILevelManager._currentToken == 0 || !UILevelManager.MapEntities.TryGetValue(UILevelManager._currentToken, out baseObject) ? (BaseObject) null : baseObject;
  }

  public static Camera GetCurrentMapCamera()
  {
    return UILevelManager._currentToken == 0 ? (Camera) null : CollectionExtensions.GetValueOrDefault<int, Camera>((IReadOnlyDictionary<int, Camera>) UILevelManager.MapCameras, UILevelManager._currentToken);
  }
}
