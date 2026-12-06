// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class UpdateCheckPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the associated parent policy.</para>
        /// <para>(The dependency hierarchy from lowest to highest is section, requirement, and standard.)</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000000000002</para>
        /// </summary>
        [NameInMap("DependentPolicyId")]
        [Validation(Required=false)]
        public long? DependentPolicyId { get; set; }

        /// <summary>
        /// <para>The ID of the custom policy.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~ListCheckPolicies~~">ListCheckPolicies</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000000000001</para>
        /// </summary>
        [NameInMap("PolicyId")]
        [Validation(Required=false)]
        public long? PolicyId { get; set; }

        /// <summary>
        /// <para>The name of the custom classification.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testPolicyName</para>
        /// </summary>
        [NameInMap("PolicyShowName")]
        [Validation(Required=false)]
        public string PolicyShowName { get; set; }

        /// <summary>
        /// <para>The policy classification type of the custom check item rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>STANDARD</b>: Standard.</description></item>
        /// <item><description><b>REQUIREMENT</b>: Requirement.</description></item>
        /// <item><description><b>SECTION</b>: Section.</description></item>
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
        /// <para>The ID of the resource folder member accounts (Alibaba Cloud account).</para>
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

        /// <summary>
        /// <para>The name of the associated policy category. This parameter is required when PolicyType is set to STANDARD. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>AISPM</b>: AI configuration management (AISPM).</description></item>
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
