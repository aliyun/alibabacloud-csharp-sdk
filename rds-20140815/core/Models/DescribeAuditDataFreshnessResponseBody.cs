// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class DescribeAuditDataFreshnessResponseBody : TeaModel {
        /// <summary>
        /// <para>The data integrity information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Status&quot;:&quot;READY&quot;,&quot;CompleteThrough&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;LatestEventTime&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;IngestionLagSeconds&quot;:1}</para>
        /// </summary>
        [NameInMap("DataCompleteness")]
        [Validation(Required=false)]
        public DescribeAuditDataFreshnessResponseBodyDataCompleteness DataCompleteness { get; set; }
        public class DescribeAuditDataFreshnessResponseBodyDataCompleteness : TeaModel {
            /// <summary>
            /// <para>The data completeness end time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("CompleteThrough")]
            [Validation(Required=false)]
            public string CompleteThrough { get; set; }

            /// <summary>
            /// <para>The data lake ingestion latency, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("IngestionLagSeconds")]
            [Validation(Required=false)]
            public long? IngestionLagSeconds { get; set; }

            /// <summary>
            /// <para>The latest event time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("LatestEventTime")]
            [Validation(Required=false)]
            public string LatestEventTime { get; set; }

            /// <summary>
            /// <para>The completeness status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>READY</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The time of the last check.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01T00:00:00Z</para>
        /// </summary>
        [NameInMap("LastCheckedTime")]
        [Validation(Required=false)]
        public string LastCheckedTime { get; set; }

        /// <summary>
        /// <para>The time of the last successful data lake ingestion.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01T00:00:00Z</para>
        /// </summary>
        [NameInMap("LastSuccessfulIngestionTime")]
        [Validation(Required=false)]
        public string LastSuccessfulIngestionTime { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-0000-0000-000000000000</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
