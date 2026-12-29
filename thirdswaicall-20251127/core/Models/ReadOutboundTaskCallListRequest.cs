// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ThirdswAicall20251127.Models
{
    public class ReadOutboundTaskCallListRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>1735689600000</para>
        /// </summary>
        [NameInMap("CallEndTimeBegin")]
        [Validation(Required=false)]
        public long? CallEndTimeBegin { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1767225600000</para>
        /// </summary>
        [NameInMap("CallEndTimeEnd")]
        [Validation(Required=false)]
        public long? CallEndTimeEnd { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>call_123456</para>
        /// </summary>
        [NameInMap("CallId")]
        [Validation(Required=false)]
        public string CallId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1735689600000</para>
        /// </summary>
        [NameInMap("CallStartTimeBegin")]
        [Validation(Required=false)]
        public long? CallStartTimeBegin { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1767225600000</para>
        /// </summary>
        [NameInMap("CallStartTimeEnd")]
        [Validation(Required=false)]
        public long? CallStartTimeEnd { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>abc123***</para>
        /// </summary>
        [NameInMap("CallerUacAccountId")]
        [Validation(Required=false)]
        public string CallerUacAccountId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Current")]
        [Validation(Required=false)]
        public int? Current { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1ab92c</para>
        /// </summary>
        [NameInMap("CurrentWorkspaceCode")]
        [Validation(Required=false)]
        public string CurrentWorkspaceCode { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>abc123***</para>
        /// </summary>
        [NameInMap("CurrentWorkspaceId")]
        [Validation(Required=false)]
        public string CurrentWorkspaceId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>张先生</para>
        /// </summary>
        [NameInMap("CustomerNameOrPhone")]
        [Validation(Required=false)]
        public string CustomerNameOrPhone { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>[&quot;1&quot;, &quot;2&quot;]</para>
        /// </summary>
        [NameInMap("DisplayStatusList")]
        [Validation(Required=false)]
        public List<string> DisplayStatusList { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>[&quot;WITHIN_15_SECONDS&quot;, &quot;FROM_1_TO_3_MINUTES&quot;]</para>
        /// </summary>
        [NameInMap("DurationRangeList")]
        [Validation(Required=false)]
        public List<string> DurationRangeList { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>[&quot;有意向&quot;, &quot;高净值&quot;]</para>
        /// </summary>
        [NameInMap("LabelTags")]
        [Validation(Required=false)]
        public List<string> LabelTags { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>51CC272E-D879-1B23-B98E-FCFB072D362B</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Size")]
        [Validation(Required=false)]
        public int? Size { get; set; }

        [NameInMap("StructuredLabelTags")]
        [Validation(Required=false)]
        public List<ReadOutboundTaskCallListRequestStructuredLabelTags> StructuredLabelTags { get; set; }
        public class ReadOutboundTaskCallListRequestStructuredLabelTags : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>是否有意向</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            [NameInMap("Value")]
            [Validation(Required=false)]
            public List<string> Value { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>[&quot;INVALID_NUMBER&quot;,&quot;USER_REJECTED&quot;]</para>
        /// </summary>
        [NameInMap("UnconnectedReasonList")]
        [Validation(Required=false)]
        public List<string> UnconnectedReasonList { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>123456789</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

    }

}
