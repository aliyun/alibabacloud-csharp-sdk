// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class GetStoryboardResponseBody : TeaModel {
        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>11-DB8D-4A9A-875B-275798</b></b></b></para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The complete JSON of the storyboard.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;xxx&quot;:&quot;xxx&quot;}</para>
        /// </summary>
        [NameInMap("Storyboard")]
        [Validation(Required=false)]
        public string Storyboard { get; set; }

    }

}
