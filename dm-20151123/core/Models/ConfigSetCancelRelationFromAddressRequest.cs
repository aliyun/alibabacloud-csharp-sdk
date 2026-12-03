// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class ConfigSetCancelRelationFromAddressRequest : TeaModel {
        /// <summary>
        /// <para>The sender address. Required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:test@example.com">test@example.com</a></para>
        /// </summary>
        [NameInMap("FromAddress")]
        [Validation(Required=false)]
        public string FromAddress { get; set; }

        /// <summary>
        /// <para>The ID of the configuration set. Required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a3xxxfee-f95e-459c-a15e-fd5xxxxxx1ba</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

    }

}
