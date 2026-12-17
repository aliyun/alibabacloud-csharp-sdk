// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeSasLeftConditionRequest : TeaModel {
        /// <summary>
        /// <para>The filter condition type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>region</b>: region</description></item>
        /// <item><description><b>assetType</b>: asset type</description></item>
        /// <item><description><b>tag</b>: asset tag</description></item>
        /// <item><description><b>clientStatus</b>: client status</description></item>
        /// <item><description><b>os</b>: operating system</description></item>
        /// <item><description><b>safeStatus</b>: security risk status (baseline check, vulnerability, and security alert)</description></item>
        /// <item><description><b>groupId</b>: asset group</description></item>
        /// <item><description><b>status</b>: ECS instance running status</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>region</para>
        /// </summary>
        [NameInMap("ConditionType")]
        [Validation(Required=false)]
        public string ConditionType { get; set; }

        /// <summary>
        /// <para>The additional filter conditions. The value is a JSON string. Supported keys:</para>
        /// <list type="bullet">
        /// <item><description><b>assetType</b>: the asset type code.</description></item>
        /// <item><description><b>tag</b>: the asset tag ID.</description></item>
        /// <item><description><b>safeStatus</b>: the security risk type. Valid values: healthCheck (baseline check), vul (vulnerability), and suspicious (security alert).</description></item>
        /// <item><description><b>region</b>: the region ID.</description></item>
        /// <item><description><b>clientStatus</b>: the client status.</description></item>
        /// <item><description><b>groupId</b>: the asset group ID.</description></item>
        /// <item><description><b>os</b>: the operating system.</description></item>
        /// <item><description><b>remark</b>: the asset remark.</description></item>
        /// <item><description><b>status</b>: the ECS instance status.</description></item>
        /// <item><description><b>importentAssetName</b>: the asset importance.
        /// The assetType, tag, region, clientStatus, groupId, and os keys support multiple values separated by commas (,).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
        /// </summary>
        [NameInMap("FilterConditions")]
        [Validation(Required=false)]
        public string FilterConditions { get; set; }

        /// <summary>
        /// <para>The language type of the request and response. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese</description></item>
        /// <item><description><b>en</b>: English</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The source IP address of the request. You do not need to specify this parameter because the system automatically obtains it.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.2.XXX.XXX</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

    }

}
