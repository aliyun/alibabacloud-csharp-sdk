// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sophonsoar20220728.Models
{
    public class DescribeEnumItemsRequest : TeaModel {
        /// <summary>
        /// <para>The type of the enumeration value. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>process</b>: the enumeration for handling scenarios.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>process</para>
        /// </summary>
        [NameInMap("EnumType")]
        [Validation(Required=false)]
        public string EnumType { get; set; }

        /// <summary>
        /// <para>The language of the request and response messages. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh_cn</b>: Simplified Chinese. This is the default value.</description></item>
        /// <item><description><b>en_us</b>: English (US).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

    }

}
