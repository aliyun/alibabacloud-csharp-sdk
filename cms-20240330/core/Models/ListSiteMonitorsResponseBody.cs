// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListSiteMonitorsResponseBody : TeaModel {
        /// <summary>
        /// <para>The maximum number of entries returned on a single page for this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token used to query the next page. Pass this value as is to the nextToken parameter in the next request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AQIDBAUGBwgJCgsMDQ4PEA</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The page number in the paginated results, returned as a string. When filtering by resource group or resource tag, 1 is returned. To continue querying, use nextToken.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public string PageNumber { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used to query call records and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F2691B24-5D17-4F88-9D37-7BA39E621F54</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of site monitoring tasks returned by this query.</para>
        /// </summary>
        [NameInMap("siteMonitors")]
        [Validation(Required=false)]
        public List<ListSiteMonitorsResponseBodySiteMonitors> SiteMonitors { get; set; }
        public class ListSiteMonitorsResponseBodySiteMonitors : TeaModel {
            /// <summary>
            /// <para>The address of the monitored object for the node. The address format varies depending on the probe task type.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example.com/health">https://example.com/health</a></para>
            /// </summary>
            [NameInMap("address")]
            [Validation(Required=false)]
            public string Address { get; set; }

            /// <summary>
            /// <para>The type of the detection point group that executes the probe. A value of PC indicates a PC detection point group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PC</para>
            /// </summary>
            [NameInMap("agentGroup")]
            [Validation(Required=false)]
            public string AgentGroup { get; set; }

            /// <summary>
            /// <para>The time when the site monitoring task was created, returned as a datetime string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-15 09:30:00</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The interval for scheduled probing. The interval is measured in minutes for minute-level tasks and in milliseconds for millisecond-level tasks. A value of 0 indicates a one-time probe.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("interval")]
            [Validation(Required=false)]
            public int? Interval { get; set; }

            /// <summary>
            /// <para>The probe task configuration, returned as a JSON string. The configuration content varies depending on the task type. For example, HTTP probes can include the request method and timeout period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;diagnosis_ping&quot;:false,&quot;http_method&quot;:&quot;get&quot;,&quot;ip_network&quot;:&quot;v4&quot;,&quot;diagnosis_mtr&quot;:false,&quot;assertions&quot;:[{&quot;type&quot;:&quot;response_time&quot;,&quot;operator&quot;:&quot;lessThan&quot;,&quot;target&quot;:5000}],&quot;time_out&quot;:60000}</para>
            /// </summary>
            [NameInMap("option")]
            [Validation(Required=false)]
            public string Option { get; set; }

            /// <summary>
            /// <para>The region of the resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The ID of the resource group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rg-aek2example1234</para>
            /// </summary>
            [NameInMap("resourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>The resource tags.</para>
            /// </summary>
            [NameInMap("tags")]
            [Validation(Required=false)]
            public List<ListSiteMonitorsResponseBodySiteMonitorsTags> Tags { get; set; }
            public class ListSiteMonitorsResponseBodySiteMonitorsTags : TeaModel {
                /// <summary>
                /// <para>The key of the resource tag.</para>
                /// 
                /// <b>Example:</b>
                /// <para>team</para>
                /// </summary>
                [NameInMap("key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The value of the resource tag, paired with the key of the same tag.</para>
                /// 
                /// <b>Example:</b>
                /// <para>a</para>
                /// </summary>
                [NameInMap("value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The ID of the site monitoring task, which can be used as a filter value for the taskId request parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>b6e69c04-8034-4cec-8c57-74dbf437f045</para>
            /// </summary>
            [NameInMap("taskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The name of the site monitoring task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>health-check</para>
            /// </summary>
            [NameInMap("taskName")]
            [Validation(Required=false)]
            public string TaskName { get; set; }

            /// <summary>
            /// <para>The running status of the site monitoring task. A value of 1 indicates that the task is running.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("taskState")]
            [Validation(Required=false)]
            public int? TaskState { get; set; }

            /// <summary>
            /// <para>The probe type of the site monitoring task, such as HTTP, PING, or DNS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HTTP</para>
            /// </summary>
            [NameInMap("taskType")]
            [Validation(Required=false)]
            public string TaskType { get; set; }

            /// <summary>
            /// <para>The time when the site monitoring task record was updated, returned as a datetime string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-16 10:45:00</para>
            /// </summary>
            [NameInMap("updateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

        }

        /// <summary>
        /// <para>The total number of tasks that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
