// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class ItemsMetricValuesValue : TeaModel {
        /// <summary>
        /// <para>The primary metric code, which is consistent with the key of MetricValues and the MetricType request parameter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>QUERY_COUNT: The number of query executions.</description></item>
        /// <item><description>CPU_COST: The CPU consumption.</description></item>
        /// <item><description>SHUFFLE_SIZE: The shuffle data volume.</description></item>
        /// <item><description>PEAK_MEMORY: The peak memory consumption.</description></item>
        /// <item><description>SCAN_SIZE: The scan data volume.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CPU_COST</para>
        /// </summary>
        [NameInMap("MetricCode")]
        [Validation(Required=false)]
        public string MetricCode { get; set; }

        /// <summary>
        /// <para>The primary metric name. The mappings are as follows:</para>
        /// <list type="bullet">
        /// <item><description>QUERY_COUNT: QueryCount.</description></item>
        /// <item><description>CPU_COST: OperatorCost.</description></item>
        /// <item><description>SHUFFLE_SIZE: ShuffleSize.</description></item>
        /// <item><description>PEAK_MEMORY: PeakMemory.</description></item>
        /// <item><description>SCAN_SIZE: ScanSize.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OperatorCost</para>
        /// </summary>
        [NameInMap("MetricName")]
        [Validation(Required=false)]
        public string MetricName { get; set; }

        /// <summary>
        /// <para>Indicates whether the metric is the primary metric for the current analysis dimension. Currently, true is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Primary")]
        [Validation(Required=false)]
        public bool? Primary { get; set; }

        /// <summary>
        /// <para>The Time 2 aggregation result for NEW reports. Returned only in NEW reports.</para>
        /// </summary>
        [NameInMap("Time2")]
        [Validation(Required=false)]
        public ItemsMetricValuesValueTime2 Time2 { get; set; }
        public class ItemsMetricValuesValueTime2 : TeaModel {
            /// <summary>
            /// <para>The sum of metric values for valid query minute buckets in Time 2. The unit is determined by MetricCode: times for QUERY_COUNT, seconds for CPU_COST, and GB for SHUFFLE_SIZE, PEAK_MEMORY, and SCAN_SIZE (calculated as 1 GB = 1024³ bytes).</para>
            /// 
            /// <b>Example:</b>
            /// <para>180</para>
            /// </summary>
            [NameInMap("SumValue")]
            [Validation(Required=false)]
            public double? SumValue { get; set; }

            /// <summary>
            /// <para>The display string for the Time 2 sum, including the unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>180s</para>
            /// </summary>
            [NameInMap("SumDisplayValue")]
            [Validation(Required=false)]
            public string SumDisplayValue { get; set; }

            /// <summary>
            /// <para>The average value of valid query minute buckets in Time 2, calculated by dividing the sum by the number of minute buckets that contain queries for this pattern. The unit is determined by MetricCode: times for QUERY_COUNT, seconds for CPU_COST, and GB for SHUFFLE_SIZE, PEAK_MEMORY, and SCAN_SIZE (calculated as 1 GB = 1024³ bytes).</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("AvgValue")]
            [Validation(Required=false)]
            public double? AvgValue { get; set; }

            /// <summary>
            /// <para>The display string for the average value of valid query minute buckets in Time 2, including the unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3s</para>
            /// </summary>
            [NameInMap("AvgDisplayValue")]
            [Validation(Required=false)]
            public string AvgDisplayValue { get; set; }

            /// <summary>
            /// <para>The maximum metric value of a single minute bucket in Time 2. The unit is determined by MetricCode: times for QUERY_COUNT, seconds for CPU_COST, and GB for SHUFFLE_SIZE, PEAK_MEMORY, and SCAN_SIZE (calculated as 1 GB = 1024³ bytes).</para>
            /// 
            /// <b>Example:</b>
            /// <para>9</para>
            /// </summary>
            [NameInMap("MaxValue")]
            [Validation(Required=false)]
            public double? MaxValue { get; set; }

            /// <summary>
            /// <para>The display string for the peak value of a single minute bucket in Time 2, including the unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9s</para>
            /// </summary>
            [NameInMap("MaxDisplayValue")]
            [Validation(Required=false)]
            public string MaxDisplayValue { get; set; }

            /// <summary>
            /// <para>The percentage of the Time 2 sum for this pattern in the total sum of the unfiltered result set for the current report and dimension. A value of 10 indicates 10%.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("SumRatioPercent")]
            [Validation(Required=false)]
            public double? SumRatioPercent { get; set; }

            /// <summary>
            /// <para>The percentage of the Time 2 average value for this pattern in the sum of the average values of all patterns before filtering for the current report and dimension. A value of 10 indicates 10%.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("AvgRatioPercent")]
            [Validation(Required=false)]
            public double? AvgRatioPercent { get; set; }

        }

        /// <summary>
        /// <para>The dual-window comparison of the average value of valid query minute buckets for CHANGED reports. Returned only in CHANGED reports.</para>
        /// </summary>
        [NameInMap("Avg")]
        [Validation(Required=false)]
        public ItemsMetricValuesValueAvg Avg { get; set; }
        public class ItemsMetricValuesValueAvg : TeaModel {
            /// <summary>
            /// <para>The change rate of the average value of valid query minute buckets, calculated as (Time 2 value - Time 1 value) / Time 1 value × 100. A value of 200 indicates a 200% increase. If the Time 1 value is 0, a finite change rate cannot be calculated. In this case, this field may not be returned and should not be considered as 0%.</para>
            /// 
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("ChangeRatePercent")]
            [Validation(Required=false)]
            public double? ChangeRatePercent { get; set; }

            /// <summary>
            /// <para>The average value of valid query minute buckets in Time 1. The unit is determined by MetricCode: times for QUERY_COUNT, seconds for CPU_COST, and GB for SHUFFLE_SIZE, PEAK_MEMORY, and SCAN_SIZE (calculated as 1 GB = 1024³ bytes).</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Time1Value")]
            [Validation(Required=false)]
            public double? Time1Value { get; set; }

            /// <summary>
            /// <para>The display string for the average value of valid query minute buckets in Time 1, including the unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1s</para>
            /// </summary>
            [NameInMap("Time1DisplayValue")]
            [Validation(Required=false)]
            public string Time1DisplayValue { get; set; }

            /// <summary>
            /// <para>The percentage of the Time 1 average value of valid query minute buckets for this pattern in the sum of the corresponding statistical values of all results before filtering for the current report and dimension. A value of 10 indicates 10%.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Time1RatioPercent")]
            [Validation(Required=false)]
            public double? Time1RatioPercent { get; set; }

            /// <summary>
            /// <para>The average value of valid query minute buckets in Time 2. The unit is determined by MetricCode: times for QUERY_COUNT, seconds for CPU_COST, and GB for SHUFFLE_SIZE, PEAK_MEMORY, and SCAN_SIZE (calculated as 1 GB = 1024³ bytes).</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("Time2Value")]
            [Validation(Required=false)]
            public double? Time2Value { get; set; }

            /// <summary>
            /// <para>The display string for the average value of valid query minute buckets in Time 2, including the unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3s</para>
            /// </summary>
            [NameInMap("Time2DisplayValue")]
            [Validation(Required=false)]
            public string Time2DisplayValue { get; set; }

            /// <summary>
            /// <para>The percentage of the Time 2 average value of valid query minute buckets for this pattern in the sum of the corresponding statistical values of all results before filtering for the current report and dimension. A value of 10 indicates 10%.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Time2RatioPercent")]
            [Validation(Required=false)]
            public double? Time2RatioPercent { get; set; }

        }

        /// <summary>
        /// <para>The dual-window comparison of the sum of metric values for valid query minute buckets for CHANGED reports. Returned only in CHANGED reports.</para>
        /// </summary>
        [NameInMap("Sum")]
        [Validation(Required=false)]
        public ItemsMetricValuesValueSum Sum { get; set; }
        public class ItemsMetricValuesValueSum : TeaModel {
            /// <summary>
            /// <para>The change rate of the sum of metric values for valid query minute buckets, calculated as (Time 2 value - Time 1 value) / Time 1 value × 100. A value of 200 indicates a 200% increase. If the Time 1 value is 0, a finite change rate cannot be calculated. In this case, this field may not be returned and should not be considered as 0%.</para>
            /// 
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("ChangeRatePercent")]
            [Validation(Required=false)]
            public double? ChangeRatePercent { get; set; }

            /// <summary>
            /// <para>The sum of metric values for valid query minute buckets in Time 1. The unit is determined by MetricCode: times for QUERY_COUNT, seconds for CPU_COST, and GB for SHUFFLE_SIZE, PEAK_MEMORY, and SCAN_SIZE (calculated as 1 GB = 1024³ bytes).</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("Time1Value")]
            [Validation(Required=false)]
            public double? Time1Value { get; set; }

            /// <summary>
            /// <para>The display string for the sum of metric values for valid query minute buckets in Time 1, including the unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60s</para>
            /// </summary>
            [NameInMap("Time1DisplayValue")]
            [Validation(Required=false)]
            public string Time1DisplayValue { get; set; }

            /// <summary>
            /// <para>The percentage of the Time 1 sum of metric values for valid query minute buckets for this pattern in the sum of the corresponding statistical values of all results before filtering for the current report and dimension. A value of 10 indicates 10%.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Time1RatioPercent")]
            [Validation(Required=false)]
            public double? Time1RatioPercent { get; set; }

            /// <summary>
            /// <para>The sum of metric values for valid query minute buckets in Time 2. The unit is determined by MetricCode: times for QUERY_COUNT, seconds for CPU_COST, and GB for SHUFFLE_SIZE, PEAK_MEMORY, and SCAN_SIZE (calculated as 1 GB = 1024³ bytes).</para>
            /// 
            /// <b>Example:</b>
            /// <para>180</para>
            /// </summary>
            [NameInMap("Time2Value")]
            [Validation(Required=false)]
            public double? Time2Value { get; set; }

            /// <summary>
            /// <para>The display string for the sum of metric values for valid query minute buckets in Time 2, including the unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>180s</para>
            /// </summary>
            [NameInMap("Time2DisplayValue")]
            [Validation(Required=false)]
            public string Time2DisplayValue { get; set; }

            /// <summary>
            /// <para>The percentage of the Time 2 sum of metric values for valid query minute buckets for this pattern in the sum of the corresponding statistical values of all results before filtering for the current report and dimension. A value of 10 indicates 10%.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Time2RatioPercent")]
            [Validation(Required=false)]
            public double? Time2RatioPercent { get; set; }

        }

        /// <summary>
        /// <para>The dual-window comparison of the peak value of a single minute bucket for CHANGED reports. Returned only in CHANGED reports.</para>
        /// </summary>
        [NameInMap("Max")]
        [Validation(Required=false)]
        public ItemsMetricValuesValueMax Max { get; set; }
        public class ItemsMetricValuesValueMax : TeaModel {
            /// <summary>
            /// <para>The change rate of the peak value of a single minute bucket, calculated as (Time 2 value - Time 1 value) / Time 1 value × 100. A value of 200 indicates a 200% increase. If the Time 1 value is 0, a finite change rate cannot be calculated. In this case, this field may not be returned and should not be considered as 0%.</para>
            /// 
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("ChangeRatePercent")]
            [Validation(Required=false)]
            public double? ChangeRatePercent { get; set; }

            /// <summary>
            /// <para>The peak value of a single minute bucket in Time 1. The unit is determined by MetricCode: times for QUERY_COUNT, seconds for CPU_COST, and GB for SHUFFLE_SIZE, PEAK_MEMORY, and SCAN_SIZE (calculated as 1 GB = 1024³ bytes).</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("Time1Value")]
            [Validation(Required=false)]
            public double? Time1Value { get; set; }

            /// <summary>
            /// <para>The display string for the peak value of a single minute bucket in Time 1, including the unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3s</para>
            /// </summary>
            [NameInMap("Time1DisplayValue")]
            [Validation(Required=false)]
            public string Time1DisplayValue { get; set; }

            /// <summary>
            /// <para>The peak value of a single minute bucket in Time 2. The unit is determined by MetricCode: times for QUERY_COUNT, seconds for CPU_COST, and GB for SHUFFLE_SIZE, PEAK_MEMORY, and SCAN_SIZE (calculated as 1 GB = 1024³ bytes).</para>
            /// 
            /// <b>Example:</b>
            /// <para>9</para>
            /// </summary>
            [NameInMap("Time2Value")]
            [Validation(Required=false)]
            public double? Time2Value { get; set; }

            /// <summary>
            /// <para>The display string for the peak value of a single minute bucket in Time 2, including the unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9s</para>
            /// </summary>
            [NameInMap("Time2DisplayValue")]
            [Validation(Required=false)]
            public string Time2DisplayValue { get; set; }

        }

    }

}
