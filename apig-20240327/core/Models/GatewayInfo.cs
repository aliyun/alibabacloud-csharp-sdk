// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class GatewayInfo : TeaModel {
        /// <summary>
        /// <para>The gateway DPI engine version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2.0.7</para>
        /// </summary>
        [NameInMap("engineVersion")]
        [Validation(Required=false)]
        public string EngineVersion { get; set; }

        /// <summary>
        /// <para>The gateway instance edition. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Professional: standard instance.</description></item>
        /// <item><description>Serverless: Serverless.</description></item>
        /// <item><description>MultiTenantServerless: multi-tenant Serverless.</description></item>
        /// <item><description>Unknown: unknown.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>MultiTenantServerless</para>
        /// </summary>
        [NameInMap("gatewayEdition")]
        [Validation(Required=false)]
        public string GatewayEdition { get; set; }

        /// <summary>
        /// <para>The gateway ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-cq7og15lhtgi6qasrj60</para>
        /// </summary>
        [NameInMap("gatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The gateway name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>apitest-gw</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The VPC information.</para>
        /// </summary>
        [NameInMap("vpcInfo")]
        [Validation(Required=false)]
        public GatewayInfoVpcInfo VpcInfo { get; set; }
        public class GatewayInfoVpcInfo : TeaModel {
            /// <summary>
            /// <para>The VPC name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>VPC for the pre-release environment of the product center</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The VPC ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-uf664nyle5kh***</para>
            /// </summary>
            [NameInMap("vpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

        }

    }

}
