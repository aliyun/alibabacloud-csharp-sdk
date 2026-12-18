// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ebs20210730.Models
{
    public class DescribeMetricDataShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The aggregation method for the time dimension. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>SUM_OVER_TIME</description></item>
        /// <item><description>COUNT_OVER_TIME</description></item>
        /// <item><description>AVG_OVER_TIME</description></item>
        /// <item><description>MAX_OVER_TIME</description></item>
        /// <item><description>MIN_OVER_TIME</description></item>
        /// <item><description>SUM_OVER_TIME_LCRO: calculates the sum over a left-closed and right-open interval.</description></item>
        /// <item><description>AVG_OVER_TIME_LCRO: calculates the average over a left-closed and right-open interval.</description></item>
        /// <item><description>SUM_OVER_TIME_LORC: calculates the sum over a left-open and right-closed interval.</description></item>
        /// <item><description>AVG_OVER_TIME_LORC: calculates the average over a left-open and right-closed interval.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>AVG_OVER_TIME</para>
        /// </summary>
        [NameInMap("AggreOps")]
        [Validation(Required=false)]
        public string AggreOps { get; set; }

        /// <summary>
        /// <para>The aggregation method across time series. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>NON: Does not perform aggregation.</description></item>
        /// <item><description>SUM: Calculates the sum.</description></item>
        /// <item><description>AVG: Calculates the average.</description></item>
        /// <item><description>COUNT: Calculates the count.</description></item>
        /// <item><description>MAX: Calculates the maximum value.</description></item>
        /// <item><description>MIN: Calculates the minimum value.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>NON</para>
        /// </summary>
        [NameInMap("AggreOverLineOps")]
        [Validation(Required=false)]
        public string AggreOverLineOps { get; set; }

        /// <summary>
        /// <para>The dimension map in JSON format, which specifies the dimensions to query. Valid keys:</para>
        /// <list type="bullet">
        /// <item><description>DiskId: the cloud disk ID, such as d-xxx.</description></item>
        /// <item><description>DeviceType: the cloud disk category. Valid values: system (system cloud disk) and data (data cloud disk).</description></item>
        /// <item><description>DeviceCategory: the cloud disk type, such as cloud_essd.</description></item>
        /// <item><description>EcsInstanceId: the ID of the ECS instance to which the cloud disk is attached, such as i-xxx.</description></item>
        /// <item><description>Azone: the zone, such as cn-hangzhou-a.</description></item>
        /// </list>
        /// <para>The returned results are the intersection of all dimension filter conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;DiskId&quot;:[&quot;d-bp14xxxx&quot;,&quot;d-bp11xxxx&quot;], &quot;DeviceCategory&quot;: [&quot;cloud_essd&quot;]}</para>
        /// </summary>
        [NameInMap("Dimensions")]
        [Validation(Required=false)]
        public string Dimensions { get; set; }

        /// <summary>
        /// <para>The end time to retrieve metric data. The end time cannot be later than the current time. Specify the time in the ISO 8601 standard in the yyyy-MM-ddTHH:mm:ssZ format. The time must be in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2023-11-21T02:00:00Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The list of fields used for grouping and aggregation.</para>
        /// </summary>
        [NameInMap("GroupByLabels")]
        [Validation(Required=false)]
        public string GroupByLabelsShrink { get; set; }

        /// <summary>
        /// <para>The metric name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>disk_bps_percent</description></item>
        /// <item><description>disk_burst_io_count</description></item>
        /// <item><description>disk_iops_percent</description></item>
        /// <item><description>disk_read_block_size</description></item>
        /// <item><description>disk_read_bps</description></item>
        /// <item><description>disk_read_iops</description></item>
        /// <item><description>disk_write_block_size</description></item>
        /// <item><description>disk_write_bps</description></item>
        /// <item><description>disk_write_iops</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>disk_bps_percent</para>
        /// </summary>
        [NameInMap("MetricName")]
        [Validation(Required=false)]
        public string MetricName { get; set; }

        /// <summary>
        /// <para>The interval to retrieve metric data. Unit: seconds. Default value: 5. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>5: 5-second precision. The maximum query time range is 12 hours.</description></item>
        /// <item><description>10: 10-second precision. The maximum query time range is 24 hours.</description></item>
        /// <item><description>60: 60-second precision. The maximum query time range is 7 days.</description></item>
        /// <item><description>300: 300-second precision. The maximum query time range is 30 days.</description></item>
        /// <item><description>600: 600-second precision. The maximum query time range is 30 days.</description></item>
        /// <item><description>3600: 3600-second precision. The maximum query time range is 30 days.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public int? Period { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The start time to retrieve metric data. The earliest start time can be 30 days before the current time. If both the StartTime and EndTime parameters are left empty, the monitoring metrics of the most recent period are queried by default. Specify the time in the ISO 8601 standard in the yyyy-MM-ddTHH:mm:ssZ format. The time must be in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2023-11-21T01:50:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

    }

}
