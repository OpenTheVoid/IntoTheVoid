// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ColorLookupLerp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;
using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace TPS.RunTime;

public class ColorLookupLerp : FloatLerpVolume
{
  public int Priority;
  public int TextureResID;
  private PriorityFloat data;
  private PriorityTexture textureData;

  public override void TakeEffect()
  {
    base.TakeEffect();
    this.InitTexture();
    this.InitColorLookup();
  }

  protected override float Getter() => this.data == null ? 0.0f : this.data.value;

  protected override void Setter(float val)
  {
    if (this.data == null)
      return;
    this.data.value = val;
  }

  public override void OnComplete()
  {
    if (this.data != null)
    {
      PriorityFloat data = this.data;
      if (data != null)
        ((IReference) data).Release();
      Singleton<VolumeManager>.instance.RemoveColorLookup(this.data);
      this.data = (PriorityFloat) null;
    }
    if (this.textureData == null)
      return;
    ResourceManager.UnloadAsset((object) this.textureData.value);
    Singleton<VolumeManager>.instance.RemoveTexture(this.textureData);
    this.textureData = (PriorityTexture) null;
  }

  protected override void OnKill()
  {
    if (this.data != null)
    {
      PriorityFloat data = this.data;
      if (data != null)
        ((IReference) data).Release();
      Singleton<VolumeManager>.instance.RemoveColorLookup(this.data);
      this.data = (PriorityFloat) null;
    }
    if (this.textureData == null)
      return;
    ResourceManager.UnloadAsset((object) this.textureData.value);
    Singleton<VolumeManager>.instance.RemoveTexture(this.textureData);
    this.textureData = (PriorityTexture) null;
  }

  private void InitColorLookup()
  {
    VolumeManager instance = Singleton<VolumeManager>.GetInstance();
    if (!instance.HasEffectComponent<ColorLookup>())
      return;
    if (this.data != null)
    {
      ColorLookup effectComponent = instance.GetEffectComponent<ColorLookup>();
      this.data.value = effectComponent != null ? effectComponent.contribution.value : 0.0f;
    }
    else
    {
      this.data = ReferencePool.Acquire<PriorityFloat>();
      ColorLookup effectComponent = instance.GetEffectComponent<ColorLookup>();
      this.data.value = effectComponent != null ? effectComponent.contribution.value : 0.0f;
      this.data.priority = this.Priority;
      instance.AddColorLookup(this.data);
    }
  }

  private void InitTexture()
  {
    if (this.textureData != null || this.TextureResID == 0)
      return;
    string path = "";
    if (!ResourceSheetMananger.GetPath(this.TextureResID, ref path))
    {
      LogManager.LogError($"@策划 [RES_LOADERROR] ---> ID: {this.TextureResID}");
    }
    else
    {
      PriorityTexture priorityTexture = new PriorityTexture();
      priorityTexture.priority = this.Priority;
      priorityTexture.value = (Texture) null;
      this.textureData = priorityTexture;
      ResourceManager.LoadTexture(AssetPathUtility.GetSpriteAsset(path), (CallBack<Texture>) (texture =>
      {
        this.textureData.value = texture;
        Singleton<VolumeManager>.instance.AddTexture(this.textureData);
      }));
    }
  }
}
