// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetSpeedResponseBody : TeaModel {
        /// <summary>
        /// <para>The migration speed statistics.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetSpeedResponseBodyData Data { get; set; }
        public class GetSpeedResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of statistics on the migration data volume for each data source.</para>
            /// </summary>
            [NameInMap("detail")]
            [Validation(Required=false)]
            public List<GetSpeedResponseBodyDataDetail> Detail { get; set; }
            public class GetSpeedResponseBodyDataDetail : TeaModel {
                /// <summary>
                /// <para>The data source ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123</para>
                /// </summary>
                [NameInMap("sourceId")]
                [Validation(Required=false)]
                public long? SourceId { get; set; }

                /// <summary>
                /// <para>The data source name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>source_demo</para>
                /// </summary>
                [NameInMap("sourceName")]
                [Validation(Required=false)]
                public string SourceName { get; set; }

                /// <summary>
                /// <para>The list of migration data volumes aggregated by the specified granularity for the data source.</para>
                /// </summary>
                [NameInMap("value")]
                [Validation(Required=false)]
                public List<GetSpeedResponseBodyDataDetailValue> Value { get; set; }
                public class GetSpeedResponseBodyDataDetailValue : TeaModel {
                    /// <summary>
                    /// <para>The actual data volume read for completed migration tasks, in bytes.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1048576000</para>
                    /// </summary>
                    [NameInMap("readSize")]
                    [Validation(Required=false)]
                    public long? ReadSize { get; set; }

                    /// <summary>
                    /// <para>The planned data volume of completed migration tasks, in bytes.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1073741824</para>
                    /// </summary>
                    [NameInMap("size")]
                    [Validation(Required=false)]
                    public long? Size { get; set; }

                    /// <summary>
                    /// <para>The statistical time. The format is yyyy-MM-dd when statistics are collected by day, and yyyy-MM-dd&quot;T&quot;HH when statistics are collected by hour.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2025-01-01</para>
                    /// </summary>
                    [NameInMap("time")]
                    [Validation(Required=false)]
                    public string Time { get; set; }

                }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
