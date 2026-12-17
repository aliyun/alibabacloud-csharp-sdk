// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ens20171110.Models
{
    public class DescribeElbAvailableResourceInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The collection of resource information.</para>
        /// </summary>
        [NameInMap("ElbAvailableResourceInfo")]
        [Validation(Required=false)]
        public List<DescribeElbAvailableResourceInfoResponseBodyElbAvailableResourceInfo> ElbAvailableResourceInfo { get; set; }
        public class DescribeElbAvailableResourceInfoResponseBodyElbAvailableResourceInfo : TeaModel {
            /// <summary>
            /// <para>The product capabilities of the edge zone.</para>
            /// </summary>
            [NameInMap("Ability")]
            [Validation(Required=false)]
            public List<string> Ability { get; set; }

            /// <summary>
            /// <para>The area.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SouthEast</para>
            /// </summary>
            [NameInMap("Area")]
            [Validation(Required=false)]
            public string Area { get; set; }

            /// <summary>
            /// <para>The purchasable quantity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CanBuyCount")]
            [Validation(Required=false)]
            public string CanBuyCount { get; set; }

            /// <summary>
            /// <para>The English name of the edge zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-guangdong-10</para>
            /// </summary>
            [NameInMap("EnName")]
            [Validation(Required=false)]
            public string EnName { get; set; }

            /// <summary>
            /// <para>The ID of the Edge Node Service (ENS) edge zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-guangdong-10</para>
            /// </summary>
            [NameInMap("EnsRegionId")]
            [Validation(Required=false)]
            public string EnsRegionId { get; set; }

            /// <summary>
            /// <para>The specification of the load balancing instance.</para>
            /// </summary>
            [NameInMap("LoadBalancerSpec")]
            [Validation(Required=false)]
            public List<string> LoadBalancerSpec { get; set; }

            /// <summary>
            /// <para>The name of the edge zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The province.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Shanghai</para>
            /// </summary>
            [NameInMap("Province")]
            [Validation(Required=false)]
            public string Province { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. This is a common parameter. Each request has a unique ID that can be used for troubleshooting and issue tracking.</para>
        /// 
        /// <b>Example:</b>
        /// <para>25AAD194-4A37-51CF-B1CA-1E86FDAC23A6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
