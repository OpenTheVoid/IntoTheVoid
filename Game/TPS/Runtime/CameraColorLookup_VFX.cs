// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraColorLookup_VFX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace TPS.RunTime;

public class CameraColorLookup_VFX : FloatLerpEffectComponent
{
  public int Priority;
  public int TextureResID;
  private PriorityFloat data;
  private PriorityTexture textureData;

  public override void Enter(GameObject ownerObj)
  {
  }

  public override void Exit(GameObject ownerObj)
  {
  }

  public override void OnSkillEnd(GameObject ownerObj, SkillUnitBase skillUnitBase)
  {
    this.UnInit();
  }

  public override void OnComplete(GameObject effectOwner) => this.UnInit();

  public override void OnKill(GameObject effectOwner) => this.UnInit();

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    base.TakeEffect(ownerObj, speed);
    this.InitTexture();
    this.InitColorLookup();
  }

  public override float Getter() => this.data == null ? 0.0f : this.data.value;

  public override void Setter(float val)
  {
    if (this.data == null)
      return;
    this.data.value = val;
  }

  private void InitColorLookup()
  {
    VolumeManager instance = Singleton<VolumeManager>.GetInstance();
    if (instance == null)
      return;
    if (!instance.HasEffectComponent<ColorLookup>())
    {
      Debug.LogWarning((object) "ColorLookup component not found in current volume");
    }
    else
    {
      ColorLookup effectComponent = instance.GetEffectComponent<ColorLookup>();
      if ((Object) effectComponent == (Object) null)
        return;
      if (this.data != null)
      {
        this.data.value = effectComponent.contribution.value;
      }
      else
      {
        this.data = ReferencePool.Acquire<PriorityFloat>();
        this.data.value = effectComponent.contribution.value;
        this.data.priority = this.Priority;
        instance.AddColorLookup(this.data);
      }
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
        if (this.textureData == null)
          return;
        this.textureData.value = texture;
        Singleton<VolumeManager>.instance.AddTexture(this.textureData);
      }));
    }
  }

  private void UnInit()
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
    if ((Object) this.textureData.value != (Object) null)
      ResourceManager.UnloadAsset((object) this.textureData.value);
    Singleton<VolumeManager>.instance.RemoveTexture(this.textureData);
    this.textureData = (PriorityTexture) null;
  }
}
