// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.TabNavigationHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (EventSystem))]
[AddComponentMenu("Event/Extensions/Tab Navigation Helper")]
public class TabNavigationHelper : MonoBehaviour
{
  private EventSystem _system;
  private Selectable StartingObject;
  private Selectable LastObject;
  [Tooltip("The path to take when user is tabbing through ui components.")]
  public Selectable[] NavigationPath;
  [Tooltip("Use the default Unity navigation system or a manual fixed order using Navigation Path")]
  public NavigationMode NavigationMode;
  [Tooltip("If True, this will loop the tab order from last to first automatically")]
  public bool CircularNavigation;

  private void Start()
  {
    this._system = this.GetComponent<EventSystem>();
    if ((Object) this._system == (Object) null)
      Debug.LogError((object) "Needs to be attached to the Event System component in the scene");
    if (this.NavigationMode == NavigationMode.Manual && this.NavigationPath.Length != 0)
      this.StartingObject = this.NavigationPath[0].gameObject.GetComponent<Selectable>();
    if (!((Object) this.StartingObject == (Object) null) || !this.CircularNavigation)
      return;
    this.SelectDefaultObject(out this.StartingObject);
  }

  public void Update()
  {
    Selectable next = (Selectable) null;
    if ((Object) this.LastObject == (Object) null && (Object) this._system.currentSelectedGameObject != (Object) null)
    {
      for (next = this._system.currentSelectedGameObject.GetComponent<Selectable>().FindSelectableOnDown(); (Object) next != (Object) null; next = next.FindSelectableOnDown())
        this.LastObject = next;
    }
    if (UIExtensionsInputManager.GetKeyDown(KeyCode.Tab) && UIExtensionsInputManager.GetKey(KeyCode.LeftShift))
    {
      if (this.NavigationMode == NavigationMode.Manual && this.NavigationPath.Length != 0)
      {
        for (int index = this.NavigationPath.Length - 1; index >= 0; --index)
        {
          if (!((Object) this._system.currentSelectedGameObject != (Object) this.NavigationPath[index].gameObject))
          {
            next = index == 0 ? this.NavigationPath[this.NavigationPath.Length - 1] : this.NavigationPath[index - 1];
            break;
          }
        }
      }
      else if ((Object) this._system.currentSelectedGameObject != (Object) null)
      {
        next = this._system.currentSelectedGameObject.GetComponent<Selectable>().FindSelectableOnUp();
        if ((Object) next == (Object) null && this.CircularNavigation)
          next = this.LastObject;
      }
      else
        this.SelectDefaultObject(out next);
    }
    else if (UIExtensionsInputManager.GetKeyDown(KeyCode.Tab))
    {
      if (this.NavigationMode == NavigationMode.Manual && this.NavigationPath.Length != 0)
      {
        for (int index = 0; index < this.NavigationPath.Length; ++index)
        {
          if (!((Object) this._system.currentSelectedGameObject != (Object) this.NavigationPath[index].gameObject))
          {
            next = index == this.NavigationPath.Length - 1 ? this.NavigationPath[0] : this.NavigationPath[index + 1];
            break;
          }
        }
      }
      else if ((Object) this._system.currentSelectedGameObject != (Object) null)
      {
        next = this._system.currentSelectedGameObject.GetComponent<Selectable>().FindSelectableOnDown();
        if ((Object) next == (Object) null && this.CircularNavigation)
          next = this.StartingObject;
      }
      else
        this.SelectDefaultObject(out next);
    }
    else if ((Object) this._system.currentSelectedGameObject == (Object) null)
      this.SelectDefaultObject(out next);
    if (this.CircularNavigation && (Object) this.StartingObject == (Object) null)
      this.StartingObject = next;
    this.selectGameObject(next);
  }

  private void SelectDefaultObject(out Selectable next)
  {
    if ((bool) (Object) this._system.firstSelectedGameObject)
      next = this._system.firstSelectedGameObject.GetComponent<Selectable>();
    else
      next = (Selectable) null;
  }

  private void selectGameObject(Selectable selectable)
  {
    if (!((Object) selectable != (Object) null))
      return;
    InputField component = selectable.GetComponent<InputField>();
    if ((Object) component != (Object) null)
      component.OnPointerClick(new PointerEventData(this._system));
    this._system.SetSelectedGameObject(selectable.gameObject, new BaseEventData(this._system));
  }
}
