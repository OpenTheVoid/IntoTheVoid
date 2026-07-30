// Decompiled with JetBrains decompiler
// Type: Protos.ScienceTreeInfoResponse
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

public sealed class ScienceTreeInfoResponse : 
  IMessage<ScienceTreeInfoResponse>,
  IMessage,
  IEquatable<ScienceTreeInfoResponse>,
  IDeepCloneable<ScienceTreeInfoResponse>
{
  private static readonly MessageParser<ScienceTreeInfoResponse> _parser = new MessageParser<ScienceTreeInfoResponse>((Func<ScienceTreeInfoResponse>) (() => new ScienceTreeInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ActiveNodesFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_activeNodes_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> activeNodes_ = new RepeatedField<int>();
  public const int UsefulNodesFieldNumber = 2;
  private static readonly FieldCodec<ScienceTreeNode> _repeated_usefulNodes_codec = FieldCodec.ForMessage<ScienceTreeNode>(18U, ScienceTreeNode.Parser);
  private readonly RepeatedField<ScienceTreeNode> usefulNodes_ = new RepeatedField<ScienceTreeNode>();

  [DebuggerNonUserCode]
  public static MessageParser<ScienceTreeInfoResponse> Parser => ScienceTreeInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ScienceReflection.Descriptor.MessageTypes[15];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ScienceTreeInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ScienceTreeInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public ScienceTreeInfoResponse(ScienceTreeInfoResponse other)
    : this()
  {
    this.activeNodes_ = other.activeNodes_.Clone();
    this.usefulNodes_ = other.usefulNodes_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ScienceTreeInfoResponse Clone() => new ScienceTreeInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> ActiveNodes => this.activeNodes_;

  [DebuggerNonUserCode]
  public RepeatedField<ScienceTreeNode> UsefulNodes => this.usefulNodes_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ScienceTreeInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(ScienceTreeInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.activeNodes_.Equals(other.activeNodes_) && this.usefulNodes_.Equals(other.usefulNodes_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.activeNodes_.GetHashCode() ^ this.usefulNodes_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.activeNodes_.WriteTo(output, ScienceTreeInfoResponse._repeated_activeNodes_codec);
    this.usefulNodes_.WriteTo(output, ScienceTreeInfoResponse._repeated_usefulNodes_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.activeNodes_.CalculateSize(ScienceTreeInfoResponse._repeated_activeNodes_codec) + this.usefulNodes_.CalculateSize(ScienceTreeInfoResponse._repeated_usefulNodes_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ScienceTreeInfoResponse other)
  {
    if (other == null)
      return;
    this.activeNodes_.Add((IEnumerable<int>) other.activeNodes_);
    this.usefulNodes_.Add((IEnumerable<ScienceTreeNode>) other.usefulNodes_);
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
        case 8:
        case 10:
          this.activeNodes_.AddEntriesFrom(input, ScienceTreeInfoResponse._repeated_activeNodes_codec);
          continue;
        case 18:
          this.usefulNodes_.AddEntriesFrom(input, ScienceTreeInfoResponse._repeated_usefulNodes_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
