// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DescribeMetricDataForAlertPreviewResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of metric data, where each element represents a time series.</para>
        /// </summary>
        [NameInMap("metricList")]
        [Validation(Required=false)]
        public List<DescribeMetricDataForAlertPreviewResponseBodyMetricList> MetricList { get; set; }
        public class DescribeMetricDataForAlertPreviewResponseBodyMetricList : TeaModel {
            /// <summary>
            /// <para>The set of labels.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;gitUID&quot;:&quot;25f8bb79a3a90eb06a9ac7fad0c7d380&quot;,&quot;platform&quot;:&quot;github&quot;}</para>
            /// </summary>
            [NameInMap("labels")]
            [Validation(Required=false)]
            public Dictionary<string, object> Labels { get; set; }

            /// <summary>
            /// <para>The list of data points.</para>
            /// </summary>
            [NameInMap("points")]
            [Validation(Required=false)]
            public List<DescribeMetricDataForAlertPreviewResponseBodyMetricListPoints> Points { get; set; }
            public class DescribeMetricDataForAlertPreviewResponseBodyMetricListPoints : TeaModel {
                /// <summary>
                /// <para>The timestamp of the data point in seconds, returned as a string.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1790000007</para>
                /// </summary>
                [NameInMap("t")]
                [Validation(Required=false)]
                public string T { get; set; }

                /// <summary>
                /// <para>The value in string format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>&quot;0.8&quot;</para>
                /// </summary>
                [NameInMap("v")]
                [Validation(Required=false)]
                public string V { get; set; }

            }

        }

        /// <summary>
        /// <para>The response body of the preview action.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;seriesCount&quot;:0,&quot;series&quot;:[],&quot;totalSeriesCount&quot;:0,&quot;truncated&quot;:false,&quot;meta&quot;:{&quot;aggregateMode&quot;:&quot;none&quot;}}</para>
        /// </summary>
        [NameInMap("previewResult")]
        [Validation(Required=false)]
        public object PreviewResult { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0B9377D9-C56B-5C2E-A8A4-************</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of warnings returned by the preview query.</para>
        /// </summary>
        [NameInMap("warnings")]
        [Validation(Required=false)]
        public List<string> Warnings { get; set; }

    }

}
