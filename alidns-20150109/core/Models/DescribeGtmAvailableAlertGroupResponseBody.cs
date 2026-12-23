// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribeGtmAvailableAlertGroupResponseBody : TeaModel {
        /// <summary>
        /// <para>The available alert groups.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;R&amp;D Group&quot;,&quot;GTM Test Group&quot;]</para>
        /// </summary>
        [NameInMap("AvailableAlertGroup")]
        [Validation(Required=false)]
        public string AvailableAlertGroup { get; set; }

        /// <summary>
        /// <para>The unique request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>29D0F8F8-5499-4F6C-9FDC-1EE13BF55925</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
