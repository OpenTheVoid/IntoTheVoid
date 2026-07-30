// Decompiled with JetBrains decompiler
// Type: Protos.GetFurnitureListRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetFurnitureListRequest : 
  IMessage<GetFurnitureListRequest>,
  IMessage,
  IEquatable<GetFurnitureListRequest>,
  IDeepCloneable<GetFurnitureListRequest>
{
  private static readonly MessageParser<GetFurnitureListRequest> _parser = new MessageParser<GetFurnitureListRequest>((Func<GetFurnitureListRequest>) (() => new GetFurnitureListRequest()));
  private UnknownFieldSet _unknownFields;
  public const int TypeFieldNumber = 1;
  private int type_;
  public const int UIDFieldNumber = 2;
  private string uID_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<GetFurnitureListRequest> Parser => GetFurnitureListRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FurnitureReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetFurnitureListRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetFurnitureListRequest()
  {
  }

  [DebuggerNonUserCode]
  public GetFurnitureListRequest(GetFurnitureListRequest other)
    : this()
  {
    this.type_ = other.type_;
    this.uID_ = other.uID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetFurnitureListRequest Clone() => new GetFurnitureListRequest(this);

  [DebuggerNonUserCode]
  public int Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetFurnitureListRequest);

  [DebuggerNonUserCode]
  public bool Equals(GetFurnitureListRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Type == other.Type && !(this.UID != other.UID) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Type != 0)
      hashCode ^= this.Type.GetHashCode();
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
    if (this.Type != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Type);
    }
    if (this.UID.Length != 0)
    {
      output.WriteRawTag((byte) 18);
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
    if (this.Type != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Type);
    if (this.UID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetFurnitureListRequest other)
  {
    if (other == null)
      return;
    if (other.Type != 0)
      this.Type = other.Type;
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
      switch (num)
      {
        case 8:
          this.Type = input.ReadInt32();
          continue;
        case 18:
          this.UID = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
