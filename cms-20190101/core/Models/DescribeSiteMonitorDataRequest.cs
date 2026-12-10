// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class DescribeSiteMonitorDataRequest : TeaModel {
        /// <summary>
        /// <para>The end time. Supported formats:</para>
        /// <list type="bullet">
        /// <item><description><para>UNIX timestamp: the number of milliseconds that have elapsed since January 1, 1970.</para>
        /// </description></item>
        /// <item><description><para>Format: YYYY-MM-DDThh:mm:ssZ.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1551581437000</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The number of data points to return.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("Length")]
        [Validation(Required=false)]
        public int? Length { get; set; }

        /// <summary>
        /// <para>The name of the metric. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Availability: availability</description></item>
        /// <item><description>ResponseTime: response time</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Availability</para>
        /// </summary>
        [NameInMap("MetricName")]
        [Validation(Required=false)]
        public string MetricName { get; set; }

        /// <summary>
        /// <para>The pagination token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>49f7b317-7645-4cc9-94fd-ea42e5220930ea42e5220930ea42e522****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The statistical period. Unit: seconds. The value must be 60 or an integer multiple of 60.</para>
        /// <remarks>
        /// <para>By default, data is returned based on the minimum period of the probing frequency.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public string Period { get; set; }

        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The start time. Supported formats:</para>
        /// <list type="bullet">
        /// <item><description><para>UNIX timestamp: the number of milliseconds that have elapsed since January 1, 1970.</para>
        /// </description></item>
        /// <item><description><para>Format: YYYY-MM-DDThh:mm:ssZ.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1551579637000</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The task ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>49f7b317-7645-4cc9-94fd-ea42e522****</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The type of monitoring data. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>metric: time series metric monitoring</description></item>
        /// <item><description>event: event monitoring</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>metric</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
