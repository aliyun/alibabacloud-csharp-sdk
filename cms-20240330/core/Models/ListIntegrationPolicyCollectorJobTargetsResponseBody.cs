// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListIntegrationPolicyCollectorJobTargetsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of collection tasks. This parameter is returned when jobName is not specified.</para>
        /// </summary>
        [NameInMap("jobs")]
        [Validation(Required=false)]
        public List<ListIntegrationPolicyCollectorJobTargetsResponseBodyJobs> Jobs { get; set; }
        public class ListIntegrationPolicyCollectorJobTargetsResponseBodyJobs : TeaModel {
            /// <summary>
            /// <para>The number of active targets.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("activeTargetCount")]
            [Validation(Required=false)]
            public long? ActiveTargetCount { get; set; }

            /// <summary>
            /// <para>The number of down targets.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("downTargetCount")]
            [Validation(Required=false)]
            public long? DownTargetCount { get; set; }

            /// <summary>
            /// <para>The number of dropped targets.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("droppedTargetCount")]
            [Validation(Required=false)]
            public long? DroppedTargetCount { get; set; }

            /// <summary>
            /// <para>The job name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>prometheus</para>
            /// </summary>
            [NameInMap("jobName")]
            [Validation(Required=false)]
            public string JobName { get; set; }

            /// <summary>
            /// <para>The duration of the last scrape.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.12345678</para>
            /// </summary>
            [NameInMap("lastScrapeDuration")]
            [Validation(Required=false)]
            public double? LastScrapeDuration { get; set; }

            /// <summary>
            /// <para>The number of time series collected in the last scrape.</para>
            /// 
            /// <b>Example:</b>
            /// <para>960</para>
            /// </summary>
            [NameInMap("lastScrapeSeries")]
            [Validation(Required=false)]
            public long? LastScrapeSeries { get; set; }

            /// <summary>
            /// <para>The time of the last scrape for the collection task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-01-14T08:30:00.123456789Z</para>
            /// </summary>
            [NameInMap("lastScrapeTime")]
            [Validation(Required=false)]
            public string LastScrapeTime { get; set; }

            /// <summary>
            /// <para>The number of targets whose collection state is unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("unknownTargetCount")]
            [Validation(Required=false)]
            public long? UnknownTargetCount { get; set; }

            /// <summary>
            /// <para>The number of targets whose collection state is up.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("upTargetCount")]
            [Validation(Required=false)]
            public long? UpTargetCount { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of entries returned on the current page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public long? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next page. To continue the query, pass this value as is to the nextToken request parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pagecursor0000000000000000000000000000000000000000000000000000000000000000000002</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7F4AA9E1-62D0-4C21-8B0C-3A71D0028FC5</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of collection targets under the specified collection task. This parameter is returned when jobName is specified.</para>
        /// </summary>
        [NameInMap("targets")]
        [Validation(Required=false)]
        public List<ListIntegrationPolicyCollectorJobTargetsResponseBodyTargets> Targets { get; set; }
        public class ListIntegrationPolicyCollectorJobTargetsResponseBodyTargets : TeaModel {
            /// <summary>
            /// <para>The service discovery labels.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;<b>address</b>&quot;:&quot;127.0.0.1:9090&quot;,&quot;job&quot;:&quot;prometheus&quot;}</para>
            /// </summary>
            [NameInMap("discoveredLabels")]
            [Validation(Required=false)]
            public Dictionary<string, string> DiscoveredLabels { get; set; }

            /// <summary>
            /// <para>The global metrics URL used to access the collection target.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://prometheus.example.com:9090/metrics">http://prometheus.example.com:9090/metrics</a></para>
            /// </summary>
            [NameInMap("globalUrl")]
            [Validation(Required=false)]
            public string GlobalUrl { get; set; }

            /// <summary>
            /// <para>The health status of the collection target.</para>
            /// 
            /// <b>Example:</b>
            /// <para>down</para>
            /// </summary>
            [NameInMap("health")]
            [Validation(Required=false)]
            public string Health { get; set; }

            /// <summary>
            /// <para>The labels of the collection target after relabeling. The key is the label name and the value is the label content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;instance&quot;:&quot;127.0.0.1:9090&quot;,&quot;job&quot;:&quot;prometheus&quot;}</para>
            /// </summary>
            [NameInMap("labels")]
            [Validation(Required=false)]
            public Dictionary<string, string> Labels { get; set; }

            /// <summary>
            /// <para>The error message of the last scrape for the target.</para>
            /// 
            /// <b>Example:</b>
            /// <para>server returned HTTP status 503 Service Unavailable</para>
            /// </summary>
            [NameInMap("lastError")]
            [Validation(Required=false)]
            public string LastError { get; set; }

            /// <summary>
            /// <para>The time of the last scrape for the target.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-01-14T08:30:00.123456789Z</para>
            /// </summary>
            [NameInMap("lastScrape")]
            [Validation(Required=false)]
            public string LastScrape { get; set; }

            /// <summary>
            /// <para>The duration of the last metrics scrape for the target.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.234567891</para>
            /// </summary>
            [NameInMap("lastScrapeDuration")]
            [Validation(Required=false)]
            public double? LastScrapeDuration { get; set; }

            /// <summary>
            /// <para>The number of time series obtained in the last scrape for the target.</para>
            /// 
            /// <b>Example:</b>
            /// <para>120</para>
            /// </summary>
            [NameInMap("lastScrapeSeries")]
            [Validation(Required=false)]
            public long? LastScrapeSeries { get; set; }

            /// <summary>
            /// <para>The name of the scrape pool to which the collection target belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>prometheus</para>
            /// </summary>
            [NameInMap("scrapePool")]
            [Validation(Required=false)]
            public string ScrapePool { get; set; }

            /// <summary>
            /// <para>The URL used by the collector to read metrics from the target.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://127.0.0.1:9090/metrics">http://127.0.0.1:9090/metrics</a></para>
            /// </summary>
            [NameInMap("scrapeUrl")]
            [Validation(Required=false)]
            public string ScrapeUrl { get; set; }

            /// <summary>
            /// <para>The category of the collection target. A value of active indicates an active target, and a value of dropped indicates a dropped target.</para>
            /// 
            /// <b>Example:</b>
            /// <para>active</para>
            /// </summary>
            [NameInMap("state")]
            [Validation(Required=false)]
            public string State { get; set; }

        }

        /// <summary>
        /// <para>The total number of entries returned for the query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>24</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
