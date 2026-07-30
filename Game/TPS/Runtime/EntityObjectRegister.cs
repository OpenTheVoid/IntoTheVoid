// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityObjectRegister
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using UnityEngine;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPS.RunTime;

[RequireComponent(typeof (Entity))]
public class EntityObjectRegister : MonoBehaviour
{
  public int EntityID;
  private EntityObject beObject;
  private EntityUnit entityUnit;
  private bool hadRegisterEntity;
  private bool hadRegisterEvent;
  public int Id4BindNetworkedUnit;

  public void Start()
  {
    this.hadRegisterEvent = false;
    this.beObject = this.gameObject.GetComponent<EntityObject>();
    if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null)
      LogManager.LogError($"@策划 {this.gameObject.name} 缺少组件EntityObject");
    else if (this.beObject.beUnit == null)
    {
      if ((Singleton<MapManager>.instance.HadResumeRegisterEventCount <= 0 ? 0 : (!Singleton<MapManager>.instance.inChangingRoom ? 1 : 0)) != 0)
        this.RegisterEntity();
      else
        this.RegisterByEvent();
    }
    else
      this.Init((BeObject) this.beObject);
  }

  private void RegisterEntity()
  {
    Singleton<EntityManager>.GetInstance().Register(this.EntityID, this.beObject, callBack: new CreateBeObjectSuccessCallback(this.Init));
  }

  private void RegisterByEvent()
  {
    this.hadRegisterEvent = true;
    Opsive.Shared.Events.EventHandler.RegisterEvent("ResumeRoomRegisterObject", new Action(this.StartRegister));
  }

  public void OnDestroy()
  {
    if (this.hadRegisterEvent)
      Opsive.Shared.Events.EventHandler.UnregisterEvent("ResumeRoomRegisterObject", new Action(this.StartRegister));
    this.UnInit();
  }

  private void StartRegister()
  {
    if (this.hadRegisterEntity)
      return;
    this.hadRegisterEntity = true;
    this.RegisterEntity();
  }

  protected virtual void Init(BeObject beObject)
  {
    if (!(beObject is EntityObject entityObject))
      return;
    this.entityUnit = entityObject.beUnit;
    this.entityUnit.Id4BindNetworkedUnit = this.Id4BindNetworkedUnit;
  }

  protected virtual void UnInit()
  {
    this.entityUnit = (EntityUnit) null;
    this.hadRegisterEntity = false;
    this.hadRegisterEvent = false;
  }
}
