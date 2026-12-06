// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class DescribeRegionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of MaxCompute regions.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<DescribeRegionsResponseBodyData> Data { get; set; }
        public class DescribeRegionsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The English name of the region.</para>
            /// 
            /// <b>Example:</b>
            /// <para>China (Hangzhou)</para>
            /// </summary>
            [NameInMap("enName")]
            [Validation(Required=false)]
            public string EnName { get; set; }

            /// <summary>
            /// <para>The region name displayed in the requested language.</para>
            /// 
            /// <b>Example:</b>
            /// <para>China East 1 (Hangzhou)</para>
            /// </summary>
            [NameInMap("localName")]
            [Validation(Required=false)]
            public string LocalName { get; set; }

            /// <summary>
            /// <para>The MaxCompute endpoint of the region.</para>
            /// 
            /// <b>Example:</b>
            /// <para>maxcompute.cn-hangzhou.aliyuncs.com</para>
            /// </summary>
            [NameInMap("regionEndpoint")]
            [Validation(Required=false)]
            public string RegionEndpoint { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

        }

        /// <summary>
        /// <para>The request ID of the current call, which can be used to query request logs and troubleshoot exceptions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A9E5C7F4-42AC-4FFA-9019-B6B2B57983EF</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
