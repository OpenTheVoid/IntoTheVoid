// Decompiled with JetBrains decompiler
// Type: CityInteractants.HorseYearCampItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace CityInteractants;

public class HorseYearCampItem : MonoBehaviour
{
  private Image image_Icon;
  private TMP_Text text_Name;
  private TMP_Text text_Rank;
  private GameObject go_MyCamp;
  private GameObject go_Lead;
  private GameObject go_Victory;
  private int rankIndex;
  private string campName;
  private float score;
  private int? icon;
  private bool isMyCamp;
  private bool isOver;

  private void Awake() => this.FindComponent();

  private void FindComponent()
  {
    this.image_Icon = this.transform.FindImage("Icon");
    this.text_Name = this.transform.FindTMP_Text("Text");
    this.text_Rank = this.transform.FindTMP_Text("Rank");
    this.go_MyCamp = this.transform.FindGameObject("MyCamp");
    this.go_Lead = this.transform.FindGameObject("Lead");
    this.go_Victory = this.transform.FindGameObject("Victory");
  }

  public void Initial(
    int rankIndex,
    string campName,
    float score,
    int? icon = null,
    bool isMyCamp = false,
    bool isOver = false)
  {
    this.rankIndex = rankIndex;
    this.campName = campName ?? "";
    this.score = score;
    this.icon = icon;
    this.isMyCamp = isMyCamp;
    this.isOver = isOver;
    this.RefreshUI();
  }

  private void RefreshUI()
  {
    if ((Object) this.text_Name != (Object) null)
      this.text_Name.text = this.campName ?? "";
    if ((Object) this.text_Rank != (Object) null)
      this.text_Rank.text = $"{this.score:0.###}%";
    if ((Object) this.image_Icon != (Object) null && this.icon.HasValue)
      this.image_Icon.SetSprite(this.icon.Value);
    if ((Object) this.go_MyCamp != (Object) null)
      this.go_MyCamp.CustomActive(this.isMyCamp);
    if ((Object) this.go_Lead != (Object) null)
      this.go_Lead.CustomActive(this.rankIndex == 1);
    if (!((Object) this.go_Victory != (Object) null))
      return;
    this.go_Victory.CustomActive(this.rankIndex == 1 && this.isOver);
  }
}
