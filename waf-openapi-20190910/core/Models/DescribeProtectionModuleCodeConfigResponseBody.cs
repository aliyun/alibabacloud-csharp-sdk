// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class DescribeProtectionModuleCodeConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The specific configurations of region codes, represented as a string converted from a JSON array. Each element in the JSON array represents a type of region code and contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><para><b>code</b>: Integer | The type of the region code. Valid values: <b>0</b> (region codes for regions inside the Chinese mainland) and <b>1</b> (region codes for regions outside the Chinese mainland).</para>
        /// </description></item>
        /// <item><description><para><b>name</b>: String | All region codes of this type. Multiple region codes are separated by commas (,). For more information about the specific meanings of region codes, see the descriptions below the <b>Response parameters</b> table.</para>
        /// </description></item>
        /// <item><description><para><b>env</b>: String | Indicates whether the region code is available. Valid values: <b>online</b> (available) and <b>offline</b> (unavailable).</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;code&quot;:0,&quot;name&quot;:&quot;310000,530000,150000,110000,TW_01,220000,510000,120000,640000,340000,370000,140000,440000,450000,650000,320000,360000,130000,410000,330000,460000,420000,430000,MO_01,620000,350000,540000,520000,210000,500000,610000,630000,HK_01,230000&quot;,&quot;env&quot;:&quot;online&quot;}]</para>
        /// </summary>
        [NameInMap("CodeConfigs")]
        [Validation(Required=false)]
        public string CodeConfigs { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BE3911B8-9D96-5B39-8875-503BBC9DA4BF</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
