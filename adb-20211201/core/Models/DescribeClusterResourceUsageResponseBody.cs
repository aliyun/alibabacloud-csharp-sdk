// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class DescribeClusterResourceUsageResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code of the API operation or the POP error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>The details of the cluster resource usage.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeClusterResourceUsageResponseBodyData Data { get; set; }
        public class DescribeClusterResourceUsageResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ACU resource usage of the cluster.</para>
            /// </summary>
            [NameInMap("AcuInfo")]
            [Validation(Required=false)]
            public List<DescribeClusterResourceUsageResponseBodyDataAcuInfo> AcuInfo { get; set; }
            public class DescribeClusterResourceUsageResponseBodyDataAcuInfo : TeaModel {
                /// <summary>
                /// <para>The state of the corresponding metric value. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>TotalAcuNumber</c>: The total number of ACUs.</description></item>
                /// <item><description><c>ReservedAcuNumber</c>: The number of reserved ACUs.</description></item>
                /// <item><description><c>ReservedAcuUsageNumber</c>: The number of used reserved ACUs.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>TotalAcuNumber</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The specific values of the corresponding metric at each time point.</para>
                /// </summary>
                [NameInMap("Values")]
                [Validation(Required=false)]
                public List<string> Values { get; set; }

            }

            /// <summary>
            /// <para>The cluster ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>amv-uf6dj23rt5zo9s9d</para>
            /// </summary>
            [NameInMap("DBClusterId")]
            [Validation(Required=false)]
            public string DBClusterId { get; set; }

            /// <summary>
            /// <para>The end time of the query in UTC. Format: <i>yyyy-MM-ddTHH:mmZ</i>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-03-23T02:31Z</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <para>The start time of the query in UTC. Format: <i>yyyy-MM-ddTHH:mmZ</i>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-03-14T03:42:15Z</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1AD222E9-E606-4A42-BF6D-8A4442913CEAW</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
