// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.Accordion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (HorizontalOrVerticalLayoutGroup), typeof (ContentSizeFitter), typeof (ToggleGroup))]
[AddComponentMenu("UI/Extensions/Accordion/Accordion Group")]
public class Accordion : MonoBehaviour
{
  private bool m_expandVertical = true;
  [SerializeField]
  private Accordion.Transition m_Transition;
  [SerializeField]
  private float m_TransitionDuration = 0.3f;

  [HideInInspector]
  public bool ExpandVerticval => this.m_expandVertical;

  public Accordion.Transition transition
  {
    get => this.m_Transition;
    set => this.m_Transition = value;
  }

  public float transitionDuration
  {
    get => this.m_TransitionDuration;
    set => this.m_TransitionDuration = value;
  }

  private void Awake()
  {
    this.m_expandVertical = !(bool) (Object) this.GetComponent<HorizontalLayoutGroup>();
    this.GetComponent<ToggleGroup>();
  }

  public enum Transition
  {
    Instant,
    Tween,
  }
}
