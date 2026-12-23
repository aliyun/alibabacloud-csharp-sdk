// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class RemovePdnsUdpIpSegmentRequest : TeaModel {
        /// <summary>
        /// <para>The IP address of the enterprise recursive gateway for public DNS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>39.165.97.159</para>
        /// </summary>
        [NameInMap("Ip")]
        [Validation(Required=false)]
        public string Ip { get; set; }

        /// <summary>
        /// <para>Specifies the language of the request and response. Valid values: zh: Chinese. en: English. Default value: zh.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

    }

}
