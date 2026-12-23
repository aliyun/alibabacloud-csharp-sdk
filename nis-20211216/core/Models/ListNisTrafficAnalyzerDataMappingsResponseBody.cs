// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class ListNisTrafficAnalyzerDataMappingsResponseBody : TeaModel {
        [NameInMap("Mappings")]
        [Validation(Required=false)]
        public List<ListNisTrafficAnalyzerDataMappingsResponseBodyMappings> Mappings { get; set; }
        public class ListNisTrafficAnalyzerDataMappingsResponseBodyMappings : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>2026-11-02 15:56:53</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public string CreationTime { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>fl-bp1example****</para>
            /// </summary>
            [NameInMap("DataSourceId")]
            [Validation(Required=false)]
            public string DataSourceId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>190681413861****</para>
            /// </summary>
            [NameInMap("DataSourceOwnerId")]
            [Validation(Required=false)]
            public string DataSourceOwnerId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("DataSourceRegionId")]
            [Validation(Required=false)]
            public string DataSourceRegionId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>VpcFlowlog</para>
            /// </summary>
            [NameInMap("DataSourceType")]
            [Validation(Required=false)]
            public string DataSourceType { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>dm-1234567890abcdef****</para>
            /// </summary>
            [NameInMap("MappingId")]
            [Validation(Required=false)]
            public string MappingId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>vpc-flowlog-main</para>
            /// </summary>
            [NameInMap("MappingName")]
            [Validation(Required=false)]
            public string MappingName { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>Added</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>nta-e821ed6cdb504a4e****</para>
            /// </summary>
            [NameInMap("TrafficAnalyzerId")]
            [Validation(Required=false)]
            public string TrafficAnalyzerId { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2A07PfBPlzmmNi/75Qca****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>11111111-2222-3333-4444-555555555555</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
