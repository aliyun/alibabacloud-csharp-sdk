// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class SubmitIspFlushCacheTaskRequest : TeaModel {
        /// <summary>
        /// <para>The idempotency token used to prevent duplicate submissions.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>client-token-123</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The domain name for Refresh Cache.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("DomainName")]
        [Validation(Required=false)]
        public string DomainName { get; set; }

        /// <summary>
        /// <para>The list of Internet service providers (ISPs) for which to refresh the cache. Currently, only TELECOM (China Telecom) is supported.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Isp")]
        [Validation(Required=false)]
        public List<string> Isp { get; set; }

        /// <summary>
        /// <para>The language of the response. Valid values: zh for Chinese and en for English.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

    }

}
