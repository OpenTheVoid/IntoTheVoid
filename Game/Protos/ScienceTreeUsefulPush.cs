// Decompiled with JetBrains decompiler
// Type: Protos.ScienceTreeUsefulPush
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

public sealed class ScienceTreeUsefulPush : 
  IMessage<ScienceTreeUsefulPush>,
  IMessage,
  IEquatable<ScienceTreeUsefulPush>,
  IDeepCloneable<ScienceTreeUsefulPush>
{
  private static readonly MessageParser<ScienceTreeUsefulPush> _parser = new MessageParser<ScienceTreeUsefulPush>((Func<ScienceTreeUsefulPush>) (() => new ScienceTreeUsefulPush()));
  private UnknownFieldSet _unknownFields;
  public const int UpdateNodesFieldNumber = 1;
  private static readonly FieldCodec<ScienceTreeNode> _repeated_updateNodes_codec = FieldCodec.ForMessage<ScienceTreeNode>(10U, ScienceTreeNode.Parser);
  private readonly RepeatedField<ScienceTreeNode> updateNodes_ = new RepeatedField<ScienceTreeNode>();

  [DebuggerNonUserCode]
  public static MessageParser<ScienceTreeUsefulPush> Parser => ScienceTreeUsefulPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ScienceReflection.Descriptor.MessageTypes[18];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ScienceTreeUsefulPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public ScienceTreeUsefulPush()
  {
  }

  [DebuggerNonUserCode]
  public ScienceTreeUsefulPush(ScienceTreeUsefulPush other)
    : this()
  {
    this.updateNodes_ = other.updateNodes_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ScienceTreeUsefulPush Clone() => new ScienceTreeUsefulPush(this);

  [DebuggerNonUserCode]
  public RepeatedField<ScienceTreeNode> UpdateNodes => this.updateNodes_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ScienceTreeUsefulPush);

  [DebuggerNonUserCode]
  public bool Equals(ScienceTreeUsefulPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.updateNodes_.Equals(other.updateNodes_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.updateNodes_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.updateNodes_.WriteTo(output, ScienceTreeUsefulPush._repeated_updateNodes_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.updateNodes_.CalculateSize(ScienceTreeUsefulPush._repeated_updateNodes_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ScienceTreeUsefulPush other)
  {
    if (other == null)
      return;
    this.updateNodes_.Add((IEnumerable<ScienceTreeNode>) other.updateNodes_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.updateNodes_.AddEntriesFrom(input, ScienceTreeUsefulPush._repeated_updateNodes_codec);
    }
  }
}
