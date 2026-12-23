// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribePdnsAppKeyRequest : TeaModel {
        /// <summary>
        /// <para>The identifier of the Public DNS AppKey to query or manage.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456_789012</para>
        /// </summary>
        [NameInMap("AppKeyId")]
        [Validation(Required=false)]
        public string AppKeyId { get; set; }

        /// <summary>
        /// <para>The verification code used to query the AppKey secret details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("AuthCode")]
        [Validation(Required=false)]
        public string AuthCode { get; set; }

        /// <summary>
        /// <para>Specifies the language for the request and response. Valid values: zh for Chinese, en for English. Default value: zh.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

    }

}
