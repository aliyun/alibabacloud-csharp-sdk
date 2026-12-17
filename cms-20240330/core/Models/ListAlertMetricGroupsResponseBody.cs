// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListAlertMetricGroupsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of alert metric groups.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<ListAlertMetricGroupsResponseBodyData> Data { get; set; }
        public class ListAlertMetricGroupsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The unique ID of the alert metric group. You can use a period (.) as a separator to distinguish the hierarchical structure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>group-ecs</para>
            /// </summary>
            [NameInMap("alertMetricGroupId")]
            [Validation(Required=false)]
            public string AlertMetricGroupId { get; set; }

            /// <summary>
            /// <para>The list of supported data source types.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecs,rds,k8s</para>
            /// </summary>
            [NameInMap("datasourceTypes")]
            [Validation(Required=false)]
            public string DatasourceTypes { get; set; }

            /// <summary>
            /// <para>The Chinese description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>用于ECS实例CPU、内存等核心指标监控</para>
            /// </summary>
            [NameInMap("descriptionCn")]
            [Validation(Required=false)]
            public string DescriptionCn { get; set; }

            /// <summary>
            /// <para>The English description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>For monitoring CPU, memory and other core metrics of ECS instances</para>
            /// </summary>
            [NameInMap("descriptionEn")]
            [Validation(Required=false)]
            public string DescriptionEn { get; set; }

            /// <summary>
            /// <para>The Chinese display name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ECS instance monitoring</para>
            /// </summary>
            [NameInMap("displayNameCn")]
            [Validation(Required=false)]
            public string DisplayNameCn { get; set; }

            /// <summary>
            /// <para>The English display name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ECS Instance Monitoring</para>
            /// </summary>
            [NameInMap("displayNameEn")]
            [Validation(Required=false)]
            public string DisplayNameEn { get; set; }

            /// <summary>
            /// <para>The shared filters for metrics under the group. Metrics automatically inherit these filters without the need for redundant definitions at the metric level.</para>
            /// </summary>
            [NameInMap("filters")]
            [Validation(Required=false)]
            public List<AlertRuleAlertMetricFilterDef> Filters { get; set; }

            /// <summary>
            /// <para>The sort priority. A larger value indicates a higher priority among items at the same level.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("orderIndex")]
            [Validation(Required=false)]
            public int? OrderIndex { get; set; }

            /// <summary>
            /// <para>The shared parameters for the group, which are automatically inherited by all metrics. Only read-only text parameters can be defined at the group level. If a parameter value references other parameters, the referenced parameters must be defined first.</para>
            /// </summary>
            [NameInMap("params")]
            [Validation(Required=false)]
            public List<AlertRuleAlertMetricParamDef> Params { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of results to return.</para>
        /// 
        /// <b>Example:</b>
        /// <para>104</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2-4b9f-4a24-9a70-3c1e5b7d2048</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123123-3213-345-9941-345345345</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>66</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
