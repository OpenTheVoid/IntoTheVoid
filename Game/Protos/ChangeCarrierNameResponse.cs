// Decompiled with JetBrains decompiler
// Type: Protos.ChangeCarrierNameResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ChangeCarrierNameResponse : 
  IMessage<ChangeCarrierNameResponse>,
  IMessage,
  IEquatable<ChangeCarrierNameResponse>,
  IDeepCloneable<ChangeCarrierNameResponse>
{
  private static readonly MessageParser<ChangeCarrierNameResponse> _parser = new MessageParser<ChangeCarrierNameResponse>((Func<ChangeCarrierNameResponse>) (() => new ChangeCarrierNameResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CarrierSeqIDFieldNumber = 1;
  private int carrierSeqID_;
  public const int ItemTypeFieldNumber = 2;
  private int itemType_;
  public const int GroupIDFieldNumber = 3;
  private int groupID_;
  public const int NameFieldNumber = 4;
  private string name_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<ChangeCarrierNameResponse> Parser
  {
    get => ChangeCarrierNameResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ModReflection.Descriptor.MessageTypes[24];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ChangeCarrierNameResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ChangeCarrierNameResponse()
  {
  }

  [DebuggerNonUserCode]
  public ChangeCarrierNameResponse(ChangeCarrierNameResponse other)
    : this()
  {
    this.carrierSeqID_ = other.carrierSeqID_;
    this.itemType_ = other.itemType_;
    this.groupID_ = other.groupID_;
    this.name_ = other.name_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ChangeCarrierNameResponse Clone() => new ChangeCarrierNameResponse(this);

  [DebuggerNonUserCode]
  public int CarrierSeqID
  {
    get => this.carrierSeqID_;
    set => this.carrierSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemType
  {
    get => this.itemType_;
    set => this.itemType_ = value;
  }

  [DebuggerNonUserCode]
  public int GroupID
  {
    get => this.groupID_;
    set => this.groupID_ = value;
  }

  [DebuggerNonUserCode]
  public string Name
  {
    get => this.name_;
    set => this.name_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ChangeCarrierNameResponse);

  [DebuggerNonUserCode]
  public bool Equals(ChangeCarrierNameResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CarrierSeqID == other.CarrierSeqID && this.ItemType == other.ItemType && this.GroupID == other.GroupID && !(this.Name != other.Name) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.CarrierSeqID != 0)
    {
      int num2 = hashCode1;
      num1 = this.CarrierSeqID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.ItemType != 0)
    {
      int num3 = hashCode1;
      num1 = this.ItemType;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.GroupID != 0)
    {
      int num4 = hashCode1;
      num1 = this.GroupID;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.Name.Length != 0)
      hashCode1 ^= this.Name.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CarrierSeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CarrierSeqID);
    }
    if (this.ItemType != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ItemType);
    }
    if (this.GroupID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.GroupID);
    }
    if (this.Name.Length != 0)
    {
      output.WriteRawTag((byte) 34);
      output.WriteString(this.Name);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.CarrierSeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CarrierSeqID);
    if (this.ItemType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemType);
    if (this.GroupID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.GroupID);
    if (this.Name.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Name);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ChangeCarrierNameResponse other)
  {
    if (other == null)
      return;
    if (other.CarrierSeqID != 0)
      this.CarrierSeqID = other.CarrierSeqID;
    if (other.ItemType != 0)
      this.ItemType = other.ItemType;
    if (other.GroupID != 0)
      this.GroupID = other.GroupID;
    if (other.Name.Length != 0)
      this.Name = other.Name;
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
          this.CarrierSeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ItemType = input.ReadInt32();
          continue;
        case 24:
          this.GroupID = input.ReadInt32();
          continue;
        case 34:
          this.Name = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
