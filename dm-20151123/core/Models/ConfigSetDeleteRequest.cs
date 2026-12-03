// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class ConfigSetDeleteRequest : TeaModel {
        /// <summary>
        /// <para>The IDs of the configuration sets. Separate multiple IDs with commas. Required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a3xxxfee-f95e-459c-a15e-fd5xxxxxx1ba</para>
        /// </summary>
        [NameInMap("Ids")]
        [Validation(Required=false)]
        public string Ids { get; set; }

        /// <summary>
        /// <para>Specifies whether to force delete the sender address associate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsForce")]
        [Validation(Required=false)]
        public bool? IsForce { get; set; }

    }

}
