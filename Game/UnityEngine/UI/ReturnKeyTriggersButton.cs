// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.ReturnKeyTriggersButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

[RequireComponent(typeof (InputField))]
[AddComponentMenu("UI/Extensions/Return Key Trigger")]
public class ReturnKeyTriggersButton : MonoBehaviour, ISubmitHandler, IEventSystemHandler
{
  private EventSystem _system;
  public Button button;
  private bool highlight = true;
  public float highlightDuration = 0.2f;

  private void Start() => this._system = EventSystem.current;

  private void RemoveHighlight() => this.button.OnPointerExit(new PointerEventData(this._system));

  public void OnSubmit(BaseEventData eventData)
  {
    if (this.highlight)
      this.button.OnPointerEnter(new PointerEventData(this._system));
    this.button.OnPointerClick(new PointerEventData(this._system));
    if (!this.highlight)
      return;
    this.Invoke("RemoveHighlight", this.highlightDuration);
  }
}
