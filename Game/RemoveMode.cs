// Decompiled with JetBrains decompiler
// Type: RemoveMode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class RemoveMode : MonoBehaviour
{
  private ObjectRemover objectRemover;
  private GridSelector gridSelector;
  private ObjectSelector objectSelector;
  private Button btn;
  private Text removeText;

  private void Awake()
  {
    this.objectRemover = Object.FindObjectOfType<ObjectRemover>();
    this.gridSelector = Object.FindObjectOfType<GridSelector>();
    this.objectSelector = Object.FindObjectOfType<ObjectSelector>();
    this.btn = this.GetComponent<Button>();
    this.removeText = this.transform.GetChild(0).GetComponent<Text>();
  }

  private void Start()
  {
    this.btn.onClick.AddListener((UnityAction) (() =>
    {
      if ((bool) (Object) this.gridSelector)
        this.gridSelector.DeselectPreview();
      if ((bool) (Object) this.objectSelector)
        this.objectSelector.DeselectObject();
      this.EnableRemoveMode();
      this.ChangeText();
    }));
  }

  private void Update()
  {
    if (!Input.GetMouseButtonDown(1) && !Input.GetKeyDown(KeyCode.Escape))
      return;
    if ((bool) (Object) this.objectRemover)
      this.objectRemover.CancelRemove();
    this.DisableRemoveMode();
    this.ChangeText();
  }

  public void DisableRemoveMode()
  {
    if (!(bool) (Object) this.objectRemover)
      return;
    this.objectRemover.enabled = false;
  }

  public void EnableRemoveMode()
  {
    if (!(bool) (Object) this.objectRemover)
      return;
    this.objectRemover.enabled = true;
  }

  public void ChangeText()
  {
    if (!(bool) (Object) this.objectRemover)
      return;
    if (this.objectRemover.enabled)
    {
      if (!(bool) (Object) this.removeText)
        return;
      this.removeText.text = "Remove Mode Active";
    }
    else
    {
      if (!(bool) (Object) this.removeText)
        return;
      this.removeText.text = "Remove Mode";
    }
  }
}
