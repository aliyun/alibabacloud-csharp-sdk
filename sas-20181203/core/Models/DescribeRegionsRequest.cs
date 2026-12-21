// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeRegionsRequest : TeaModel {
        /// <summary>
        /// <para>The Alibaba Cloud account UID, which is typically injected by the gateway based on the caller identity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("AliUid")]
        [Validation(Required=false)]
        public long? AliUid { get; set; }

        /// <summary>
        /// <para>The business type, which is used to determine whether a special region uses a special management center. This takes effect when the supported business types configured for the special region include this value or <b>default</b>. If you do not specify this parameter, the default value is <b>default</b>. The valid values are driven by server-side configurations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("BizType")]
        [Validation(Required=false)]
        public string BizType { get; set; }

        /// <summary>
        /// <para>Specifies the ID of the region to query. If you specify this parameter, only the endpoint information for the specified region is returned. If the region is not configured, an empty list is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("QueryRegion")]
        [Validation(Required=false)]
        public string QueryRegion { get; set; }

    }

}
