// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class DescribeIntelligentGuardTaskInstanceResponseBody : TeaModel {
        /// <summary>
        /// <para>The business status code. The value is <c>200</c> if the query is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The list of instances protected by the intelligent protection task returned on the current page. Each record contains the instance information and the task status for each protection type.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<DescribeIntelligentGuardTaskInstanceResponseBodyData> Data { get; set; }
        public class DescribeIntelligentGuardTaskInstanceResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The category of the Alibaba Cloud service to which the instance belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eip</para>
            /// </summary>
            [NameInMap("Category")]
            [Validation(Required=false)]
            public string Category { get; set; }

            /// <summary>
            /// <para>The description of the instance recorded when the instance is added to the intelligent protection task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Elastic IP address for the service entry point</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The list of protection statuses for the instance under the task. Each item corresponds to a protection type.</para>
            /// </summary>
            [NameInMap("GuardStatus")]
            [Validation(Required=false)]
            public List<DescribeIntelligentGuardTaskInstanceResponseBodyDataGuardStatus> GuardStatus { get; set; }
            public class DescribeIntelligentGuardTaskInstanceResponseBodyDataGuardStatus : TeaModel {
                /// <summary>
                /// <para>The identifier of the protection type corresponding to the status record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>NetOutRatePercentageRaise</para>
                /// </summary>
                [NameInMap("GuardType")]
                [Validation(Required=false)]
                public string GuardType { get; set; }

                /// <summary>
                /// <para>The ID of the downstream protection job corresponding to the protection type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123ab4c56d789e012f34ab567cdefa8b</para>
                /// </summary>
                [NameInMap("JobId")]
                [Validation(Required=false)]
                public string JobId { get; set; }

                /// <summary>
                /// <para>The task status of the protection type. A value of <c>running</c> indicates that the task is running, <c>stop</c> indicates that the task is stopped, and <c>fail</c> indicates that the task failed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>running</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

            /// <summary>
            /// <para>The ID of the instance protected by the intelligent protection task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eip-bp1example00000000000</para>
            /// </summary>
            [NameInMap("Instance")]
            [Validation(Required=false)]
            public string Instance { get; set; }

            /// <summary>
            /// <para>The ID of the region where the instance resides.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The ID (UUID) of the intelligent protection task to which the instance belongs. You can use this value as the <c>TaskId</c> in a query request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2fdcdb67-1d4c-4182-b5fe-0c13bb870ec4</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

        }

        /// <summary>
        /// <para>The message returned by the API. The value is <c>success</c> if the query is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The page number returned in the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries returned per page in the current query. The instance IDs are deduplicated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>a53b79dc-b3fd-4f70-825d-d4421038234b</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the query is successful. A value of <c>true</c> indicates success, and a value of <c>false</c> indicates failure.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of instances that meet the filter conditions. The instance IDs are deduplicated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}
