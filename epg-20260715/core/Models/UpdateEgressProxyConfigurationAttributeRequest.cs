// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EPG20260715.Models
{
    public class UpdateEgressProxyConfigurationAttributeRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request.</para>
        /// <para>You can use the client to generate the value, but you must ensure that it is unique among different requests. The client token can contain only ASCII characters.</para>
        /// <remarks>
        /// <para>Note If you do not specify this parameter, the system automatically uses the RequestId of the API request as the client token. The RequestId of each API request is different.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>5A2CFF0E-5718-45B5-9D4D-70B******</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The default actions to be executed in each effective phase (PreDns, PreRequest, and PostResponse) when traffic does not hit any rules.</para>
        /// </summary>
        [NameInMap("DefaultRulePhaseActions")]
        [Validation(Required=false)]
        public UpdateEgressProxyConfigurationAttributeRequestDefaultRulePhaseActions DefaultRulePhaseActions { get; set; }
        public class UpdateEgressProxyConfigurationAttributeRequestDefaultRulePhaseActions : TeaModel {
            /// <summary>
            /// <para>The default action to be executed in the PostResponse phase (after the response is returned) when traffic does not hit any rules. This phase supports only the Allow value (default), which allows the traffic.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Allow</para>
            /// </summary>
            [NameInMap("PostResponse")]
            [Validation(Required=false)]
            public string PostResponse { get; set; }

            /// <summary>
            /// <para>The default action to be executed in the PreDns phase (before DNS resolution) when traffic does not hit any rules. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Allow</b>: allows the traffic.</para>
            /// </description></item>
            /// <item><description><para><b>Deny</b>: denies the traffic.</para>
            /// </description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Allow</para>
            /// </summary>
            [NameInMap("PreDns")]
            [Validation(Required=false)]
            public string PreDns { get; set; }

            /// <summary>
            /// <para>The default action to be executed in the PreRequest phase (before request forwarding) when traffic does not hit any rules. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Allow</b>: allows the traffic.</para>
            /// </description></item>
            /// <item><description><para><b>Deny</b>: denies the traffic.</para>
            /// </description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Allow</para>
            /// </summary>
            [NameInMap("PreRequest")]
            [Validation(Required=false)]
            public string PreRequest { get; set; }

        }

        /// <summary>
        /// <para>The description of the egress proxy configuration. The description must be 2 to 256 characters in length, and can contain letters, digits, hyphens (-), forward slashes (/), periods (.), and underscores (_).</para>
        /// 
        /// <b>Example:</b>
        /// <para>testEpg</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform only a dry run. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: performs a dry run and does not update the configuration. The system checks whether required parameters are specified, the request format, and service limits. If the request fails the dry run, an error is returned. If the request passes the dry run, the DryRunOperation error code is returned.</para>
        /// </description></item>
        /// <item><description><para><b>false</b> (default): performs a dry run and sends the request. If the request passes the dry run, an HTTP 2xx status code is returned and the operation is performed.</para>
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
        /// <para>The ID of the egress proxy configuration.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>epc-gw80d16a969933e7****</para>
        /// </summary>
        [NameInMap("EgressProxyConfigurationId")]
        [Validation(Required=false)]
        public string EgressProxyConfigurationId { get; set; }

        /// <summary>
        /// <para>The name of the egress proxy configuration. The name must be 2 to 128 characters in length, start with a letter or a Chinese character, and can contain digits, periods (.), underscores (_), and hyphens (-).</para>
        /// 
        /// <b>Example:</b>
        /// <para>testEpg</para>
        /// </summary>
        [NameInMap("EgressProxyConfigurationName")]
        [Validation(Required=false)]
        public string EgressProxyConfigurationName { get; set; }

        /// <summary>
        /// <para>The list of referenced egress proxy rule groups.</para>
        /// </summary>
        [NameInMap("EgressProxyRuleGroups")]
        [Validation(Required=false)]
        public List<UpdateEgressProxyConfigurationAttributeRequestEgressProxyRuleGroups> EgressProxyRuleGroups { get; set; }
        public class UpdateEgressProxyConfigurationAttributeRequestEgressProxyRuleGroups : TeaModel {
            /// <summary>
            /// <para>The ID of the egress proxy rule group.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eprg-gw80bb6a95380edb****</para>
            /// </summary>
            [NameInMap("EgressProxyRuleGroupId")]
            [Validation(Required=false)]
            public string EgressProxyRuleGroupId { get; set; }

            /// <summary>
            /// <para>The priority of the egress proxy rule group in the egress proxy configuration. Valid values: 1 to 1000. A smaller value indicates a higher priority.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("Priority")]
            [Validation(Required=false)]
            public int? Priority { get; set; }

        }

    }

}
