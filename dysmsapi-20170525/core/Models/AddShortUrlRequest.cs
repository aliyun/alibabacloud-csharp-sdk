// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class AddShortUrlRequest : TeaModel {
        /// <summary>
        /// <para>The validity period of the short URL service. Unit: days. The maximum validity period is 90 days.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("EffectiveDays")]
        [Validation(Required=false)]
        public string EffectiveDays { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>Service name of the short URL service. Service name can be up to 13 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Short URL test</para>
        /// </summary>
        [NameInMap("ShortUrlName")]
        [Validation(Required=false)]
        public string ShortUrlName { get; set; }

        /// <summary>
        /// <para>The original URL. The URL can be up to 1,000 characters in length.</para>
        /// <remarks>
        /// <para>Notice: Short Message Service (SMS) does not currently support this operation.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://www.****.com/product/sms">https://www.****.com/product/sms</a></para>
        /// </summary>
        [NameInMap("SourceUrl")]
        [Validation(Required=false)]
        public string SourceUrl { get; set; }

    }

}
