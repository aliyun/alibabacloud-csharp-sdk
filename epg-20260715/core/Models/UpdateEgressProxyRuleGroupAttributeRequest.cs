// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EPG20260715.Models
{
    public class UpdateEgressProxyRuleGroupAttributeRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request.</para>
        /// <para>You can use the client to generate the value. Make sure that the value is unique across different requests. The ClientToken parameter can contain only ASCII characters.</para>
        /// <remarks>
        /// <para>Note If you do not specify this parameter, the system automatically uses the RequestId of the API request as the ClientToken. The RequestId of each API request is different.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>5A2CFF0E-5718-45B5-9D4D-70B******</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The description of the egress rule group. The description must be 2 to 256 characters in length and can contain Chinese characters, letters, digits, hyphens (-), forward slashes (/), periods (.), and underscores (_).</para>
        /// 
        /// <b>Example:</b>
        /// <para>testEpg</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform only a dry run on the request. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: sends a check request and does not update the rule group. The system checks whether the required parameters are specified, the request format is valid, and the service limits are met. If the request fails the check, the system returns an error. If the request passes the check, the system returns the DryRunOperation error code.</para>
        /// </description></item>
        /// <item><description><para><b>false</b> (default): sends a regular request. If the request passes the check, the system returns an HTTP 2xx status code and performs the operation.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The ID of the egress IP pool associated with the egress rule group. After you specify this parameter, the egress IP pool is associated with the egress rule group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eppool-gw80d96a96ca0b00****</para>
        /// </summary>
        [NameInMap("EgressProxyIpPoolId")]
        [Validation(Required=false)]
        public string EgressProxyIpPoolId { get; set; }

        /// <summary>
        /// <para>The ID of the egress rule group to be updated.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eprg-uf60966a9633667c****</para>
        /// </summary>
        [NameInMap("EgressProxyRuleGroupId")]
        [Validation(Required=false)]
        public string EgressProxyRuleGroupId { get; set; }

        /// <summary>
        /// <para>The name of the egress proxy rule group. The name must be 2 to 128 characters in length and must start with a letter or a Chinese character. It can contain digits, periods (.), underscores (_), and hyphens (-).</para>
        /// 
        /// <b>Example:</b>
        /// <para>testEpg</para>
        /// </summary>
        [NameInMap("EgressProxyRuleGroupName")]
        [Validation(Required=false)]
        public string EgressProxyRuleGroupName { get; set; }

        /// <summary>
        /// <para>The forwarding rule.</para>
        /// </summary>
        [NameInMap("ForwardPolicy")]
        [Validation(Required=false)]
        public UpdateEgressProxyRuleGroupAttributeRequestForwardPolicy ForwardPolicy { get; set; }
        public class UpdateEgressProxyRuleGroupAttributeRequestForwardPolicy : TeaModel {
            /// <summary>
            /// <para>The list of upstream proxies to be added.</para>
            /// </summary>
            [NameInMap("AddUpstreamProxies")]
            [Validation(Required=false)]
            public List<UpdateEgressProxyRuleGroupAttributeRequestForwardPolicyAddUpstreamProxies> AddUpstreamProxies { get; set; }
            public class UpdateEgressProxyRuleGroupAttributeRequestForwardPolicyAddUpstreamProxies : TeaModel {
                /// <summary>
                /// <para>The ID of the upstream proxy. This ID is required for each list item when AddUpstreamProxies is specified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>epus-bp1ab2cd3ef4gh****</para>
                /// </summary>
                [NameInMap("EgressProxyUpstreamId")]
                [Validation(Required=false)]
                public string EgressProxyUpstreamId { get; set; }

            }

            /// <summary>
            /// <para>Required when ForwardPolicy is specified. Direct indicates direct forwarding and clears all upstream proxy associations. UpstreamProxy indicates forwarding through an upstream proxy. You must specify AddUpstreamProxies or RemoveUpstreamProxies, and at least one upstream proxy must be retained after the update.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Direct</para>
            /// </summary>
            [NameInMap("Mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The list of upstream proxies to be disassociated.</para>
            /// </summary>
            [NameInMap("RemoveUpstreamProxies")]
            [Validation(Required=false)]
            public List<UpdateEgressProxyRuleGroupAttributeRequestForwardPolicyRemoveUpstreamProxies> RemoveUpstreamProxies { get; set; }
            public class UpdateEgressProxyRuleGroupAttributeRequestForwardPolicyRemoveUpstreamProxies : TeaModel {
                /// <summary>
                /// <para>The ID of the upstream proxy. This ID is required for each list item when RemoveUpstreamProxies is specified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>epus-bp1ab2cd3ef4gh****</para>
                /// </summary>
                [NameInMap("EgressProxyUpstreamId")]
                [Validation(Required=false)]
                public string EgressProxyUpstreamId { get; set; }

            }

        }

    }

}
