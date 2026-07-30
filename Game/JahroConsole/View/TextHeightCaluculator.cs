// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.TextHeightCaluculator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class TextHeightCaluculator
{
  private const int MINIMUM_ITEM_SIZE = 20;
  private const int OFFSET_ITEM_MAIN = 10;
  private Dictionary<int, int> cachedTextHeightValues = new Dictionary<int, int>(1000);
  private TextGenerationSettings mainTextSettings;
  private TextGenerationSettings detailsTextSettings;
  private TextGenerator generator;
  private Text mainText;
  private Text detailsText;
  private static TextHeightCaluculator _instance;
  public float defaultWidth;

  public static TextHeightCaluculator Instance
  {
    get
    {
      if (TextHeightCaluculator._instance == null)
        TextHeightCaluculator._instance = new TextHeightCaluculator();
      return TextHeightCaluculator._instance;
    }
  }

  public TextHeightCaluculator() => this.generator = new TextGenerator();

  public void SetTextComponents(Text mainText, Text detailsText)
  {
    this.mainText = mainText;
    this.detailsText = detailsText;
  }

  public void UpdateReferenceSize(float width)
  {
    this.defaultWidth = width;
    this.mainTextSettings = this.mainText.GetGenerationSettings(new Vector2(this.defaultWidth, 0.0f));
    this.mainTextSettings.generateOutOfBounds = false;
    this.detailsTextSettings = this.detailsText.GetGenerationSettings(new Vector2(this.defaultWidth, 0.0f));
    this.detailsTextSettings.generateOutOfBounds = false;
  }

  public int GetMainTextHeight(string text)
  {
    if (string.IsNullOrEmpty(text))
      text = string.Empty;
    int hashCode = text.GetHashCode();
    int num;
    int mainTextHeight;
    if (this.cachedTextHeightValues.TryGetValue(hashCode, out num))
    {
      mainTextHeight = num;
    }
    else
    {
      mainTextHeight = Mathf.Clamp(Mathf.RoundToInt(this.generator.GetPreferredHeight(text, this.mainTextSettings)) + 10, 20, int.MaxValue);
      this.cachedTextHeightValues.Add(hashCode, mainTextHeight);
    }
    return mainTextHeight;
  }

  public int GetDetailsTextHeight(string text)
  {
    return Mathf.Clamp(Mathf.RoundToInt(this.generator.GetPreferredHeight(text, this.detailsTextSettings)) + 10, 20, int.MaxValue);
  }
}
