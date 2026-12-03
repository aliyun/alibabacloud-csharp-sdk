// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.STAROps20260428.Models
{
    public class ListSatellitesResponseBody : TeaModel {
        /// <summary>
        /// <para>The maximum number of entries per page used for this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next page. An empty string indicates that no more results are available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-next-token</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0E5B3C2A-1D4F-4A6B-8C9D-7E1F2A3B4C5D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of environment agents. Bound tokens are not included.</para>
        /// </summary>
        [NameInMap("satellites")]
        [Validation(Required=false)]
        public List<ListSatellitesResponseBodySatellites> Satellites { get; set; }
        public class ListSatellitesResponseBodySatellites : TeaModel {
            /// <summary>
            /// <para>The creation time in ISO 8601 format (UTC), accurate to seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-13T08:00:00Z</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the environment agent. If not set, the value is an empty string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Environment agent in the production network</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The ID of the environment agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sat-0123456789abcdef</para>
            /// </summary>
            [NameInMap("satelliteId")]
            [Validation(Required=false)]
            public string SatelliteId { get; set; }

            /// <summary>
            /// <para>The name of the environment agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>prod-network</para>
            /// </summary>
            [NameInMap("satelliteName")]
            [Validation(Required=false)]
            public string SatelliteName { get; set; }

            /// <summary>
            /// <para>The last update time in ISO 8601 format (UTC), accurate to seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-13T08:00:00Z</para>
            /// </summary>
            [NameInMap("updateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

        }

        /// <summary>
        /// <para>The total number of environment agents.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public long? Total { get; set; }

    }

}
