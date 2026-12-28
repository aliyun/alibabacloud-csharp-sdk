// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyBinarySecurityPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The cluster information.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Namespaces&quot;:[&quot;default&quot;],&quot;ClusterId&quot;:&quot;c9f5b93a8da8f4341b77***********&quot;},{&quot;Namespaces&quot;:[&quot;default&quot;],&quot;ClusterId&quot;:&quot;cc12429dbb8f644f690b0***********&quot;}]</para>
        /// </summary>
        [NameInMap("Clusters")]
        [Validation(Required=false)]
        public string Clusters { get; set; }

        /// <summary>
        /// <para>The policy name.</para>
        /// <para>This parameter is required. If this parameter is not specified, the service returns InvalidParam (HTTP 400).</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-policy-04-11</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The policy content in JSON format. Valid keys:</para>
        /// <list type="bullet">
        /// <item><description><b>policyMode</b>: the policy type. Default value: requireAttestor.</description></item>
        /// <item><description><b>requiredAttestors</b>: the required attestors.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;PolicyMode&quot;:&quot;requireAttestor&quot;,&quot;RequiredAttestors&quot;:[&quot;test-xcs-04-11-****&quot;]}</para>
        /// </summary>
        [NameInMap("Policy")]
        [Validation(Required=false)]
        public string Policy { get; set; }

        /// <summary>
        /// <para>The remark.</para>
        /// <para>This parameter is required. If this parameter is not specified, the service returns InvalidParam (HTTP 400).</para>
        /// 
        /// <b>Example:</b>
        /// <para>Remark</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The source IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>115.213.XX.XX</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

        /// <summary>
        /// <para>Settings to enable or disable the policy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>enabled</b>: enables the mitigation policies.</description></item>
        /// <item><description><b>disabled</b>: disables the mitigation policies.</description></item>
        /// </list>
        /// <para>This parameter is required. If this parameter is not specified, the service returns InvalidParam (HTTP 400).</para>
        /// 
        /// <b>Example:</b>
        /// <para>enabled</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
