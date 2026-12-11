// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Vpc20160428.Models
{
    public class GetAvailableVSwitchCidrResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of available vSwitch CIDR blocks.</para>
        /// </summary>
        [NameInMap("AvailableCidrs")]
        [Validation(Required=false)]
        public List<GetAvailableVSwitchCidrResponseBodyAvailableCidrs> AvailableCidrs { get; set; }
        public class GetAvailableVSwitchCidrResponseBodyAvailableCidrs : TeaModel {
            /// <summary>
            /// <para>The available vSwitch CIDR block.</para>
            /// 
            /// <b>Example:</b>
            /// <para>172.16.0.0/24</para>
            /// </summary>
            [NameInMap("CidrBlock")]
            [Validation(Required=false)]
            public string CidrBlock { get; set; }

            /// <summary>
            /// <para>The instance ID of the IPAM applicable scope.</para>
            /// <para>If the specified VPC is in an IPAM applicable scope where vSwitch conflict detection is enabled, this information is included in the response.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ipam-scope-glfmcyldpm8lsy****</para>
            /// </summary>
            [NameInMap("IpamScopeId")]
            [Validation(Required=false)]
            public string IpamScopeId { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>C6532AA8-D0F7-497F-A8EE-094126D441F5</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public string TotalCount { get; set; }

    }

}
