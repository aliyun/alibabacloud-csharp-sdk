// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListAlertsResponseBody : TeaModel {
        /// <summary>
        /// <para>The alert list.</para>
        /// </summary>
        [NameInMap("Alerts")]
        [Validation(Required=false)]
        public List<ListAlertsResponseBodyAlerts> Alerts { get; set; }
        public class ListAlertsResponseBodyAlerts : TeaModel {
            /// <summary>
            /// <para>The category. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Scheduling Error: An error occurred while building the schedule.</description></item>
            /// <item><description>PlayBack Warning: An exception occurred while pulling the address when adding a source.</description></item>
            /// <item><description>info: Information.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Scheduling Error</para>
            /// </summary>
            [NameInMap("Category")]
            [Validation(Required=false)]
            public string Category { get; set; }

            /// <summary>
            /// <para>The error code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ScheduleError</para>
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
            /// <para>xxxxx</para>
            /// </summary>
            [NameInMap("Message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The ARNs of related resources.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:ims:mediaweaver:<regionId>:<userId>:vodSource/mySourceLocation/MySource</para>
            /// </summary>
            [NameInMap("RelatedResourceArns")]
            [Validation(Required=false)]
            public string RelatedResourceArns { get; set; }

            /// <summary>
            /// <para>The resource ARN.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:ims:mediaweaver:<regionId>:<userId>:vodSource/mySourceLocation/MySource</para>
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
        /// <para>The number of entries per page. Default value: 10. Maximum value: 100.</para>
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
