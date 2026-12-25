// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyHybridProxyPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The name of the proxy cluster.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sas-proxy</para>
        /// </summary>
        [NameInMap("ClusterName")]
        [Validation(Required=false)]
        public string ClusterName { get; set; }

        /// <summary>
        /// <para>Specifies the policy information of the proxy cluster. The value must be a JSON string.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[
        ///     {
        ///         &quot;policyType&quot;: &quot;limitFrequency&quot;,
        ///         &quot;info&quot;:
        ///         [
        ///             {
        ///                 &quot;type&quot;: &quot;file&quot;,
        ///                 &quot;config&quot;: &quot;10&quot;
        ///             }
        ///         ]
        ///     },
        ///     {
        ///         &quot;policyType&quot;: &quot;limitBandWidth&quot;,
        ///         &quot;info&quot;:
        ///         [
        ///             {
        ///                 &quot;type&quot;: &quot;net&quot;
        ///             },
        ///             {
        ///                 &quot;type&quot;: &quot;process&quot;
        ///             }
        ///         ]
        ///     }
        /// ]</para>
        /// </summary>
        [NameInMap("PolicyInfo")]
        [Validation(Required=false)]
        public string PolicyInfo { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder. The ID is an Alibaba Cloud account ID.</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain the value of this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
