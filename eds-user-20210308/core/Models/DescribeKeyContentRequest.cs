// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_user20210308.Models
{
    public class DescribeKeyContentRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the API key to query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ak-xxxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("KeyId")]
        [Validation(Required=false)]
        public string KeyId { get; set; }

    }

}
