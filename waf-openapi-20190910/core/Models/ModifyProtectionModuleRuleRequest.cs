// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class ModifyProtectionModuleRuleRequest : TeaModel {
        /// <summary>
        /// <para>The protection feature module to which the rule configuration belongs. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>tamperproof</b>: web tamper-proofing rules.</para>
        /// </description></item>
        /// <item><description><para><b>dlp</b>: sensitive information leak prevention rules.</para>
        /// </description></item>
        /// <item><description><para><b>ng_account</b>: account security rules.</para>
        /// </description></item>
        /// <item><description><para><b>bot_intelligence</b>: crawler threat intelligence.</para>
        /// </description></item>
        /// <item><description><para><b>antifraud</b>: data risk control protection requests.</para>
        /// </description></item>
        /// <item><description><para><b>antifraud_js</b>: data risk control JS insertion pages.</para>
        /// </description></item>
        /// <item><description><para><b>bot_algorithm</b>: intelligent algorithm rules for bot management.</para>
        /// </description></item>
        /// <item><description><para><b>bot_wxbb_pkg</b>: version protection rules for app protection.</para>
        /// </description></item>
        /// <item><description><para><b>bot_wxbb</b>: path protection rules for app protection.</para>
        /// </description></item>
        /// <item><description><para><b>ac_blacklist</b>: IP blacklist rules.</para>
        /// </description></item>
        /// <item><description><para><b>ac_highfreq</b>: automatic blocking rules for high-frequency web attack IP addresses.</para>
        /// </description></item>
        /// <item><description><para><b>ac_dirscan</b>: folder scan protection rules.</para>
        /// </description></item>
        /// <item><description><para><b>ac_custom</b>: custom mitigation policy rules.</para>
        /// </description></item>
        /// <item><description><para><b>whitelist</b>: whitelist rules.</para>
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
        /// <para>The domain name whose rule configurations you want to modify.</para>
        /// <remarks>
        /// <para>You can call <a href="https://help.aliyun.com/document_detail/86373.html">DescribeDomainNames</a> to query all domain names that are added to WAF for protection.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.example.com">www.example.com</a></para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>Instance ID of the WAF instance.</para>
        /// <remarks>
        /// <para>You can call <a href="https://help.aliyun.com/document_detail/140857.html">DescribeInstanceInfo</a> to query instance ID of the current WAF instance.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf-cn-0xldbqt****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The version number of the rule configuration to modify.</para>
        /// <remarks>
        /// <para>You can call <a href="https://help.aliyun.com/document_detail/100398.html">DescribeProtectionModuleRules</a> to query the version number of a rule configuration.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("LockVersion")]
        [Validation(Required=false)]
        public long? LockVersion { get; set; }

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
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-aek2lav****s77i</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The rule configuration content, specified as a string converted from a JSON object constructed with a series of parameters.</para>
        /// <remarks>
        /// <para>The specific parameters vary depending on the protection module configuration (<b>DefenseType</b>) you specify. For more information, see the detailed description of the Rule parameter.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;action&quot;:&quot;monitor&quot;,&quot;name&quot;:&quot;test&quot;,&quot;scene&quot;:&quot;custom_acl&quot;,&quot;conditions&quot;:[{&quot;opCode&quot;:1,&quot;key&quot;:&quot;URL&quot;,&quot;values&quot;:&quot;/example&quot;}]}</para>
        /// </summary>
        [NameInMap("Rule")]
        [Validation(Required=false)]
        public string Rule { get; set; }

        /// <summary>
        /// <para>The ID of the rule configuration to modify.</para>
        /// <remarks>
        /// <para>You can call <a href="https://help.aliyun.com/document_detail/100398.html">DescribeProtectionModuleRules</a> to query the IDs of all created rules.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>369998</para>
        /// </summary>
        [NameInMap("RuleId")]
        [Validation(Required=false)]
        public long? RuleId { get; set; }

    }

}
