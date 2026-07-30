// Decompiled with JetBrains decompiler
// Type: Protos.SendTeamLoadSceneRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SendTeamLoadSceneRequest : 
  IMessage<SendTeamLoadSceneRequest>,
  IMessage,
  IEquatable<SendTeamLoadSceneRequest>,
  IDeepCloneable<SendTeamLoadSceneRequest>
{
  private static readonly MessageParser<SendTeamLoadSceneRequest> _parser = new MessageParser<SendTeamLoadSceneRequest>((Func<SendTeamLoadSceneRequest>) (() => new SendTeamLoadSceneRequest()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int LoadProgressFieldNumber = 2;
  private int loadProgress_;

  [DebuggerNonUserCode]
  public static MessageParser<SendTeamLoadSceneRequest> Parser => SendTeamLoadSceneRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes[18];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SendTeamLoadSceneRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SendTeamLoadSceneRequest()
  {
  }

  [DebuggerNonUserCode]
  public SendTeamLoadSceneRequest(SendTeamLoadSceneRequest other)
    : this()
  {
    this.uID_ = other.uID_;
    this.loadProgress_ = other.loadProgress_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SendTeamLoadSceneRequest Clone() => new SendTeamLoadSceneRequest(this);

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int LoadProgress
  {
    get => this.loadProgress_;
    set => this.loadProgress_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SendTeamLoadSceneRequest);

  [DebuggerNonUserCode]
  public bool Equals(SendTeamLoadSceneRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && this.LoadProgress == other.LoadProgress && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
    if (this.LoadProgress != 0)
      hashCode ^= this.LoadProgress.GetHashCode();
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
    if (this.LoadProgress != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.LoadProgress);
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
    if (this.LoadProgress != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.LoadProgress);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SendTeamLoadSceneRequest other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.LoadProgress != 0)
      this.LoadProgress = other.LoadProgress;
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
          this.UID = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.LoadProgress = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
