// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.EquipButtonExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Spine.Unity.Examples;

public class EquipButtonExample : MonoBehaviour
{
  public EquipAssetExample asset;
  public EquipSystemExample equipSystem;
  public Image inventoryImage;

  private void OnValidate() => this.MatchImage();

  private void MatchImage()
  {
    if (!((Object) this.inventoryImage != (Object) null))
      return;
    this.inventoryImage.sprite = this.asset.sprite;
  }

  private void Start()
  {
    this.MatchImage();
    this.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.equipSystem.Equip(this.asset)));
  }
}
