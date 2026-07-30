// Decompiled with JetBrains decompiler
// Type: Protos.CraftAccelerateResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CraftAccelerateResponse : 
  IMessage<CraftAccelerateResponse>,
  IMessage,
  IEquatable<CraftAccelerateResponse>,
  IDeepCloneable<CraftAccelerateResponse>
{
  private static readonly MessageParser<CraftAccelerateResponse> _parser = new MessageParser<CraftAccelerateResponse>((Func<CraftAccelerateResponse>) (() => new CraftAccelerateResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PendingEntryFieldNumber = 1;
  private CraftPendingEntry pendingEntry_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<CraftAccelerateResponse> Parser => CraftAccelerateResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[96 /*0x60*/];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CraftAccelerateResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CraftAccelerateResponse()
  {
  }

  [DebuggerNonUserCode]
  public CraftAccelerateResponse(CraftAccelerateResponse other)
    : this()
  {
    this.pendingEntry_ = other.pendingEntry_ != null ? other.pendingEntry_.Clone() : (CraftPendingEntry) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CraftAccelerateResponse Clone() => new CraftAccelerateResponse(this);

  [DebuggerNonUserCode]
  public CraftPendingEntry PendingEntry
  {
    get => this.pendingEntry_;
    set => this.pendingEntry_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CraftAccelerateResponse);

  [DebuggerNonUserCode]
  public bool Equals(CraftAccelerateResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.PendingEntry, (object) other.PendingEntry) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.pendingEntry_ != null)
      hashCode ^= this.PendingEntry.GetHashCode();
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
    if (this.pendingEntry_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.PendingEntry);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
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
    if (this.pendingEntry_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.PendingEntry);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CraftAccelerateResponse other)
  {
    if (other == null)
      return;
    if (other.pendingEntry_ != null)
    {
      if (this.pendingEntry_ == null)
        this.PendingEntry = new CraftPendingEntry();
      this.PendingEntry.MergeFrom(other.PendingEntry);
    }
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
        case 10:
          if (this.pendingEntry_ == null)
            this.PendingEntry = new CraftPendingEntry();
          input.ReadMessage((IMessage) this.PendingEntry);
          continue;
        case 18:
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
