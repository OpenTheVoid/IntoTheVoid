// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.SequenceRendererUGUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

[ExecuteInEditMode]
[RequireComponent(typeof (EnergyBar))]
public class SequenceRendererUGUI : EnergyBarUGUIBase
{
  public SequenceRendererUGUI.RenderMethod renderMethod;
  public EnergyBarUGUIBase.SpriteTex gridSprite = new EnergyBarUGUIBase.SpriteTex();
  public int gridWidth = 3;
  public int gridHeight = 3;
  public bool frameCountAuto = true;
  public int frameCount;
  public List<EnergyBarUGUIBase.SpriteTex> sequenceSprites = new List<EnergyBarUGUIBase.SpriteTex>();
  public Color sequenceTint = Color.white;
  [SerializeField]
  private int lastRebuildHash;
  private bool dirty;
  [SerializeField]
  private Image2 barImage;

  public override void SetNativeSize()
  {
    switch (this.renderMethod)
    {
      case SequenceRendererUGUI.RenderMethod.Grid:
        this.SetNativeSizeGrid();
        break;
      case SequenceRendererUGUI.RenderMethod.Sequence:
        this.SetNativeSizeSequence();
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  private void SetNativeSizeGrid()
  {
    if ((UnityEngine.Object) this.gridSprite.sprite == (UnityEngine.Object) null)
    {
      this.Rebuild();
      if ((UnityEngine.Object) this.gridSprite.sprite == (UnityEngine.Object) null)
      {
        Debug.LogWarning((object) "Cannot resize bar that has not been created yet");
        return;
      }
    }
    Rect rect = this.gridSprite.sprite.rect;
    this.SetSize(this.rectTransform, rect.width / (float) this.gridWidth, rect.height / (float) this.gridHeight);
  }

  private void SetNativeSizeSequence()
  {
    if (this.sequenceSprites.Count == 0)
    {
      this.Rebuild();
      if (this.sequenceSprites.Count == 0)
      {
        Debug.LogWarning((object) "Cannot resize bar that has not been created yet");
        return;
      }
    }
    EnergyBarUGUIBase.SpriteTex sequenceSprite = this.sequenceSprites[0];
    if (sequenceSprite == null || (UnityEngine.Object) sequenceSprite.sprite == (UnityEngine.Object) null)
      return;
    Rect rect = sequenceSprite.sprite.rect;
    this.SetSize(this.rectTransform, rect.width, rect.height);
  }

  protected override void Update()
  {
    base.Update();
    if (this.RebuildNeeded())
      this.Rebuild();
    this.UpdateNonIntrusive();
  }

  private void UpdateNonIntrusive()
  {
    this.UpdateSize();
    this.UpdateValue();
    this.UpdateColor();
  }

  private void UpdateSize()
  {
    RectTransform component = this.GetComponent<RectTransform>();
    for (int index = 0; index < this.createdChildren.Count; ++index)
      this.SetSize(this.createdChildren[index].GetComponent<RectTransform>(), component.rect.size);
  }

  private void UpdateValue()
  {
    switch (this.renderMethod)
    {
      case SequenceRendererUGUI.RenderMethod.Grid:
        this.UpdateValueGrid();
        break;
      case SequenceRendererUGUI.RenderMethod.Sequence:
        this.UpdateValueSequence();
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  private void UpdateValueGrid()
  {
    int frameIndex = this.GetFrameIndex(this.ValueF2);
    this.barImage.uvTiling = this.GetTilling();
    this.barImage.uvOffset = this.GetOffset(frameIndex);
    this.barImage.sprite = this.gridSprite.sprite;
    this.barImage.color = this.gridSprite.color;
    this.barImage.material = this.gridSprite.material;
    this.barImage.SetAllDirty();
  }

  private void UpdateColor()
  {
    switch (this.renderMethod)
    {
      case SequenceRendererUGUI.RenderMethod.Grid:
        this.barImage.color = this.ComputeColor(this.gridSprite.color);
        break;
      case SequenceRendererUGUI.RenderMethod.Sequence:
        this.barImage.color = this.ComputeColor(this.sequenceTint);
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  private Vector2 GetOffset(int frameIndex)
  {
    Vector2 tilling = this.GetTilling();
    int num1 = frameIndex / this.gridWidth;
    int num2 = frameIndex - num1 * this.gridWidth;
    return new Vector2(tilling.x * (float) num2, (float) (1.0 - (double) tilling.y * (double) num1) - tilling.y);
  }

  private Vector2 GetTilling()
  {
    return new Vector2(1f / (float) this.gridWidth, 1f / (float) this.gridHeight);
  }

  private void UpdateValueSequence()
  {
    if (this.GetFrameCount() == 0)
      return;
    EnergyBarUGUIBase.SpriteTex sequenceSprite = this.sequenceSprites[this.GetFrameIndex(this.ValueF2)];
    this.barImage.sprite = sequenceSprite.sprite;
    this.barImage.color = sequenceSprite.color;
    this.barImage.material = sequenceSprite.material;
    this.barImage.uvOffset = Vector2.zero;
    this.barImage.uvTiling = Vector2.one;
    this.barImage.SetAllDirty();
  }

  private int GetFrameIndex(float progress)
  {
    return Mathf.FloorToInt((float) (this.GetFrameCount() - 1) * progress);
  }

  private int GetFrameCount()
  {
    switch (this.renderMethod)
    {
      case SequenceRendererUGUI.RenderMethod.Grid:
        return this.frameCountAuto ? this.gridWidth * this.gridHeight : this.frameCount;
      case SequenceRendererUGUI.RenderMethod.Sequence:
        return this.sequenceSprites.Count;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  private bool RebuildNeeded()
  {
    int num = MadHashCode.AddList<EnergyBarUGUIBase.SpriteTex>(MadHashCode.AddList<EnergyBarUGUIBase.SpriteTex>(37, this.spritesBackground), this.spritesForeground);
    if (num == this.lastRebuildHash && !this.dirty)
      return false;
    this.lastRebuildHash = num;
    this.dirty = false;
    return true;
  }

  public override void Rebuild()
  {
    this.RemoveCreatedChildren();
    this.BuildBackgroundImages();
    this.BuildBar();
    this.BuildForegroundImages();
    this.UpdateSize();
    this.MoveLabelToTop();
  }

  private void BuildBar() => this.barImage = this.CreateChild<Image2>("bar");

  public enum RenderMethod
  {
    Grid,
    Sequence,
  }
}
