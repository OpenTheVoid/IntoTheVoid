// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.Examples.ExampleController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace UI.ThreeDimensional.Examples;

public class ExampleController : MonoBehaviour
{
  public Canvas Canvas;
  public List<GameObject> Examples = new List<GameObject>();
  public GameObject WordSpaceText;
  public List<UIObject3DBase> gridItems = new List<UIObject3DBase>();

  public void SelectExample(int number)
  {
    this.Examples.ForEach((Action<GameObject>) (e => e.SetActive(false)));
    this.Examples[number].SetActive(true);
  }

  public void SetCanvasMode(int mode)
  {
    this.Canvas.renderMode = (RenderMode) mode;
    this.Canvas.transform.position = Vector3.zero;
    this.Canvas.transform.localScale = Vector3.one;
    this.Canvas.transform.rotation = Quaternion.identity;
    Camera.main.transform.position = new Vector3(0.0f, 0.0f, -500f);
    Camera.main.transform.rotation = Quaternion.identity;
    this.WordSpaceText.SetActive(this.Canvas.renderMode == RenderMode.WorldSpace);
  }

  private void EnsureGridItemsCollectionIsPopulated()
  {
    if (this.gridItems.Any<UIObject3DBase>())
      return;
    this.gridItems = ((IEnumerable<UIObject3DBase>) this.Examples[0].GetComponentsInChildren<UIObject3DBase>()).ToList<UIObject3DBase>();
  }

  public void ToggleGridItemOutlines(bool toggle)
  {
    this.EnsureGridItemsCollectionIsPopulated();
    foreach (UIObject3DBase gridItem in this.gridItems)
      (gridItem.GetComponent<Outline>() ?? gridItem.gameObject.AddComponent<Outline>()).enabled = toggle;
  }

  public void ToggleGridItemRotation(bool toggle)
  {
    this.EnsureGridItemsCollectionIsPopulated();
    foreach (UIObject3DBase gridItem in this.gridItems)
      (gridItem.GetComponent<RotateUIObject3D>() ?? gridItem.gameObject.AddComponent<RotateUIObject3D>()).enabled = toggle;
  }

  public void ToggleImageColor(bool toggle)
  {
    this.EnsureGridItemsCollectionIsPopulated();
    foreach (Component gridItem in this.gridItems)
      gridItem.GetComponent<Image>().color = toggle ? Color.green : Color.white;
  }
}
