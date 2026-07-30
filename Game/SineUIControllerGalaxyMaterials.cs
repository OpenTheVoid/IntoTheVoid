// Decompiled with JetBrains decompiler
// Type: SineUIControllerGalaxyMaterials
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class SineUIControllerGalaxyMaterials : MonoBehaviour
{
  public Transform prefabHolder;
  public CanvasGroup canvasGroup;
  private Transform[] prefabs;
  private List<Transform> lt;
  private int activeNumber;

  private void Start()
  {
    this.lt = new List<Transform>();
    this.prefabs = this.prefabHolder.GetComponentsInChildren<Transform>(true);
    foreach (Transform prefab in this.prefabs)
    {
      if ((Object) prefab.parent == (Object) this.prefabHolder)
        this.lt.Add(prefab);
    }
    this.prefabs = this.lt.ToArray();
    this.EnableActive();
  }

  private void Update()
  {
    if (Input.GetKeyDown(KeyCode.H))
      this.canvasGroup.alpha = 1f - this.canvasGroup.alpha;
    if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
      this.ChangeEffect(true);
    if (!Input.GetKeyDown(KeyCode.A) && !Input.GetKeyDown(KeyCode.LeftArrow))
      return;
    this.ChangeEffect(false);
  }

  public void EnableActive()
  {
    for (int index = 0; index < this.prefabs.Length; ++index)
    {
      if (index == this.activeNumber)
        this.prefabs[index].gameObject.SetActive(true);
      else
        this.prefabs[index].gameObject.SetActive(false);
    }
  }

  public void ChangeEffect(bool bo)
  {
    if (bo)
    {
      ++this.activeNumber;
      if (this.activeNumber == this.prefabs.Length)
        this.activeNumber = 0;
    }
    else
    {
      --this.activeNumber;
      if (this.activeNumber == -1)
        this.activeNumber = this.prefabs.Length - 1;
    }
    this.EnableActive();
  }
}
