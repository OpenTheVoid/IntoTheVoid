// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Input.VirtualControls.VirtualControlsManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Input.VirtualControls;

public class VirtualControlsManager : MonoBehaviour
{
  [Tooltip("The character used by the virtual input. Can be null.")]
  [SerializeField]
  protected GameObject m_Character;
  private GameObject m_GameObject;
  private GameObject m_CameraGameObject;
  private Dictionary<string, VirtualControl> m_NameVirtualControlsMap = new Dictionary<string, VirtualControl>();

  public GameObject Character
  {
    get => this.m_Character;
    set => this.OnAttachCharacter(value);
  }

  protected virtual void Awake()
  {
    this.m_GameObject = this.gameObject;
    if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) null)
    {
      UnityEngine.Camera camera = UnityEngineUtility.FindCamera((GameObject) null);
      if ((UnityEngine.Object) camera != (UnityEngine.Object) null)
      {
        this.m_CameraGameObject = camera.gameObject;
        Opsive.Shared.Events.EventHandler.RegisterEvent<GameObject>((object) this.m_CameraGameObject, "OnCameraAttachCharacter", new Action<GameObject>(this.OnAttachCharacter));
      }
    }
    else
    {
      GameObject character = this.m_Character;
      this.m_Character = (GameObject) null;
      this.OnAttachCharacter(character);
    }
    this.m_GameObject.SetActive(false);
  }

  private void OnAttachCharacter(GameObject character)
  {
    if ((UnityEngine.Object) character == (UnityEngine.Object) this.m_Character)
      return;
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      UnityInput component = this.m_Character.GetComponent<UnityInput>();
      if ((UnityEngine.Object) component == (UnityEngine.Object) null)
        return;
      component.UnegisterVirtualControlsManager();
    }
    this.m_Character = character;
    bool flag = false;
    if ((UnityEngine.Object) character != (UnityEngine.Object) null)
    {
      UnityInput component = this.m_Character.GetComponent<UnityInput>();
      if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      {
        Debug.LogError((object) $"Error: The character {this.m_Character.name} has no UnityInput component.");
        return;
      }
      flag = component.RegisterVirtualControlsManager(this);
    }
    this.m_GameObject.SetActive(flag);
  }

  public void RegisterVirtualControl(string inputName, VirtualControl virtualControl)
  {
    this.m_NameVirtualControlsMap.Add(inputName, virtualControl);
  }

  public bool GetButton(string name, InputBase.ButtonAction action)
  {
    VirtualControl virtualControl;
    return this.m_NameVirtualControlsMap.TryGetValue(name, out virtualControl) && virtualControl.GetButton(action);
  }

  public float GetAxis(string name)
  {
    VirtualControl virtualControl;
    return !this.m_NameVirtualControlsMap.TryGetValue(name, out virtualControl) ? 0.0f : virtualControl.GetAxis(name);
  }

  public void UnregisterVirtualControl(string inputName)
  {
    this.m_NameVirtualControlsMap.Remove(inputName);
  }

  protected virtual void OnDestroy()
  {
    if (!((UnityEngine.Object) this.m_CameraGameObject != (UnityEngine.Object) null))
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<GameObject>((object) this.m_CameraGameObject, "OnCameraAttachCharacter", new Action<GameObject>(this.OnAttachCharacter));
  }
}
