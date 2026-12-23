// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class RemovePdnsAppKeyRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the Public DNS AppKey to query or manage.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456_789012</para>
        /// </summary>
        [NameInMap("AppKeyId")]
        [Validation(Required=false)]
        public string AppKeyId { get; set; }

        /// <summary>
        /// <para>Specifies the language of the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

    }

}
