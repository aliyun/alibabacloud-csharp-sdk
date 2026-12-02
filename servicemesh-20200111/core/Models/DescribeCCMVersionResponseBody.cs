// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeCCMVersionResponseBody : TeaModel {
        /// <summary>
        /// <para>The CCM version information for all data plane clusters.</para>
        /// </summary>
        [NameInMap("CCMVersions")]
        [Validation(Required=false)]
        public Dictionary<string, CCMVersionsValue> CCMVersions { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BD65C0AD-D3C6-48D3-8D93-38D2015C****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
