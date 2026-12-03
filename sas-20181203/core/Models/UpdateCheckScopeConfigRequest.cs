// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class UpdateCheckScopeConfigRequest : TeaModel {
        /// <summary>
        /// <para>The JSON string for the automatic scan configuration. Fields:</para>
        /// <list type="bullet">
        /// <item><description><b>autoInclude</b>: specifies whether to enable automatic scanning. Valid values: <b>true</b> (enabled) and <b>false</b> (disabled).</description></item>
        /// <item><description><b>autoRule</b>: the enablement configuration.</description></item>
        /// <item><description><b>ruleOperator</b>: the enablement configuration rule. Valid value: <b>include</b>.</description></item>
        /// <item><description><b>operator</b>: the logical operator. Valid value: <b>or</b>.</description></item>
        /// <item><description><b>rule</b>: the rule.</description></item>
        /// <item><description><b>condition</b>: the rule condition. Valid values: <b>vendor</b> (vendor), <b>assetType</b> (primary asset type), and <b>assetSubType</b> (secondary asset type).<remarks>
        /// <para>For more information about the specific meanings, refer to the <a href="~~GetCloudAssetCriteria~~">GetCloudAssetCriteria</a> operation.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// <para>If AutoType is set to 1 (enable automatic scanning), this parameter is required and must be a valid JSON configuration string. If AutoType is set to 0, this parameter is optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;{&quot;autoInclude&quot;:true,&quot;autoRule&quot;:{&quot;ruleOperator&quot;:&quot;include&quot;,&quot;operator&quot;:&quot;or&quot;,&quot;rule&quot;:[{&quot;condition&quot;:&quot;assetSubType&quot;,&quot;ruleOperator&quot;:&quot;include&quot;,&quot;value&quot;:[{&quot;vendor&quot;:&quot;0&quot;,&quot;assetType&quot;:&quot;0&quot;,&quot;assetSubType&quot;:&quot;100&quot;}]}]}}&quot;</para>
        /// </summary>
        [NameInMap("AutoConfig")]
        [Validation(Required=false)]
        public string AutoConfig { get; set; }

        /// <summary>
        /// <para>The type of the automatic scan configuration. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: disable automatic scanning</description></item>
        /// <item><description><b>1</b>: automatically scan new cloud assets</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("AutoType")]
        [Validation(Required=false)]
        public int? AutoType { get; set; }

        /// <summary>
        /// <para>The configuration ID. You can call the <a href="~~GetCheckScopeConfig~~">GetCheckScopeConfig</a> operation to query this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00cfa8161da093089e6804ba6a33****</para>
        /// </summary>
        [NameInMap("ConfigId")]
        [Validation(Required=false)]
        public string ConfigId { get; set; }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud account that is the primary account of the member accounts of the resource folder. You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to query this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The type of the scan scope configuration. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: scan by instance</description></item>
        /// <item><description><b>3</b>: scan all</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public int? Type { get; set; }

    }

}
