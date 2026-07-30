// Decompiled with JetBrains decompiler
// Type: Relic3DIconComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Guirao.UltimateTextDamage;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class Relic3DIconComponent : EntityComponentBase
{
  public SharedPInt bGameObject;
  public SharedPInt buffID;
  private BaseObject _ui;
  private Image _image;

  public override void OnAwake(int uid)
  {
    this.bGameObject?.SafeSetReferenceID(uid);
    this.buffID?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    Relic3DIconComponent relic3DiconComponent = ReferencePool.Acquire<Relic3DIconComponent>();
    relic3DiconComponent.bGameObject = this.bGameObject?.Copy();
    relic3DiconComponent.buffID = this.buffID?.Copy();
    return (IComponent) relic3DiconComponent;
  }

  public override void Clear()
  {
    SharedPInt bGameObject = this.bGameObject;
    if (bGameObject != null)
      ((IReference) bGameObject).Release();
    SharedPInt buffId = this.buffID;
    if (buffId == null)
      return;
    ((IReference) buffId).Release();
  }

  public override bool OnEnter()
  {
    base.OnEnter();
    GameObject entity = this.m_EntityGO;
    EntityExtension.ShowCommonEntity(this.bGameObject.Value, (TPSFramework.CreateBeObjectSuccessCallback) (ui =>
    {
      this._ui = (BaseObject) ui;
      if ((Object) this._ui == (Object) null)
        return;
      this._ui.transform.SetParent(entity.transform);
      this._ui.transform.localPosition = new Vector3(0.0f, 2.5f, 0.0f);
      BuffSht buffSht = Singleton<ExcelDataLoader>.GetInstance().Get<BuffSht>(this.buffID.Value);
      if (buffSht == null)
        return;
      this._ui.gameObject.SafeAddComponent<LookAtCameraTextDamage>().trCamera = Singleton<CameraManager>.instance.MainCamera.transform;
      this._image = this._ui.GetComponentInChildren<Image>();
      this._image.SetSprite(buffSht.Icon);
    }));
    return true;
  }

  public override bool OnExit()
  {
    if ((Object) this._ui != (Object) null)
      EntityExtension.HideCommonEntity(this._ui);
    if ((Object) this._image != (Object) null)
      this._image.ReleaseImgSprite();
    return base.OnExit();
  }
}
