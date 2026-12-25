// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DescribeExpressSyncsRequest : TeaModel {
        /// <summary>
        /// <para>The name of the bucket. If this parameter is not specified, all express synchronization groups under the user are queried by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sgw****</para>
        /// </summary>
        [NameInMap("BucketName")]
        [Validation(Required=false)]
        public string BucketName { get; set; }

        /// <summary>
        /// <para>The subdirectory of the bucket. If this parameter is not specified, the express synchronization groups of the bucket are queried. If an empty string is passed, the express synchronization groups in the root directory of the bucket are queried by default.</para>
        /// <remarks>
        /// <para>Scenarios where the bucket name is empty and only the bucket subdirectory is queried are not supported.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>test****</para>
        /// </summary>
        [NameInMap("BucketPrefix")]
        [Validation(Required=false)]
        public string BucketPrefix { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

    }

}
