// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetProjectRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to search for the project across regions. Default value: false. If set to true, you can search for the project across regions. This feature is available only in specific regions.</para>
        /// </summary>
        [NameInMap("crossRegion")]
        [Validation(Required=false)]
        public bool? CrossRegion { get; set; }

    }

}
