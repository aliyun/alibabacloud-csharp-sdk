// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alb20200616.Models
{
    public class UpdateAddressIpVersionRequest : TeaModel {
        /// <summary>
        /// <para>The target IP address version. A value of <c>Ipv4</c> indicates IPv4 single-stack. A value of <c>DualStack</c> indicates IPv4 and IPv6 dual-stack.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DualStack</para>
        /// </summary>
        [NameInMap("AddressIpVersion")]
        [Validation(Required=false)]
        public string AddressIpVersion { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the same value when you retry the same request. The token must be 1 to 64 characters in length and can contain only letters, digits, and hyphens (<c>-</c>).</para>
        /// 
        /// <b>Example:</b>
        /// <para>ettsdgfsdgdfg</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a dry run. A value of <c>true</c> indicates that only the request parameters and business conditions are verified. If the verification passes, <c>DryRunOperation</c> is returned. If the verification fails, a corresponding error is returned. In both cases, the instance is not changed. A value of <c>false</c> is the default value, which indicates that the change is submitted after the verification passes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public string DryRun { get; set; }

        /// <summary>
        /// <para>The ID of the ALB instance to be changed.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alb-bp1b6c6b******</para>
        /// </summary>
        [NameInMap("LoadBalancerId")]
        [Validation(Required=false)]
        public string LoadBalancerId { get; set; }

    }

}
