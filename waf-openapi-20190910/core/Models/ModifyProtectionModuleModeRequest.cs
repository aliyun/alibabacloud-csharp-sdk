// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class ModifyProtectionModuleModeRequest : TeaModel {
        /// <summary>
        /// <para>The protection module. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>waf</b>: RegEx protection engine</para>
        /// </description></item>
        /// <item><description><para><b>dld</b>: big data deep learning engine</para>
        /// </description></item>
        /// <item><description><para><b>ac_cc</b>: CC attack protection</para>
        /// </description></item>
        /// <item><description><para><b>antifraud</b>: data risk control</para>
        /// </description></item>
        /// <item><description><para><b>normalized</b>: proactive defense.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf</para>
        /// </summary>
        [NameInMap("DefenseType")]
        [Validation(Required=false)]
        public string DefenseType { get; set; }

        /// <summary>
        /// <para>The domain name that has been added to WAF.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.example.com">www.example.com</a></para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>The ID of the WAF instance.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/140857.html">DescribeInstanceInfo</a> operation to query the ID of the current WAF instance.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf_elasticity-cn-0xldbqt****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The protection mode.</para>
        /// <remarks>
        /// <para>The meaning of the <b>Mode</b> value varies depending on the specified protection module (<b>DefenseType</b>).</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>RegEx protection engine (<b>waf</b>)<list type="bullet">
        /// <item><description><b>0</b>: Block mode.</description></item>
        /// <item><description><b>1</b>: Warn mode.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Big data deep learning engine (<b>dld</b>)<list type="bullet">
        /// <item><description><b>0</b>: Warn mode.</description></item>
        /// <item><description><b>1</b>: Block mode.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>CC attack protection (<b>ac_cc</b>)<list type="bullet">
        /// <item><description><b>0</b>: Protection mode.</description></item>
        /// <item><description><b>1</b>: Protection-emergency mode.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Data risk control (<b>antifraud</b>)<list type="bullet">
        /// <item><description><b>0</b>: Warn mode.</description></item>
        /// <item><description><b>1</b>: Block mode.</description></item>
        /// <item><description><b>2</b>: Strict block mode.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>Proactive defense (<b>normalized</b>)<list type="bullet">
        /// <item><description><b>1</b>: Block mode.</description></item>
        /// <item><description><b>0</b>: Warn mode.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Mode")]
        [Validation(Required=false)]
        public int? Mode { get; set; }

        /// <summary>
        /// <para>The region where the WAF instance is deployed. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>cn-hangzhou</b>: Chinese mainland.</para>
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

    }

}
