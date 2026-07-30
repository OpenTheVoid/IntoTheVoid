// Decompiled with JetBrains decompiler
// Type: Protos.FrameColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class FrameColor : 
  IMessage<FrameColor>,
  IMessage,
  IEquatable<FrameColor>,
  IDeepCloneable<FrameColor>
{
  private static readonly MessageParser<FrameColor> _parser = new MessageParser<FrameColor>((Func<FrameColor>) (() => new FrameColor()));
  private UnknownFieldSet _unknownFields;
  public const int CurrentColorFieldNumber = 1;
  private string currentColor_ = "";
  public const int RecentColorsFieldNumber = 2;
  private static readonly FieldCodec<string> _repeated_recentColors_codec = FieldCodec.ForString(18U);
  private readonly RepeatedField<string> recentColors_ = new RepeatedField<string>();
  public const int GreatColorFieldNumber = 3;
  private int greatColor_;

  [DebuggerNonUserCode]
  public static MessageParser<FrameColor> Parser => FrameColor._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[109];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => FrameColor.Descriptor;
  }

  [DebuggerNonUserCode]
  public FrameColor()
  {
  }

  [DebuggerNonUserCode]
  public FrameColor(FrameColor other)
    : this()
  {
    this.currentColor_ = other.currentColor_;
    this.recentColors_ = other.recentColors_.Clone();
    this.greatColor_ = other.greatColor_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public FrameColor Clone() => new FrameColor(this);

  [DebuggerNonUserCode]
  public string CurrentColor
  {
    get => this.currentColor_;
    set => this.currentColor_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public RepeatedField<string> RecentColors => this.recentColors_;

  [DebuggerNonUserCode]
  public int GreatColor
  {
    get => this.greatColor_;
    set => this.greatColor_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as FrameColor);

  [DebuggerNonUserCode]
  public bool Equals(FrameColor other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.CurrentColor != other.CurrentColor) && this.recentColors_.Equals(other.recentColors_) && this.GreatColor == other.GreatColor && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.CurrentColor.Length != 0)
      num ^= this.CurrentColor.GetHashCode();
    int hashCode = num ^ this.recentColors_.GetHashCode();
    if (this.GreatColor != 0)
      hashCode ^= this.GreatColor.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CurrentColor.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.CurrentColor);
    }
    this.recentColors_.WriteTo(output, FrameColor._repeated_recentColors_codec);
    if (this.GreatColor != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.GreatColor);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.CurrentColor.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.CurrentColor);
    int size = num + this.recentColors_.CalculateSize(FrameColor._repeated_recentColors_codec);
    if (this.GreatColor != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.GreatColor);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(FrameColor other)
  {
    if (other == null)
      return;
    if (other.CurrentColor.Length != 0)
      this.CurrentColor = other.CurrentColor;
    this.recentColors_.Add((IEnumerable<string>) other.recentColors_);
    if (other.GreatColor != 0)
      this.GreatColor = other.GreatColor;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 10:
          this.CurrentColor = input.ReadString();
          continue;
        case 18:
          this.recentColors_.AddEntriesFrom(input, FrameColor._repeated_recentColors_codec);
          continue;
        case 24:
          this.GreatColor = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
