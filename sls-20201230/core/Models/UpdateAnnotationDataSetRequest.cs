// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class UpdateAnnotationDataSetRequest : TeaModel {
        /// <summary>
        /// <para>The request struct for the dataset.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public MLDataSetParam Body { get; set; }

    }

}
