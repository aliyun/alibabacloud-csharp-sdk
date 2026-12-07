// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class CheckCustomDomainCnameBindRequest : TeaModel {
        /// <summary>
        /// <para>The domain name whose binding status is to be checked.</para>
        /// 
        /// <b>Example:</b>
        /// <para>desktop.example.com</para>
        /// </summary>
        [NameInMap("CustomDomain")]
        [Validation(Required=false)]
        public string CustomDomain { get; set; }

        /// <summary>
        /// <para>The primary business type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enterprise</para>
        /// </summary>
        [NameInMap("MainBizType")]
        [Validation(Required=false)]
        public string MainBizType { get; set; }

    }

}
