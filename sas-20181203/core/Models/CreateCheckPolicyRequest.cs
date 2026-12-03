// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class CreateCheckPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the associated parent policy.</para>
        /// <para>(The dependency hierarchy from lowest to highest is section &gt; requirement &gt; standard.)</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("DependentPolicyId")]
        [Validation(Required=false)]
        public long? DependentPolicyId { get; set; }

        /// <summary>
        /// <para>The name of the custom policy.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TestPolicyName</para>
        /// </summary>
        [NameInMap("PolicyShowName")]
        [Validation(Required=false)]
        public string PolicyShowName { get; set; }

        /// <summary>
        /// <para>The policy classification type of the custom check item rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>STANDARD</b>: Adds a standard.</description></item>
        /// <item><description><b>REQUIREMENT</b>: Adds a requirement.</description></item>
        /// <item><description><b>SECTION</b>: Adds a section.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>STANDARD</para>
        /// </summary>
        [NameInMap("PolicyType")]
        [Validation(Required=false)]
        public string PolicyType { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to retrieve this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The name of the associated policy category. This parameter is required when PolicyType is set to STANDARD. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>AISPM</b>: AI configuration management (AISPM).</description></item>
        /// <item><description><b>IDENTITY_PERMISSION</b>: Identity and permission management (CIEM).</description></item>
        /// <item><description><b>RISK</b>: Security risk.</description></item>
        /// <item><description><b>COMPLIANCE</b>: Compliance risk.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>AISPM</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
