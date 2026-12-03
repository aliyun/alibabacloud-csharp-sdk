// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OutboundBot20251111.Models
{
    public class ListCallDetailRecordsRequest : TeaModel {
        /// <summary>
        /// <para>The access channel ID. This parameter is used to filter call records of the specified channel.</para>
        /// 
        /// <b>Example:</b>
        /// <para>channel-example-001</para>
        /// </summary>
        [NameInMap("AccessChannelId")]
        [Validation(Required=false)]
        public string AccessChannelId { get; set; }

        /// <summary>
        /// <para>The access channel type. This parameter is used to filter call records. Valid values: PSTN, TEST, and TRIAL.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TEST</para>
        /// </summary>
        [NameInMap("AccessChannelType")]
        [Validation(Required=false)]
        public string AccessChannelType { get; set; }

        /// <summary>
        /// <para>The callee number. This parameter is used to filter call records. The sample number is synthetic data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>19900000000</para>
        /// </summary>
        [NameInMap("Callee")]
        [Validation(Required=false)]
        public string Callee { get; set; }

        /// <summary>
        /// <para>The caller number. This parameter is used to filter call records. The sample number is synthetic data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01000000000</para>
        /// </summary>
        [NameInMap("Caller")]
        [Validation(Required=false)]
        public string Caller { get; set; }

        /// <summary>
        /// <para>The case ID. This parameter is used to filter call records associated with the case.</para>
        /// 
        /// <b>Example:</b>
        /// <para>case-example-001</para>
        /// </summary>
        [NameInMap("CaseId")]
        [Validation(Required=false)]
        public string CaseId { get; set; }

        /// <summary>
        /// <para>The list of disposition codes for filtering. The value is a JSON string array. Valid values: Answered, Unanswered, and Forbidden.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;Answered&quot;]</para>
        /// </summary>
        [NameInMap("DispositionCodes")]
        [Validation(Required=false)]
        public List<string> DispositionCodes { get; set; }

        /// <summary>
        /// <para>The list of disposition reasons for filtering. The value is a JSON string array. Valid values for Answered: Normal, SilenceTimeout, TurnsLimitExceeded, Exception, and Transferred. Valid values for Unanswered: Busy, NotExist, PowerOff, OutOfService, NotConnected, NoAnswer, Restricted, and NoRecognized. Valid values for Forbidden: IVR and IVA.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;Transferred&quot;]</para>
        /// </summary>
        [NameInMap("DispositionReasons")]
        [Validation(Required=false)]
        public List<string> DispositionReasons { get; set; }

        /// <summary>
        /// <para>Specifies whether to filter call records of the draft version. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Draft version.</description></item>
        /// <item><description>false: Non-draft version.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DraftVersion")]
        [Validation(Required=false)]
        public bool? DraftVersion { get; set; }

        /// <summary>
        /// <para>The end time of the query. The value is a UNIX timestamp in milliseconds. If this parameter is not specified, the default value is the current time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1794826800000</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>Specifies whether to include dialogue transcripts in the response. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Include transcripts.</description></item>
        /// <item><description>false: Do not include transcripts.
        /// Default value: false.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IncludeTranscripts")]
        [Validation(Required=false)]
        public bool? IncludeTranscripts { get; set; }

        /// <summary>
        /// <para>The outbound robot instance ID. This parameter is used to specify the instance to query.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>instance-example-001</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The label search conditions. The value is a JSON object where the key is the label query field and the value is a string. The key must be 1 to 64 characters in length and can contain only letters, digits, underscores, and Chinese characters. The value can be up to 64 characters in length and cannot be null.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;MatchedValue_Intention&quot;:&quot;High&quot;}</para>
        /// </summary>
        [NameInMap("LabelSearch")]
        [Validation(Required=false)]
        public Dictionary<string, string> LabelSearch { get; set; }

        /// <summary>
        /// <para>The maximum number of dialogue turns for filtering.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxTalkTurns")]
        [Validation(Required=false)]
        public long? MaxTalkTurns { get; set; }

        /// <summary>
        /// <para>The minimum number of dialogue turns for filtering.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MinTalkTurns")]
        [Validation(Required=false)]
        public long? MinTalkTurns { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 10.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The product code. Default value: OUTBOUND_BOT.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OUTBOUND_BOT</para>
        /// </summary>
        [NameInMap("ProductCode")]
        [Validation(Required=false)]
        public string ProductCode { get; set; }

        /// <summary>
        /// <para>The script ID. This parameter is used to filter call records that use the script.</para>
        /// 
        /// <b>Example:</b>
        /// <para>script-example-001</para>
        /// </summary>
        [NameInMap("ScriptId")]
        [Validation(Required=false)]
        public string ScriptId { get; set; }

        /// <summary>
        /// <para>The list of call session IDs. The value is a JSON string array and can contain up to 100 IDs. If this parameter is not empty, the system queries records by session ID, ignores other call filtering conditions, and does not truncate the results based on PageNumber or PageSize.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;session-example-001&quot;]</para>
        /// </summary>
        [NameInMap("SessionIds")]
        [Validation(Required=false)]
        public List<string> SessionIds { get; set; }

        /// <summary>
        /// <para>The start time of the query. The value is a UNIX timestamp in milliseconds. If this parameter is not specified, the default value is 00:00:00 on the day specified by EndTime.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1794823200000</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The task completion status for filtering. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Completed.</description></item>
        /// <item><description>false: Not completed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("TaskCompleted")]
        [Validation(Required=false)]
        public bool? TaskCompleted { get; set; }

    }

}
