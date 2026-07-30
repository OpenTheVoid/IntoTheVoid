// Decompiled with JetBrains decompiler
// Type: GridBuilder2_Core.PickBuildingWithKey
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace GridBuilder2_Core;

public class PickBuildingWithKey : MonoBehaviour
{
  private GridSelector gridSelector;
  private RemoveMode removeMode;
  private ObjectSelector objectSelector;
  [SerializeField]
  private Building building;
  [SerializeField]
  private KeyCode keyToPickObject;

  private void Awake() => this.removeMode = Object.FindObjectOfType<RemoveMode>();

  private void Start()
  {
    this.gridSelector = GridBuilder2Manager.Instance.GridSelector;
    this.objectSelector = GridBuilder2Manager.Instance.ObjectSelector;
    if (!(bool) (Object) this.building)
      return;
    this.building.SaveStartChecks();
  }

  private void Update()
  {
    if (!Input.GetKeyDown(this.keyToPickObject))
      return;
    this.SetBuildObject();
  }

  private void SetBuildObject()
  {
    if ((bool) (Object) this.removeMode)
    {
      this.removeMode.DisableRemoveMode();
      this.removeMode.ChangeText();
    }
    if ((bool) (Object) this.objectSelector && (bool) (Object) this.objectSelector.SelectedObj)
      this.objectSelector.DeselectObject();
    if (!(bool) (Object) this.gridSelector)
      return;
    this.gridSelector.DeselectPreview();
    if (!(bool) (Object) this.building)
      return;
    this.building.ResetStartChecks();
    this.gridSelector.DragMove = false;
    this.gridSelector.SetGameObjectToPlace(this.building);
  }
}
