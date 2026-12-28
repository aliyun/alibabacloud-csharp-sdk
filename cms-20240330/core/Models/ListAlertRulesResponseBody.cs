// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListAlertRulesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of alert rules that meet the query conditions.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<ListAlertRulesResponseBodyData> Data { get; set; }
        public class ListAlertRulesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The unique ID of the alert rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>b3af7daa-7545-4975-a077-81d7f65f299f</para>
            /// </summary>
            [NameInMap("alertRuleId")]
            [Validation(Required=false)]
            public string AlertRuleId { get; set; }

            /// <summary>
            /// <para>The annotations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;message&quot;:&quot;Node instance {{ $tags.instanceId }}, current memory usage is  {{ printf &quot;%.2f&quot; $value }}%.&quot;}</para>
            /// </summary>
            [NameInMap("annotations")]
            [Validation(Required=false)]
            public Dictionary<string, string> Annotations { get; set; }

            /// <summary>
            /// <para>The business source, which indicates the monitoring type and serves as the business source identifier for the rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>log_audit</para>
            /// </summary>
            [NameInMap("bizSource")]
            [Validation(Required=false)]
            public string BizSource { get; set; }

            /// <summary>
            /// <para>The alert condition.</para>
            /// </summary>
            [NameInMap("condition")]
            [Validation(Required=false)]
            public AlertRuleCondition Condition { get; set; }

            /// <summary>
            /// <para>A read-only property that indicates the caller who created the rule if it was not manually created by a user, such as rules from automatic creation in the integration center.</para>
            /// 
            /// <b>Example:</b>
            /// <para>integrationCenter</para>
            /// </summary>
            [NameInMap("createdBy")]
            [Validation(Required=false)]
            public string CreatedBy { get; set; }

            /// <summary>
            /// <para>The datasource config.</para>
            /// </summary>
            [NameInMap("datasource")]
            [Validation(Required=false)]
            public AlertRuleDataSource Datasource { get; set; }

            /// <summary>
            /// <para>The data source type of the alert rule, which is the same as datasource.type. Examples include CMS_BASIC_DS for the CloudMonitor basic monitoring data source and PROMETHEUS_DS for the Prometheus data source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CMS_BASIC_DS</para>
            /// </summary>
            [NameInMap("datasourceType")]
            [Validation(Required=false)]
            public string DatasourceType { get; set; }

            /// <summary>
            /// <para>The display name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Cluster Pod CrashLooping exception</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>Specifies whether the alert rule is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1751608363000</para>
            /// </summary>
            [NameInMap("gmtCreate")]
            [Validation(Required=false)]
            public long? GmtCreate { get; set; }

            /// <summary>
            /// <para>The modification time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1751608363000</para>
            /// </summary>
            [NameInMap("gmtModified")]
            [Validation(Required=false)]
            public long? GmtModified { get; set; }

            /// <summary>
            /// <para>The alert check interval, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("interval")]
            [Validation(Required=false)]
            public long? Interval { get; set; }

            /// <summary>
            /// <para>The labels of the alert rule, which are active and can be used to filter rules or alert events generated by this rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;team&quot;:&quot;system&quot;}</para>
            /// </summary>
            [NameInMap("labels")]
            [Validation(Required=false)]
            public Dictionary<string, string> Labels { get; set; }

            /// <summary>
            /// <para>The alert level.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INFO</para>
            /// </summary>
            [NameInMap("level")]
            [Validation(Required=false)]
            public string Level { get; set; }

            /// <summary>
            /// <para>The notification message content of the alert rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The number of zombie child processes for process {{$tags.comm}} [Username: {{$tags.user}}, PID: {{$tags.pid}}] running on instance {{$tags.instanceId}} is greater than 128. Current value: {{ printf &quot;%.0f&quot; $value }}</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>Specifies whether the alert rule applies to all resources of the specified type in the account and region. A value of true indicates a global scope, and false indicates a non-global scope. This field does not indicate whether the rule is enabled; the enabled status is represented by the enabled field.</para>
            /// </summary>
            [NameInMap("observeResourceGlobalScope")]
            [Validation(Required=false)]
            public bool? ObserveResourceGlobalScope { get; set; }

            /// <summary>
            /// <para>The list of monitored resource IDs associated with the alert rule, represented as a comma-separated string rather than a JSON array. Depending on the resource type, this may include APM service IDs, instance IDs, monitoring task IDs, bucket names, or group IDs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>app-1,app-2</para>
            /// </summary>
            [NameInMap("observeResourceList")]
            [Validation(Required=false)]
            public string ObserveResourceList { get; set; }

            /// <summary>
            /// <para>The monitored resource or entity type associated with the alert rule, such as acs.ecs.instance for ECS instances or apm.service for APM services.</para>
            /// 
            /// <b>Example:</b>
            /// <para>apm.service</para>
            /// </summary>
            [NameInMap("observeResourceType")]
            [Validation(Required=false)]
            public string ObserveResourceType { get; set; }

            /// <summary>
            /// <para>The alert query configuration.</para>
            /// </summary>
            [NameInMap("query")]
            [Validation(Required=false)]
            public AlertRuleQuery Query { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The alert sending configuration.</para>
            /// </summary>
            [NameInMap("send")]
            [Validation(Required=false)]
            public AlertRuleSend Send { get; set; }

            /// <summary>
            /// <para>The bitmap of alert severity levels configured for the rule, not a single level number or the currently triggered level. CRITICAL, ERROR, WARNING, and INFO correspond to bit values 1, 2, 4, and 8, respectively. Multiple levels are combined using bitwise OR. For example, 3 indicates that both CRITICAL and ERROR are configured. The levels are preferentially extracted from the alert condition; if unavailable, the outermost level of the rule is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("severityFlags")]
            [Validation(Required=false)]
            public int? SeverityFlags { get; set; }

            /// <summary>
            /// <para>The current alert status of the rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Ok</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The workspace identifier to which the alert rule belongs. The business source is represented by bizSource, which is different from the workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default-cms-<userId>-cn-hangzhou</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of results to return.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2-ba4d-4b9f-aa24-dcb067a30f1c</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The page number. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A7488E71-8287-5C58-8CB6-7C6758750D9A</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of alert rules that meet the conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>81</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
