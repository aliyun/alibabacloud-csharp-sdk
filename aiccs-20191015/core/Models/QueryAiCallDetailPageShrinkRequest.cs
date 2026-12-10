// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiccs20191015.Models
{
    public class QueryAiCallDetailPageShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The batch ID. You can view the batch ID by clicking Details on the <b>Call Task Management</b> page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1183**************</para>
        /// </summary>
        [NameInMap("BatchId")]
        [Validation(Required=false)]
        public string BatchId { get; set; }

        /// <summary>
        /// <para>The call result. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>CALL_FORWARDING: Call forwarded.</description></item>
        /// <item><description>INCOMING_CALL_BARRED: Incoming call barred.</description></item>
        /// <item><description>CALL_REJECTED: Call rejected.</description></item>
        /// <item><description>ANSWERED: Answered.</description></item>
        /// <item><description>USER_BUSY: User busy.</description></item>
        /// <item><description>POWERED_OFF: Powered off.</description></item>
        /// <item><description>NO_USER_RESPONSE: Out of service area.</description></item>
        /// <item><description>OPERATOR_BLOCK: Blocked by operator.</description></item>
        /// <item><description>OTHERS: Other statuses.</description></item>
        /// <item><description>SUSPEND: Service suspended.</description></item>
        /// <item><description>CANCEL: Canceled by caller.</description></item>
        /// <item><description>INVALID_NUMBER: Invalid number.</description></item>
        /// <item><description>UNAVAILABLE: Temporarily unavailable.</description></item>
        /// <item><description>NETWORK_BUSY: Network busy.</description></item>
        /// <item><description>NO_ANSWER: No answer.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ANSWERED</para>
        /// </summary>
        [NameInMap("CallResult")]
        [Validation(Required=false)]
        public string CallResult { get; set; }

        /// <summary>
        /// <para>The called number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>053714454****</para>
        /// </summary>
        [NameInMap("CalledNumber")]
        [Validation(Required=false)]
        public string CalledNumber { get; set; }

        /// <summary>
        /// <para>The list of task detail IDs. You can specify up to 100 IDs.</para>
        /// </summary>
        [NameInMap("DetailIds")]
        [Validation(Required=false)]
        public string DetailIdsShrink { get; set; }

        /// <summary>
        /// <para>The encryption method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: No encryption.</description></item>
        /// <item><description>1: MD5.</description></item>
        /// <item><description>2: SHA256.</description></item>
        /// <item><description>3: SM3.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("EncryptionType")]
        [Validation(Required=false)]
        public long? EncryptionType { get; set; }

        /// <summary>
        /// <para>The end time of the call. The value is a timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1748948749000</para>
        /// </summary>
        [NameInMap("EndCallingTime")]
        [Validation(Required=false)]
        public long? EndCallingTime { get; set; }

        /// <summary>
        /// <para>The end time of the import. The value is a timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1748948749000</para>
        /// </summary>
        [NameInMap("EndImportedTime")]
        [Validation(Required=false)]
        public long? EndImportedTime { get; set; }

        /// <summary>
        /// <para>The primary intent. You can view the primary intent by clicking Agent Details on the <a href="https://aiccs.console.aliyun.com/agent/customize">Communication Agent Management</a> page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A</para>
        /// </summary>
        [NameInMap("MajorIntent")]
        [Validation(Required=false)]
        public string MajorIntent { get; set; }

        /// <summary>
        /// <para>The maximum call duration. Unit: minutes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxConversationDuration")]
        [Validation(Required=false)]
        public long? MaxConversationDuration { get; set; }

        /// <summary>
        /// <para>The minimum call duration. Unit: minutes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("MinConversationDuration")]
        [Validation(Required=false)]
        public long? MinConversationDuration { get; set; }

        /// <summary>
        /// <para>The ID reserved for the caller. This ID is returned to the caller in the receipt message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>94ba739b-c01a-ef91-335d-4be006c34899</para>
        /// </summary>
        [NameInMap("OutId")]
        [Validation(Required=false)]
        public string OutId { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The page number. Valid values: greater than <b>0</b>. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNo")]
        [Validation(Required=false)]
        public long? PageNo { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: <b>10</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The start time of the call. The value is a timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1748948749000</para>
        /// </summary>
        [NameInMap("StartCallingTime")]
        [Validation(Required=false)]
        public long? StartCallingTime { get; set; }

        /// <summary>
        /// <para>The start time of the import. The value is a timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1748948749000</para>
        /// </summary>
        [NameInMap("StartImportedTime")]
        [Validation(Required=false)]
        public long? StartImportedTime { get; set; }

        /// <summary>
        /// <para>The task status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>0: Pending.</para>
        /// </description></item>
        /// <item><description><para>1: Completed.</para>
        /// </description></item>
        /// <item><description><para>2: Failed.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public long? Status { get; set; }

        /// <summary>
        /// <para>The task ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1187**************</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
