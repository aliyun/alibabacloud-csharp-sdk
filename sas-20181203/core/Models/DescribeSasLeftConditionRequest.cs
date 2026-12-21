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
        /// <item><description><b>region</b>: Region.</description></item>
        /// <item><description><b>assetType</b>: Asset type.</description></item>
        /// <item><description><b>tag</b>: Asset tag.</description></item>
        /// <item><description><b>clientStatus</b>: Agent status.</description></item>
        /// <item><description><b>os</b>: Operating system.</description></item>
        /// <item><description><b>safeStatus</b>: Security risk status (baseline check, vulnerability, and security alert).</description></item>
        /// <item><description><b>groupId</b>: Asset group.</description></item>
        /// <item><description><b>status</b>: ECS instance running status.</description></item>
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
        /// <para>The additional filter conditions. The value is a JSON-formatted string. Supported keys:</para>
        /// <list type="bullet">
        /// <item><description><b>assetType</b>: The asset type code.</description></item>
        /// <item><description><b>tag</b>: The asset tag ID.</description></item>
        /// <item><description><b>safeStatus</b>: The security risk type. Valid values: healthCheck (baseline check), vul (vulnerability), and suspicious (security alert).</description></item>
        /// <item><description><b>region</b>: The region ID.</description></item>
        /// <item><description><b>clientStatus</b>: The agent status.</description></item>
        /// <item><description><b>groupId</b>: The asset group ID.</description></item>
        /// <item><description><b>os</b>: The operating system.</description></item>
        /// <item><description><b>remark</b>: The asset remark.</description></item>
        /// <item><description><b>status</b>: The ECS instance status.</description></item>
        /// <item><description><b>importentAssetName</b>: The asset importance.
        /// The assetType, tag, region, clientStatus, groupId, and os parameters support multiple values, which are separated by commas (,).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
        /// </summary>
        [NameInMap("FilterConditions")]
        [Validation(Required=false)]
        public string FilterConditions { get; set; }

        /// <summary>
        /// <para>The language of the request and response. Default value: <b>zh</b>. Valid values:</para>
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
        /// <para>The source IP address of the request. You do not need to specify this parameter. The system automatically obtains the value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.2.XXX.XXX</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

    }

}
