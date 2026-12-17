// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ens20171110.Models
{
    public class DescribeHistoryEventsResponseBody : TeaModel {
        /// <summary>
        /// <para>The events.</para>
        /// </summary>
        [NameInMap("Events")]
        [Validation(Required=false)]
        public List<DescribeHistoryEventsResponseBodyEvents> Events { get; set; }
        public class DescribeHistoryEventsResponseBodyEvents : TeaModel {
            /// <summary>
            /// <para>The event ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>e-d71ff150945b9c02eb6ebc0016328468</para>
            /// </summary>
            [NameInMap("EventId")]
            [Validation(Required=false)]
            public string EventId { get; set; }

            /// <summary>
            /// <para>The specific event level. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>CRITICAL: Critical.</description></item>
            /// <item><description>WARN: Warning.</description></item>
            /// <item><description>INFO: Information.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>WARN</para>
            /// </summary>
            [NameInMap("EventLevel")]
            [Validation(Required=false)]
            public string EventLevel { get; set; }

            /// <summary>
            /// <para>The event status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Inquiring: Inquiring.</description></item>
            /// <item><description>Scheduled: Scheduled.</description></item>
            /// <item><description>Executing: Executing.</description></item>
            /// <item><description>Executed: Executed.</description></item>
            /// <item><description>Failed: Failed.</description></item>
            /// <item><description>Canceled: Canceled.</description></item>
            /// <item><description>Avoided: Avoided.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Inquiring</para>
            /// </summary>
            [NameInMap("EventStatus")]
            [Validation(Required=false)]
            public string EventStatus { get; set; }

            /// <summary>
            /// <para>The event type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Instance:SystemFailure.Redeploy: The instance undergoes a new deployment due to a system failure.</description></item>
            /// <item><description>Instance:SystemFailure.Reboot: The instance is restarted due to a system fault.</description></item>
            /// <item><description>Instance:RegionNetworkDown: Edge zone network break.</description></item>
            /// <item><description>Disk:Stalled: The cloud disk performance is impaired.</description></item>
            /// <item><description>EnsRegion:NetworkMigration: Instance migration due to a system fault.</description></item>
            /// <item><description>IP:SafeRisk: IP address alerting.</description></item>
            /// <item><description>IP:SafeBan: The IP address is blocked.</description></item>
            /// <item><description>Instance:SystemUpgrade.Migrate: Instance migration due to an underlying upgrade.</description></item>
            /// <item><description>Instance:SystemMaintenance.Redeploy: The instance undergoes a new deployment due to system maintenance.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Instance:SystemFailure.Reboot</para>
            /// </summary>
            [NameInMap("EventType")]
            [Validation(Required=false)]
            public string EventType { get; set; }

            /// <summary>
            /// <para>The extended attributes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("ExtendedAttribute")]
            [Validation(Required=false)]
            public string ExtendedAttribute { get; set; }

            /// <summary>
            /// <para>The scheduled execution time of the event, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1715578245000</para>
            /// </summary>
            [NameInMap("NotBefore")]
            [Validation(Required=false)]
            public long? NotBefore { get; set; }

            /// <summary>
            /// <para>The scheduled execution time of the event in UTC. The format is yyyy-MM-ddTHH:mm:ssZ.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-03-25T15:42:09Z</para>
            /// </summary>
            [NameInMap("NotBeforeUtcTime")]
            [Validation(Required=false)]
            public string NotBeforeUtcTime { get; set; }

            /// <summary>
            /// <para>The time when the event was published, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1715578245000</para>
            /// </summary>
            [NameInMap("PublishTime")]
            [Validation(Required=false)]
            public long? PublishTime { get; set; }

            /// <summary>
            /// <para>The time when the event was published in UTC. The format is yyyy-MM-ddTHH:mm:ssZ.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-03-20T15:42:09Z</para>
            /// </summary>
            [NameInMap("PublishUtcTime")]
            [Validation(Required=false)]
            public string PublishUtcTime { get; set; }

            /// <summary>
            /// <para>The cause of the event.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The current system policy quota is insufficient</para>
            /// </summary>
            [NameInMap("Reason")]
            [Validation(Required=false)]
            public string Reason { get; set; }

            /// <summary>
            /// <para>The ID of the associated resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-55qi8m11rr53c4i964md8a00l</para>
            /// </summary>
            [NameInMap("ResourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

        }

        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page for paging in a paged query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5359599C-F656-57BD-8A0D-329A2FD511A6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
