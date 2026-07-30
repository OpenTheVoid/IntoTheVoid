// Decompiled with JetBrains decompiler
// Type: Protos.SetNodeHiddenResponse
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

public sealed class SetNodeHiddenResponse : 
  IMessage<SetNodeHiddenResponse>,
  IMessage,
  IEquatable<SetNodeHiddenResponse>,
  IDeepCloneable<SetNodeHiddenResponse>
{
  private static readonly MessageParser<SetNodeHiddenResponse> _parser = new MessageParser<SetNodeHiddenResponse>((Func<SetNodeHiddenResponse>) (() => new SetNodeHiddenResponse()));
  private UnknownFieldSet _unknownFields;
  public const int NodeInfosFieldNumber = 1;
  private static readonly FieldCodec<NodeInfo> _repeated_nodeInfos_codec = FieldCodec.ForMessage<NodeInfo>(10U, NodeInfo.Parser);
  private readonly RepeatedField<NodeInfo> nodeInfos_ = new RepeatedField<NodeInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<SetNodeHiddenResponse> Parser => SetNodeHiddenResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetNodeHiddenResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetNodeHiddenResponse()
  {
  }

  [DebuggerNonUserCode]
  public SetNodeHiddenResponse(SetNodeHiddenResponse other)
    : this()
  {
    this.nodeInfos_ = other.nodeInfos_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetNodeHiddenResponse Clone() => new SetNodeHiddenResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<NodeInfo> NodeInfos => this.nodeInfos_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetNodeHiddenResponse);

  [DebuggerNonUserCode]
  public bool Equals(SetNodeHiddenResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.nodeInfos_.Equals(other.nodeInfos_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.nodeInfos_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.nodeInfos_.WriteTo(output, SetNodeHiddenResponse._repeated_nodeInfos_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.nodeInfos_.CalculateSize(SetNodeHiddenResponse._repeated_nodeInfos_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetNodeHiddenResponse other)
  {
    if (other == null)
      return;
    this.nodeInfos_.Add((IEnumerable<NodeInfo>) other.nodeInfos_);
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
        this.nodeInfos_.AddEntriesFrom(input, SetNodeHiddenResponse._repeated_nodeInfos_codec);
    }
  }
}
