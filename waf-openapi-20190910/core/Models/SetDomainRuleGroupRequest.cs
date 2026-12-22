// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class SetDomainRuleGroupRequest : TeaModel {
        /// <summary>
        /// <para>The list of domain names for which you want to configure the protection rule group. The value is a string converted from an array.</para>
        /// <para>You can configure multiple domain names at a time in the following format: <c>[&quot;&lt;Domain name 1&gt;&quot;,&quot;&lt;Domain name 2&gt;&quot;,...]</c>.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/255880.html">DescribeDomainList</a> operation to query all domain names that are added to WAF.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;<a href="http://www.aliyundoc.com%22%5D">www.aliyundoc.com&quot;]</a></para>
        /// </summary>
        [NameInMap("Domains")]
        [Validation(Required=false)]
        public string Domains { get; set; }

        /// <summary>
        /// <para>Instance ID of the WAF instance.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/140857.html">DescribeInstanceInfo</a> operation to query instance ID of the current WAF instance.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf-cn-tl32ast****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The region where the WAF instance resides. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>cn-hangzhou</b>: the Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>ap-southeast-1</b>: outside the Chinese mainland.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group to which the website domain name belongs in Resource Management.</para>
        /// <para>If you do not specify this parameter, the default resource group is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfm2pz25js****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The ID of the protection rule group to be applied to the rule protection engine. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1011</b>: the built-in strict rule group of WAF.</description></item>
        /// <item><description><b>1012</b>: the built-in medium rule group of WAF.</description></item>
        /// <item><description><b>1013</b>: the built-in loose rule group of WAF.</description></item>
        /// </list>
        /// <para>In addition to the preceding built-in rule groups, you can also specify the ID of a custom rule group.</para>
        /// <remarks>
        /// <para>You can obtain the ID of a custom rule group on the <b>Protection Rule Group</b> page in the <a href="https://yundun.console.aliyun.com/?p=wafnext">Web Application Firewall console</a>.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1012</para>
        /// </summary>
        [NameInMap("RuleGroupId")]
        [Validation(Required=false)]
        public long? RuleGroupId { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the intelligent rule hosting feature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: disables the feature.</description></item>
        /// <item><description><b>1</b>: enables the feature. This is the default value.</description></item>
        /// </list>
        /// <para>Intelligent rule hosting allows WAF to intelligently learn the behavior patterns of historical service traffic, identify protection rules that may cause false positives for normal services, and automatically configure the web intrusion protection whitelist to bypass the corresponding protection rules in specific service protection scenarios. After the risk of false positives is eliminated, the bypassed protection rules are restored.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("WafAiStatus")]
        [Validation(Required=false)]
        public int? WafAiStatus { get; set; }

        /// <summary>
        /// <para>The version number configured for the current settings to implement optimistic locking.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("WafVersion")]
        [Validation(Required=false)]
        public long? WafVersion { get; set; }

    }

}
