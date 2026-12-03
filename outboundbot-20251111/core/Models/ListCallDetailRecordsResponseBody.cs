// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OutboundBot20251111.Models
{
    public class ListCallDetailRecordsResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code. It is used to troubleshoot errors when a call fails. An empty string indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The paginated call details, including the total number of entries, page number, page size, and call list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;TotalCount&quot;:1,&quot;PageNumber&quot;:1,&quot;PageSize&quot;:10,&quot;List&quot;:[{&quot;SessionId&quot;:&quot;session-example-001&quot;,&quot;StartTime&quot;:1794823500000,&quot;EndTime&quot;:1794823565000,&quot;Caller&quot;:&quot;01000000000&quot;,&quot;Callee&quot;:&quot;19900000000&quot;,&quot;DispositionCode&quot;:&quot;Answered&quot;,&quot;DispositionReason&quot;:&quot;Transferred&quot;,&quot;ReleaseInitiator&quot;:&quot;Assistant&quot;,&quot;TransferType&quot;:&quot;Agent&quot;,&quot;TransferTarget&quot;:&quot;agent-example-001&quot;,&quot;TalkTurns&quot;:1,&quot;TalkTime&quot;:60000,&quot;Duration&quot;:65000,&quot;DraftVersion&quot;:false,&quot;AccessChannelType&quot;:&quot;TEST&quot;,&quot;AccessChannelId&quot;:&quot;channel-example-001&quot;,&quot;TaskCompleted&quot;:true,&quot;CaseId&quot;:&quot;case-example-001&quot;,&quot;Transcripts&quot;:[{&quot;SessionId&quot;:&quot;session-example-001&quot;,&quot;StreamId&quot;:&quot;stream-example-user-001&quot;,&quot;EventTime&quot;:1794823509000,&quot;Role&quot;:&quot;USER&quot;,&quot;Utterance&quot;:&quot;I would like to learn about the services.&quot;,&quot;Answer&quot;:&quot;&quot;,&quot;BeginTime&quot;:1794823506000,&quot;EndTime&quot;:1794823509000,&quot;Interrupted&quot;:false},{&quot;SessionId&quot;:&quot;session-example-001&quot;,&quot;StreamId&quot;:&quot;stream-example-001&quot;,&quot;EventTime&quot;:1794823515000,&quot;Role&quot;:&quot;ASSISTANT&quot;,&quot;Utterance&quot;:&quot;&quot;,&quot;Answer&quot;:&quot;Hello, this is a follow-up call for the sample service.&quot;,&quot;BeginTime&quot;:1794823510000,&quot;EndTime&quot;:1794823514000,&quot;Interrupted&quot;:false}],&quot;Labels&quot;:[{&quot;Name&quot;:&quot;Intent&quot;,&quot;Description&quot;:&quot;The customer&quot;s intention level for the sample service&quot;,&quot;CandidateValues&quot;:[&quot;High&quot;,&quot;Low&quot;],&quot;MatchedValue&quot;:&quot;High&quot;,&quot;System&quot;:false,&quot;Collected&quot;:true}]}]}</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListCallDetailRecordsResponseBodyData Data { get; set; }
        public class ListCallDetailRecordsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of call details on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;SessionId&quot;:&quot;session-example-001&quot;,&quot;StartTime&quot;:1794823500000,&quot;EndTime&quot;:1794823565000,&quot;Caller&quot;:&quot;01000000000&quot;,&quot;Callee&quot;:&quot;19900000000&quot;,&quot;DispositionCode&quot;:&quot;Answered&quot;,&quot;DispositionReason&quot;:&quot;Transferred&quot;,&quot;ReleaseInitiator&quot;:&quot;Assistant&quot;,&quot;TransferType&quot;:&quot;Agent&quot;,&quot;TransferTarget&quot;:&quot;agent-example-001&quot;,&quot;TalkTurns&quot;:1,&quot;TalkTime&quot;:60000,&quot;Duration&quot;:65000,&quot;DraftVersion&quot;:false,&quot;AccessChannelType&quot;:&quot;TEST&quot;,&quot;AccessChannelId&quot;:&quot;channel-example-001&quot;,&quot;TaskCompleted&quot;:true,&quot;CaseId&quot;:&quot;case-example-001&quot;,&quot;Transcripts&quot;:[{&quot;SessionId&quot;:&quot;session-example-001&quot;,&quot;StreamId&quot;:&quot;stream-example-user-001&quot;,&quot;EventTime&quot;:1794823509000,&quot;Role&quot;:&quot;USER&quot;,&quot;Utterance&quot;:&quot;I would like to learn about the services.&quot;,&quot;Answer&quot;:&quot;&quot;,&quot;BeginTime&quot;:1794823506000,&quot;EndTime&quot;:1794823509000,&quot;Interrupted&quot;:false},{&quot;SessionId&quot;:&quot;session-example-001&quot;,&quot;StreamId&quot;:&quot;stream-example-001&quot;,&quot;EventTime&quot;:1794823515000,&quot;Role&quot;:&quot;ASSISTANT&quot;,&quot;Utterance&quot;:&quot;&quot;,&quot;Answer&quot;:&quot;Hello, this is a follow-up call for the sample service.&quot;,&quot;BeginTime&quot;:1794823510000,&quot;EndTime&quot;:1794823514000,&quot;Interrupted&quot;:false}],&quot;Labels&quot;:[{&quot;Name&quot;:&quot;Intent&quot;,&quot;Description&quot;:&quot;The customer&quot;s intention level for the sample service&quot;,&quot;CandidateValues&quot;:[&quot;High&quot;,&quot;Low&quot;],&quot;MatchedValue&quot;:&quot;High&quot;,&quot;System&quot;:false,&quot;Collected&quot;:true}]}]</para>
            /// </summary>
            [NameInMap("List")]
            [Validation(Required=false)]
            public List<ListCallDetailRecordsResponseBodyDataList> List { get; set; }
            public class ListCallDetailRecordsResponseBodyDataList : TeaModel {
                /// <summary>
                /// <para>The ID of the access channel used for the call.</para>
                /// 
                /// <b>Example:</b>
                /// <para>channel-example-001</para>
                /// </summary>
                [NameInMap("AccessChannelId")]
                [Validation(Required=false)]
                public string AccessChannelId { get; set; }

                /// <summary>
                /// <para>The access channel type. Valid values: PSTN (public switched telephone network), TEST (test channel), and TRIAL (trial channel).</para>
                /// 
                /// <b>Example:</b>
                /// <para>TEST</para>
                /// </summary>
                [NameInMap("AccessChannelType")]
                [Validation(Required=false)]
                public string AccessChannelType { get; set; }

                /// <summary>
                /// <para>The callee number. The example value is synthetic data.</para>
                /// 
                /// <b>Example:</b>
                /// <para>19900000000</para>
                /// </summary>
                [NameInMap("Callee")]
                [Validation(Required=false)]
                public string Callee { get; set; }

                /// <summary>
                /// <para>The caller number. The example value is synthetic data.</para>
                /// 
                /// <b>Example:</b>
                /// <para>01000000000</para>
                /// </summary>
                [NameInMap("Caller")]
                [Validation(Required=false)]
                public string Caller { get; set; }

                /// <summary>
                /// <para>The ID of the case associated with the call.</para>
                /// 
                /// <b>Example:</b>
                /// <para>case-example-001</para>
                /// </summary>
                [NameInMap("CaseId")]
                [Validation(Required=false)]
                public string CaseId { get; set; }

                /// <summary>
                /// <para>The call disposition code. Valid values: Answered, Unanswered, and Forbidden.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Answered</para>
                /// </summary>
                [NameInMap("DispositionCode")]
                [Validation(Required=false)]
                public string DispositionCode { get; set; }

                /// <summary>
                /// <para>The reason for the call disposition, grouped by disposition code. For Answered: Normal (normal end), SilenceTimeout (silence timeout), TurnsLimitExceeded (turn limit exceeded), Exception (exception), and Transferred (transferred). For Unanswered: Busy (busy), NotExist (nonexistent number), PowerOff (powered off), OutOfService (out of service), NotConnected (not connected), NoAnswer (no answer), Restricted (restricted), and NoRecognized (unrecognized). For Forbidden: IVR (IVR interception) and IVA (IVA interception).</para>
                /// 
                /// <b>Example:</b>
                /// <para>Transferred</para>
                /// </summary>
                [NameInMap("DispositionReason")]
                [Validation(Required=false)]
                public string DispositionReason { get; set; }

                /// <summary>
                /// <para>Indicates whether the draft version is used. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: The draft version is used.</description></item>
                /// <item><description>false: The draft version is not used.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("DraftVersion")]
                [Validation(Required=false)]
                public bool? DraftVersion { get; set; }

                /// <summary>
                /// <para>The total duration of the call, in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>65000</para>
                /// </summary>
                [NameInMap("Duration")]
                [Validation(Required=false)]
                public long? Duration { get; set; }

                /// <summary>
                /// <para>The end time of the call. It is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1794823565000</para>
                /// </summary>
                [NameInMap("EndTime")]
                [Validation(Required=false)]
                public long? EndTime { get; set; }

                /// <summary>
                /// <para>The list of labels for the current call, including label definitions and matching results.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{&quot;Name&quot;:&quot;Intention&quot;,&quot;Description&quot;:&quot;The customer&quot;s intention level towards the sample service&quot;,&quot;CandidateValues&quot;:[&quot;High&quot;,&quot;Low&quot;],&quot;MatchedValue&quot;:&quot;High&quot;,&quot;System&quot;:false,&quot;Collected&quot;:true}]</para>
                /// </summary>
                [NameInMap("Labels")]
                [Validation(Required=false)]
                public List<ListCallDetailRecordsResponseBodyDataListLabels> Labels { get; set; }
                public class ListCallDetailRecordsResponseBodyDataListLabels : TeaModel {
                    /// <summary>
                    /// <para>The set of predefined candidate values for the label.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[&quot;High&quot;,&quot;Low&quot;]</para>
                    /// </summary>
                    [NameInMap("CandidateValues")]
                    [Validation(Required=false)]
                    public List<string> CandidateValues { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the label was collected. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>true: Collected.</description></item>
                    /// <item><description>false: Not collected.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("Collected")]
                    [Validation(Required=false)]
                    public bool? Collected { get; set; }

                    /// <summary>
                    /// <para>The description of the label, which explains the meaning of the label.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>The customer&quot;s intention level towards the sample service</para>
                    /// </summary>
                    [NameInMap("Description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <para>The label value matched in the dialogue.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>High</para>
                    /// </summary>
                    [NameInMap("MatchedValue")]
                    [Validation(Required=false)]
                    public string MatchedValue { get; set; }

                    /// <summary>
                    /// <para>The name of the label.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Intention</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the label is a system label. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>true: System label.</description></item>
                    /// <item><description>false: Non-system label.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("System")]
                    [Validation(Required=false)]
                    public bool? System { get; set; }

                }

                /// <summary>
                /// <para>The party that initiates the hang-up. Valid values: Customer (the customer hangs up) and Assistant (the robot hangs up).</para>
                /// 
                /// <b>Example:</b>
                /// <para>Assistant</para>
                /// </summary>
                [NameInMap("ReleaseInitiator")]
                [Validation(Required=false)]
                public string ReleaseInitiator { get; set; }

                /// <summary>
                /// <para>The ID of the call session. It is used to associate the call with its transcript records.</para>
                /// 
                /// <b>Example:</b>
                /// <para>session-example-001</para>
                /// </summary>
                [NameInMap("SessionId")]
                [Validation(Required=false)]
                public string SessionId { get; set; }

                /// <summary>
                /// <para>The start time of the call. It is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1794823500000</para>
                /// </summary>
                [NameInMap("StartTime")]
                [Validation(Required=false)]
                public long? StartTime { get; set; }

                /// <summary>
                /// <para>The system call variables.</para>
                /// </summary>
                [NameInMap("SystemCallVariables")]
                [Validation(Required=false)]
                public ListCallDetailRecordsResponseBodyDataListSystemCallVariables SystemCallVariables { get; set; }
                public class ListCallDetailRecordsResponseBodyDataListSystemCallVariables : TeaModel {
                    /// <summary>
                    /// <para>The call type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>OUTBOUND: Outbound call.</description></item>
                    /// <item><description>INBOUND: Inbound call.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>OUTBOUND</para>
                    /// </summary>
                    [NameInMap("CallType")]
                    [Validation(Required=false)]
                    public string CallType { get; set; }

                }

                /// <summary>
                /// <para>The talk time of the call, in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60000</para>
                /// </summary>
                [NameInMap("TalkTime")]
                [Validation(Required=false)]
                public long? TalkTime { get; set; }

                /// <summary>
                /// <para>The number of dialogue turns in the call.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("TalkTurns")]
                [Validation(Required=false)]
                public long? TalkTurns { get; set; }

                /// <summary>
                /// <para>Indicates whether the task is completed. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: The task is completed.</description></item>
                /// <item><description>false: The task is not completed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("TaskCompleted")]
                [Validation(Required=false)]
                public bool? TaskCompleted { get; set; }

                /// <summary>
                /// <para>The list of transcript records. This parameter is returned only when IncludeTranscripts is set to true.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{&quot;SessionId&quot;:&quot;session-example-001&quot;,&quot;StreamId&quot;:&quot;stream-example-user-001&quot;,&quot;EventTime&quot;:1794823509000,&quot;Role&quot;:&quot;USER&quot;,&quot;Utterance&quot;:&quot;I would like to learn about the services.&quot;,&quot;Answer&quot;:&quot;&quot;,&quot;BeginTime&quot;:1794823506000,&quot;EndTime&quot;:1794823509000,&quot;Interrupted&quot;:false},{&quot;SessionId&quot;:&quot;session-example-001&quot;,&quot;StreamId&quot;:&quot;stream-example-001&quot;,&quot;EventTime&quot;:1794823515000,&quot;Role&quot;:&quot;ASSISTANT&quot;,&quot;Utterance&quot;:&quot;&quot;,&quot;Answer&quot;:&quot;Hello, this is a follow-up call for the sample service.&quot;,&quot;BeginTime&quot;:1794823510000,&quot;EndTime&quot;:1794823514000,&quot;Interrupted&quot;:false}]</para>
                /// </summary>
                [NameInMap("Transcripts")]
                [Validation(Required=false)]
                public List<ListCallDetailRecordsResponseBodyDataListTranscripts> Transcripts { get; set; }
                public class ListCallDetailRecordsResponseBodyDataListTranscripts : TeaModel {
                    /// <summary>
                    /// <para>The bot response text. This field is valid only when Role is ASSISTANT.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Hello, this is a follow-up call for the sample service</para>
                    /// </summary>
                    [NameInMap("Answer")]
                    [Validation(Required=false)]
                    public string Answer { get; set; }

                    /// <summary>
                    /// <para>The start time of the sentence. It is a UNIX timestamp in milliseconds, not a relative offset from the recording. The value may be 0.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1794823510000</para>
                    /// </summary>
                    [NameInMap("BeginTime")]
                    [Validation(Required=false)]
                    public long? BeginTime { get; set; }

                    /// <summary>
                    /// <para>The end time of the sentence. It is a UNIX timestamp in milliseconds, not a relative offset from the recording. The value may be 0.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1794823514000</para>
                    /// </summary>
                    [NameInMap("EndTime")]
                    [Validation(Required=false)]
                    public long? EndTime { get; set; }

                    /// <summary>
                    /// <para>The event time of the transcript record. It is a UNIX timestamp in milliseconds. The value may be 0.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1794823515000</para>
                    /// </summary>
                    [NameInMap("EventTime")]
                    [Validation(Required=false)]
                    public long? EventTime { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the dialogue was interrupted. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>true: Interrupted.</description></item>
                    /// <item><description>false: Not interrupted.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("Interrupted")]
                    [Validation(Required=false)]
                    public bool? Interrupted { get; set; }

                    /// <summary>
                    /// <para>The dialogue role. Valid values: USER (user) and ASSISTANT (robot).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ASSISTANT</para>
                    /// </summary>
                    [NameInMap("Role")]
                    [Validation(Required=false)]
                    public string Role { get; set; }

                    /// <summary>
                    /// <para>The ID of the call session. It is used to associate the call with its transcript records.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>session-example-001</para>
                    /// </summary>
                    [NameInMap("SessionId")]
                    [Validation(Required=false)]
                    public string SessionId { get; set; }

                    /// <summary>
                    /// <para>The stream ID of the dialogue turn. It is used to identify the corresponding dialogue text stream.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>stream-example-001</para>
                    /// </summary>
                    [NameInMap("StreamId")]
                    [Validation(Required=false)]
                    public string StreamId { get; set; }

                    /// <summary>
                    /// <para>The text spoken by the user. This parameter is valid only when Role is set to USER.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>I want to learn about the services</para>
                    /// </summary>
                    [NameInMap("Utterance")]
                    [Validation(Required=false)]
                    public string Utterance { get; set; }

                }

                /// <summary>
                /// <para>The transfer target. This parameter must be interpreted in combination with TransferType, corresponding to the agent, skill group, external number, or IVR flow.</para>
                /// 
                /// <b>Example:</b>
                /// <para>agent-example-001</para>
                /// </summary>
                [NameInMap("TransferTarget")]
                [Validation(Required=false)]
                public string TransferTarget { get; set; }

                /// <summary>
                /// <para>The transfer type. Valid values: Agent (human agent), SkillGroup (skill group), External (external number), and Flow (IVR flow).</para>
                /// 
                /// <b>Example:</b>
                /// <para>Agent</para>
                /// </summary>
                [NameInMap("TransferType")]
                [Validation(Required=false)]
                public string TransferType { get; set; }

            }

            /// <summary>
            /// <para>The current page number. Pages start from 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNumber")]
            [Validation(Required=false)]
            public int? PageNumber { get; set; }

            /// <summary>
            /// <para>The maximum number of records returned per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of records that meet the query conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code. 200 indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The error message. It describes the cause of the error when a call fails. An empty string indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The list of response pass-through parameters. In error scenarios, this list may contain relevant parameter names. In normal success scenarios, this list is an empty array.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[]</para>
        /// </summary>
        [NameInMap("Params")]
        [Validation(Required=false)]
        public List<string> Params { get; set; }

        /// <summary>
        /// <para>The unique ID of the request. It is used to locate and trace the call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>request-example-001</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call is successful. Valid values: true: Successful. false: Failed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
