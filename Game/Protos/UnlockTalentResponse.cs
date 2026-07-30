// Decompiled with JetBrains decompiler
// Type: Protos.UnlockTalentResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class UnlockTalentResponse : 
  IMessage<UnlockTalentResponse>,
  IMessage,
  IEquatable<UnlockTalentResponse>,
  IDeepCloneable<UnlockTalentResponse>
{
  private static readonly MessageParser<UnlockTalentResponse> _parser = new MessageParser<UnlockTalentResponse>((Func<UnlockTalentResponse>) (() => new UnlockTalentResponse()));
  private UnknownFieldSet _unknownFields;
  public const int FormalTalentIDFieldNumber = 1;
  private int formalTalentID_;
  public const int NewTalentIDFieldNumber = 2;
  private int newTalentID_;
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<UnlockTalentResponse> Parser => UnlockTalentResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[148];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => UnlockTalentResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public UnlockTalentResponse()
  {
  }

  [DebuggerNonUserCode]
  public UnlockTalentResponse(UnlockTalentResponse other)
    : this()
  {
    this.formalTalentID_ = other.formalTalentID_;
    this.newTalentID_ = other.newTalentID_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public UnlockTalentResponse Clone() => new UnlockTalentResponse(this);

  [DebuggerNonUserCode]
  public int FormalTalentID
  {
    get => this.formalTalentID_;
    set => this.formalTalentID_ = value;
  }

  [DebuggerNonUserCode]
  public int NewTalentID
  {
    get => this.newTalentID_;
    set => this.newTalentID_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as UnlockTalentResponse);

  [DebuggerNonUserCode]
  public bool Equals(UnlockTalentResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.FormalTalentID == other.FormalTalentID && this.NewTalentID == other.NewTalentID && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.FormalTalentID != 0)
    {
      int num2 = hashCode1;
      num1 = this.FormalTalentID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.NewTalentID != 0)
    {
      int num3 = hashCode1;
      num1 = this.NewTalentID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.updateInfo_ != null)
      hashCode1 ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.FormalTalentID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.FormalTalentID);
    }
    if (this.NewTalentID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.NewTalentID);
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
    if (this.FormalTalentID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.FormalTalentID);
    if (this.NewTalentID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NewTalentID);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(UnlockTalentResponse other)
  {
    if (other == null)
      return;
    if (other.FormalTalentID != 0)
      this.FormalTalentID = other.FormalTalentID;
    if (other.NewTalentID != 0)
      this.NewTalentID = other.NewTalentID;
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
          this.FormalTalentID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.NewTalentID = input.ReadInt32();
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
