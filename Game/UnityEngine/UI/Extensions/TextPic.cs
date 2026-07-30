// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.TextPic
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/TextPic")]
[ExecuteInEditMode]
public class TextPic : 
  UnityEngine.UI.Text,
  IPointerClickHandler,
  IEventSystemHandler,
  IPointerExitHandler,
  IPointerEnterHandler,
  ISelectHandler
{
  public TextPic.IconName[] inspectorIconList;
  [Tooltip("Global scaling factor for all images")]
  public float ImageScalingFactor = 1f;
  public string hyperlinkColor = "blue";
  public Vector2 imageOffset = Vector2.zero;
  public bool isCreating_m_HrefInfos = true;
  [SerializeField]
  private TextPic.HrefClickEvent m_OnHrefClick = new TextPic.HrefClickEvent();
  private readonly List<Image> m_ImagesPool = new List<Image>();
  private readonly List<GameObject> culled_ImagesPool = new List<GameObject>();
  private bool clearImages;
  private UnityEngine.Object thisLock = new UnityEngine.Object();
  private readonly List<int> m_ImagesVertexIndex = new List<int>();
  private static readonly Regex s_Regex = new Regex("<quad name=(.+?) size=(\\d*\\.?\\d+%?) width=(\\d*\\.?\\d+%?) />", RegexOptions.Singleline);
  private static readonly Regex s_HrefRegex = new Regex("<a href=([^>\\n\\s]+)>(.*?)(</a>)", RegexOptions.Singleline);
  private string fixedString;
  private bool updateQuad;
  private string m_OutputText;
  private Button button;
  private bool selected;
  private List<Vector2> positions = new List<Vector2>();
  private string previousText = "";
  private readonly List<TextPic.HrefInfo> m_HrefInfos = new List<TextPic.HrefInfo>();
  private static readonly StringBuilder s_TextBuilder = new StringBuilder();
  private MatchCollection matches;
  private MatchCollection href_matches;
  private MatchCollection removeCharacters;
  private int picIndex;
  private int vertIndex;
  private bool usesNewRendering;
  private static readonly Regex remove_Regex = new Regex("<b>|</b>|<i>|</i>|<size=.*?>|</size>|<color=.*?>|</color>|<material=.*?>|</material>|<quad name=(.+?) size=(\\d*\\.?\\d+%?) width=(\\d*\\.?\\d+%?) />|<a href=([^>\\n\\s]+)>|</a>|\\s", RegexOptions.Singleline);
  private List<int> indexes = new List<int>();
  private int charactersRemoved;
  private int startCharactersRemoved;
  private int endCharactersRemoved;
  private int count;
  private int indexText;
  private string originalText;
  private UIVertex vert;
  private Vector2 lp;

  public TextPic.HrefClickEvent onHrefClick
  {
    get => this.m_OnHrefClick;
    set => this.m_OnHrefClick = value;
  }

  public bool Selected
  {
    get => this.selected;
    set => this.selected = value;
  }

  public void ResetIconList()
  {
    this.Reset_m_HrefInfos();
    base.Start();
  }

  protected void UpdateQuadImage()
  {
    this.m_OutputText = this.GetOutputText();
    this.matches = TextPic.s_Regex.Matches(this.m_OutputText);
    if (this.matches != null && this.matches.Count > 0)
    {
      for (int index1 = 0; index1 < this.matches.Count; ++index1)
      {
        this.m_ImagesPool.RemoveAll((Predicate<Image>) (image => (UnityEngine.Object) image == (UnityEngine.Object) null));
        if (this.m_ImagesPool.Count == 0)
          this.GetComponentsInChildren<Image>(true, this.m_ImagesPool);
        if (this.matches.Count > this.m_ImagesPool.Count)
        {
          GameObject image = DefaultControls.CreateImage(new DefaultControls.Resources());
          image.layer = this.gameObject.layer;
          RectTransform transform = image.transform as RectTransform;
          if ((bool) (UnityEngine.Object) transform)
          {
            transform.SetParent((Transform) this.rectTransform);
            transform.anchoredPosition3D = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
          }
          this.m_ImagesPool.Add(image.GetComponent<Image>());
        }
        string str = this.matches[index1].Groups[1].Value;
        Image image1 = this.m_ImagesPool[index1];
        Vector2 vector2 = Vector2.zero;
        if (((UnityEngine.Object) image1.sprite == (UnityEngine.Object) null || image1.sprite.name != str) && this.inspectorIconList != null && this.inspectorIconList.Length != 0)
        {
          for (int index2 = 0; index2 < this.inspectorIconList.Length; ++index2)
          {
            if (this.inspectorIconList[index2].name == str)
            {
              image1.sprite = this.inspectorIconList[index2].sprite;
              image1.preserveAspect = true;
              image1.rectTransform.sizeDelta = new Vector2((float) this.fontSize * this.ImageScalingFactor * this.inspectorIconList[index2].scale.x, (float) this.fontSize * this.ImageScalingFactor * this.inspectorIconList[index2].scale.y);
              vector2 = this.inspectorIconList[index2].offset;
              break;
            }
          }
        }
        image1.enabled = true;
        if (this.positions.Count > 0 && index1 < this.positions.Count)
          image1.rectTransform.anchoredPosition = (this.positions[index1] += vector2);
      }
    }
    else
    {
      for (int index = this.m_ImagesPool.Count - 1; index > 0; --index)
      {
        if ((bool) (UnityEngine.Object) this.m_ImagesPool[index] && !this.culled_ImagesPool.Contains(this.m_ImagesPool[index].gameObject))
        {
          this.culled_ImagesPool.Add(this.m_ImagesPool[index].gameObject);
          this.m_ImagesPool.Remove(this.m_ImagesPool[index]);
        }
      }
    }
    for (int index = this.m_ImagesPool.Count - 1; index >= this.matches.Count; --index)
    {
      if (index >= 0 && this.m_ImagesPool.Count > 0 && (bool) (UnityEngine.Object) this.m_ImagesPool[index] && !this.culled_ImagesPool.Contains(this.m_ImagesPool[index].gameObject))
      {
        this.culled_ImagesPool.Add(this.m_ImagesPool[index].gameObject);
        this.m_ImagesPool.Remove(this.m_ImagesPool[index]);
      }
    }
    if (this.culled_ImagesPool.Count <= 0)
      return;
    this.clearImages = true;
  }

  private void Reset_m_HrefInfos()
  {
    this.previousText = this.text;
    this.m_HrefInfos.Clear();
    this.isCreating_m_HrefInfos = true;
  }

  protected string GetOutputText()
  {
    TextPic.s_TextBuilder.Length = 0;
    this.indexText = 0;
    this.fixedString = this.text;
    if (this.inspectorIconList != null && this.inspectorIconList.Length != 0)
    {
      for (int index = 0; index < this.inspectorIconList.Length; ++index)
      {
        if (!string.IsNullOrEmpty(this.inspectorIconList[index].name))
          this.fixedString = this.fixedString.Replace(this.inspectorIconList[index].name, $"<quad name={this.inspectorIconList[index].name} size={this.fontSize.ToString()} width=1 />");
      }
    }
    this.count = 0;
    this.href_matches = TextPic.s_HrefRegex.Matches(this.fixedString);
    if (this.href_matches != null && this.href_matches.Count > 0)
    {
      for (int i = 0; i < this.href_matches.Count; ++i)
      {
        TextPic.s_TextBuilder.Append(this.fixedString.Substring(this.indexText, this.href_matches[i].Index - this.indexText));
        TextPic.s_TextBuilder.Append($"<color={this.hyperlinkColor}>");
        Group group = this.href_matches[i].Groups[1];
        if (this.isCreating_m_HrefInfos)
          this.m_HrefInfos.Add(new TextPic.HrefInfo()
          {
            startIndex = this.usesNewRendering ? TextPic.s_TextBuilder.Length : TextPic.s_TextBuilder.Length * 4,
            endIndex = this.usesNewRendering ? TextPic.s_TextBuilder.Length + this.href_matches[i].Groups[2].Length - 1 : (TextPic.s_TextBuilder.Length + this.href_matches[i].Groups[2].Length - 1) * 4 + 3,
            name = group.Value
          });
        else if (this.count <= this.m_HrefInfos.Count - 1)
        {
          this.m_HrefInfos[this.count].startIndex = this.usesNewRendering ? TextPic.s_TextBuilder.Length : TextPic.s_TextBuilder.Length * 4;
          this.m_HrefInfos[this.count].endIndex = this.usesNewRendering ? TextPic.s_TextBuilder.Length + this.href_matches[i].Groups[2].Length - 1 : (TextPic.s_TextBuilder.Length + this.href_matches[i].Groups[2].Length - 1) * 4 + 3;
          ++this.count;
        }
        TextPic.s_TextBuilder.Append(this.href_matches[i].Groups[2].Value);
        TextPic.s_TextBuilder.Append("</color>");
        this.indexText = this.href_matches[i].Index + this.href_matches[i].Length;
      }
    }
    if (this.isCreating_m_HrefInfos)
      this.isCreating_m_HrefInfos = false;
    TextPic.s_TextBuilder.Append(this.fixedString.Substring(this.indexText, this.fixedString.Length - this.indexText));
    this.m_OutputText = TextPic.s_TextBuilder.ToString();
    this.m_ImagesVertexIndex.Clear();
    this.matches = TextPic.s_Regex.Matches(this.m_OutputText);
    this.href_matches = TextPic.s_HrefRegex.Matches(this.m_OutputText);
    this.indexes.Clear();
    for (int i = 0; i < this.matches.Count; ++i)
      this.indexes.Add(this.matches[i].Index);
    if (this.matches != null && this.matches.Count > 0)
    {
      for (int i1 = 0; i1 < this.matches.Count; ++i1)
      {
        this.picIndex = this.matches[i1].Index;
        if (this.usesNewRendering)
        {
          this.charactersRemoved = 0;
          this.removeCharacters = TextPic.remove_Regex.Matches(this.m_OutputText);
          for (int i2 = 0; i2 < this.removeCharacters.Count; ++i2)
          {
            if (this.removeCharacters[i2].Index < this.picIndex && !this.indexes.Contains(this.removeCharacters[i2].Index))
              this.charactersRemoved += this.removeCharacters[i2].Length;
          }
          for (int i3 = 0; i3 < i1; ++i3)
            this.charactersRemoved += this.matches[i3].Length - 1;
          this.picIndex -= this.charactersRemoved;
        }
        this.vertIndex = this.picIndex * 4 + 3;
        this.m_ImagesVertexIndex.Add(this.vertIndex);
      }
    }
    if (this.usesNewRendering && this.m_HrefInfos != null && this.m_HrefInfos.Count > 0)
    {
      for (int index = 0; index < this.m_HrefInfos.Count; ++index)
      {
        this.startCharactersRemoved = 0;
        this.endCharactersRemoved = 0;
        this.removeCharacters = TextPic.remove_Regex.Matches(this.m_OutputText);
        for (int i = 0; i < this.removeCharacters.Count; ++i)
        {
          if (this.removeCharacters[i].Index < this.m_HrefInfos[index].startIndex && !this.indexes.Contains(this.removeCharacters[i].Index))
            this.startCharactersRemoved += this.removeCharacters[i].Length;
          else if (this.removeCharacters[i].Index < this.m_HrefInfos[index].startIndex && this.indexes.Contains(this.removeCharacters[i].Index))
            this.startCharactersRemoved += this.removeCharacters[i].Length - 1;
          if (this.removeCharacters[i].Index < this.m_HrefInfos[index].endIndex && !this.indexes.Contains(this.removeCharacters[i].Index))
            this.endCharactersRemoved += this.removeCharacters[i].Length;
          else if (this.removeCharacters[i].Index < this.m_HrefInfos[index].endIndex && this.indexes.Contains(this.removeCharacters[i].Index))
            this.endCharactersRemoved += this.removeCharacters[i].Length - 1;
        }
        this.m_HrefInfos[index].startIndex -= this.startCharactersRemoved;
        this.m_HrefInfos[index].startIndex *= 4;
        this.m_HrefInfos[index].endIndex -= this.endCharactersRemoved;
        this.m_HrefInfos[index].endIndex = this.m_HrefInfos[index].endIndex * 4 + 3;
      }
    }
    return this.m_OutputText;
  }

  public virtual void OnHrefClick(string hrefName) => Application.OpenURL(hrefName);

  protected override void OnPopulateMesh(VertexHelper toFill)
  {
    this.originalText = this.m_Text;
    this.m_Text = this.GetOutputText();
    base.OnPopulateMesh(toFill);
    this.m_DisableFontTextureRebuiltCallback = true;
    this.m_Text = this.originalText;
    this.positions.Clear();
    this.vert = new UIVertex();
    for (int index1 = 0; index1 < this.m_ImagesVertexIndex.Count; ++index1)
    {
      int i1 = this.m_ImagesVertexIndex[index1];
      if (i1 < toFill.currentVertCount)
      {
        toFill.PopulateUIVertex(ref this.vert, i1);
        this.positions.Add(new Vector2(this.vert.position.x + (float) (this.fontSize / 2), this.vert.position.y + (float) (this.fontSize / 2)) + this.imageOffset);
        toFill.PopulateUIVertex(ref this.vert, i1 - 3);
        Vector3 position = this.vert.position;
        int i2 = i1;
        for (int index2 = i1 - 3; i2 > index2; --i2)
        {
          toFill.PopulateUIVertex(ref this.vert, i1);
          this.vert.position = position;
          toFill.SetUIVertex(this.vert, i2);
        }
      }
    }
    for (int index = 0; index < this.m_HrefInfos.Count; ++index)
    {
      this.m_HrefInfos[index].boxes.Clear();
      if (this.m_HrefInfos[index].startIndex < toFill.currentVertCount)
      {
        toFill.PopulateUIVertex(ref this.vert, this.m_HrefInfos[index].startIndex);
        Bounds bounds = new Bounds(this.vert.position, Vector3.zero);
        int startIndex = this.m_HrefInfos[index].startIndex;
        for (int endIndex = this.m_HrefInfos[index].endIndex; startIndex < endIndex && startIndex < toFill.currentVertCount; ++startIndex)
        {
          toFill.PopulateUIVertex(ref this.vert, startIndex);
          Vector3 position = this.vert.position;
          if ((double) position.x < (double) bounds.min.x)
          {
            this.m_HrefInfos[index].boxes.Add(new Rect((Vector2) bounds.min, (Vector2) bounds.size));
            bounds = new Bounds(position, Vector3.zero);
          }
          else
            bounds.Encapsulate(position);
        }
        this.m_HrefInfos[index].boxes.Add(new Rect((Vector2) bounds.min, (Vector2) bounds.size));
      }
    }
    this.updateQuad = true;
    this.m_DisableFontTextureRebuiltCallback = false;
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    RectTransformUtility.ScreenPointToLocalPointInRectangle(this.rectTransform, eventData.position, eventData.pressEventCamera, out this.lp);
    for (int index1 = 0; index1 < this.m_HrefInfos.Count; ++index1)
    {
      for (int index2 = 0; index2 < this.m_HrefInfos[index1].boxes.Count; ++index2)
      {
        if (this.m_HrefInfos[index1].boxes[index2].Contains(this.lp))
        {
          this.m_OnHrefClick.Invoke(this.m_HrefInfos[index1].name);
          return;
        }
      }
    }
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    this.selected = true;
    if (this.m_ImagesPool.Count < 1)
      return;
    for (int index = 0; index < this.m_ImagesPool.Count; ++index)
    {
      if ((UnityEngine.Object) this.button != (UnityEngine.Object) null && this.button.isActiveAndEnabled)
        this.m_ImagesPool[index].color = this.button.colors.highlightedColor;
    }
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    this.selected = false;
    if (this.m_ImagesPool.Count < 1)
      return;
    for (int index = 0; index < this.m_ImagesPool.Count; ++index)
    {
      if ((UnityEngine.Object) this.button != (UnityEngine.Object) null && this.button.isActiveAndEnabled)
        this.m_ImagesPool[index].color = this.button.colors.normalColor;
      else
        this.m_ImagesPool[index].color = this.color;
    }
  }

  public void OnSelect(BaseEventData eventData)
  {
    this.selected = true;
    if (this.m_ImagesPool.Count < 1)
      return;
    for (int index = 0; index < this.m_ImagesPool.Count; ++index)
    {
      if ((UnityEngine.Object) this.button != (UnityEngine.Object) null && this.button.isActiveAndEnabled)
        this.m_ImagesPool[index].color = this.button.colors.highlightedColor;
    }
  }

  public void OnDeselect(BaseEventData eventData)
  {
    this.selected = false;
    if (this.m_ImagesPool.Count < 1)
      return;
    for (int index = 0; index < this.m_ImagesPool.Count; ++index)
    {
      if ((UnityEngine.Object) this.button != (UnityEngine.Object) null && this.button.isActiveAndEnabled)
        this.m_ImagesPool[index].color = this.button.colors.normalColor;
    }
  }

  public override void SetVerticesDirty()
  {
    base.SetVerticesDirty();
    this.updateQuad = true;
  }

  protected override void OnEnable()
  {
    this.usesNewRendering = false;
    if (Application.unityVersion.StartsWith("2019.1."))
    {
      if (!char.IsDigit(Application.unityVersion[8]))
      {
        if (Convert.ToInt32(Application.unityVersion[7].ToString()) > 4)
          this.usesNewRendering = true;
      }
      else
        this.usesNewRendering = true;
    }
    else
      this.usesNewRendering = true;
    base.OnEnable();
    this.supportRichText = true;
    this.alignByGeometry = true;
    if (this.m_ImagesPool.Count >= 1)
    {
      for (int index = 0; index < this.m_ImagesPool.Count; ++index)
      {
        if ((UnityEngine.Object) this.m_ImagesPool[index] != (UnityEngine.Object) null)
          this.m_ImagesPool[index].enabled = true;
      }
    }
    this.updateQuad = true;
    this.onHrefClick.AddListener(new UnityAction<string>(this.OnHrefClick));
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    if (this.m_ImagesPool.Count >= 1)
    {
      for (int index = 0; index < this.m_ImagesPool.Count; ++index)
      {
        if ((UnityEngine.Object) this.m_ImagesPool[index] != (UnityEngine.Object) null)
          this.m_ImagesPool[index].enabled = false;
      }
    }
    this.onHrefClick.RemoveListener(new UnityAction<string>(this.OnHrefClick));
  }

  private new void Start()
  {
    this.button = this.GetComponent<Button>();
    this.ResetIconList();
  }

  private void LateUpdate()
  {
    if (this.previousText != this.text)
    {
      this.Reset_m_HrefInfos();
      this.updateQuad = true;
    }
    lock (this.thisLock)
    {
      if (this.updateQuad)
      {
        this.UpdateQuadImage();
        this.updateQuad = false;
      }
      if (!this.clearImages)
        return;
      for (int index = 0; index < this.culled_ImagesPool.Count; ++index)
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.culled_ImagesPool[index]);
      this.culled_ImagesPool.Clear();
      this.clearImages = false;
    }
  }

  [Serializable]
  public struct IconName
  {
    public string name;
    public Sprite sprite;
    public Vector2 offset;
    public Vector2 scale;
  }

  [Serializable]
  public class HrefClickEvent : UnityEvent<string>
  {
  }

  [Serializable]
  public class HrefInfo
  {
    public int startIndex;
    public int endIndex;
    public string name;
    public readonly List<Rect> boxes = new List<Rect>();
  }
}
