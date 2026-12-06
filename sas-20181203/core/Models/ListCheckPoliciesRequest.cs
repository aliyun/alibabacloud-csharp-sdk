// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListCheckPoliciesRequest : TeaModel {
        /// <summary>
        /// <para>The types of policies to query. By default, both custom and system predefined policies are queried.</para>
        /// </summary>
        [NameInMap("CheckTypes")]
        [Validation(Required=false)]
        public List<string> CheckTypes { get; set; }

        /// <summary>
        /// <para>The page number of the page to return. Pages start from page <b>1</b>. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The ID of the associated parent policy.
        /// The dependency hierarchy from lowest to highest is section &gt; requirement &gt; standard.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000000000002</para>
        /// </summary>
        [NameInMap("DependentPolicyId")]
        [Validation(Required=false)]
        public long? DependentPolicyId { get; set; }

        /// <summary>
        /// <para>The language of the request and response. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese.</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The number of check item entries displayed per page during paging in a paged query. Default value: <b>50</b>, which indicates that 50 check item entries are displayed per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the added classification setting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000000000001</para>
        /// </summary>
        [NameInMap("PolicyId")]
        [Validation(Required=false)]
        public long? PolicyId { get; set; }

        /// <summary>
        /// <para>The name of the added classification setting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testPolicyName</para>
        /// </summary>
        [NameInMap("PolicyShowName")]
        [Validation(Required=false)]
        public string PolicyShowName { get; set; }

        /// <summary>
        /// <para>The policy type of the custom check item rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>STANDARD</b>: standard.</description></item>
        /// <item><description><b>REQUIREMENT</b>: requirement.</description></item>
        /// <item><description><b>SECTION</b>: section.</description></item>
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
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain the value of this parameter.</para>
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
        /// <item><description><b>AISPM</b>: AI security posture management (AI-SPM).</description></item>
        /// <item><description><b>IDENTITY_PERMISSION</b>: identity and permission management (CIEM).</description></item>
        /// <item><description><b>RISK</b>: security risk.</description></item>
        /// <item><description><b>COMPLIANCE</b>: compliance risk.</description></item>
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
