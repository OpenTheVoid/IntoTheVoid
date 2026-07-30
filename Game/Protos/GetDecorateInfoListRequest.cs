// Decompiled with JetBrains decompiler
// Type: Protos.GetDecorateInfoListRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetDecorateInfoListRequest : 
  IMessage<GetDecorateInfoListRequest>,
  IMessage,
  IEquatable<GetDecorateInfoListRequest>,
  IDeepCloneable<GetDecorateInfoListRequest>
{
  private static readonly MessageParser<GetDecorateInfoListRequest> _parser = new MessageParser<GetDecorateInfoListRequest>((Func<GetDecorateInfoListRequest>) (() => new GetDecorateInfoListRequest()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<GetDecorateInfoListRequest> Parser
  {
    get => GetDecorateInfoListRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => DecorateReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetDecorateInfoListRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetDecorateInfoListRequest()
  {
  }

  [DebuggerNonUserCode]
  public GetDecorateInfoListRequest(GetDecorateInfoListRequest other)
    : this()
  {
    this.uID_ = other.uID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetDecorateInfoListRequest Clone() => new GetDecorateInfoListRequest(this);

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetDecorateInfoListRequest);

  [DebuggerNonUserCode]
  public bool Equals(GetDecorateInfoListRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.UID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.UID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.UID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetDecorateInfoListRequest other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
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
        this.UID = input.ReadString();
    }
  }
}
