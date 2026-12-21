// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListManagedCollectorRuntimeVersionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The query results on the current page. To query the next page, use the nextToken value returned in the response.</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListManagedCollectorRuntimeVersionsResponseBodyItems> Items { get; set; }
        public class ListManagedCollectorRuntimeVersionsResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The open-source version number of the Collector. The available values are returned by the ListManagedCollectorRuntimeVersions operation in the current region. When you switch versions, you must also submit a complete configYaml that matches the target version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.165.0</para>
            /// </summary>
            [NameInMap("collectorVersion")]
            [Validation(Required=false)]
            public string CollectorVersion { get; set; }

            /// <summary>
            /// <para>The list of component names supported by the current Collector version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;otlp&quot;]</para>
            /// </summary>
            [NameInMap("components")]
            [Validation(Required=false)]
            public List<string> Components { get; set; }

            /// <summary>
            /// <para>The initial native YAML example for this version. Before you create an instance, adjust the example based on the actual receiving protocol and data processing requirements, and submit it as configYaml.</para>
            /// 
            /// <b>Example:</b>
            /// <para>receivers:\n  otlp:\n    protocols:\n      grpc: {}\n      http: {}\nprocessors:\n  batch: {}\nservice:\n  pipelines:\n    traces:\n      receivers: [otlp]\n      processors: [batch]\n      exporters: [otlp_grpc/arms]\n</para>
            /// </summary>
            [NameInMap("exampleYaml")]
            [Validation(Required=false)]
            public string ExampleYaml { get; set; }

            /// <summary>
            /// <para>Specifies whether the Collector version is recommended in the current region. A value of true indicates that the version is recommended. A value of false indicates that the version is available but not recommended.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("recommended")]
            [Validation(Required=false)]
            public bool? Recommended { get; set; }

        }

        /// <summary>
        /// <para>The actual page size used. If this parameter is omitted or set to 0, the default value 20 is used. The maximum value is 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next page. An empty value indicates that no more pages are available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDowLjE2NS4w</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. You can use this ID to locate the request on the server and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
