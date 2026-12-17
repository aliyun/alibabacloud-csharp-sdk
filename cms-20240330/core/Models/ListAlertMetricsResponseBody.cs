// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListAlertMetricsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of alert metrics.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<ListAlertMetricsResponseBodyData> Data { get; set; }
        public class ListAlertMetricsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The pre-filled level for the alert rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CRITICAL</para>
            /// </summary>
            [NameInMap("alertLevel")]
            [Validation(Required=false)]
            public string AlertLevel { get; set; }

            /// <summary>
            /// <para>The Chinese message template for the alert, which allows the frontend to pre-fill the message field when creating a rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CPU使用率超过{param} %</para>
            /// </summary>
            [NameInMap("alertMessageCn")]
            [Validation(Required=false)]
            public string AlertMessageCn { get; set; }

            /// <summary>
            /// <para>The English message template for the alert, which allows the frontend to pre-fill the message field when creating a rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CPU usage exceeds {param}%</para>
            /// </summary>
            [NameInMap("alertMessageEn")]
            [Validation(Required=false)]
            public string AlertMessageEn { get; set; }

            /// <summary>
            /// <para>The unique key of the metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cpu.usage</para>
            /// </summary>
            [NameInMap("alertMetricId")]
            [Validation(Required=false)]
            public string AlertMetricId { get; set; }

            /// <summary>
            /// <para>The unit used to describe the underlying data.</para>
            /// 
            /// <b>Example:</b>
            /// <para>seconds</para>
            /// </summary>
            [NameInMap("baseUnit")]
            [Validation(Required=false)]
            public string BaseUnit { get; set; }

            /// <summary>
            /// <para>The Chinese display name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CPU使用率</para>
            /// </summary>
            [NameInMap("displayNameCn")]
            [Validation(Required=false)]
            public string DisplayNameCn { get; set; }

            /// <summary>
            /// <para>The English display name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CPU Usage</para>
            /// </summary>
            [NameInMap("displayNameEn")]
            [Validation(Required=false)]
            public string DisplayNameEn { get; set; }

            /// <summary>
            /// <para>The Chinese condition description of the alert rule. The referenced param is rendered by the frontend as a user-fillable field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>当CPU使用率大于{param}时触发告警</para>
            /// </summary>
            [NameInMap("displayStatementCn")]
            [Validation(Required=false)]
            public string DisplayStatementCn { get; set; }

            /// <summary>
            /// <para>The Chinese condition description of the alert rule. The referenced param is rendered by the frontend as a user-fillable field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Trigger when CPU usage exceeds {param}</para>
            /// </summary>
            [NameInMap("displayStatementEn")]
            [Validation(Required=false)]
            public string DisplayStatementEn { get; set; }

            /// <summary>
            /// <para>The data duration for the alert rule, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>365</para>
            /// </summary>
            [NameInMap("duration")]
            [Validation(Required=false)]
            public long? Duration { get; set; }

            /// <summary>
            /// <para>The query statement template.</para>
            /// </summary>
            [NameInMap("exprTemplate")]
            [Validation(Required=false)]
            public ListAlertMetricsResponseBodyDataExprTemplate ExprTemplate { get; set; }
            public class ListAlertMetricsResponseBodyDataExprTemplate : TeaModel {
                /// <summary>
                /// <para>The PromQL template.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sum(rate(container_cpu_usage_seconds_total[5m])) by (pod_name)</para>
                /// </summary>
                [NameInMap("tpl")]
                [Validation(Required=false)]
                public string Tpl { get; set; }

                /// <summary>
                /// <para>The expression template type. Valid values: SIMPLE_EXPR_TPL and LOOP_JOIN_EXPR_TPL.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SIMPLE_EXPR_TPL</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The extended properties related to business scenarios:</para>
            /// <list type="bullet">
            /// <item><description>previewPromContent: Used to generate preview charts. The PromQL for the preview chart can differ from the PromQL executed by the actual rule.</description></item>
            /// <item><description>previewPromLabel: Used to generate label filter options in the preview chart.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;previewPromLabel&quot;:&quot;[]&quot;,&quot;previewPromContent&quot;:&quot;{&quot;previewPromQL&quot;:&quot;100 - avg by(instance, ecs_instance_id, ecs_instance_name, ecs_vpc_id, ecs_zone_id, region_id) (rate(node_cpu_seconds_total{mode=\&quot;idle\&quot;}[2m])) * 100 &quot;,&quot;unit&quot;:&quot;%&quot;,&quot;lines&quot;:[]}&quot;}</para>
            /// </summary>
            [NameInMap("extInfo")]
            [Validation(Required=false)]
            public Dictionary<string, string> ExtInfo { get; set; }

            /// <summary>
            /// <para>The shared filter conditions for metrics under the group. Metrics automatically inherit these filter conditions without the need for redundant definitions at the metric level.</para>
            /// </summary>
            [NameInMap("filters")]
            [Validation(Required=false)]
            public List<AlertRuleAlertMetricFilterDef> Filters { get; set; }

            /// <summary>
            /// <para>The key of the group to which the metric belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecs</para>
            /// </summary>
            [NameInMap("group")]
            [Validation(Required=false)]
            public string Group { get; set; }

            /// <summary>
            /// <para>The shared parameters under the group, which are automatically inherited by all metrics. Only read-only text type parameters can be defined at the group level.</para>
            /// <list type="bullet">
            /// <item><description>If a parameter value references other parameters, the referenced parameters must be defined first.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("params")]
            [Validation(Required=false)]
            public List<AlertRuleAlertMetricParamDef> Params { get; set; }

            /// <summary>
            /// <para>The Chinese unit of the metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>%</para>
            /// </summary>
            [NameInMap("unitCn")]
            [Validation(Required=false)]
            public string UnitCn { get; set; }

            /// <summary>
            /// <para>The English unit of the metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>%</para>
            /// </summary>
            [NameInMap("unitEn")]
            [Validation(Required=false)]
            public string UnitEn { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of results to return.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2-1a2b-4cd5-8ef0-123456789abc</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>264C3E89-BE6E-5F82-A484-CE9C2196C7DC</para>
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
