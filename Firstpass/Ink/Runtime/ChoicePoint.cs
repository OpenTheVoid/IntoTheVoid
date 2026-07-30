// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.ChoicePoint
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Runtime;

public class ChoicePoint : Object
{
  private Path _pathOnChoice;

  public Path pathOnChoice
  {
    get
    {
      if (this._pathOnChoice != null && this._pathOnChoice.isRelative)
      {
        Container choiceTarget = this.choiceTarget;
        if ((bool) (Object) choiceTarget)
          this._pathOnChoice = choiceTarget.path;
      }
      return this._pathOnChoice;
    }
    set => this._pathOnChoice = value;
  }

  public Container choiceTarget => this.ResolvePath(this._pathOnChoice).container;

  public string pathStringOnChoice
  {
    get => this.CompactPathString(this.pathOnChoice);
    set => this.pathOnChoice = new Path(value);
  }

  public bool hasCondition { get; set; }

  public bool hasStartContent { get; set; }

  public bool hasChoiceOnlyContent { get; set; }

  public bool onceOnly { get; set; }

  public bool isInvisibleDefault { get; set; }

  public int flags
  {
    get
    {
      int flags = 0;
      if (this.hasCondition)
        flags |= 1;
      if (this.hasStartContent)
        flags |= 2;
      if (this.hasChoiceOnlyContent)
        flags |= 4;
      if (this.isInvisibleDefault)
        flags |= 8;
      if (this.onceOnly)
        flags |= 16 /*0x10*/;
      return flags;
    }
    set
    {
      this.hasCondition = (value & 1) > 0;
      this.hasStartContent = (value & 2) > 0;
      this.hasChoiceOnlyContent = (value & 4) > 0;
      this.isInvisibleDefault = (value & 8) > 0;
      this.onceOnly = (value & 16 /*0x10*/) > 0;
    }
  }

  public ChoicePoint(bool onceOnly) => this.onceOnly = onceOnly;

  public ChoicePoint()
    : this(true)
  {
  }

  public override string ToString()
  {
    int? nullable = this.DebugLineNumberOfPath(this.pathOnChoice);
    string str = this.pathOnChoice.ToString();
    if (nullable.HasValue)
      str = $" line {nullable.ToString()}({str})";
    return "Choice: -> " + str;
  }
}
