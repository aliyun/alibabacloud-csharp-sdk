// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DescribeMetricDataForAlertPreviewRequest : TeaModel {
        /// <summary>
        /// <para>The comparison direction.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gt</para>
        /// </summary>
        [NameInMap("comparator")]
        [Validation(Required=false)]
        public string Comparator { get; set; }

        /// <summary>
        /// <para>The detection condition configuration (V2, recommended).</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;type&quot;:&quot;APM_SIMPLE_CONDITION&quot;,&quot;operator&quot;:&quot;GT&quot;,&quot;aggregate&quot;:&quot;AVG&quot;,&quot;thresholdList&quot;:[{&quot;severity&quot;:&quot;CRITICAL&quot;,&quot;threshold&quot;:1000}]}</para>
        /// </summary>
        [NameInMap("conditionConfig")]
        [Validation(Required=false)]
        public string ConditionConfig { get; set; }

        /// <summary>
        /// <para>The applicable data source types: APM_DS and PROMETHEUS_DS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;type&quot;:&quot;PROMETHEUS_DS&quot;,&quot;regionId&quot;:&quot;cn-hangzhou&quot;,&quot;instanceId&quot;:&quot;prom-xxxxxxx&quot;}</para>
        /// </summary>
        [NameInMap("datasource")]
        [Validation(Required=false)]
        public string Datasource { get; set; }

        /// <summary>
        /// <para>The datasource config (V2, recommended).</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;type&quot;:&quot;APM&quot;,&quot;regionId&quot;:&quot;cn-hangzhou&quot;}</para>
        /// </summary>
        [NameInMap("datasourceConfig")]
        [Validation(Required=false)]
        public string DatasourceConfig { get; set; }

        /// <summary>
        /// <para>The threshold direction.</para>
        /// 
        /// <b>Example:</b>
        /// <para>upper</para>
        /// </summary>
        [NameInMap("direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

        /// <summary>
        /// <para>The end timestamp of the query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1790000187</para>
        /// </summary>
        [NameInMap("endTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The forecast horizon in seconds for the baseline preview.</para>
        /// 
        /// <b>Example:</b>
        /// <para>21600</para>
        /// </summary>
        [NameInMap("forecastHorizonSecs")]
        [Validation(Required=false)]
        public int? ForecastHorizonSecs { get; set; }

        /// <summary>
        /// <para>The maximum number of time series returned during a standard curve preview.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("limit")]
        [Validation(Required=false)]
        public int? Limit { get; set; }

        /// <summary>
        /// <para>The preview action.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alertCountPreview</para>
        /// </summary>
        [NameInMap("previewAction")]
        [Validation(Required=false)]
        public string PreviewAction { get; set; }

        /// <summary>
        /// <para>The PromQL or custom query statement used to retrieve metric data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;type&quot;:&quot;PROMQL_QUERY&quot;,&quot;expr&quot;:&quot;sum(rate(container_cpu_usage_seconds_total[5m])) by (pod_name)&quot;,&quot;checkAfterDataComplete&quot;:true,&quot;duration&quot;:60}</para>
        /// </summary>
        [NameInMap("query")]
        [Validation(Required=false)]
        public string Query { get; set; }

        /// <summary>
        /// <para>The query configuration (V2, recommended).</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;type&quot;:&quot;APM_MULTI_QUERY&quot;,&quot;serviceIdList&quot;:[&quot;svc-001&quot;],&quot;measureList&quot;:[{&quot;measureCode&quot;:&quot;responseTime&quot;,&quot;windowSecs&quot;:60,&quot;groupBy&quot;:[&quot;serviceName&quot;,&quot;endpoint&quot;]}]}</para>
        /// </summary>
        [NameInMap("queryConfig")]
        [Validation(Required=false)]
        public string QueryConfig { get; set; }

        /// <summary>
        /// <para>The index of the multi-subquery.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("queryIndex")]
        [Validation(Required=false)]
        public int? QueryIndex { get; set; }

        /// <summary>
        /// <para>The start timestamp of the query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1790000007</para>
        /// </summary>
        [NameInMap("startTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The playback threshold.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("threshold")]
        [Validation(Required=false)]
        public double? Threshold { get; set; }

        /// <summary>
        /// <para>The workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-cms-1654218***343050-cn-hangzhou</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
