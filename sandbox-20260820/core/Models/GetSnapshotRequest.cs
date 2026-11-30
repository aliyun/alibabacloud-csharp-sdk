// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sandbox20260820.Models
{
    public class GetSnapshotRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the team to which the snapshot belongs. This parameter is required. If this parameter is not specified, the API returns a 400 error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>team-0123456789abcdef</para>
        /// </summary>
        [NameInMap("teamID")]
        [Validation(Required=false)]
        public string TeamID { get; set; }

    }

}
