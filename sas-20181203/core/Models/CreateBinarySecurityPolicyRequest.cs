// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class CreateBinarySecurityPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The cluster information.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;ClusterId&quot;:&quot;cc12429dbb8f644f690b0623fb52b4737&quot;,&quot;Namespaces&quot;:[&quot;default&quot;]},{&quot;ClusterId&quot;:&quot;c9f5b93a8da8f4341b774d79fdbcedb3c&quot;,&quot;Namespaces&quot;:[&quot;default&quot;]}]</para>
        /// </summary>
        [NameInMap("Clusters")]
        [Validation(Required=false)]
        public string Clusters { get; set; }

        /// <summary>
        /// <para>The policy name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mv-test</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The content of the policy. The value is in JSON format. Valid keys:</para>
        /// <list type="bullet">
        /// <item><description><b>policyMode</b>: the policy type. Default value: requireAttestor.</description></item>
        /// <item><description><b>requiredAttestors</b>: the required attestors.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;PolicyMode&quot;:&quot;requireAttestor&quot;,&quot;RequiredAttestors&quot;:[&quot;test-xcs-04-12-heyuan&quot;]}</para>
        /// </summary>
        [NameInMap("Policy")]
        [Validation(Required=false)]
        public string Policy { get; set; }

        /// <summary>
        /// <para>The remarks.</para>
        /// <remarks>
        /// <para>Note: This parameter is actually required. If it is not provided, the API returns InvalidParam (HTTP 400) with the error message The parameter Remark should not be empty.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>remark test</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The ID of the member account in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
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
        /// <para>59.82.XXX.XXX</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

        /// <summary>
        /// <para>The status of the policy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>enabled</b>: enables the policy.</description></item>
        /// <item><description><b>disabled</b>: disables the policy.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>enabled</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
