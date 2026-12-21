// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class UpdateWhiteListRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the image registry. &gt; You can call the <a href="~~PageImageRegistry~~">PageImageRegistry</a> operation to obtain this parameter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>19882</para>
        /// </summary>
        [NameInMap("RegistryId")]
        [Validation(Required=false)]
        public long? RegistryId { get; set; }

        /// <summary>
        /// <para>The whitelist. If you want to add multiple IP addresses to the whitelist, separate them with semicolons (;). You can add up to 20 IP addresses. Each entry supports a single IPv4 address or a CIDR block. Only the /8, /16, and /24 subnet masks are supported. If you use commas (,) as separators, the validation fails and an IllegalParameter error (HTTP 400, error code -101) is returned.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.XXX.XXX;192.180.XXX.XXX</para>
        /// </summary>
        [NameInMap("WhiteList")]
        [Validation(Required=false)]
        public string WhiteList { get; set; }

    }

}
