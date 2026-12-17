// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeRegionsResponseBody : TeaModel {
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<DescribeRegionsResponseBodyData> Data { get; set; }
        public class DescribeRegionsResponseBodyData : TeaModel {
            [NameInMap("Endpoints")]
            [Validation(Required=false)]
            public Dictionary<string, DataEndpointsValue> Endpoints { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>cn-hangzhou-center</para>
            /// </summary>
            [NameInMap("ManagementCenter")]
            [Validation(Required=false)]
            public string ManagementCenter { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2C0699D3-4107-5A46-A4C4-E129A5967788</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
