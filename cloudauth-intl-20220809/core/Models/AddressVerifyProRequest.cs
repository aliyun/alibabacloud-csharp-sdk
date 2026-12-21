// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth_intl20220809.Models
{
    public class AddressVerifyProRequest : TeaModel {
        /// <summary>
        /// <para>The list of allowed countries and regions. Only PHL (Philippines) is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PHL</para>
        /// </summary>
        [NameInMap("AllowedCountry")]
        [Validation(Required=false)]
        public string AllowedCountry { get; set; }

        /// <summary>
        /// <para>The device token collected by the client SDK.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Tk9SSUQuMS*****************ZDNmNWY5NzQxOW1o</para>
        /// </summary>
        [NameInMap("DeviceToken")]
        [Validation(Required=false)]
        public string DeviceToken { get; set; }

        /// <summary>
        /// <para>The product solution to be integrated. Valid values: ADD_VERIFY_PRO.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ADD_VERIFY_PRO</para>
        /// </summary>
        [NameInMap("ProductCode")]
        [Validation(Required=false)]
        public string ProductCode { get; set; }

    }

}
