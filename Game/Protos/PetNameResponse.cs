// Decompiled with JetBrains decompiler
// Type: Protos.PetNameResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PetNameResponse : 
  IMessage<PetNameResponse>,
  IMessage,
  IEquatable<PetNameResponse>,
  IDeepCloneable<PetNameResponse>
{
  private static readonly MessageParser<PetNameResponse> _parser = new MessageParser<PetNameResponse>((Func<PetNameResponse>) (() => new PetNameResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PetSeqIDFieldNumber = 1;
  private int petSeqID_;
  public const int PetNameFieldNumber = 2;
  private string petName_ = "";
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<PetNameResponse> Parser => PetNameResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PetReflection.Descriptor.MessageTypes[19];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PetNameResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public PetNameResponse()
  {
  }

  [DebuggerNonUserCode]
  public PetNameResponse(PetNameResponse other)
    : this()
  {
    this.petSeqID_ = other.petSeqID_;
    this.petName_ = other.petName_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PetNameResponse Clone() => new PetNameResponse(this);

  [DebuggerNonUserCode]
  public int PetSeqID
  {
    get => this.petSeqID_;
    set => this.petSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public string PetName
  {
    get => this.petName_;
    set => this.petName_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PetNameResponse);

  [DebuggerNonUserCode]
  public bool Equals(PetNameResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.PetSeqID == other.PetSeqID && !(this.PetName != other.PetName) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.PetSeqID != 0)
      hashCode ^= this.PetSeqID.GetHashCode();
    if (this.PetName.Length != 0)
      hashCode ^= this.PetName.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.PetSeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.PetSeqID);
    }
    if (this.PetName.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.PetName);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.PetSeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PetSeqID);
    if (this.PetName.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.PetName);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PetNameResponse other)
  {
    if (other == null)
      return;
    if (other.PetSeqID != 0)
      this.PetSeqID = other.PetSeqID;
    if (other.PetName.Length != 0)
      this.PetName = other.PetName;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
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
          this.PetSeqID = input.ReadInt32();
          continue;
        case 18:
          this.PetName = input.ReadString();
          continue;
        case 26:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
