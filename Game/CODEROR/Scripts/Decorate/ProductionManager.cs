// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Decorate.ProductionManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using Google.Protobuf;
using Opsive.Shared.Events;
using Protos;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime;
using TPSData;



#nullable disable
namespace CODEROR.Scripts.Decorate;

public class ProductionManager
{
  private Dictionary<long, ProductionDevice> _productionDevices;
  public int Level = 1;
  private int _maxLevel = 1;
  public long SelectDeviceID;
  public Dictionary<int, ProductionFactorySht> FactoryShtDic;

  public void Init()
  {
    this.FactoryShtDic = new Dictionary<int, ProductionFactorySht>();
    List<EERowData> shtList = LuaCSharpBridgeUtil.GetShtList(typeof (ProductionFactorySht));
    if (shtList != null)
    {
      int index = 0;
      for (int count = shtList.Count; index < count; ++index)
      {
        if (shtList[index] is ProductionFactorySht productionFactorySht)
        {
          this.FactoryShtDic.Add(productionFactorySht.Level, productionFactorySht);
          if (this._maxLevel < productionFactorySht.Level)
            this._maxLevel = productionFactorySht.Level;
        }
      }
    }
    this.RegisterEvent();
    this.SendGetProductionInfoReq();
  }

  public void Clear() => this.UnRegisterEvent();

  private void RegisterEvent()
  {
    GlobalEvent.AddEvent((Enum) NetRspType.GetProductionInfoResponse, (EventHandle) (resp =>
    {
      if (!(resp[0] is GetProductionInfoResponse productionInfoResponse2))
        return;
      this._productionDevices = new Dictionary<long, ProductionDevice>(productionInfoResponse2.DeviceList.Count);
      int num = 0;
      for (int count = productionInfoResponse2.DeviceList.Count; num < count; ++num)
      {
        ProductionDevice device = productionInfoResponse2.DeviceList[num];
        this._productionDevices.Add(device.Id, device);
      }
      this.Level = productionInfoResponse2.Level;
      if (this.Level < 1)
        this.Level = 1;
      else if (this.Level > this._maxLevel)
        this.Level = this._maxLevel;
      GlobalEvent.DispatchEvent("RefreshDeviceInfoEvent", (object) this._productionDevices);
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.ProductionInfoMsgPush, (EventHandle) (resp =>
    {
      if (!(resp[0] is ProductionInfoMsgPush productionInfoMsgPush2))
        return;
      this.Level = productionInfoMsgPush2.Level;
      if (this.Level < 1)
        this.Level = 1;
      else if (this.Level > this._maxLevel)
        this.Level = this._maxLevel;
      GlobalEvent.DispatchEvent("RefreshProductionFacLv");
      if (productionInfoMsgPush2.UpdateInfo != null)
        GlobalEvent.DispatchEvent("RefreshUpdateInfoEvent", (object) productionInfoMsgPush2, (object) 1);
      int num = 0;
      for (int count = productionInfoMsgPush2.UpdateDeviceList.Count; num < count; ++num)
        this.ChangeSingleInfo(productionInfoMsgPush2.UpdateDeviceList[num]);
      GlobalEvent.DispatchEvent("RefreshDeviceInfoEvent", (object) this._productionDevices);
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.ProductionDeviceUpgradeResponse, (EventHandle) (resp =>
    {
      if (!(resp[0] is ProductionDeviceUpgradeResponse deviceUpgradeResponse2) || this._productionDevices == null)
        return;
      if (deviceUpgradeResponse2.UpdateInfo != null)
        GlobalEvent.DispatchEvent("RefreshUpdateInfoEvent", (object) deviceUpgradeResponse2, deviceUpgradeResponse2.UpgradeType == 0 ? (object) 2 : (object) null);
      this.ChangeSingleInfo(deviceUpgradeResponse2.Info);
      GlobalEvent.DispatchEvent("RefreshDeviceInfoEvent", (object) this._productionDevices);
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.ProductionClaimResponse, (EventHandle) (resp =>
    {
      if (!(resp[0] is ProductionClaimResponse productionClaimResponse2))
        return;
      if (productionClaimResponse2.UpdateInfo != null)
        GlobalEvent.DispatchEvent("RefreshUpdateInfoEvent", (object) productionClaimResponse2, (object) 1);
      int num = 0;
      for (int count = productionClaimResponse2.DeviceInfoList.Count; num < count; ++num)
        this.ChangeSingleInfo(productionClaimResponse2.DeviceInfoList[num]);
      GlobalEvent.DispatchEvent("RefreshDeviceInfoEvent", (object) this._productionDevices);
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.ProductionItemChangeResponse, (EventHandle) (resp =>
    {
      if (!(resp[0] is ProductionItemChangeResponse itemChangeResponse2))
        return;
      if (itemChangeResponse2.UpdateInfo != null)
        GlobalEvent.DispatchEvent("RefreshUpdateInfoEvent", (object) itemChangeResponse2, (object) 1);
      this.ChangeSingleInfo(itemChangeResponse2.DeviceInfo);
      GlobalEvent.DispatchEvent("RefreshDeviceInfoEvent", (object) this._productionDevices);
    }));
  }

  public void UnRegisterEvent()
  {
    GlobalEvent.RemoveEvent((Enum) NetRspType.GetProductionInfoResponse);
    GlobalEvent.RemoveEvent((Enum) NetRspType.ProductionInfoMsgPush);
    GlobalEvent.RemoveEvent((Enum) NetRspType.ProductionDeviceUpgradeResponse);
    GlobalEvent.RemoveEvent((Enum) NetRspType.ProductionClaimResponse);
    GlobalEvent.RemoveEvent((Enum) NetRspType.ProductionItemChangeResponse);
  }

  public void SendGetProductionInfoReq()
  {
    NetworkManager.SendProtoMessage((IMessage) new GetProductionInfoRequest());
  }

  public void SendProductionItemChangeReq(long deviceUId)
  {
    if (deviceUId == 0L)
      return;
    NetworkManager.SendProtoMessage((IMessage) new ProductionItemChangeRequest()
    {
      Id = deviceUId,
      ResId = 0
    });
  }

  public void SendProductionClaimReq(long deviceUId)
  {
    if (deviceUId == 0L)
      return;
    NetworkManager.SendProtoMessage((IMessage) new ProductionClaimRequest()
    {
      Id = deviceUId
    });
  }

  private void ChangeSingleInfo(ProductionDevice info)
  {
    if (this._productionDevices == null)
      return;
    this._productionDevices[info.Id] = info;
    GlobalEvent.DispatchEvent("RefreshProductionDevice", (object) info);
  }

  public ProductionDevice GetProductionDevices(long deviceUId)
  {
    ProductionDevice productionDevice;
    return this._productionDevices == null || !this._productionDevices.TryGetValue(deviceUId, out productionDevice) ? (ProductionDevice) null : productionDevice;
  }

  public List<ProductionDevice> GetAssignDeviceList(
    int deviceID,
    Dictionary<InteractiveUnit, DecorateFurniture> dic)
  {
    Dictionary<long, int> dictionary = (Dictionary<long, int>) null;
    Dictionary<long, ProductionDevice> productionDevices = this._productionDevices;
    if (productionDevices == null || productionDevices.Count <= 0)
      return (List<ProductionDevice>) null;
    if (dic != null && dic.Count > 0)
    {
      dictionary = new Dictionary<long, int>(dic.Count);
      foreach (KeyValuePair<InteractiveUnit, DecorateFurniture> keyValuePair in dic)
      {
        if (keyValuePair.Value.DeviceUId != 0L)
          dictionary.TryAdd(keyValuePair.Value.DeviceUId, 1);
      }
    }
    List<ProductionDevice> assignDeviceList = new List<ProductionDevice>(this._productionDevices.Count);
    foreach (KeyValuePair<long, ProductionDevice> productionDevice in this._productionDevices)
    {
      if (productionDevice.Value.DeviceId == deviceID && (dictionary == null || !dictionary.ContainsKey(productionDevice.Value.Id)))
        assignDeviceList.Add(productionDevice.Value);
    }
    return assignDeviceList;
  }

  public int[] GetWorkAndMaxCount(int deviceID, int[] counts)
  {
    Dictionary<long, ProductionDevice> productionDevices = this._productionDevices;
    if (productionDevices != null && productionDevices.Count > 0)
    {
      foreach (KeyValuePair<long, ProductionDevice> productionDevice in this._productionDevices)
      {
        if (productionDevice.Value.DeviceId == deviceID)
        {
          ++counts[1];
          if (productionDevice.Value.ResId != 0)
            ++counts[0];
        }
      }
    }
    return counts;
  }

  public List<ProductionDevice> GetAllDeviceList()
  {
    Dictionary<long, ProductionDevice> productionDevices = this._productionDevices;
    return productionDevices == null || productionDevices.Count <= 0 ? (List<ProductionDevice>) null : this._productionDevices.Values.ToList<ProductionDevice>();
  }

  public ProductionLevelSht GetProductionLevelSht(int id, int level = 1)
  {
    return Singleton<ExcelDataLoader>.instance.Get<ProductionLevelSht>(id + level + 300000);
  }

  public void RefreshEntity(long deviceUId, InteractiveUnit unit)
  {
    ProductionDevice productionDevice;
    if (this._productionDevices == null || !this._productionDevices.TryGetValue(deviceUId, out productionDevice))
      return;
    int num = productionDevice.ResId != 0 ? 1 : 0;
    if (unit.beObject.LinkEntityIndex == num)
      return;
    unit.beObject.LinkEntityIndex = num;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) unit, "OnInteractionChangeEntity", num);
    ProductionSht productionSht = Singleton<ExcelDataLoader>.instance.Get<ProductionSht>(productionDevice.DeviceId);
    if (productionSht == null)
      return;
    bool isPlay = productionDevice.ResId != 0;
    switch (productionSht.SubTag)
    {
      case "Trade":
        this.PlayAudio(isPlay, 61258513, "Stop_ProductDevice01", unit);
        break;
      case "Piece":
        this.PlayAudio(isPlay, 61258514, "Stop_ProductDevice02", unit);
        break;
      case "Material":
        this.PlayAudio(isPlay, 61258515, "Stop_ProductDevice03", unit);
        break;
      case "Kang":
        this.PlayAudio(isPlay, 61258516, "Stop_ProductDevice04", unit);
        break;
      case "Overwrite":
        this.PlayAudio(isPlay, 61258517, "Stop_ProductDevice05", unit);
        break;
    }
  }

  private void PlayAudio(bool isPlay, int resID, string stopStr, InteractiveUnit unit)
  {
    InteractiveObject beObject = unit.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null || (UnityEngine.Object) beObject.gameObject == (UnityEngine.Object) null)
      return;
    if (isPlay)
    {
      Singleton<AudioManager>.GetInstance().PlayVoice(resID, beObject.gameObject);
      DecorateFurniture component = beObject.gameObject.GetComponent<DecorateFurniture>();
      if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
        return;
      component.stopAudio = stopStr;
    }
    else
      Singleton<AudioManager>.GetInstance().PlayVoice(stopStr, beObject.gameObject);
  }
}
