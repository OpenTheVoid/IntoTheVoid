// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventInteractUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventInteractUI : IGameEvent, IComponentGameEvent
{
  private InteractiveUnit m_InteractiveUnit;
  private EntityUnit m_LinkEntity;
  private EntityObject m_LinkEntityObj;
  private GameObject m_UiParent;
  private Animator m_Animator;
  private string[] m_AnimatorParametersNameAray;
  private static readonly int Active = Animator.StringToHash(nameof (Active));
  private static readonly int Interact = Animator.StringToHash("Inter");
  private List<Sprite> _sprite;
  private bool activeSetting;

  public override bool AllowMultiple => false;

  public override string GameEventTag => nameof (GameEventInteractUI);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this.m_InteractiveUnit = baseUnit as InteractiveUnit;
    if (this.m_InteractiveUnit == null || (UnityEngine.Object) this.m_InteractiveUnit.beObject == (UnityEngine.Object) null)
      return;
    this.activeSetting = true;
    this.InitInteractiveParent();
    this.InitInteractiveName();
    this.InitInteractiveIcon();
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_InteractiveUnit, this.GameEventTag, new Action<bool>(this.SetInteractUIActive));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>((object) this.m_InteractiveUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
  }

  public override void UnInit()
  {
    if (this.m_InteractiveUnit != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_InteractiveUnit, this.GameEventTag, new Action<bool>(this.SetInteractUIActive));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>((object) this.m_InteractiveUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
    if (this.m_LinkEntity != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, float, float>((object) this.m_LinkEntity, "OnEntityAttrValueChange", new Action<int, float, float>(this.OnAttrValueChange));
    if ((bool) (UnityEngine.Object) this.m_LinkEntityObj)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.m_LinkEntityObj.gameObject, "OnCharacterEnter", new Action<CharacterObject>(this.OnCharacterEnter));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.m_LinkEntityObj.gameObject, "OnCharacterExit", new Action<CharacterObject>(this.OnCharacterExit));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int>((object) this.m_LinkEntityObj.gameObject, "OnEntityInteractEvent", new Action<int>(this.OnInteract));
    }
    this.m_InteractiveUnit = (InteractiveUnit) null;
    this.m_LinkEntity = (EntityUnit) null;
    this.m_LinkEntityObj = (EntityObject) null;
    this.m_UiParent = (GameObject) null;
    this.m_Animator = (Animator) null;
    this.m_AnimatorParametersNameAray = (string[]) null;
    if (this._sprite == null)
      return;
    for (int index = 0; index < this._sprite.Count; ++index)
    {
      if ((UnityEngine.Object) this._sprite[index] != (UnityEngine.Object) null)
        GameEntry.Resource.UnloadAsset((object) this._sprite[index]);
    }
    this._sprite = (List<Sprite>) null;
  }

  private void Wait(BeUnit beUnit)
  {
    this.m_LinkEntity = this.m_InteractiveUnit.beObject.GetLinkEntity();
    if (this.m_LinkEntity == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, float, float>((object) this.m_LinkEntity, "OnEntityAttrValueChange", new Action<int, float, float>(this.OnAttrValueChange));
    this.m_LinkEntityObj = this.m_LinkEntity.beObject;
    if ((UnityEngine.Object) this.m_LinkEntityObj == (UnityEngine.Object) null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) this.m_LinkEntityObj.gameObject, "OnCharacterEnter", new Action<CharacterObject>(this.OnCharacterEnter));
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) this.m_LinkEntityObj.gameObject, "OnCharacterExit", new Action<CharacterObject>(this.OnCharacterExit));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>((object) this.m_LinkEntityObj.gameObject, "OnEntityInteractEvent", new Action<int>(this.OnInteract));
  }

  private void InitInteractiveParent()
  {
    this.m_UiParent = this.m_InteractiveUnit.beObject.GetPointObjByName("InteractiveObject_ChatBox", true);
    if (!(bool) (UnityEngine.Object) this.m_UiParent)
      return;
    this.m_Animator = this.m_UiParent.GetComponent<Animator>();
    if (!(bool) (UnityEngine.Object) this.m_Animator)
      return;
    bool activeInHierarchy = this.m_Animator.gameObject.activeInHierarchy;
    this.m_Animator.gameObject.SetActive(true);
    AnimatorControllerParameter[] parameters = this.m_Animator.parameters;
    this.m_Animator.gameObject.SetActive(activeInHierarchy);
    if (LinqExtensions.IsNullOrEmpty<AnimatorControllerParameter>((IList<AnimatorControllerParameter>) parameters))
      return;
    this.m_AnimatorParametersNameAray = new string[parameters.Length];
    for (int index = 0; index < parameters.Length; ++index)
      this.m_AnimatorParametersNameAray[index] = parameters[index].name;
  }

  private void InitInteractiveName()
  {
    if (!this.m_InteractiveUnit.InteractionLevelSht.HasNormalInteractiveName)
      return;
    string normalInteractiveName = this.m_InteractiveUnit.InteractionLevelSht.NormalInteractiveName;
    if (normalInteractiveName.StringIsNull())
      return;
    GameObject pointObjByName = this.m_InteractiveUnit.beObject.GetPointObjByName("InteractiveObjectName", true);
    if (!(bool) (UnityEngine.Object) pointObjByName)
      return;
    pointObjByName.GetComponent<TMP_Text>().text = normalInteractiveName;
  }

  private void InitInteractiveIcon()
  {
    int normalInteractiveIcon = this.m_InteractiveUnit.InteractionLevelSht.NormalInteractiveIcon;
    if (normalInteractiveIcon == 0)
      return;
    GameObject pointObjByName = this.m_InteractiveUnit.beObject.GetPointObjByName("InteractiveObjectIcon", true);
    if (!(bool) (UnityEngine.Object) pointObjByName)
      return;
    SpriteRenderer spriteRenderer = pointObjByName.GetComponent<SpriteRenderer>();
    if ((UnityEngine.Object) spriteRenderer == (UnityEngine.Object) null)
    {
      LogManager.LogError($"@策划 InteractionLevelID:{this.m_InteractiveUnit.InteractionLevelSht.ID}的InteractiveObjectIcon上没挂SpriteRenderer");
    }
    else
    {
      string path = "";
      if (!ResourceSheetMananger.GetPath(normalInteractiveIcon, ref path))
        LogManager.LogError($"@策划 [RES_LOADERROR] ---> ID: {normalInteractiveIcon}");
      else
        ResourceManager.LoadIcon(AssetPathUtility.GetSpriteAsset(path), (CallBack<Sprite>) (sprite =>
        {
          spriteRenderer.sprite = sprite;
          if (!((UnityEngine.Object) sprite != (UnityEngine.Object) null))
            return;
          if (this._sprite == null)
            this._sprite = new List<Sprite>();
          this._sprite.Add(sprite);
        }));
    }
  }

  private void OnCharacterEnter(CharacterObject characterObject)
  {
    if ((UnityEngine.Object) this.m_Animator == (UnityEngine.Object) null || this.m_AnimatorParametersNameAray == null || !((IEnumerable<string>) this.m_AnimatorParametersNameAray).Contains<string>("Active"))
      return;
    this.m_Animator.SetBool(GameEventInteractUI.Active, true);
  }

  private void OnCharacterExit(CharacterObject characterObject)
  {
    if ((UnityEngine.Object) this.m_Animator == (UnityEngine.Object) null || this.m_AnimatorParametersNameAray == null || !((IEnumerable<string>) this.m_AnimatorParametersNameAray).Contains<string>("Active"))
      return;
    this.m_Animator.SetBool(GameEventInteractUI.Active, false);
  }

  private void OnInteract(int index)
  {
    if ((UnityEngine.Object) this.m_Animator == (UnityEngine.Object) null || this.m_AnimatorParametersNameAray == null || !((IEnumerable<string>) this.m_AnimatorParametersNameAray).Contains<string>("Inter"))
      return;
    this.m_Animator.SetTrigger(GameEventInteractUI.Interact);
  }

  private void OnAttrValueChange(int attr, float finaleValue, float changedValue)
  {
    if (attr != 2)
      return;
    this.m_UiParent.CustomActive((double) finaleValue > 0.0 && this.activeSetting);
  }

  private void SetInteractUIActive(bool active)
  {
    if (this.activeSetting == active)
      return;
    this.activeSetting = active;
    this.m_UiParent.CustomActive(active);
  }
}
