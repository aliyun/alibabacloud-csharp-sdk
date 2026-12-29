// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class DescribeSnapshotWarmupsResponseBody : TeaModel {
        /// <summary>
        /// <para>The maximum number of entries per page in a paging query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The query token. Set the value to the <c>NextToken</c> value returned from the previous API call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f84eb48b699f0a****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The snapshot prefetch information.</para>
        /// </summary>
        [NameInMap("SnapshotWarmups")]
        [Validation(Required=false)]
        public List<DescribeSnapshotWarmupsResponseBodySnapshotWarmups> SnapshotWarmups { get; set; }
        public class DescribeSnapshotWarmupsResponseBodySnapshotWarmups : TeaModel {
            /// <summary>
            /// <para>The number of performance-preserved disks that can be concurrently created from the prefetched snapshot in a single operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("AvailablePerformancePreservedCount")]
            [Validation(Required=false)]
            public int? AvailablePerformancePreservedCount { get; set; }

            /// <summary>
            /// <para>The time when the prefetch disabling was completed. The time is displayed in the yyyy-MM-ddTHH:mm:ssZ format in accordance with the <a href="https://www.alibabacloud.com/help/en/ecs/developer-reference/iso-8601-time-format">ISO 8601</a> standard. The time is in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-06-20T10:01:00Z</para>
            /// </summary>
            [NameInMap("DisabledTime")]
            [Validation(Required=false)]
            public string DisabledTime { get; set; }

            /// <summary>
            /// <para>The time when the prefetch disabling started. The time is displayed in the yyyy-MM-ddTHH:mm:ssZ format in accordance with the <a href="https://www.alibabacloud.com/help/en/ecs/developer-reference/iso-8601-time-format">ISO 8601</a> standard. The time is in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-06-20T10:00:00Z</para>
            /// </summary>
            [NameInMap("DisablingTime")]
            [Validation(Required=false)]
            public string DisablingTime { get; set; }

            /// <summary>
            /// <para>The time when the prefetch was completed. The time is displayed in the yyyy-MM-ddTHH:mm:ssZ format in accordance with the <a href="https://www.alibabacloud.com/help/en/ecs/developer-reference/iso-8601-time-format">ISO 8601</a> standard. The time is in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-06-20T08:01:00Z</para>
            /// </summary>
            [NameInMap("EnabledTime")]
            [Validation(Required=false)]
            public string EnabledTime { get; set; }

            /// <summary>
            /// <para>The time when the prefetch was enabled. The time is displayed in the yyyy-MM-ddTHH:mm:ssZ format in accordance with the <a href="https://www.alibabacloud.com/help/en/ecs/developer-reference/iso-8601-time-format">ISO 8601</a> standard. The time is in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-06-20T08:00:00Z</para>
            /// </summary>
            [NameInMap("EnablingTime")]
            [Validation(Required=false)]
            public string EnablingTime { get; set; }

            /// <summary>
            /// <para>The maximum number of performance-preserved disks that can be concurrently created from the prefetched snapshot in a single operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("MaxConcurrencyCreateDiskCount")]
            [Validation(Required=false)]
            public int? MaxConcurrencyCreateDiskCount { get; set; }

            /// <summary>
            /// <para>The retention period of the snapshot prefetch.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("RetentionHours")]
            [Validation(Required=false)]
            public int? RetentionHours { get; set; }

            /// <summary>
            /// <para>The ID of the snapshot.</para>
            /// 
            /// <b>Example:</b>
            /// <para>s-bp15ed6xe1yxeycg7****</para>
            /// </summary>
            [NameInMap("SnapshotId")]
            [Validation(Required=false)]
            public string SnapshotId { get; set; }

            /// <summary>
            /// <para>The prefetch status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Enabled</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The ID of the zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou-h</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

    }

}
