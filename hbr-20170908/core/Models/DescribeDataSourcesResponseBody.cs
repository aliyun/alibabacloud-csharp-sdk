// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class DescribeDataSourcesResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. A value of 200 indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The list of data sources.</para>
        /// </summary>
        [NameInMap("DataSources")]
        [Validation(Required=false)]
        public List<DescribeDataSourcesResponseBodyDataSources> DataSources { get; set; }
        public class DescribeDataSourcesResponseBodyDataSources : TeaModel {
            /// <summary>
            /// <para>The ID of the client group used to access the data source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cl-0003jyv******fsku5m</para>
            /// </summary>
            [NameInMap("ClusterId")]
            [Validation(Required=false)]
            public string ClusterId { get; set; }

            /// <summary>
            /// <para>The connection information of the data source, which describes how to access the data source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///     &quot;dataServerAddresses&quot;: [
            ///         {
            ///             &quot;host&quot;: &quot;123.123.123.123&quot;,
            ///             &quot;port&quot;: &quot;8080&quot;
            ///         }
            ///     ],
            ///     &quot;sharePath&quot;: &quot;/share&quot;,
            ///     &quot;mountOptions&quot;: &quot;vers=3&quot;,
            ///     &quot;fileSystemType&quot;: &quot;nfs&quot;
            /// }</para>
            /// </summary>
            [NameInMap("ConnectionInfo")]
            [Validation(Required=false)]
            public string ConnectionInfo { get; set; }

            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1770257653</para>
            /// </summary>
            [NameInMap("CreatedTime")]
            [Validation(Required=false)]
            public long? CreatedTime { get; set; }

            /// <summary>
            /// <para>The ID of the data source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ds-000******2nqeo</para>
            /// </summary>
            [NameInMap("DataSourceId")]
            [Validation(Required=false)]
            public string DataSourceId { get; set; }

            /// <summary>
            /// <para>The name of the data source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>COMMON_NAS</para>
            /// </summary>
            [NameInMap("DataSourceName")]
            [Validation(Required=false)]
            public string DataSourceName { get; set; }

            /// <summary>
            /// <para>The type of the data source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>COMMON_NAS</para>
            /// </summary>
            [NameInMap("DataSourceType")]
            [Validation(Required=false)]
            public string DataSourceType { get; set; }

            /// <summary>
            /// <para>The filter that specifies the files to exclude. This parameter is used only for data source analysis in the archiving feature. Do not use it in other scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[
            ///       &quot;/home/alice/log&quot;
            /// ]</para>
            /// </summary>
            [NameInMap("Exclude")]
            [Validation(Required=false)]
            public string Exclude { get; set; }

            /// <summary>
            /// <para>The filter that specifies the files to include. This parameter is used only for data source analysis in the archiving feature. Do not use it in other scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[
            ///       &quot;/home/alice&quot;,
            ///       &quot;/home/bob&quot;
            /// ]</para>
            /// </summary>
            [NameInMap("Include")]
            [Validation(Required=false)]
            public string Include { get; set; }

            /// <summary>
            /// <para>Indicates whether the index is available. This parameter is used only for data source analysis in the archiving feature. Do not use it in other scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IndexAvailable")]
            [Validation(Required=false)]
            public bool? IndexAvailable { get; set; }

            /// <summary>
            /// <para>The index level. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>OFF: No index is created.</description></item>
            /// <item><description>META: Metadata index.</description></item>
            /// <item><description>ALL: Full-text index. <b>[Deprecated]</b></description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>META</para>
            /// </summary>
            [NameInMap("IndexLevel")]
            [Validation(Required=false)]
            public string IndexLevel { get; set; }

            /// <summary>
            /// <para>The index update time. This parameter is used only for data source analysis in the archiving feature. Do not use it in other scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1745454604</para>
            /// </summary>
            [NameInMap("IndexUpdateTime")]
            [Validation(Required=false)]
            public bool? IndexUpdateTime { get; set; }

            /// <summary>
            /// <para>Indicates whether an index is being created. This parameter is used only for data source analysis in the archiving feature. Do not use it in other scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Indexing")]
            [Validation(Required=false)]
            public bool? Indexing { get; set; }

            /// <summary>
            /// <para>The data source analysis options. This parameter is used only for data source analysis in the archiving feature. Do not use it in other scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("Options")]
            [Validation(Required=false)]
            public string Options { get; set; }

            /// <summary>
            /// <para>The list of paths for data source analysis. This parameter is used only for data source analysis in the archiving feature. Do not use it in other scenarios.</para>
            /// </summary>
            [NameInMap("Paths")]
            [Validation(Required=false)]
            public List<string> Paths { get; set; }

            /// <summary>
            /// <para>The ID of the analysis plan. This parameter is used only for data source analysis in the archiving feature. Do not use it in other scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>plan-123***7890</para>
            /// </summary>
            [NameInMap("PlanId")]
            [Validation(Required=false)]
            public string PlanId { get; set; }

            /// <summary>
            /// <para>The execution cycle. This parameter is used only for data source analysis in the archiving feature. Do not use it in other scenarios. Format: I{startTime}{interval}. This indicates that a task is executed every {interval} starting from {startTime}. startTime: the start time, which is a UNIX timestamp in seconds. interval: an ISO 8601 time interval. For example, PT1H indicates an interval of one hour, and P1D indicates an interval of one day.</para>
            /// 
            /// <b>Example:</b>
            /// <para>I|1729493847|P1D</para>
            /// </summary>
            [NameInMap("Schedule")]
            [Validation(Required=false)]
            public string Schedule { get; set; }

            /// <summary>
            /// <para>The throttling limit. This parameter is used only for data source analysis in the archiving feature. Do not use it in other scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6:21:10240</para>
            /// </summary>
            [NameInMap("SpeedLimit")]
            [Validation(Required=false)]
            public string SpeedLimit { get; set; }

            /// <summary>
            /// <para>The update time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1745454604</para>
            /// </summary>
            [NameInMap("UpdatedTime")]
            [Validation(Required=false)]
            public long? UpdatedTime { get; set; }

        }

        /// <summary>
        /// <para>The message returned. If the request is successful, &quot;successful&quot; is returned. If an error occurs, the corresponding error message is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Minimum value: 1. Maximum value: 99. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>36A5CD24-<b><b>-</b></b>-****-5F30C3F1753F</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The request is successful.</description></item>
        /// <item><description>false: The request fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of data sources.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
