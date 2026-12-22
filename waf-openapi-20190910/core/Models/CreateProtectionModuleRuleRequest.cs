// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class CreateProtectionModuleRuleRequest : TeaModel {
        /// <summary>
        /// <para>The protection feature to configure. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>waf-codec</b>: decoding settings of the rule protection DPI engine.</para>
        /// </description></item>
        /// <item><description><para><b>tamperproof</b>: website tamper-proofing rule configuration.</para>
        /// </description></item>
        /// <item><description><para><b>dlp</b>: sensitive information leakage prevention rule configuration.</para>
        /// </description></item>
        /// <item><description><para><b>ng_account</b>: account security rule configuration.</para>
        /// </description></item>
        /// <item><description><para><b>antifraud</b>: data risk control request configuration.</para>
        /// </description></item>
        /// <item><description><para><b>antifraud_js</b>: data risk control JavaScript insertion page configuration.</para>
        /// </description></item>
        /// <item><description><para><b>bot_algorithm</b>: intelligent algorithm rules for bot management.</para>
        /// </description></item>
        /// <item><description><para><b>bot_wxbb_pkg</b>: version protection rules for app protection.</para>
        /// </description></item>
        /// <item><description><para><b>bot_wxbb</b>: path protection rules for app protection.</para>
        /// </description></item>
        /// <item><description><para><b>ac_custom</b>: custom protection policy rule configuration.</para>
        /// </description></item>
        /// <item><description><para><b>whitelist</b>: whitelist rule configuration.</para>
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
        /// <para>The domain name for which you want to add a protection rule configuration.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/86373.html">DescribeDomainNames</a> operation to query all domain names that are added to WAF for protection.</para>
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
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/140857.html">DescribeInstanceInfo</a> operation to query instance ID of the current WAF instance.</para>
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
        /// <para>The ID of the resource group to which the WAF instance belongs in Resource Management. Default value: empty, which indicates the default resource group.</para>
        /// <para>For more information about resource groups, see <a href="https://help.aliyun.com/document_detail/94485.html">Create a resource group</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-atstuj3rtop****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The rule configuration content, which is a JSON string constructed from a series of parameters.</para>
        /// <remarks>
        /// <para>The specific parameters vary based on the specified protection module (<b>DefenseType</b>). For more information, see the detailed description of the Rule parameter.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;action&quot;:&quot;monitor&quot;,&quot;name&quot;:&quot;test&quot;,&quot;scene&quot;:&quot;custom_acl&quot;,&quot;conditions&quot;:[{&quot;opCode&quot;:1,&quot;key&quot;:&quot;URL&quot;,&quot;values&quot;:&quot;/example&quot;}]}</para>
        /// </summary>
        [NameInMap("Rule")]
        [Validation(Required=false)]
        public string Rule { get; set; }

    }

}
