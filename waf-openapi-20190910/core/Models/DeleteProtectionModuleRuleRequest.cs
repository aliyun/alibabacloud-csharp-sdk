// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class DeleteProtectionModuleRuleRequest : TeaModel {
        /// <summary>
        /// <para>The protection feature module to which the rule to be deleted belongs. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>waf-codec</b>: the decoding settings of the rule protection DPI engine</para>
        /// </description></item>
        /// <item><description><para><b>tamperproof</b>: the website tamper-proofing rule configurations</para>
        /// </description></item>
        /// <item><description><para><b>dlp</b>: the sensitive information leak prevention rule configurations</para>
        /// </description></item>
        /// <item><description><para><b>ng_account</b>: the account security rule configurations</para>
        /// </description></item>
        /// <item><description><para><b>antifraud</b>: the data risk control protection request configurations</para>
        /// </description></item>
        /// <item><description><para><b>antifraud_js</b>: the JavaScript (JS) insertion page configurations for data risk control</para>
        /// </description></item>
        /// <item><description><para><b>bot_algorithm</b>: the intelligent algorithm rules for bot management</para>
        /// </description></item>
        /// <item><description><para><b>bot_wxbb_pkg</b>: the version protection rules for app protection</para>
        /// </description></item>
        /// <item><description><para><b>bot_wxbb</b>: the path protection rules for app protection</para>
        /// </description></item>
        /// <item><description><para><b>ac_custom</b>: the custom mitigation policy rule configurations</para>
        /// </description></item>
        /// <item><description><para><b>whitelist</b>: the whitelist rule configurations</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ac_custom</para>
        /// </summary>
        [NameInMap("DefenseType")]
        [Validation(Required=false)]
        public string DefenseType { get; set; }

        /// <summary>
        /// <para>The domain name for which you want to delete the protection rule.</para>
        /// <remarks>
        /// <para>You can call <a href="https://help.aliyun.com/document_detail/255880.html">DescribeDomainList</a> to query all domain names that are added to WAF.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.aliyundoc.com">www.aliyundoc.com</a></para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>The ID of the WAF instance.</para>
        /// <remarks>
        /// <para>You can call <a href="https://help.aliyun.com/document_detail/140857.html">DescribeInstanceInfo</a> to query the ID of the WAF instance.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf-cn-mp9153****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The region where the WAF instance resides. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>cn-hangzhou</b>: the Chinese mainland</para>
        /// </description></item>
        /// <item><description><para><b>ap-southeast-1</b>: outside the Chinese mainland</para>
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
        /// <para>The ID of the resource group to which the WAF instance belongs in Resource Management. Default value: empty, which indicates the default resource group.</para>
        /// <para>For more information about resource groups, see <a href="https://help.aliyun.com/document_detail/94485.html">Create a resource group</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfm2pz25js****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The ID of the protection rule to be deleted.</para>
        /// <remarks>
        /// <para>You can call <a href="https://help.aliyun.com/document_detail/100398.html">DescribeProtectionModuleRules</a> to query the IDs of all rules in a specified protection module.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>42754</para>
        /// </summary>
        [NameInMap("RuleId")]
        [Validation(Required=false)]
        public long? RuleId { get; set; }

    }

}
