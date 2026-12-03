// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class UnbindCustomDomainRequest : TeaModel {
        /// <summary>
        /// <para>The custom domain name to be dissociated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>desktop.example.com</para>
        /// </summary>
        [NameInMap("CustomDomain")]
        [Validation(Required=false)]
        public string CustomDomain { get; set; }

        /// <summary>
        /// <para>The business type that corresponds to the custom domain name configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enterprise</para>
        /// </summary>
        [NameInMap("MainBizType")]
        [Validation(Required=false)]
        public string MainBizType { get; set; }

    }

}
