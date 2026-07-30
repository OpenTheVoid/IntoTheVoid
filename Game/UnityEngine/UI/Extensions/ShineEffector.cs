// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ShineEffector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[ExecuteInEditMode]
[RequireComponent(typeof (Image))]
[AddComponentMenu("UI/Effects/Extensions/Shining Effect")]
public class ShineEffector : MonoBehaviour
{
  public ShineEffect effector;
  [SerializeField]
  [HideInInspector]
  private GameObject effectRoot;
  [Range(-1f, 1f)]
  public float yOffset = -1f;
  [Range(0.1f, 1f)]
  public float width = 0.5f;
  private RectTransform effectorRect;

  public float YOffset
  {
    get => this.yOffset;
    set
    {
      this.ChangeVal(value);
      this.yOffset = value;
    }
  }

  private void OnEnable()
  {
    if (!((Object) this.effector == (Object) null))
      return;
    GameObject gameObject = new GameObject("effector");
    this.effectRoot = new GameObject("ShineEffect");
    this.effectRoot.transform.SetParent(this.transform);
    this.effectRoot.AddComponent<Image>().sprite = this.gameObject.GetComponent<Image>().sprite;
    this.effectRoot.GetComponent<Image>().type = this.gameObject.GetComponent<Image>().type;
    this.effectRoot.AddComponent<Mask>().showMaskGraphic = false;
    this.effectRoot.transform.localScale = Vector3.one;
    this.effectRoot.GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero;
    this.effectRoot.GetComponent<RectTransform>().anchorMax = Vector2.one;
    this.effectRoot.GetComponent<RectTransform>().anchorMin = Vector2.zero;
    this.effectRoot.GetComponent<RectTransform>().offsetMax = Vector2.zero;
    this.effectRoot.GetComponent<RectTransform>().offsetMin = Vector2.zero;
    this.effectRoot.transform.SetAsFirstSibling();
    gameObject.AddComponent<RectTransform>();
    gameObject.transform.SetParent(this.effectRoot.transform);
    this.effectorRect = gameObject.GetComponent<RectTransform>();
    this.effectorRect.localScale = Vector3.one;
    this.effectorRect.anchoredPosition3D = Vector3.zero;
    this.effectorRect.gameObject.AddComponent<ShineEffect>();
    this.effectorRect.anchorMax = Vector2.one;
    this.effectorRect.anchorMin = Vector2.zero;
    this.effectorRect.Rotate(0.0f, 0.0f, -8f);
    this.effector = gameObject.GetComponent<ShineEffect>();
    this.effectorRect.offsetMax = Vector2.zero;
    this.effectorRect.offsetMin = Vector2.zero;
    this.OnValidate();
  }

  private void OnValidate()
  {
    this.effector.Yoffset = this.yOffset;
    this.effector.Width = this.width;
    if ((double) this.yOffset <= -1.0 || (double) this.yOffset >= 1.0)
    {
      this.effectRoot.SetActive(false);
    }
    else
    {
      if (this.effectRoot.activeSelf)
        return;
      this.effectRoot.SetActive(true);
    }
  }

  private void ChangeVal(float value)
  {
    this.effector.Yoffset = value;
    if ((double) value <= -1.0 || (double) value >= 1.0)
    {
      this.effectRoot.SetActive(false);
    }
    else
    {
      if (this.effectRoot.activeSelf)
        return;
      this.effectRoot.SetActive(true);
    }
  }

  private void OnDestroy()
  {
    if (!Application.isPlaying)
      Object.DestroyImmediate((Object) this.effectRoot);
    else
      Object.Destroy((Object) this.effectRoot);
  }
}
