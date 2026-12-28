// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class DescribeSnapshotWarmupsResponseBody : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f84eb48b699f0a****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        [NameInMap("SnapshotWarmups")]
        [Validation(Required=false)]
        public List<DescribeSnapshotWarmupsResponseBodySnapshotWarmups> SnapshotWarmups { get; set; }
        public class DescribeSnapshotWarmupsResponseBodySnapshotWarmups : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("AvailablePerformancePreservedCount")]
            [Validation(Required=false)]
            public int? AvailablePerformancePreservedCount { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>2026-06-20T10:01:00Z</para>
            /// </summary>
            [NameInMap("DisabledTime")]
            [Validation(Required=false)]
            public string DisabledTime { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>2026-06-20T10:00:00Z</para>
            /// </summary>
            [NameInMap("DisablingTime")]
            [Validation(Required=false)]
            public string DisablingTime { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>2026-06-20T08:01:00Z</para>
            /// </summary>
            [NameInMap("EnabledTime")]
            [Validation(Required=false)]
            public string EnabledTime { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>2026-06-20T08:00:00Z</para>
            /// </summary>
            [NameInMap("EnablingTime")]
            [Validation(Required=false)]
            public string EnablingTime { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("MaxConcurrencyCreateDiskCount")]
            [Validation(Required=false)]
            public int? MaxConcurrencyCreateDiskCount { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("RetentionHours")]
            [Validation(Required=false)]
            public int? RetentionHours { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>s-bp15ed6xe1yxeycg7****</para>
            /// </summary>
            [NameInMap("SnapshotId")]
            [Validation(Required=false)]
            public string SnapshotId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>Enabled</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>cn-hangzhou-h</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

    }

}
