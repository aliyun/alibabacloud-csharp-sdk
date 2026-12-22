// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class ModifyProtectionModuleStatusRequest : TeaModel {
        /// <summary>
        /// <para>The WAF protection feature module. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>waf</b>: the rule protection engine</description></item>
        /// <item><description><b>dld</b>: the depth learning engine</description></item>
        /// <item><description><b>tamperproof</b>: web tamper-proofing</description></item>
        /// <item><description><b>dlp</b>: sensitive information leakage prevention</description></item>
        /// <item><description><b>normalized</b>: proactive defense</description></item>
        /// <item><description><b>bot_crawler</b>: allowed crawlers</description></item>
        /// <item><description><b>bot_intelligence</b>: crawler threat intelligence</description></item>
        /// <item><description><b>antifraud</b>: data risk control</description></item>
        /// <item><description><b>bot_algorithm</b>: intelligent algorithms</description></item>
        /// <item><description><b>bot_wxbb</b>: app protection</description></item>
        /// <item><description><b>bot_wxbb_pkg</b>: version protection in app protection</description></item>
        /// <item><description><b>ac_cc</b>: CC security protection</description></item>
        /// <item><description><b>ac_blacklist</b>: IP blacklist</description></item>
        /// <item><description><b>ac_highfreq</b>: high-frequency web attack blocking in scan protection</description></item>
        /// <item><description><b>ac_dirscan</b>: directory traversal protection in scan protection</description></item>
        /// <item><description><b>ac_scantools</b>: scan tool blocking in scan protection</description></item>
        /// <item><description><b>ac_collaborative</b>: collaborative defense in scan protection</description></item>
        /// <item><description><b>ac_custom</b>: custom protection policy</description></item>
        /// </list>
        /// <remarks>
        /// <para>You can configure only one feature module.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf</para>
        /// </summary>
        [NameInMap("DefenseType")]
        [Validation(Required=false)]
        public string DefenseType { get; set; }

        /// <summary>
        /// <para>The domain name of the website.</para>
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
        /// <para>waf-cn-zz11sr5****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The status of the protection feature module. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: disables the feature module</description></item>
        /// <item><description><b>1</b>: enables the feature module</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ModuleStatus")]
        [Validation(Required=false)]
        public int? ModuleStatus { get; set; }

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
        /// <para>The ID of the resource group to which the WAF instance belongs in Resource Management.</para>
        /// <para>If you do not specify this parameter, the default resource group is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-aekztsixucs****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

    }

}
