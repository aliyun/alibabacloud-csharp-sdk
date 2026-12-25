// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListAlertRulesResponseBody : TeaModel {
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<ListAlertRulesResponseBodyData> Data { get; set; }
        public class ListAlertRulesResponseBodyData : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>b3af7daa-7545-4975-a077-81d7f65f299f</para>
            /// </summary>
            [NameInMap("alertRuleId")]
            [Validation(Required=false)]
            public string AlertRuleId { get; set; }

            [NameInMap("annotations")]
            [Validation(Required=false)]
            public Dictionary<string, string> Annotations { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>log_audit</para>
            /// </summary>
            [NameInMap("bizSource")]
            [Validation(Required=false)]
            public string BizSource { get; set; }

            [NameInMap("condition")]
            [Validation(Required=false)]
            public AlertRuleCondition Condition { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>integrationCenter</para>
            /// </summary>
            [NameInMap("createdBy")]
            [Validation(Required=false)]
            public string CreatedBy { get; set; }

            [NameInMap("datasource")]
            [Validation(Required=false)]
            public AlertRuleDataSource Datasource { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>CMS_BASIC_DS</para>
            /// </summary>
            [NameInMap("datasourceType")]
            [Validation(Required=false)]
            public string DatasourceType { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>集群Pod出现CrashLooping异常</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>1751608363000</para>
            /// </summary>
            [NameInMap("gmtCreate")]
            [Validation(Required=false)]
            public long? GmtCreate { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>1751608363000</para>
            /// </summary>
            [NameInMap("gmtModified")]
            [Validation(Required=false)]
            public long? GmtModified { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("interval")]
            [Validation(Required=false)]
            public long? Interval { get; set; }

            [NameInMap("labels")]
            [Validation(Required=false)]
            public Dictionary<string, string> Labels { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>INFO</para>
            /// </summary>
            [NameInMap("level")]
            [Validation(Required=false)]
            public string Level { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>运行在实例{{$tags.instanceId}}上的进程{{$tags.comm}}【用户名：{{$tags.user}}，pid：{{$tags.pid}}】的僵尸子进程数量大于 128，当前值{{ printf &quot;%.0f&quot; $value }}</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            [NameInMap("observeResourceGlobalScope")]
            [Validation(Required=false)]
            public bool? ObserveResourceGlobalScope { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>app-1,app-2</para>
            /// </summary>
            [NameInMap("observeResourceList")]
            [Validation(Required=false)]
            public string ObserveResourceList { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>apm.service</para>
            /// </summary>
            [NameInMap("observeResourceType")]
            [Validation(Required=false)]
            public string ObserveResourceType { get; set; }

            [NameInMap("query")]
            [Validation(Required=false)]
            public AlertRuleQuery Query { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            [NameInMap("send")]
            [Validation(Required=false)]
            public AlertRuleSend Send { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("severityFlags")]
            [Validation(Required=false)]
            public int? SeverityFlags { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>Ok</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>default-cms-<userId>-cn-hangzhou</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2-ba4d-4b9f-aa24-dcb067a30f1c</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>A7488E71-8287-5C58-8CB6-7C6758750D9A</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>81</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
