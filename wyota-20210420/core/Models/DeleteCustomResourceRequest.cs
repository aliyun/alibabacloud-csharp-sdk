// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class DeleteCustomResourceRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the custom resource task to delete.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cr-***</para>
        /// </summary>
        [NameInMap("CustomResourceId")]
        [Validation(Required=false)]
        public string CustomResourceId { get; set; }

        /// <summary>
        /// <para>The business type to which the custom resource belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enterprise</para>
        /// </summary>
        [NameInMap("MainBizType")]
        [Validation(Required=false)]
        public string MainBizType { get; set; }

    }

}
