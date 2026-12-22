// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class TriggerCondition : TeaModel {
        /// <summary>
        /// <para>The comparison operator. This parameter is required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>EQ: equal to.</description></item>
        /// <item><description>NE: not equal to.</description></item>
        /// <item><description>GT: greater than.</description></item>
        /// <item><description>LT: less than.</description></item>
        /// <item><description>GE: greater than or equal to.</description></item>
        /// <item><description>LE: less than or equal to.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>LT</para>
        /// </summary>
        [NameInMap("ComparisonOperator")]
        [Validation(Required=false)]
        public string ComparisonOperator { get; set; }

        /// <summary>
        /// <para>The metric name. This parameter is required and cannot be an empty character string. You can view metric names in <a href="https://help.aliyun.com/document_detail/445658.html">Add elastic scaling rules</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>yarn_resourcemanager_queue_PendingVCores</para>
        /// </summary>
        [NameInMap("MetricName")]
        [Validation(Required=false)]
        public string MetricName { get; set; }

        /// <summary>
        /// <para>The statistic name. This parameter is required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>MAX: maximum value.</description></item>
        /// <item><description>MIN: minimum value.</description></item>
        /// <item><description>AVG: average value.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AVG</para>
        /// </summary>
        [NameInMap("Statistics")]
        [Validation(Required=false)]
        public string Statistics { get; set; }

        /// <summary>
        /// <para>The list of metric partition tags.</para>
        /// <h3>For metrics with queue</h3>
        /// <para>Default value:</para>
        /// <para>Tag key: queue_name. Value: root.</para>
        /// <para>When you use metrics with a queue, you can set the queue_name tag to specify the queue. Ensure that you enter the full queue hierarchy name.</para>
        /// <para>Example</para>
        /// <para>Metric name: yarn_resourcemanager_queue_AvailableVCoresPercentage</para>
        /// <para>Tag:
        /// <c>queue_name: root.default.a</c></para>
        /// <h3>For metrics with partition</h3>
        /// <para>Default value:
        /// Tag key: none. Value: none.</para>
        /// <remarks>
        /// <para>For metrics with a partition, you must set the partition_name tag and explicitly specify the partition name.</para>
        /// </remarks>
        /// <para>Example</para>
        /// <para>Metric name: yarn_cluster_availMemoryMBByPartition</para>
        /// <para>Tag: <c>partition_name: DEFAULT_PARTITION</c></para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public List<Tag> Tags { get; set; }

        /// <summary>
        /// <para>The trigger threshold. This parameter is required.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12.5</para>
        /// </summary>
        [NameInMap("Threshold")]
        [Validation(Required=false)]
        public double? Threshold { get; set; }

    }

}
