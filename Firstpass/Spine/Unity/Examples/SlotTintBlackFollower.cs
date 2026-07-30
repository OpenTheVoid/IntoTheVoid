// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SlotTintBlackFollower
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class SlotTintBlackFollower : MonoBehaviour
{
  [SpineSlot("", "", false, true, false)]
  [SerializeField]
  protected string slotName;
  [SerializeField]
  protected string colorPropertyName = "_Color";
  [SerializeField]
  protected string blackPropertyName = "_Black";
  public Slot slot;
  private MeshRenderer mr;
  private MaterialPropertyBlock mb;
  private int colorPropertyId;
  private int blackPropertyId;

  private void Start() => this.Initialize(false);

  public void Initialize(bool overwrite)
  {
    if (!overwrite && this.mb != null)
      return;
    this.mb = new MaterialPropertyBlock();
    this.mr = this.GetComponent<MeshRenderer>();
    this.slot = this.GetComponent<ISkeletonComponent>().Skeleton.FindSlot(this.slotName);
    this.colorPropertyId = Shader.PropertyToID(this.colorPropertyName);
    this.blackPropertyId = Shader.PropertyToID(this.blackPropertyName);
  }

  public void Update()
  {
    Slot slot = this.slot;
    if (slot == null)
      return;
    this.mb.SetColor(this.colorPropertyId, slot.GetColor());
    this.mb.SetColor(this.blackPropertyId, slot.GetColorTintBlack());
    this.mr.SetPropertyBlock(this.mb);
  }

  private void OnDisable()
  {
    this.mb.Clear();
    this.mr.SetPropertyBlock(this.mb);
  }
}
