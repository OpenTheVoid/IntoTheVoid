// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SpriteAttacher
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Spine.Unity.Modules.AttachmentTools;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class SpriteAttacher : MonoBehaviour
{
  public const string DefaultPMAShader = "Spine/Skeleton";
  public const string DefaultStraightAlphaShader = "Sprites/Default";
  public bool attachOnStart = true;
  public bool overrideAnimation = true;
  public Sprite sprite;
  [SpineSlot("", "", false, true, false)]
  public string slot;
  private RegionAttachment attachment;
  private Spine.Slot spineSlot;
  private bool applyPMA;
  private static Dictionary<Texture, AtlasPage> atlasPageCache;

  private static AtlasPage GetPageFor(Texture texture, Shader shader)
  {
    if (SpriteAttacher.atlasPageCache == null)
      SpriteAttacher.atlasPageCache = new Dictionary<Texture, AtlasPage>();
    AtlasPage spineAtlasPage;
    SpriteAttacher.atlasPageCache.TryGetValue(texture, out spineAtlasPage);
    if (spineAtlasPage == null)
    {
      spineAtlasPage = new Material(shader).ToSpineAtlasPage();
      SpriteAttacher.atlasPageCache[texture] = spineAtlasPage;
    }
    return spineAtlasPage;
  }

  private void Start()
  {
    this.Initialize(false);
    if (!this.attachOnStart)
      return;
    this.Attach();
  }

  private void AnimationOverrideSpriteAttach(ISkeletonAnimation animated)
  {
    if (!this.overrideAnimation || !this.isActiveAndEnabled)
      return;
    this.Attach();
  }

  public void Initialize(bool overwrite = true)
  {
    if (!overwrite && this.attachment != null)
      return;
    ISkeletonComponent component = this.GetComponent<ISkeletonComponent>();
    SkeletonRenderer skeletonRenderer = component as SkeletonRenderer;
    if ((Object) skeletonRenderer != (Object) null)
    {
      this.applyPMA = skeletonRenderer.pmaVertexColors;
    }
    else
    {
      SkeletonGraphic skeletonGraphic = component as SkeletonGraphic;
      if ((Object) skeletonGraphic != (Object) null)
        this.applyPMA = skeletonGraphic.MeshGenerator.settings.pmaVertexColors;
    }
    if (this.overrideAnimation && component is ISkeletonAnimation skeletonAnimation)
    {
      skeletonAnimation.UpdateComplete -= new UpdateBonesDelegate(this.AnimationOverrideSpriteAttach);
      skeletonAnimation.UpdateComplete += new UpdateBonesDelegate(this.AnimationOverrideSpriteAttach);
    }
    this.spineSlot = this.spineSlot ?? component.Skeleton.FindSlot(this.slot);
    Shader shader = this.applyPMA ? Shader.Find("Spine/Skeleton") : Shader.Find("Sprites/Default");
    this.attachment = this.applyPMA ? this.sprite.ToRegionAttachmentPMAClone(shader) : this.sprite.ToRegionAttachment(SpriteAttacher.GetPageFor((Texture) this.sprite.texture, shader));
  }

  private void OnDestroy()
  {
    ISkeletonAnimation component = this.GetComponent<ISkeletonAnimation>();
    if (component == null)
      return;
    component.UpdateComplete -= new UpdateBonesDelegate(this.AnimationOverrideSpriteAttach);
  }

  public void Attach()
  {
    if (this.spineSlot == null)
      return;
    this.spineSlot.Attachment = (Attachment) this.attachment;
  }
}
