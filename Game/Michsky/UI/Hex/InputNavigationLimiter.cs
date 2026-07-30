// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.InputNavigationLimiter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Michsky.UI.Hex;

[AddComponentMenu("Hex UI/Input/Input Navigation Limiter")]
public class InputNavigationLimiter : MonoBehaviour
{
  [SerializeField]
  private GameObject sourceButton;

  private void Awake()
  {
    if (!((Object) this.sourceButton == (Object) null))
      return;
    this.sourceButton = this.gameObject;
  }

  private void Update()
  {
    if (!((Object) ControllerManager.instance != (Object) null) || !((Object) EventSystem.current.currentSelectedGameObject != (Object) this.sourceButton) || !((Object) EventSystem.current.currentSelectedGameObject != (Object) null) || !((Object) EventSystem.current.currentSelectedGameObject.transform.parent != (Object) this.transform))
      return;
    ControllerManager.instance.SelectUIObject(this.transform.GetChild(0).gameObject);
  }
}
