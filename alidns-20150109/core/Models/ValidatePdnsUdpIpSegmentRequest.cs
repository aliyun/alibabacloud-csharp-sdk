// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class ValidatePdnsUdpIpSegmentRequest : TeaModel {
        /// <summary>
        /// <para>The IP address of the Public DNS enterprise recursive gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>39.165.97.159</para>
        /// </summary>
        [NameInMap("Ip")]
        [Validation(Required=false)]
        public string Ip { get; set; }

        /// <summary>
        /// <para>The client IP validation token. The service uses this token to look up cached client IP addresses. If no match is found, the client IP address in the request is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test_token</para>
        /// </summary>
        [NameInMap("IpToken")]
        [Validation(Required=false)]
        public string IpToken { get; set; }

        /// <summary>
        /// <para>Specifies the language of the request and response messages. Valid values: zh for Chinese and en for English. Default value: zh.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

    }

}
