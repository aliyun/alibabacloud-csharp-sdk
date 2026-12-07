// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListAlertsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of alerts.</para>
        /// </summary>
        [NameInMap("Alerts")]
        [Validation(Required=false)]
        public List<ListAlertsResponseBodyAlerts> Alerts { get; set; }
        public class ListAlertsResponseBodyAlerts : TeaModel {
            /// <summary>
            /// <para>The alert category identifier, returned as a number by the server. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>0: Scheduling error (SchedulingError).</description></item>
            /// <item><description>1: Playback alert (PlayBackWarning).</description></item>
            /// <item><description>2: Information (Info).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Category")]
            [Validation(Required=false)]
            public string Category { get; set; }

            /// <summary>
            /// <para>The error code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SourceCodecNotMatch</para>
            /// </summary>
            [NameInMap("Code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-07-16T10:03Z</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public string GmtCreate { get; set; }

            /// <summary>
            /// <para>The modification time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-07-16T10:03Z</para>
            /// </summary>
            [NameInMap("GmtModified")]
            [Validation(Required=false)]
            public string GmtModified { get; set; }

            /// <summary>
            /// <para>The error message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>At least two source&quot;s codec does not match which may affect the playback effect. Info: SourceGroup: group1, Source:MySource,Codec:[mp4a.40.2, avc1.64001f] and Source:MySource2,Codec:[mp4a.40.2, hev1.1.6.L120.90]</para>
            /// </summary>
            [NameInMap("Message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The ARNs of related resources.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:ims:mediaWeaver:<regionId>:<userId>:vodSource/mySourceLocation/MySource</para>
            /// </summary>
            [NameInMap("RelatedResourceArns")]
            [Validation(Required=false)]
            public string RelatedResourceArns { get; set; }

            /// <summary>
            /// <para>The ARN of the resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:ims:mediaWeaver:<regionId>:<userId>:program/<channelName>/<programName></para>
            /// </summary>
            [NameInMap("ResourceArn")]
            [Validation(Required=false)]
            public string ResourceArn { get; set; }

        }

        /// <summary>
        /// <para>The current page number. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNo")]
        [Validation(Required=false)]
        public int? PageNo { get; set; }

        /// <summary>
        /// <para>The page size, which is the number of entries per page. Default value: 10. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para><b>The request ID.</b></para>
        /// 
        /// <b>Example:</b>
        /// <para>xxx-xxxx-xxxxx-xxxx</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries that meet the conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
